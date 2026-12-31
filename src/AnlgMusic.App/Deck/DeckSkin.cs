using Avalonia;
using Avalonia.Media;

namespace AnlgMusic.App.Deck;

/// <summary>
/// 皮肤只描述材质与色相，不描述布局。布局由 DeckView 的常量固定，
/// 换皮肤等于换金属、换木头、换刻字色，跟漆音一样把材质做进资产层。
/// </summary>
public sealed class DeckSkin
{
    public required string Name { get; init; }

    // 机身
    public required Color WoodLight { get; init; }
    public required Color WoodDark { get; init; }
    public required Color Grain { get; init; }

    // 面板
    public required Color PlateTop { get; init; }
    public required Color PlateBottom { get; init; }
    public required Color Hairline { get; init; }

    // 金属件（卷盘、按键、螺丝）
    public required Color MetalLight { get; init; }
    public required Color MetalDark { get; init; }

    // 文字
    public required Color Ink { get; init; }
    public required Color InkMuted { get; init; }
    public required Color Accent { get; init; }

    public static readonly DeckSkin Walnut = new()
    {
        Name = "深胡桃",
        WoodLight = Color.Parse("#6d4229"),
        WoodDark = Color.Parse("#3a2216"),
        Grain = Color.Parse("#2a170e"),
        PlateTop = Color.Parse("#c3c7cb"),
        PlateBottom = Color.Parse("#8b9197"),
        Hairline = Color.Parse("#ffffff"),
        MetalLight = Color.Parse("#d7dce0"),
        MetalDark = Color.Parse("#666c72"),
        Ink = Color.Parse("#f0e7d6"),
        InkMuted = Color.Parse("#a2937f"),
        Accent = Color.Parse("#d9a441")
    };

    public static readonly DeckSkin Graphite = new()
    {
        Name = "石墨黑",
        WoodLight = Color.Parse("#3a3c40"),
        WoodDark = Color.Parse("#1b1c1f"),
        Grain = Color.Parse("#121315"),
        PlateTop = Color.Parse("#5c6167"),
        PlateBottom = Color.Parse("#33373b"),
        Hairline = Color.Parse("#ffffff"),
        MetalLight = Color.Parse("#9aa0a6"),
        MetalDark = Color.Parse("#3c4145"),
        Ink = Color.Parse("#e8e9ea"),
        InkMuted = Color.Parse("#8b8f94"),
        Accent = Color.Parse("#7fb2a8")
    };

    public static readonly DeckSkin Silver = new()
    {
        Name = "雪花砂",
        WoodLight = Color.Parse("#c9cacb"),
        WoodDark = Color.Parse("#8f9295"),
        Grain = Color.Parse("#7b7e81"),
        PlateTop = Color.Parse("#e7e9ea"),
        PlateBottom = Color.Parse("#b6b9bc"),
        Hairline = Color.Parse("#ffffff"),
        MetalLight = Color.Parse("#f0f2f3"),
        MetalDark = Color.Parse("#8d9297"),
        Ink = Color.Parse("#23262a"),
        InkMuted = Color.Parse("#5d636a"),
        Accent = Color.Parse("#a4642a")
    };

    public static readonly DeckSkin[] All = { Walnut, Graphite, Silver };
}
