using AnlgMusic.Core.Models;

namespace AnlgMusic.Core.Platform;

/// <summary>平台专属能力的唯一入口。核心与 UI 只从这里取，不出现任何平台判断。</summary>
public interface IPlatformService
{
    string Name { get; }
    IMediaSessionService MediaSession { get; }
    IBackgroundAudioHost BackgroundAudio { get; }
    IPlatformPaths Paths { get; }
}

/// <summary>当前平台实现。各端启动时赋值一次，之后全局读到的是同一套接口。</summary>
public static class PlatformServices
{
    private static IPlatformService? _current;

    public static IPlatformService Current => _current ??= new PortablePlatformService();

    public static void Use(IPlatformService services) => _current = services;
}

/// <summary>兜底实现：桌面与浏览器都用它，能力缺失时安静退化。</summary>
public sealed class PortablePlatformService : IPlatformService
{
    public PortablePlatformService(string name = "portable", IPlatformPaths? paths = null)
    {
        Name = name;
        Paths = paths ?? new DefaultPlatformPaths();
    }

    public string Name { get; }
    public IMediaSessionService MediaSession { get; } = new NullMediaSession();
    public IBackgroundAudioHost BackgroundAudio { get; } = new NullBackgroundHost();
    public IPlatformPaths Paths { get; }
}

/// <summary>音源抽象放在这里，避免 UI 层直接碰文件系统或网络协议。</summary>
public interface ILibrarySource
{
    IReadOnlyList<Track> Scan();
    string UriFor(Track track);
}
