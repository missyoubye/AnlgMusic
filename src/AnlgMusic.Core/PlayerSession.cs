using AnlgMusic.Core.Library;
using AnlgMusic.Core.Models;
using AnlgMusic.Core.Playback;
using AnlgMusic.Core.Sync;

namespace AnlgMusic.Core;

/// <summary>
/// 一次会话：曲库视图 + 变更日志 + 播放引擎 + 当前播放状态。
/// 桌面、安卓、浏览器三端共用这一个类；平台差异只在引擎与存储实现里。
/// </summary>
public sealed class PlayerSession : IDisposable
{
    private readonly OpLog _log = new();
    private readonly LamportClock _clock = new();
    private int _index = -1;
    private DateTimeOffset _lastReport = DateTimeOffset.MinValue;

    public PlayerSession(string deviceName, IAudioEngine? engine = null, IEnumerable<Track>? seed = null)
    {
        DeviceName = deviceName;
        DeviceId = $"{deviceName}-{Op.Fingerprint(Environment.MachineName + deviceName).Substring(0, 4)}";
        Library = new CrdtLibrary();
        Engine = engine ?? new SimulatedEngine();

        Engine.Ended += () => Next(autoPlay: true);

        Seed(seed ?? SampleCatalog.Tracks);
    }

    public string DeviceId { get; }
    public string DeviceName { get; }
    public CrdtLibrary Library { get; }
    public IAudioEngine Engine { get; }
    public OpLog Log => _log;

    public event Action? StateChanged;

    public Track? Current => _index >= 0 && _index < Library.Playlist.Count ? Library.Playlist[_index] : null;

    public int CurrentIndex => _index;

    public bool IsPlaying => Engine.IsPlaying;

    public TimeSpan Position => Engine.Position;

    public TimeSpan Duration => Current?.Duration ?? Engine.Duration;

    /// <summary>把曲目灌进曲库（本地扫描或首次启动的示例曲库）。</summary>
    public void Seed(IEnumerable<Track> tracks)
    {
        foreach (var track in tracks)
        {
            if (Library.Find(track.Id) is not null)
            {
                continue;
            }

            Write(OpKind.TrackAdded, track.Id, TrackCodec.Encode(track));
            Write(OpKind.PlaylistAdded, track.Id, null);
        }

        if (_index < 0 && Library.Playlist.Count > 0)
        {
            Select(0, autoPlay: false);
        }

        StateChanged?.Invoke();
    }

    public void Select(int index, bool autoPlay = true)
    {
        var playlist = Library.Playlist;
        if (index < 0 || index >= playlist.Count)
        {
            return;
        }

        _index = index;
        var track = playlist[index];
        var uri = Path.IsPathRooted(track.SourceId) || track.SourceId.StartsWith("file:", StringComparison.OrdinalIgnoreCase)
            ? track.SourceId
            : $"anlgmusic://{track.SourceId}/{track.Id}";
        Engine.Load(uri, track.Duration);
        if (autoPlay)
        {
            Engine.Play();
        }

        StateChanged?.Invoke();
    }

    public void TogglePlay()
    {
        if (IsPlaying)
        {
            Engine.Pause();
        }
        else
        {
            Engine.Play();
        }

        ReportProgress(force: true);
        StateChanged?.Invoke();
    }

    public void Next(bool autoPlay = true)
    {
        var count = Library.Playlist.Count;
        if (count == 0)
        {
            return;
        }

        Select((_index + 1) % count, autoPlay);
    }

    public void Previous()
    {
        var count = Library.Playlist.Count;
        if (count == 0)
        {
            return;
        }

        Select((_index - 1 + count) % count, autoPlay: true);
    }

    public void SeekFraction(double fraction)
    {
        var target = TimeSpan.FromMilliseconds(Duration.TotalMilliseconds * Math.Clamp(fraction, 0, 1));
        Engine.Seek(target);
        ReportProgress(force: true);
        StateChanged?.Invoke();
    }

    public void ToggleFavorite()
    {
        var current = Current;
        if (current is null)
        {
            return;
        }

        var kind = Library.IsFavorite(current.Id) ? OpKind.Unfavorited : OpKind.Favorited;
        Write(kind, current.Id, null);
        StateChanged?.Invoke();
    }

    /// <summary>把当前进度写进日志，供其他端接管。节流到 2 秒一次。</summary>
    public void ReportProgress(bool force = false)
    {
        var current = Current;
        if (current is null)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        if (!force && now - _lastReport < TimeSpan.FromSeconds(2))
        {
            return;
        }

        _lastReport = now;
        Write(OpKind.PlaybackProgress, current.Id,
            $"{(int)Engine.Position.TotalMilliseconds}|{(IsPlaying ? 1 : 0)}");
    }

    /// <summary>收到其他端的进度：只有比本地新才接管。</summary>
    public void Adopt(PlaybackSnapshot snapshot)
    {
        if (snapshot.DeviceId == DeviceId)
        {
            return;
        }

        var playlist = Library.Playlist;
        var index = -1;
        for (var i = 0; i < playlist.Count; i++)
        {
            if (playlist[i].Id == snapshot.TrackId)
            {
                index = i;
                break;
            }
        }

        if (index < 0)
        {
            return;
        }

        Select(index, autoPlay: snapshot.IsPlaying);
        Engine.Seek(TimeSpan.FromMilliseconds(snapshot.PositionMs));
        StateChanged?.Invoke();
    }

    public IReadOnlyList<Op> MergeRemote(IEnumerable<Op> remote)
    {
        var applied = _log.Merge(remote);
        if (applied.Count == 0)
        {
            return applied;
        }

        foreach (var op in applied)
        {
            _clock.Observe(op.Lamport);
            Library.Apply(op);
        }

        StateChanged?.Invoke();
        return applied;
    }

    private Op Write(OpKind kind, string targetId, string? payload)
    {
        var op = new Op(DeviceId, _clock.Next(), kind, targetId, payload, DateTimeOffset.UtcNow);
        _log.Append(op);
        Library.Apply(op);
        return op;
    }

    public void Dispose() => Engine.Dispose();
}
