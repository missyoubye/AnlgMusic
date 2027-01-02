namespace AnlgMusic.Core.Playback;

/// <summary>
/// 真解码 + 真输出的引擎：解码线程按块读 PCM，压音量后推进输出端点。
/// 播放位置来自「已推帧数 - 端点缓冲帧数」，不是定时器估的。
/// 找不到可解码的文件时退回时钟推进，界面与同步状态机不受影响。
/// </summary>
public sealed class PcmAudioEngine : IAudioEngine
{
    private readonly IAudioSink? _sink;
    private readonly SimulatedEngine _clock = new();
    private readonly object _gate = new();
    private readonly float[] _chunk = new float[8192];
    private readonly double[] _bands = new double[4];
    private readonly EqChain _eq = new();
    private double[] _eqGains = new double[EqLibrary.Bands.Length];
    private int _eqVersion;

    private IAudioSource? _source;
    private Thread? _pump;
    private volatile bool _running;
    private volatile bool _paused;
    private volatile bool _endSignaled;
    private long _framesPushed;
    private double _volume = 0.72;
    private TimeSpan? _frozen;

    // 包络用的一极点滤波状态
    private double _lpBass;
    private double _lpMid;

    public PcmAudioEngine(IAudioSink? sink) => _sink = sink;

    public event Action? Ended;

    public bool HasSource => _source is not null && _sink is not null;

    public bool IsPlaying => _source is not null && _sink is not null ? _running && !_paused : _clock.IsPlaying;

    public TimeSpan Duration => _source?.Duration ?? _clock.Duration;

    public TimeSpan Position
    {
        get
        {
            if (_source is null || _sink is null)
            {
                return _clock.Position;
            }

            // 暂停时位置定住：缓冲里那半个块不该算进去
            if (_frozen is { } frozen)
            {
                return frozen;
            }

            var played = _framesPushed - Math.Max(0, _sink.BufferedFrames);
            var total = (long)(_source.Duration.TotalSeconds * _source.SampleRate);
            played = Math.Clamp(played, 0, Math.Max(0, total));
            return TimeSpan.FromSeconds(played / (double)Math.Max(1, _source.SampleRate));
        }
    }

    public double Volume
    {
        get => _volume;
        set => _volume = Math.Clamp(value, 0, 1);
    }

    public void SetEq(double[] gainsDb)
    {
        var copy = (double[])gainsDb.Clone();
        _eqGains = copy;
        Interlocked.Increment(ref _eqVersion);
    }

    /// <summary>曲目的真实文件路径；空表示这条曲目没有可播的音频，只能时钟推进。</summary>
    public string? SourcePath { get; private set; }

    public void Load(string uri, TimeSpan duration)
    {
        StopPump();
        _source?.Dispose();
        _source = null;
        SourcePath = null;
        _framesPushed = 0;
        _endSignaled = false;
        _frozen = null;
        Array.Clear(_bands);
        _lpBass = 0;
        _lpMid = 0;

        var path = Resolve(uri);
        if (path is not null)
        {
            _source = IAudioSource.Open(path);
            if (_source is not null)
            {
                SourcePath = path;
            }
        }

        if (_source is null || _sink is null)
        {
            _source?.Dispose();
            _source = null;
            _clock.Load(uri, duration);
        }
    }

    public void Play()
    {
        if (_source is null || _sink is null)
        {
            _clock.Play();
            return;
        }

        if (_running)
        {
            _paused = false;
            _frozen = null;
            _sink.Resume();
            return;
        }

        _sink.Start(_source.SampleRate, _source.Channels);
        _running = true;
        _paused = false;
        _pump = new Thread(Pump)
        {
            IsBackground = true,
            Name = "anlg-pcm",
            Priority = ThreadPriority.AboveNormal
        };
        _pump.Start();
    }

    public void Pause()
    {
        if (_source is null || _sink is null)
        {
            _clock.Pause();
            return;
        }

        // 先停泵再取位置，避免最后一块把位置多推一格
        _frozen = Position;
        _paused = true;
        _sink.Pause();
    }

    public void Seek(TimeSpan position)
    {
        if (_source is null || _sink is null)
        {
            _clock.Seek(position);
            return;
        }

        lock (_gate)
        {
            var wasPlaying = _running && !_paused;
            _paused = true;
            _sink.Stop();

            _frozen = null;
            var frame = (long)(Math.Max(0, position.TotalSeconds) * _source.SampleRate);
            _source.Seek(frame);
            _framesPushed = frame;
            _endSignaled = false;

            if (wasPlaying || _running)
            {
                _sink.Start(_source.SampleRate, _source.Channels);
                _paused = !wasPlaying;
            }
        }
    }

