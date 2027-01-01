using AnlgMusic.Core.Models;
using AnlgMusic.Core.Sync;

namespace AnlgMusic.Core.Library;

/// <summary>
/// 曲库的 CRDT 视图。只由 Op 重放得到，不直接接受 UI 的写操作——
/// UI 写的是 Op，曲库是 Op 的函数，这样跨端合并才有唯一解。
/// </summary>
public sealed class CrdtLibrary
{
    private readonly Dictionary<string, Track> _tracks = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (DateTimeOffset At, bool Value)> _favorites = new(StringComparer.Ordinal);
    private readonly List<string> _playlist = new();
    private readonly Dictionary<string, (string Value, DateTimeOffset At)> _settings = new(StringComparer.Ordinal);

    public event Action? Changed;

    public IReadOnlyCollection<Track> Tracks => _tracks.Values;

    public IReadOnlyList<Track> Playlist =>
        _playlist.Where(id => _tracks.ContainsKey(id)).Select(id => _tracks[id]).ToArray();

    public IReadOnlyDictionary<string, (string Value, DateTimeOffset At)> Settings => _settings;

    public bool IsFavorite(string trackId) => _favorites.TryGetValue(trackId, out var v) && v.Value;

    public Track? Find(string id) => _tracks.TryGetValue(id, out var t) ? t : null;

    /// <summary>应用一条变更。返回 true 表示视图真的变了，调用方可据此决定是否重绘。</summary>
    public bool Apply(Op op)
    {
        var changed = false;
        switch (op.Kind)
        {
            case OpKind.TrackAdded:
            {
                var track = TrackCodec.Decode(op.Payload);
                if (track is not null)
                {
                    // 主键认 op 的目标 ID：解码重算的哈希只用于内容识别，
                    // 本地扫描（按文件路径成 ID）与远端写入才不会错位成两条。
                    _tracks[op.TargetId] = track with { Id = op.TargetId };
                    changed = true;
                }

                break;
            }

            case OpKind.TrackRemoved:
                changed = _tracks.Remove(op.TargetId);
                break;

            case OpKind.Favorited:
            case OpKind.Unfavorited:
            {
                var value = op.Kind == OpKind.Favorited;
                if (_favorites.TryGetValue(op.TargetId, out var existing) && existing.At > op.Wall)
                {
                    break;
                }

                _favorites[op.TargetId] = (op.Wall, value);
                changed = true;
                break;
            }

            case OpKind.PlaylistAdded:
                if (!_playlist.Contains(op.TargetId))
                {
                    _playlist.Add(op.TargetId);
                    changed = true;
                }

                break;

            case OpKind.PlaylistRemoved:
                changed = _playlist.RemoveAll(id => id == op.TargetId) > 0;
                break;

            case OpKind.SettingChanged:
            {
                var (name, value) = TrackCodec.SplitSetting(op.Payload);
                if (_settings.TryGetValue(name, out var existing) && existing.At > op.Wall)
                {
                    break;
                }

                _settings[name] = (value, op.Wall);
                changed = true;
                break;
            }
        }

        if (changed)
        {
            Changed?.Invoke();
        }

        return changed;
    }

    public string? Setting(string name) => _settings.TryGetValue(name, out var v) ? v.Value : null;
}

/// <summary>把曲目与设置压成 Op.Payload 的字符串编码，保持简单可读，避免另一套二进制协议。</summary>
public static class TrackCodec
{
    private const char Sep = '\u001f';

    public static string Encode(Track t) =>
        string.Join(Sep, t.Title, t.Artist, t.Album, t.DurationMs, t.CoverKey ?? "", t.SourceId);

    public static Track? Decode(string? payload)
    {
        if (string.IsNullOrEmpty(payload))
        {
            return null;
        }

        var parts = payload.Split(Sep);
        if (parts.Length < 6 || !int.TryParse(parts[3], out var ms))
        {
            return null;
        }

        var id = TrackIdentity.For(parts[0], parts[1], parts[2]);
        return new Track(id, parts[0], parts[1], parts[2], ms,
            string.IsNullOrEmpty(parts[4]) ? null : parts[4],
            string.IsNullOrEmpty(parts[5]) ? "local" : parts[5]);
    }

    public static string EncodeSetting(string name, string value) => name + Sep + value;

    public static (string Name, string Value) SplitSetting(string? payload)
    {
        var parts = (payload ?? "").Split(Sep, 2);
        return parts.Length == 2 ? (parts[0], parts[1]) : (parts[0], "");
    }
}


/// <summary>曲目的稳定标识。扫描端与重放端必须用同一个算法，否则歌单会对不上。</summary>
public static class TrackIdentity
{
    public static string For(string title, string artist, string album)
        => Sync.Op.Fingerprint($"{(title ?? "").Trim()}|{(artist ?? "").Trim()}|{(album ?? "").Trim()}");
}
