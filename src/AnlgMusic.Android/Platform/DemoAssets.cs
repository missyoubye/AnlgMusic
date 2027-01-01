using AnlgMusic.Core.Library;
using AnlgMusic.Core.Models;

namespace AnlgMusic.Droid.Platform;

/// <summary>
/// 内置示例音轨。APK 里的 demo/*.wav 是打包资源，解码要走真实文件，
/// 所以首次启动时释放到私有目录，再交给同一套 FolderScanner 扫描。
/// </summary>
public static class DemoAssets
{
    private const string AssetFolder = "demo";

    public static IReadOnlyList<Track> Seeds()
    {
        var root = Materialize();
        if (root is null)
        {
            return Array.Empty<Track>();
        }

        return new FolderScanner(root, "ANLG 示例 · DEMO").Enumerate().ToArray();
    }

    private static string? Materialize()
    {
        var context = Android.App.Application.Context;
        var target = Path.Combine(context.FilesDir!.AbsolutePath, "demo");
        try
        {
            var names = context.Assets?.List(AssetFolder);
            if (names is null || names.Length == 0)
            {
                return null;
            }

            Directory.CreateDirectory(target);
            foreach (var name in names)
            {
                var destination = Path.Combine(target, name);
                if (File.Exists(destination) && new FileInfo(destination).Length > 0)
                {
                    continue;
                }

                using var source = context.Assets!.Open($"{AssetFolder}/{name}");
                using var output = File.Create(destination);
                source.CopyTo(output);
            }

            return target;
        }
        catch (Exception)
        {
            // 资源缺失不影响启动，退回空曲库。
            return null;
        }
    }
}
