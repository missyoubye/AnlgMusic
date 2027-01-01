using AnlgMusic.Core.Models;
using AnlgMusic.Core.Playback;
using AnlgMusic.Core.Sync;

namespace AnlgMusic.Core.Library;

/// <summary>
/// 本地目录音源：扫 wav/mp3，把曲目解析成真实文件路径。
/// 有它，引擎才不是空转——示例曲库只用来出图，真播放靠这里。
/// </summary>
public sealed class FolderScanner : IMusicSource
{
    private readonly string _root;
    private readonly string? _albumName;

    public FolderScanner(string root, string? albumName = null)
    {
        _root = root;
        _albumName = albumName;
    }

    public string Id => "folder";
    public string DisplayName => Path.GetFileName(_root.TrimEnd(Path.DirectorySeparatorChar));

    public bool HasAudio => Enumerate().Any();

    public IEnumerable<Track> Enumerate()
    {
        if (!Directory.Exists(_root))
        {
            yield break;
        }

        var files = Directory
            .EnumerateFiles(_root, "*.*", SearchOption.AllDirectories)
            .Where(path => IAudioSource.SupportedExtensions.Contains(
                Path.GetExtension(path).ToLowerInvariant()))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase);

        foreach (var path in files)
        {
            var duration = TimeSpan.Zero;
            try
            {
                using var source = IAudioSource.Open(path);
                duration = source?.Duration ?? TimeSpan.Zero;
            }
            catch
            {
                // 解析不了时长为 0，引擎打开时还会再试一次
            }

            var title = Path.GetFileNameWithoutExtension(path);
            var album = _albumName ?? Path.GetFileName(Path.GetDirectoryName(path)) ?? DisplayName;
            yield return new Track(
                Id: Op.Fingerprint(path),
                Title: title,
                Artist: album,
                Album: album,
                DurationMs: (int)duration.TotalMilliseconds,
                CoverKey: null,
                SourceId: path);
        }
    }

    public string ResolvePlaybackUri(Track track) => track.SourceId;
}
