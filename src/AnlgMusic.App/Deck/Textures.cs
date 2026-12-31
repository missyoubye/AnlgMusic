using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace AnlgMusic.App.Deck;

/// <summary>
/// 材质贴图。图源沿用 LacquerMusic 那套实拍素材：木纹、黄铜、皮革，
/// 全部已是压缩过的 WebP/JPG，直接嵌进程序集，运行时不落盘。
/// </summary>
public static class Textures
{
    private static readonly Dictionary<string, Bitmap?> Cache = new(StringComparer.Ordinal);

    public static Bitmap? Image(string relative)
    {
        if (Cache.TryGetValue(relative, out var cached))
        {
            return cached;
        }

        Bitmap? bitmap = null;
        try
        {
            using var stream = AssetLoader.Open(new Uri($"avares://AnlgMusic.App/Assets/{relative}"));
            bitmap = new Bitmap(stream);
        }
        catch
        {
            bitmap = null;
        }

        Cache[relative] = bitmap;
        return bitmap;
    }

    public static IBrush? Brush(string relative, Stretch stretch = Stretch.Fill, double opacity = 1)
    {
        var bitmap = Image(relative);
        return bitmap is null
            ? null
            : new ImageBrush(bitmap)
            {
                Stretch = stretch,
                TileMode = TileMode.None,
                Opacity = opacity
            };
    }
}
