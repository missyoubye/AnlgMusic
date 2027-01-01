namespace AnlgMusic.Core.Playback;

/// <summary>
/// 音频输出端点。引擎只管往里推 float 帧，具体是 WASAPI、Oboe 还是 CoreAudio
/// 由各端实现，引擎与界面都不做平台判断。
/// </summary>
public interface IAudioSink : IDisposable
{
    /// <summary>已写进硬件缓冲、还没播完的帧数，用来算真实播放位置。</summary>
    long BufferedFrames { get; }

    bool IsRunning { get; }

    void Start(int sampleRate, int channels);

    /// <summary>阻塞推送交错 float 帧（左、右、左、右…）。</summary>
    void Write(ReadOnlySpan<float> interleaved);

    void Pause();

    void Resume();

    void Stop();
}

/// <summary>各端启动时注册自己的输出端点，核心与 UI 只调这里。</summary>
public static class AudioSinks
{
    private static Func<IAudioSink?>? _factory;

    public static void Register(Func<IAudioSink?> factory) => _factory = factory;

    public static IAudioSink? TryCreate()
    {
        try
        {
            return _factory?.Invoke();
        }
        catch
        {
            return null;
        }
    }

    public static bool HasFactory => _factory is not null;
}

/// <summary>
/// 不出声的端点：给无输出设备的机器（CI、出图工具）用，
/// 让整条解码链路照样跑起来，位置和电平都是真数据。
/// </summary>
public sealed class HeadlessSink : IAudioSink
{
    private long _framesWritten;
    private bool _paused;

    public int SampleRate { get; private set; } = 48000;
    public int Channels { get; private set; } = 2;
    public bool IsRunning { get; private set; }
    public long BufferedFrames => IsRunning && !_paused ? 0 : 0;

    public long FramesWritten => _framesWritten;

    public void Start(int sampleRate, int channels)
    {
        SampleRate = sampleRate;
        Channels = channels;
        _framesWritten = 0;
        IsRunning = true;
        _paused = false;
    }

    public void Write(ReadOnlySpan<float> interleaved)
    {
        if (!IsRunning)
        {
            return;
        }

        // 真的按实时速度走，不然出图时进度条会瞬间冲到底。
        var frames = interleaved.Length / Math.Max(1, Channels);
        _framesWritten += frames;
        var ms = frames * 1000.0 / Math.Max(1, SampleRate);
        Thread.Sleep(TimeSpan.FromMilliseconds(Math.Max(1, ms)));
    }

    public void Pause() => _paused = true;

    public void Resume() => _paused = false;

    public void Stop() => IsRunning = false;

    public void Dispose() => IsRunning = false;
}
