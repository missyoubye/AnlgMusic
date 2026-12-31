namespace AnlgMusic.Core.Platform;

/// <summary>系统媒体会话要显示的信息，桌面/安卓/iOS/浏览器各自翻译成自家格式。</summary>
public sealed record MediaSessionInfo(
    string Title,
    string Artist,
    string Album,
    TimeSpan Duration,
    TimeSpan Position,
    bool IsPlaying,
    string? ArtUri);

public enum MediaCommand
{
    Play,
    Pause,
    Toggle,
    Next,
    Previous,
    Stop,
    SeekTo
}

/// <summary>
/// 媒体会话：桌面 SMTC / MPRIS、安卓 MediaSession + 通知栏、iOS NowPlaying、浏览器 navigator.mediaSession。
/// UI 只认这个接口，不判断平台。
/// </summary>
public interface IMediaSessionService
{
    bool IsAvailable { get; }
    void Update(MediaSessionInfo info);
    void Bind(Action<MediaCommand, TimeSpan?> handler);
    void Clear();
}

/// <summary>
/// 后台音频宿主。安卓 = ForegroundService（必须，否则锁屏几秒就被系统回收），
/// iOS = AVAudioSession + 后台音频权限，桌面与浏览器为空实现。
/// </summary>
public interface IBackgroundAudioHost
{
    bool IsSupported { get; }
    void Acquire(string reason);
    void Release();
}

public interface IPlatformPaths
{
    string DatabasePath { get; }
    string CacheDirectory { get; }
}

public sealed class NullMediaSession : IMediaSessionService
{
    public bool IsAvailable => false;
    public void Update(MediaSessionInfo info) { }
    public void Bind(Action<MediaCommand, TimeSpan?> handler) { }
    public void Clear() { }
}

public sealed class NullBackgroundHost : IBackgroundAudioHost
{
    public bool IsSupported => false;
    public void Acquire(string reason) { }
    public void Release() { }
}

public sealed class DefaultPlatformPaths : IPlatformPaths
{
    public DefaultPlatformPaths(string? root = null)
    {
        root ??= Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AnlgMusic");
        Directory.CreateDirectory(root);
        DatabasePath = Path.Combine(root, "anlgmusic.db");
        CacheDirectory = Path.Combine(root, "cache");
        Directory.CreateDirectory(CacheDirectory);
    }

    public string DatabasePath { get; }
    public string CacheDirectory { get; }
}