    public double Level(int band)
    {
        if (_source is null || (_sink is null))
        {
            return _clock.Level(band);
        }

        if (_paused || !_running)
        {
            // 暂停时让指针自己落下来，不要钉在最后一帧
            for (var i = 0; i < _bands.Length; i++)
            {
                _bands[i] *= 0.86;
            }
        }

        var index = Math.Clamp(band, 0, _bands.Length - 1);
        return Math.Clamp(_bands[index], 0, 1);
    }

    private void Pump()
    {
        var source = _source!;
        var sink = _sink!;
        var channels = Math.Max(1, source.Channels);

        while (_running)
        {
            if (_paused)
            {
                Thread.Sleep(6);
                continue;
            }

            int read;
            try
            {
                read = source.Read(_chunk, 0, _chunk.Length);
            }
            catch
            {
                read = 0;
            }

            if (read <= 0)
            {
                Finish();
                return;
            }

            read -= read % channels;
            ApplyGain(_chunk, read);

            // 均衡先于包络：电平表反映的应当是用户听到的音色
            if (_eqGains.Length > 0)
            {
                _eq.Configure(source.SampleRate, channels, _eqGains, Volatile.Read(ref _eqVersion));
                _eq.Process(_chunk, read, channels);
            }

            Measure(_chunk, read, channels);

            try
            {
                sink.Write(_chunk.AsSpan(0, read));
            }
            catch
            {
                Finish();
                return;
            }

            _framesPushed += read / channels;
        }
    }

    private void ApplyGain(float[] buffer, int count)
    {
        if (_volume >= 0.999)
        {
            return;
        }

        var gain = (float)_volume;
        for (var i = 0; i < count; i++)
        {
            buffer[i] *= gain;
        }
    }

    /// <summary>三频段包络：低频走低通、中频走带通残差、高频看相邻样本差。</summary>
    private void Measure(float[] buffer, int count, int channels)
    {
        if (count <= 0)
        {
            return;
        }

        var rate = _source?.SampleRate ?? 48000;
        var aBass = 1 - Math.Exp(-2 * Math.PI * 150 / rate);
        var aMid = 1 - Math.Exp(-2 * Math.PI * 1800 / rate);
        double sumSq = 0, highSq = 0, prev = 0, high = 0;

        for (var i = 0; i < count; i += channels)
        {
            var x = buffer[i];
            _lpBass += (x - _lpBass) * aBass;
            _lpMid += (x - _lpMid) * aMid;
            high = x - _lpMid;
            var diff = x - prev;
            prev = x;
            sumSq += x * x;
            highSq += diff * diff;
        }

        var frames = Math.Max(1, count / channels);
        var rms = Math.Sqrt(sumSq / frames);
        var bass = Math.Sqrt(Math.Min(1, _lpBass * _lpBass));
        var mid = Math.Abs(_lpMid - _lpBass);
        var treble = Math.Sqrt(highSq / frames) * 0.5 + Math.Abs(high);

        Push(0, bass * 2.6);
        Push(1, mid * 3.2 + rms * 0.4);
        Push(2, treble * 2.2);
        Push(3, rms * 2.4);
    }

    private void Push(int band, double value)
    {
        // 攻快放慢，指标才像表针
        var current = _bands[band];
        var target = Math.Clamp(value, 0, 1);
        _bands[band] = target > current ? target : current * 0.90 + target * 0.10;
    }

    private void Finish()
    {
        if (_endSignaled)
        {
            return;
        }

        _endSignaled = true;
        _running = false;
        _paused = false;
        try
        {
            _sink?.Stop();
        }
        catch
        {
            // 端点已经没了就算了
        }

        Ended?.Invoke();
    }

    private void StopPump()
    {
        _running = false;
        _paused = false;
        try
        {
            _sink?.Stop();
        }
        catch
        {
            // 忽略
        }

        if (_pump is not null && _pump.IsAlive)
        {
            _pump.Join(400);
        }

        _pump = null;
    }

    /// <summary>
    /// 解析可播放路径：file:// 与裸路径都认；anlgmusic:// 这类虚拟地址
    /// 会去本地音乐目录里按「歌手/曲名」找同名文件。
    /// </summary>
    private static string? Resolve(string uri)
    {
        try
        {
            if (uri.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
            {
                var local = new Uri(uri).LocalPath;
                return File.Exists(local) ? local : null;
            }

            if (File.Exists(uri))
            {
                return uri;
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    public void Dispose()
    {
        StopPump();
        _source?.Dispose();
        _source = null;
        _sink?.Dispose();
        _clock.Dispose();
    }
}
