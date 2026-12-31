using Microsoft.Data.Sqlite;
using AnlgMusic.Core.Sync;

namespace AnlgMusic.Core.Storage;

/// <summary>本地存储：oplog 是唯一真源，曲库视图可以从它完整重放出来。</summary>
public interface IOpStore
{
    IReadOnlyList<Op> LoadAll();
    void Append(Op op);
    long Cursor { get; }
}

public sealed class InMemoryOpStore : IOpStore
{
    private readonly List<Op> _ops = new();
    public IReadOnlyList<Op> LoadAll() => _ops.ToArray();
    public void Append(Op op) => _ops.Add(op);
    public long Cursor => _ops.Count == 0 ? 0 : _ops[^1].Lamport;
}

public sealed class SqliteOpStore : IOpStore, IDisposable
{
    private readonly SqliteConnection _conn;

    public SqliteOpStore(string path)
    {
        _conn = new SqliteConnection($"Data Source={path}");
        _conn.Open();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = """
            PRAGMA journal_mode=WAL;
            CREATE TABLE IF NOT EXISTS ops (
                device_id TEXT NOT NULL,
                lamport   INTEGER NOT NULL,
                kind      INTEGER NOT NULL,
                target_id TEXT NOT NULL,
                payload   TEXT,
                wall      TEXT NOT NULL,
                PRIMARY KEY (device_id, lamport)
            );
            CREATE INDEX IF NOT EXISTS ix_ops_lamport ON ops(lamport);
            CREATE TABLE IF NOT EXISTS meta (key TEXT PRIMARY KEY, value TEXT);
            """;
        cmd.ExecuteNonQuery();
    }

    public long Cursor
    {
        get
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = "SELECT COALESCE(MAX(lamport), 0) FROM ops";
            return Convert.ToInt64(cmd.ExecuteScalar() ?? 0L);
        }
    }

    public IReadOnlyList<Op> LoadAll()
    {
        var result = new List<Op>();
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = "SELECT device_id, lamport, kind, target_id, payload, wall FROM ops ORDER BY wall, device_id, lamport";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Op(
                reader.GetString(0),
                reader.GetInt64(1),
                (OpKind)reader.GetInt32(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                DateTimeOffset.Parse(reader.GetString(5))));
        }

        return result;
    }

    public void Append(Op op)
    {
        using var cmd = _conn.CreateCommand();
        cmd.CommandText = """
            INSERT OR IGNORE INTO ops (device_id, lamport, kind, target_id, payload, wall)
            VALUES ($d, $l, $k, $t, $p, $w)
            """;
        cmd.Parameters.AddWithValue("$d", op.DeviceId);
        cmd.Parameters.AddWithValue("$l", op.Lamport);
        cmd.Parameters.AddWithValue("$k", (int)op.Kind);
        cmd.Parameters.AddWithValue("$t", op.TargetId);
        cmd.Parameters.AddWithValue("$p", (object?)op.Payload ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$w", op.Wall.ToString("O"));
        cmd.ExecuteNonQuery();
    }

    public void Dispose() => _conn.Dispose();
}
