using System.Security.Cryptography;
using System.Text;

namespace AnlgMusic.Core.Sync;

/// <summary>
/// 变更记录。所有写操作都要产出一条，跨端只交换这个。
/// Lamport 用来在无时钟同步的离线场景下保持因果序，Wall 用来做 LWW 的最终裁决。
/// </summary>
public sealed record Op(
    string DeviceId,
    long Lamport,
    OpKind Kind,
    string TargetId,
    string? Payload,
    DateTimeOffset Wall)
{
    public string Key => $"{DeviceId}:{Lamport}";

    public static string Fingerprint(string value)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)))[..16].ToLowerInvariant();
}

public enum OpKind
{
    TrackAdded,
    TrackRemoved,
    Favorited,
    Unfavorited,
    PlaylistAdded,
    PlaylistRemoved,
    SettingChanged,
    PlaybackProgress
}

/// <summary>Lamport 时钟：本地递增，收到远端时把自己的状态推到 max(local, remote)+1。</summary>
public sealed class LamportClock
{
    private long _value;

    public long Value => Interlocked.Read(ref _value);

    public long Next() => Interlocked.Increment(ref _value);

    public void Observe(long remote)
    {
        while (true)
        {
            var current = Interlocked.Read(ref _value);
            if (remote < current)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref _value, remote + 1, current) == current)
            {
                return;
            }
        }
    }
}

/// <summary>
/// 只增不改的变更日志。合并时按 (DeviceId, Lamport) 去重，
/// 结果按 Wall 排序，保证两端重放顺序一致。
/// </summary>
public sealed class OpLog
{
    private readonly List<Op> _ops = new();
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    private readonly object _gate = new();

    public IReadOnlyList<Op> Ops
    {
        get { lock (_gate) { return _ops.ToArray(); } }
    }

    public long LastLamport
    {
        get { lock (_gate) { return _ops.Count == 0 ? 0 : _ops[^1].Lamport; } }
    }

    public bool Append(Op op)
    {
        lock (_gate)
        {
            if (!_seen.Add(op.Key))
            {
                return false;
            }

            _ops.Add(op);
            return true;
        }
    }

    public IReadOnlyList<Op> Merge(IEnumerable<Op> remote)
    {
        var applied = new List<Op>();
        lock (_gate)
        {
            foreach (var op in remote.OrderBy(o => o.Lamport).ThenBy(o => o.Wall))
            {
                if (_seen.Add(op.Key))
                {
                    _ops.Add(op);
                    applied.Add(op);
                }
            }

            _ops.Sort((a, b) =>
            {
                var byWall = a.Wall.CompareTo(b.Wall);
                return byWall != 0 ? byWall : string.CompareOrdinal(a.Key, b.Key);
            });
        }

        return applied;
    }

    /// <summary>只取远端还没有的部分：优先按增量游标，其次按指纹过滤。</summary>
    public IReadOnlyList<Op> Since(long lamportCursor, ISet<string>? exclude = null)
    {
        lock (_gate)
        {
            return _ops
                .Where(o => o.Lamport > lamportCursor && (exclude is null || !exclude.Contains(o.Key)))
                .ToArray();
        }
    }
}
