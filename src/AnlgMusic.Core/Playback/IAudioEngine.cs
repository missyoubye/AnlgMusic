namespace AnlgMusic.Core.Playback;

/// <summary>
/// 播放引擎抽象。桌面走 WASAPI/CoreAudio/ALSA，安卓走 Oboe，iOS 走 CoreAudio，
/// 但上层只认这个接口。
/// </summary>
public interface IAudioEngine : IDisposable
{
    /// <summary>自然播完时触发，上层据此自动下一首。</summary>
    event Action? Ended;

    bool IsPlaying { get; }
    TimeSpan Position { get; }
    TimeSpan Duration { get; }
    double Volume { get; set; }

    /// <summary>频谱包络，0..1，按频段取值，用于推 VU 表指针。</summary>
    double Level(int band);

    /// <summary>下发 8 段均衡增益（dB）。不支持的引擎默认忽略。</summary>
    void SetEq(double[] gainsDb)
    {
    }

    void Load(string uri, TimeSpan duration);
    void Play();
    void Pause();
    void Seek(TimeSpan position);
}

/// <summary>
/// 无音频后端的模拟引擎：按时钟推进进度，用曲目哈希与时间合成一条平滑包络。
/// 骨架阶段用它把 UI、同步和状态机打通，接真引擎时行为不变。
/// </summary>
public sealed class SimulatedEngine : IAudioEngine
{
    private readonly Random _rand = new(20270101);
    private TimeSpan _position;
    private TimeSpan _duration = TimeSpan.FromSeconds(224);
    private DateTime _lastTick = DateTime.UtcNow;
    private double _level;
    private double _levelTarget;

    public bool IsPlaying { get; private set; }
    public double Volume { get; set; } = 0.72;
    public TimeSpan Duration => _duration;

    public TimeSpan Position
    {
        get
        {
            Tick();
            return _position;
        }
    }

    public double Level(int band)
    {
        Tick();
        // 低频重一点，高频轻一点，让指针有来回的活气。
        var weight = band switch
        {
            0 => 1.0,
            1 => 0.82,
            2 => 0.55,
            _ => 0.38
        };
        return Math.Clamp(_level * weight, 0, 1);
    }

    public void Load(string uri, TimeSpan duration)
    {
        _duration = duration <= TimeSpan.Zero ? TimeSpan.FromSeconds(224) : duration;
        _position = TimeSpan.Zero;
        _levelTarget = 0.35;
        _level = 0.2;
        _lastTick = DateTime.UtcNow;
    }

    public void Play()
    {
        _lastTick = DateTime.UtcNow;
        IsPlaying = true;
    }

    public void Pause()
    {
        Tick();
        IsPlaying = false;
    }

    public void Seek(TimeSpan position)
    {
        _position = position < TimeSpan.Zero ? TimeSpan.Zero
            : position > _duration ? _duration
            : position;
        _lastTick = DateTime.UtcNow;
    }

    private void Tick()
    {
        var now = DateTime.UtcNow;
        var dt = now - _lastTick;
        _lastTick = now;
        if (dt > TimeSpan.FromMilliseconds(500))
        {
            dt = TimeSpan.FromMilliseconds(16);
        }

        if (IsPlaying)
        {
            _position += dt;
            if (_position >= _duration)
            {
                _position = _duration;
                IsPlaying = false;
                Ended?.Invoke();
            }
        }

        // 包络：目标值随机跳动，实际值缓慢追，模拟指针的惯性。
        if (_rand.NextDouble() < 0.05 || _levelTarget < 0.02)
        {
            _levelTarget = IsPlaying ? 0.18 + _rand.NextDouble() * 0.72 : 0.02;
        }

        _level += (_levelTarget - _level) * 0.12;
    }

    public event Action? Ended;

    public void Dispose() => IsPlaying = false;
}
