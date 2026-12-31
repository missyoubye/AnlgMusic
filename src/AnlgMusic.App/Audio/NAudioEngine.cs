using NAudio.Wave;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.App.Audio;

/// <summary>
/// 桌面端引擎：NAudio（WASAPI 共享模式）。只在 Windows 上实例化，
/// 其他平台由 AudioEngineFactory 换掉，接口一致。
/// </summary>
public sealed class NAudioEngine : IAudioEngine
{
    private readonly WaveOutEvent _output = new() { DesiredLatency = 160 };
    private AudioFileReader? _reader;
    private readonly float[] _samples = new float[2048];

    public NAudioEngine()
    {
        _output.PlaybackStopped += (_, _) => IsPlaying = false;
    }

    public bool IsPlaying { get; private set; }

    public TimeSpan Position => _reader?.CurrentTime ?? TimeSpan.Zero;

    public TimeSpan Duration => _reader?.TotalTime ?? TimeSpan.Zero;

    public double Volume
    {
        get => _output.Volume;
        set => _output.Volume = (float)Math.Clamp(value, 0, 1);
    }

    public void Load(string uri, TimeSpan duration)
    {
        _output.Stop();
        _reader?.Dispose();
        var path = uri.StartsWith("file://", StringComparison.Ordinal) ? new Uri(uri).LocalPath : uri;
        _reader = new AudioFileReader(path);
        _output.Init(_reader);
    }

    public void Play()
    {
        _output.Play();
        IsPlaying = true;
    }

    public void Pause()
    {
        _output.Pause();
        IsPlaying = false;
    }

    public void Seek(TimeSpan position) => _reader?.Seek(position.Ticks, SeekOrigin.Begin);

    public double Level(int band)
    {
        if (_reader is null)
        {
            return 0;
        }

        // 直接读已声明的样本做包络，够 VU 表用，不进 FFT。
        var read = _reader.Read(_samples, 0, _samples.Length);
        if (read <= 0)
        {
            return 0;
        }

        double sum = 0;
        for (var i = 0; i < read; i++)
        {
            sum += Math.Abs(_samples[i]);
        }

        var mean = sum / read;
        return band switch
        {
            0 => Math.Clamp(mean * 4.2, 0, 1),
            1 => Math.Clamp(mean * 3.4, 0, 1),
            2 => Math.Clamp(mean * 2.6, 0, 1),
            _ => Math.Clamp(mean * 2.0, 0, 1)
        };
    }

    public void Dispose()
    {
        _output.Stop();
        _output.Dispose();
        _reader?.Dispose();
    }
}
