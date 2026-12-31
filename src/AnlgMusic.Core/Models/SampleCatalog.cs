using AnlgMusic.Core.Sync;

namespace AnlgMusic.Core.Models;

/// <summary>
/// 首次启动用的示例曲库。真机上由 IMusicSource 扫描得到，
/// 这里只为了让骨架在三端都有一份同样长相的数据。
/// </summary>
public static class SampleCatalog
{
    private static readonly (string Title, string Artist, string Album, int Seconds)[] Raw =
    {
        ("夜航西飞", "林间电波", "低空飞行", 254),
        ("七号月台", "陈默与蓝", "县城黄昏", 221),
        ("铜线", "Signal Hill", "Analog Days", 198),
        ("慢半拍", "周予安", "慢半拍", 236),
        ("Riverbed", "Hollow Pines", "Riverbed", 287),
        ("雨落铝板", "雨落铝板", "城市采样", 173),
        ("十一点半的电梯", "吴限", "夜班", 246),
        ("Tape Hiss Lullaby", "Mono Lake", "Tape Hiss", 312),
        ("旧磁带", "何川", "旧磁带", 205),
        ("Spool", "Kite Season", "Spool", 264),
        ("不锈钢海", "林间电波", "低空飞行", 231),
        ("打烊之后", "陈默与蓝", "县城黄昏", 279)
    };

    public static IReadOnlyList<Track> Tracks { get; } = Raw
        .Select(r => new Track(
            Library.TrackIdentity.For(r.Title, r.Artist, r.Album),
            r.Title,
            r.Artist,
            r.Album,
            r.Seconds * 1000))
        .ToArray();
}
