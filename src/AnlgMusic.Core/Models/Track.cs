namespace AnlgMusic.Core.Models;

/// <summary>一条曲目。Id 是内容哈希派生的稳定标识，跨端一致。</summary>
public sealed record Track(
    string Id,
    string Title,
    string Artist,
    string Album,
    int DurationMs,
    string? CoverKey = null,
    string SourceId = "local")
{
    public TimeSpan Duration => TimeSpan.FromMilliseconds(DurationMs);
}

/// <summary>音源抽象：本地目录、Subsonic、WebDAV 都实现它，内核不关心具体协议。</summary>
public interface IMusicSource
{
    string Id { get; }
    string DisplayName { get; }

    /// <summary>枚举曲目。同步枚举，调用方自行放到后台线程。</summary>
    IEnumerable<Track> Enumerate();

    /// <summary>把曲目解析成播放引擎可用的地址。</summary>
    string ResolvePlaybackUri(Track track);
}

/// <summary>播放快照：跨端接管时同步的最小状态。</summary>
public sealed record PlaybackSnapshot(
    string TrackId,
    long PositionMs,
    bool IsPlaying,
    string DeviceId,
    DateTimeOffset UpdatedAt);
