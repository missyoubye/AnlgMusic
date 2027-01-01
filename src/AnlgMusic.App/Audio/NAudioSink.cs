using AnlgMusic.Core.Playback;
using NAudio.Wave;

namespace AnlgMusic.App.Audio;

/// <summary>
/// Windows 输出端点：NAudio 的 WaveOutEvent（waveOut/WASAPI 兼容层）。
/// 引擎推 float 帧进来，这里转 16 位 PCM 交给声卡，中间隔一段环形缓冲，
/// 让解码线程与声卡线程彻底解耦。
/// </summary>
public sealed class NAudioSink : IAudioSink
{
    private readonly object _lock = new();
    private WaveOutEvent? _output;
    private FloatRingProvider? _provider;
    private int _sampleRate = 48000;
    private int _channels = 2;

    public static bool IsAvailable
    {
        get
        {
            if (!OperatingSystem.IsWindows())
            {
                return false;
            }

            // NAudio 2.x 没有稳定的设备计数 API，直接拿默认设备开一次静音流试探，
            // 开得起来就说明有声卡可写。
            try
            {
                using var probe = new WaveOutEvent();
                probe.Init(new SilenceProvider(WaveFormat.CreateIeeeFloatWaveFormat(44100, 2)));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public bool IsRunning { get; private set; }

    public long BufferedFrames
    {
        get
        {
            lock (_lock)
            {
                return _provider?.BufferedFrames ?? 0;
            }
        }
    }

    public void Start(int sampleRate, int channels)
    {
        lock (_lock)
        {
            StopLocked();
            _sampleRate = Math.Max(8000, sampleRate);
            _channels = Math.Clamp(channels, 1, 2);
            _provider = new FloatRingProvider(_sampleRate, _channels, _sampleRate * _channels * 2);
            _output = new WaveOutEvent { DesiredLatency = 150, NumberOfBuffers = 3 };
            _output.Init(_provider);
            _output.Play();
            IsRunning = true;
        }
    }

    public void Write(ReadOnlySpan<float> interleaved)
    {
        FloatRingProvider? provider;
        lock (_lock)
        {
            provider = _provider;
        }

        provider?.Add(interleaved);
    }

    public void Pause()
    {
        lock (_lock)
        {
            _output?.Pause();
        }
    }

    public void Resume()
    {
        lock (_lock)
        {
            _output?.Play();
        }
    }

    public void Stop()
    {
        lock (_lock)
        {
            StopLocked();
        }
    }

    private void StopLocked()
    {
        IsRunning = false;
        try
        {
            _output?.Stop();
            _output?.Dispose();
        }
        catch
        {
            // 设备拔掉就算了
        }

        _output = null;
        _provider?.Release();
        _provider = null;
    }

    public void Dispose() => Stop();

    /// <summary>float 进、16 位 PCM 出，带阻塞式背压：缓冲满了写入方等一会，不会丢帧。</summary>
    private sealed class FloatRingProvider : IWaveProvider
    {
        private readonly object _gate = new();
        private readonly short[] _ring;
        private int _read;
        private int _count;
        private bool _released;

        public FloatRingProvider(int sampleRate, int channels, int capacitySamples)
        {
            WaveFormat = new WaveFormat(sampleRate, 16, channels);
            _ring = new short[Math.Max(capacitySamples, 4096)];
        }

        public WaveFormat WaveFormat { get; }

        public long BufferedFrames => _count / Math.Max(1, WaveFormat.Channels);

        public void Add(ReadOnlySpan<float> samples)
        {
            lock (_gate)
            {
                for (var i = 0; i < samples.Length; i++)
                {
                    while (_count >= _ring.Length && !_released)
                    {
                        Monitor.Wait(_gate, 6);
                    }

                    if (_released)
                    {
                        return;
                    }

                    _ring[(_read + _count) % _ring.Length] = (short)Math.Clamp(samples[i] * 32767f, -32768, 32767);
                    _count++;
                }
            }
        }

        public int Read(byte[] buffer, int offset, int count)
        {
            var samples = count / 2;
            var produced = 0;
            lock (_gate)
            {
                if (_count == 0 && !_released)
                {
                    Monitor.Wait(_gate, 4);
                }

                while (produced < samples && _count > 0)
                {
                    var value = _ring[_read];
                    _read = (_read + 1) % _ring.Length;
                    _count--;
                    buffer[offset + produced * 2] = (byte)(value & 0xFF);
                    buffer[offset + produced * 2 + 1] = (byte)((value >> 8) & 0xFF);
                    produced++;
                }

                Monitor.PulseAll(_gate);
            }

            // 没喂饱就补静音，避免声卡卡壳
            for (var i = produced * 2; i < count; i++)
            {
                buffer[offset + i] = 0;
            }

            return count;
        }

        public void Release()
        {
            lock (_gate)
            {
                _released = true;
                Monitor.PulseAll(_gate);
            }
        }
    }
}
