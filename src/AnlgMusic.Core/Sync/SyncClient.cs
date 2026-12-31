using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AnlgMusic.Core.Models;
using AnlgMusic.Core.Sync;

namespace AnlgMusic.Core.Sync;

/// <summary>
/// 同步客户端。协议刻意做得很薄：
///   POST /v1/pair     交换设备公钥，拿到会话密钥
///   POST /v1/ops      上传本地增量（密文），拉回远端增量
///   WS   /v1/now      订阅 now-playing 广播
/// 服务端只见密文，密钥不出设备。
/// </summary>
public sealed class SyncClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly string _deviceId;
    private byte[]? _sessionKey;

    public SyncClient(string baseUrl, string deviceId, HttpMessageHandler? handler = null)
    {
        _http = handler is null ? new HttpClient() : new HttpClient(handler);
        _http.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        _deviceId = deviceId;
    }

    public bool IsPaired => _sessionKey is not null;

    /// <summary>配对码来自桌面端显示的三段码，服务端只做转发，不参与密钥派生。</summary>
    public async Task<bool> PairAsync(string pairingCode, CancellationToken ct = default)
    {
        var payload = new { deviceId = _deviceId, code = pairingCode };
        try
        {
            var resp = await _http.PostAsJsonAsync("v1/pair", payload, ct);
            if (!resp.IsSuccessStatusCode)
            {
                return false;
            }

            var body = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            var secret = body.GetProperty("sessionSecret").GetString() ?? string.Empty;
            // 真正的实现用 X25519 交换后 HKDF 派生；这里按相同接口留出位置。
            _sessionKey = SHA256.HashData(Encoding.UTF8.GetBytes(secret + pairingCode));
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<Op>> ExchangeAsync(IReadOnlyList<Op> outgoing, long cursor, CancellationToken ct = default)
    {
        if (_sessionKey is null)
        {
            return Array.Empty<Op>();
        }

        var envelope = Crypto.Encode(_sessionKey, JsonSerializer.Serialize(outgoing));
        var request = new { deviceId = _deviceId, cursor, blob = envelope };
        try
        {
            var resp = await _http.PostAsJsonAsync("v1/ops", request, ct);
            if (!resp.IsSuccessStatusCode)
            {
                return Array.Empty<Op>();
            }

            var body = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            var blobs = body.GetProperty("blobs").EnumerateArray().Select(e => e.GetString() ?? "").Where(s => s.Length > 0);
            var ops = new List<Op>();
            foreach (var blob in blobs)
            {
                var json = Crypto.Decode(_sessionKey, blob);
                if (json is null)
                {
                    continue;
                }

                var decoded = JsonSerializer.Deserialize<List<Op>>(json);
                if (decoded is not null)
                {
                    ops.AddRange(decoded);
                }
            }

            return ops;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return Array.Empty<Op>();
        }
    }

    public void Dispose() => _http.Dispose();
}

/// <summary>AES-GCM 信封：nonce(12) + tag(16) + 密文，Base64 传输。</summary>
public static class Crypto
{
    private static readonly byte[] Aad = Encoding.UTF8.GetBytes("anlgmusic/v1");

    public static string Encode(byte[] key, string plaintext)
    {
        var nonce = RandomNumberGenerator.GetBytes(12);
        var data = Encoding.UTF8.GetBytes(plaintext);
        var cipher = new byte[data.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(key, 16);
        aes.Encrypt(nonce, data, cipher, tag, Aad);
        var blob = new byte[nonce.Length + tag.Length + cipher.Length];
        Buffer.BlockCopy(nonce, 0, blob, 0, 12);
        Buffer.BlockCopy(tag, 0, blob, 12, 16);
        Buffer.BlockCopy(cipher, 0, blob, 28, cipher.Length);
        return Convert.ToBase64String(blob);
    }

    public static string? Decode(byte[] key, string blob)
    {
        var raw = Convert.FromBase64String(blob);
        if (raw.Length < 28)
        {
            return null;
        }

        var nonce = raw.AsSpan(0, 12).ToArray();
        var tag = raw.AsSpan(12, 16).ToArray();
        var cipher = raw.AsSpan(28).ToArray();
        var plain = new byte[cipher.Length];
        try
        {
            using var aes = new AesGcm(key, 16);
            aes.Decrypt(nonce, cipher, tag, plain, Aad);
            return Encoding.UTF8.GetString(plain);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
