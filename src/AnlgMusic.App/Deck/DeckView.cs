using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using AnlgMusic.Core;
using AnlgMusic.Core.Models;

namespace AnlgMusic.App.Deck;

public enum DeckLayout
{
    Desk,
    Tablet,
    Phone
}

/// <summary>
/// 三段布局的几何。桌面、平板、手机各有一套坐标，材质、控件词汇、动效同一套。
/// </summary>
public sealed class DeckMetrics
{
    public required double Width { get; init; }
    public required double Height { get; init; }
    public required Rect Chassis { get; init; }
    public required Point PlatterCenter { get; init; }
    public required double PlatterRadius { get; init; }
    public required Point ArmPivot { get; init; }
    public required Rect Now { get; init; }
    public required Rect Seek { get; init; }
    public required Rect Keys { get; init; }
    public required double KeyWidth { get; init; }
    public required double KeyHeight { get; init; }
    public required double KeyGap { get; init; }
    public required Rect List { get; init; }
    public required int Rows { get; init; }
    public required Rect Devices { get; init; }
    public required Rect NamePlate { get; init; }
    public required Point BrandAnchor { get; init; }
    public required Point HeaderButton { get; init; }
    public required double HeaderButtonRadius { get; init; }
    public required Point ChipAnchor { get; init; }
    public required double TextScale { get; init; }

    public static readonly DeckMetrics Desk = new()
    {
        Width = 1440,
        Height = 900,
        Chassis = new Rect(70, 60, 1300, 780),
        PlatterCenter = new Point(400, 404),
        PlatterRadius = 238,
        ArmPivot = new Point(648, 214),
        Now = new Rect(760, 156, 540, 150),
        Seek = new Rect(760, 330, 540, 12),
        Keys = new Rect(170, 662, 520, 64),
        KeyWidth = 96,
        KeyHeight = 64,
        KeyGap = 10,
        List = new Rect(760, 372, 540, 312),
        Rows = 8,
        Devices = new Rect(760, 700, 540, 116),
        NamePlate = new Rect(170, 772, 300, 46),
        BrandAnchor = new Point(206, 82),
        HeaderButton = new Point(140, 104),
        HeaderButtonRadius = 26,
        ChipAnchor = new Point(1340, 92),
        TextScale = 1.0
    };

    public static readonly DeckMetrics Tablet = new()
    {
        Width = 1024,
        Height = 768,
        Chassis = new Rect(36, 36, 952, 696),
        PlatterCenter = new Point(500, 258),
        PlatterRadius = 178,
        ArmPivot = new Point(700, 146),
        Now = new Rect(90, 464, 500, 100),
        Seek = new Rect(90, 572, 500, 12),
        Keys = new Rect(90, 602, 460, 58),
        KeyWidth = 84,
        KeyHeight = 58,
        KeyGap = 10,
        List = new Rect(618, 456, 330, 210),
        Rows = 5,
        Devices = default,
        NamePlate = new Rect(90, 682, 260, 40),
        BrandAnchor = new Point(152, 54),
        HeaderButton = new Point(96, 78),
        HeaderButtonRadius = 23,
        ChipAnchor = new Point(956, 62),
        TextScale = 0.92
    };

    public static readonly DeckMetrics Phone = new()
    {
        Width = 390,
        Height = 844,
        Chassis = new Rect(10, 10, 370, 824),
        PlatterCenter = new Point(195, 224),
        PlatterRadius = 130,
        ArmPivot = new Point(318, 104),
        Now = new Rect(26, 372, 338, 90),
        Seek = new Rect(26, 466, 338, 10),
        Keys = new Rect(26, 498, 344, 56),
        KeyWidth = 64,
        KeyHeight = 56,
        KeyGap = 6,
        List = new Rect(20, 568, 350, 172),
        Rows = 4,
        Devices = default,
        NamePlate = new Rect(26, 758, 200, 40),
        BrandAnchor = new Point(88, 32),
        HeaderButton = new Point(48, 52),
        HeaderButtonRadius = 19,
        ChipAnchor = new Point(362, 44),
        TextScale = 0.86
    };

    public static DeckMetrics For(DeckLayout layout) => layout switch
    {
        DeckLayout.Tablet => Tablet,
        DeckLayout.Phone => Phone,
        _ => Desk
    };
}

/// <summary>
/// 唱盘形态。唱片是主体：黄铜盘沿、黑胶刻纹、材质标签、定长唱臂。
/// 木纹与皮革取自 LacquerMusic 的实拍素材，三端共用同一套。
/// </summary>
public sealed class DeckView : Control
{
    private static readonly FontFamily UiFamily =
        new("Noto Sans CJK SC, Noto Sans, DejaVu Sans, sans-serif");

    private static readonly FontFamily MonoFamily =
        new("DejaVu Sans Mono, Noto Sans Mono, monospace");

    private static readonly string[] Woods = { "wood/walnut.jpg", "wood/graphite.jpg", "wood/silver.jpg" };

    private readonly PlayerSession _session;
    private readonly DispatcherTimer _timer;
    private readonly DeckMetrics _m;

    private DeckSkin _skin = DeckSkin.Walnut;
    private double _platterAngle;
    private double _needle;
    private double _drawer;
    private bool _drawerOpen;
    private readonly Rect[] _sleeves = new Rect[4];
    private Point _heartCenter;
    private DateTime _lastReport = DateTime.UtcNow;

    public DeckView(PlayerSession session, DeckLayout layout = DeckLayout.Desk)
    {
        _session = session;
        Layout = layout;
        _m = DeckMetrics.For(layout);
        Focusable = true;
        ClipToBounds = true;

        _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(33), DispatcherPriority.Render, OnTick);
        _timer.Start();
        _session.StateChanged += InvalidateVisual;
    }

    public DeckLayout Layout { get; }

    public Size DesignSize => new(_m.Width, _m.Height);

    public DeckSkin Skin
    {
        get => _skin;
        set
        {
            _skin = value;
            InvalidateVisual();
        }
    }

    public void SetDrawer(bool open)
    {
        _drawerOpen = open;
        _drawer = open ? 1 : 0;
        InvalidateVisual();
    }

    public void CycleSkin()
    {
        var index = Array.IndexOf(DeckSkin.All, _skin);
        Skin = DeckSkin.All[(index + 1) % DeckSkin.All.Length];
    }

    protected override Size MeasureOverride(Size availableSize) => DesignSize;

    private Color PanelInk => (_skin == DeckSkin.Silver ? Color.Parse("#ece7dc") : _skin.Ink);

    private Color PanelInkMuted => (_skin == DeckSkin.Silver ? Color.Parse("#a89f90") : _skin.InkMuted);

    private int SkinIndex => Math.Max(0, Array.IndexOf(DeckSkin.All, _skin));

    private void OnTick(object? sender, EventArgs e)
    {
        var playing = _session.IsPlaying;
        var level = playing ? _session.Engine.Level(0) : 0.02;
        _platterAngle += playing ? 1.4 : 0;
        _needle += (level - _needle) * 0.18;
        _drawer += ((_drawerOpen ? 1 : 0) - _drawer) * 0.24;

        if (DateTime.UtcNow - _lastReport > TimeSpan.FromSeconds(2))
        {
            _lastReport = DateTime.UtcNow;
            _session.ReportProgress();
        }

        InvalidateVisual();
    }

    private double Progress => _session.Duration.TotalMilliseconds <= 0
        ? 0
        : Math.Clamp(_session.Position.TotalMilliseconds / _session.Duration.TotalMilliseconds, 0, 1);

    public override void Render(DrawingContext ctx)
    {
        DrawRoom(ctx);
        DrawChassis(ctx);
        DrawBrand(ctx);
        DrawHeaderButton(ctx);
        DrawPlatter(ctx);
        DrawTonearm(ctx);
        DrawNowPlaying(ctx);
        DrawSeek(ctx);
        DrawKeys(ctx);
        DrawList(ctx);
        DrawDrawer(ctx);
        DrawDevices(ctx);
        DrawNamePlate(ctx);
    }

    // ───────────────────────────── 底 ─────────────────────────────

    private void DrawRoom(DrawingContext ctx)
    {
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.5, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.5, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#1d1712"), 0),
                new GradientStop(Color.Parse("#0e0b08"), 1)
            }
        }, null, new Rect(0, 0, _m.Width, _m.Height));

        var glow = new Point(_m.PlatterCenter.X, _m.PlatterCenter.Y - _m.PlatterRadius * 0.5);
        for (var i = 10; i >= 1; i--)
        {
            var r = _m.PlatterRadius * (0.6 + i * 0.18);
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#e0a860"), 0.012), null, glow, r * 1.5, r * 0.8);
        }
    }

    private void DrawChassis(DrawingContext ctx)
    {
        SoftShadow(ctx, _m.Chassis, 24, 42, 0.55);

        using (ctx.PushClip(new RoundedRect(_m.Chassis, 24)))
        {
            var wood = Textures.Brush(Woods[SkinIndex]);
            if (wood is not null)
            {
                ctx.DrawRectangle(wood, null, _m.Chassis);
            }
            else
            {
                ctx.DrawRectangle(new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(0.9, 1, RelativeUnit.Relative),
                    GradientStops =
                    {
                        new GradientStop(_skin.WoodLight, 0),
                        new GradientStop(_skin.WoodDark, 1)
                    }
                }, null, _m.Chassis);
            }

            // 贴图上压一层光：上缘见灯，下缘沉下去，左右各收一道暗边。
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.15, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.85, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(_skin.WoodLight, 0.30), 0),
                    new GradientStop(A(_skin.WoodDark, 0.10), 0.42),
                    new GradientStop(A(Darken(_skin.WoodDark, 0.6), 0.42), 1)
                }
            }, null, _m.Chassis);

            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(Color.Parse("#000000"), 0.34), 0),
                    new GradientStop(A(Color.Parse("#000000"), 0), 0.14),
                    new GradientStop(A(Color.Parse("#000000"), 0), 0.86),
                    new GradientStop(A(Color.Parse("#000000"), 0.34), 1)
                }
            }, null, _m.Chassis);

            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(Color.Parse("#ffffff"), 0.12), 0),
                    new GradientStop(A(Color.Parse("#ffffff"), 0), 0.045)
                }
            }, null, _m.Chassis);
        }

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(Color.Parse("#000000"), 0.6)), 1.6),
            _m.Chassis.Deflate(0.8), 24, 24);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Ink, 0.10)), 1),
            _m.Chassis.Deflate(4.5), 20, 20);
    }

    private void DrawBrand(DrawingContext ctx)
    {
        var s = _m.TextScale;
        ctx.DrawText(T("ANLG MUSIC", 18 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold), _m.BrandAnchor);
        ctx.DrawText(T("M U L T I - D E C K   ·   A N A L O G", 7.5 * s, A(_skin.InkMuted, 0.90)),
            _m.BrandAnchor + new Point(1, 24 * s));

        var chipText = T(Layout == DeckLayout.Phone ? "3 台" : "3 台设备在线", 9.5 * s, A(_skin.Ink, 0.90));
        var width = chipText.Width + 28 * s;
        var rect = new Rect(_m.ChipAnchor.X - width, _m.ChipAnchor.Y - 12 * s, width, 23 * s);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.32),
            new Pen(new SolidColorBrush(A(_skin.Ink, 0.14)), 1), rect, 11 * s, 11 * s);

        var led = new Point(rect.X + 11 * s, rect.Center.Y);
        for (var i = 7; i >= 1; i--)
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#7ee08a"), 0.06), null, led, i * 0.9 * s, i * 0.9 * s);
        }

        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#8fe89b")), null, led, 2.8 * s, 2.8 * s);
        ctx.DrawText(chipText, new Point(rect.X + 19 * s, rect.Y + 5.5 * s));
    }

    // ──────────────────────────── 唱盘 ────────────────────────────

    private void DrawPlatter(DrawingContext ctx)
    {
        var c = _m.PlatterCenter;
        var r = _m.PlatterRadius;
        var discR = r * 0.88;
        var labelR = discR * 0.35;

        // 落地影与黄铜盘沿
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, c + new Point(3, 11), r + 3, r + 3);

        var brass = Textures.Brush("tex/brass-flat.webp");
        ctx.DrawEllipse(brass ?? Metal(_skin.MetalLight, _skin.MetalDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.5), 1.4), c, r, r);
        ctx.DrawEllipse(new RadialGradientBrush
        {
            GradientOrigin = new RelativePoint(0.35, 0.2, RelativeUnit.Relative),
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.75, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.75, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#fff4d8"), 0.20), 0),
                new GradientStop(A(_skin.MetalDark, 0.32), 0.62),
                new GradientStop(A(Color.Parse("#000000"), 0.42), 1)
            }
        }, null, c, r, r);

        // 盘沿车削纹，越靠外越密
        for (var i = 0; i < 22; i++)
        {
            var rr = r - 1.5 - i * (r - discR) / 21.0;
            if (rr <= discR)
            {
                break;
            }

            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.06 + (i % 3) * 0.03), 0.8), c, rr, rr);
        }

        // 黑胶本体
        ctx.DrawEllipse(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.15, 0.05, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.9, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#242322"), 0),
                new GradientStop(Color.Parse("#111110"), 0.45),
                new GradientStop(Color.Parse("#050505"), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.6), 1), c, discR, discR);

        ctx.DrawEllipse(new RadialGradientBrush
        {
            Center = new RelativePoint(0.32, 0.24, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#ffffff"), 0.07), 0),
                new GradientStop(A(Color.Parse("#ffffff"), 0.01), 0.6),
                new GradientStop(A(Color.Parse("#000000"), 0.10), 1)
            }
        }, null, c, discR, discR);

        // 刻纹：细环 + 每八圈一条音轨间隙
        var step = (discR - labelR) / 64.0;
        for (var i = 0; i < 64; i++)
        {
            var rr = discR - 2 - i * step;
            if (rr <= labelR)
            {
                break;
            }

            var isGap = i % 8 == 0;
            var alpha = isGap ? 0.15 : 0.045 + (i % 2) * 0.035;
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#cdcac2"), alpha), isGap ? 1.3 : 0.7), c, rr, rr);
        }

        // 转动反光：两个扇形光斑跟着盘走，静止时也能看出这是块会转的盘
        var start = _platterAngle * Math.PI / 180;
        DrawSector(ctx, c, discR * 0.995, start, 0.55, 0.026);
        DrawSector(ctx, c, discR * 0.995, start + 1.55, 0.26, 0.012);

        // 标签：黄铜贴图平贴上去，压一条窄边，不要做成凸起的旋钮
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.55), null, c + new Point(0, 1.4), labelR + 2, labelR + 2);

        var label = Textures.Brush("tex/brass-flat.webp");
        ctx.DrawEllipse(label ?? Metal(Blend(_skin.Accent, Color.Parse("#f4e6c8"), 0.4), Darken(_skin.Accent, 0.35)),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 1.2), c, labelR, labelR);

        ctx.DrawEllipse(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.15, 0.05, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.8, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#ffffff"), 0.06), 0),
                new GradientStop(A(_skin.Accent, 0.04), 0.5),
                new GradientStop(A(Color.Parse("#000000"), 0.26), 1)
            }
        }, null, c, labelR, labelR);

        // 标签上的同心车纹，跟着黄铜贴图走一圈
        for (var i = 0; i < 14; i++)
        {
            var rr = labelR * (0.94 - i * 0.055);
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.05), 0.8), c, rr, rr);
        }

        var inkLabel = Color.Parse("#2c1e10");
        var title = _session.Current?.Title ?? "—";
        var artist = _session.Current?.Artist ?? "";
        var maxW = labelR * 1.55;

        ctx.DrawText(T(title, Math.Max(7, labelR * 0.185), inkLabel, FontWeight.SemiBold, TextAlignment.Center, maxW),
            new Point(c.X - maxW / 2, c.Y - labelR * 0.34));
        ctx.DrawText(T(artist, Math.Max(6, labelR * 0.125), A(inkLabel, 0.80), FontWeight.Normal, TextAlignment.Center, maxW),
            new Point(c.X - maxW / 2, c.Y + labelR * 0.06));

        if (labelR > 56)
        {
            ctx.DrawText(T("3 3 ⅓  ·  S T E R E O", Math.Max(5, labelR * 0.070), A(inkLabel, 0.62),
                    FontWeight.Normal, TextAlignment.Center, maxW),
                new Point(c.X - maxW / 2, c.Y + labelR * 0.36));
        }

        // 标签外沿一圈压痕，把贴纸和黑胶分开
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.38), 1.4), c, labelR, labelR);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.10), 1), c, labelR + 1.4, labelR + 1.4);

        // 轴心
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#0b0b0b")), null, c, labelR * 0.12, labelR * 0.12);
        ctx.DrawEllipse(Metal(_skin.MetalLight, _skin.MetalDark), null, c, labelR * 0.08, labelR * 0.08);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.2), 1.1), c, discR + 1, discR + 1);
    }

    private static Point ArcPoint(Point c, double r, double a) => new(c.X + Math.Cos(a) * r, c.Y + Math.Sin(a) * r);

    private static void DrawSector(DrawingContext ctx, Point c, double r, double from, double sweep, double alpha)
    {
        var geo = new StreamGeometry();
        using (var gc = geo.Open())
        {
            gc.BeginFigure(c, true);
            for (var i = 0; i <= 16; i++)
            {
                gc.LineTo(ArcPoint(c, r, from + sweep * i / 16.0));
            }

            gc.EndFigure(true);
        }

        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#ffffff"), alpha), null, geo);
    }

    private void DrawTonearm(DrawingContext ctx)
    {
        var c = _m.PlatterCenter;
        var r = _m.PlatterRadius;

        // 支点落在盘心右后方，臂长略短于支点到盘心的距离——九寸臂的比例。
        var pivotAngle = -25 * Math.PI / 180;
        var pivot = new Point(c.X + Math.Cos(pivotAngle) * r * 1.40, c.Y + Math.Sin(pivotAngle) * r * 1.40);
        var d = Point.Distance(pivot, c);
        var armLen = r * 0.98;
        var stylusRadius = r * (0.78 - 0.36 * Progress);

        // 定长臂 + 针尖落在沟槽上：两圆求交，取屏幕下方那个解，臂才是真的从外圈扫到标签边。
        var ux = (c.X - pivot.X) / d;
        var uy = (c.Y - pivot.Y) / d;
        var a = (armLen * armLen - stylusRadius * stylusRadius + d * d) / (2 * d);
        var h = Math.Sqrt(Math.Max(armLen * armLen - a * a, 0.0001));
        var mid = new Point(pivot.X + a * ux, pivot.Y + a * uy);
        var s1 = new Point(mid.X - h * uy, mid.Y + h * ux);
        var s2 = new Point(mid.X + h * uy, mid.Y - h * ux);
        var stylus = s1.Y > s2.Y ? s1 : s2;

        var armAngle = Math.Atan2(stylus.Y - pivot.Y, stylus.X - pivot.X);
        var back = new Point(pivot.X - Math.Cos(armAngle) * armLen * 0.15, pivot.Y - Math.Sin(armAngle) * armLen * 0.15);

        // 臂与唱头在盘面上的投影
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.24), r * 0.05) { LineCap = PenLineCap.Round },
            pivot + new Point(7, 11), stylus + new Point(7, 11));
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.20), null, stylus + new Point(5, 7), r * 0.085, r * 0.045);

        // 配重：一根粗圆柱挂在支点后方
        var cw = r * 0.070;
        ctx.DrawLine(new Pen(new SolidColorBrush(Darken(_skin.MetalDark, 0.40)), cw) { LineCap = PenLineCap.Round }, pivot, back);
        ctx.DrawLine(new Pen(new SolidColorBrush(_skin.MetalLight, 0.45), cw * 0.28) { LineCap = PenLineCap.Round },
            pivot + new Point(-1, -cw * 0.34), back + new Point(-1, -cw * 0.34));
        ctx.DrawEllipse(Metal(_skin.MetalLight, _skin.MetalDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.48), 1), back, cw * 0.60, cw * 0.60);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.32), 1), back, cw * 0.38, cw * 0.38);

        // 轴承座：带滚花的圆盘，中心一颗黄铜轴帽
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, pivot + new Point(2, 6), r * 0.10, r * 0.10);
        ctx.DrawEllipse(Metal(_skin.MetalLight, _skin.MetalDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.5), 1.2), pivot, r * 0.095, r * 0.095);
        for (var i = 0; i < 28; i++)
        {
            var ang = i * Math.PI / 14;
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.17), 1),
                ArcPoint(pivot, r * 0.074, ang), ArcPoint(pivot, r * 0.092, ang));
        }

        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#2b2118"), 0.92), null, pivot, r * 0.044, r * 0.044);
        ctx.DrawEllipse(Metal(Blend(_skin.Accent, Color.Parse("#f0dcb4"), 0.55), _skin.Accent), null, pivot, r * 0.026, r * 0.026);

        // 臂管：深灰钢，细高光走偏上，下沿留一道暗线，读起来是根圆管
        var nx = -Math.Sin(armAngle);
        var ny = Math.Cos(armAngle);
        var armW = r * 0.036;
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#0d0f11"), 0.55), armW * 1.22) { LineCap = PenLineCap.Round }, pivot, stylus);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#33383c")), armW) { LineCap = PenLineCap.Round }, pivot, stylus);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#6b7176")), armW * 0.62) { LineCap = PenLineCap.Round },
            pivot + new Point(nx * armW * 0.16, ny * armW * 0.16), stylus + new Point(nx * armW * 0.16, ny * armW * 0.16));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#c3c9cd"), 0.85), armW * 0.20) { LineCap = PenLineCap.Round },
            pivot + new Point(nx * armW * 0.24, ny * armW * 0.24), stylus + new Point(nx * armW * 0.24, ny * armW * 0.24));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#08090a"), 0.5), armW * 0.14) { LineCap = PenLineCap.Round },
            pivot - new Point(nx * armW * 0.30, ny * armW * 0.30), stylus - new Point(nx * armW * 0.30, ny * armW * 0.30));

        // 唱头：一块斜装的壳，前面挂唱针，侧面一颗黄铜指扣
        var headAngle = armAngle + 0.34;
        var headCenter = new Point(stylus.X - Math.Cos(armAngle) * r * 0.062, stylus.Y - Math.Sin(armAngle) * r * 0.062);
        var shell = Quad(headCenter, headAngle, r * 0.044, r * 0.072);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#000000"), 0.35), null, Poly(Offset(shell, 4, 6)));
        ctx.DrawGeometry(Metal(Color.Parse("#7d8388"), Color.Parse("#2b3033")),
            new Pen(new SolidColorBrush(Color.Parse("#0b0c0d"), 0.85), 1.2), Poly(shell));

        var cartCenter = new Point(headCenter.X + Math.Cos(headAngle) * r * 0.008, headCenter.Y + Math.Sin(headAngle) * r * 0.008);
        var cart = Quad(cartCenter, headAngle, r * 0.032, r * 0.050);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#191512")), null, Poly(cart));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#5a5147"), 0.6), 1), Poly(cart));
        foreach (var screw in cart)
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#b8b2a6"), 0.85), null, screw, r * 0.005, r * 0.005);
        }

        var lift = Quad(new Point(headCenter.X - Math.Sin(headAngle) * r * 0.055, headCenter.Y + Math.Cos(headAngle) * r * 0.055),
            headAngle, r * 0.005, r * 0.020);
        ctx.DrawGeometry(new SolidColorBrush(Blend(_skin.Accent, Color.Parse("#f2d9a4"), 0.45)), null, Poly(lift));

        // 唱针：从唱头前端斜插到沟槽
        var tip = new Point(stylus.X + Math.Cos(headAngle) * r * 0.018, stylus.Y + Math.Sin(headAngle) * r * 0.018);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#cfc7b6")), null,
            Poly(new Point(stylus.X - r * 0.008, stylus.Y - r * 0.006),
                new Point(stylus.X + r * 0.010, stylus.Y + r * 0.004), tip));

        for (var i = 4; i >= 1; i--)
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#e0b25a"), 0.04), null, tip, i * 2.2, i * 1.6);
        }

        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#fff6e2")), null, tip, r * 0.007, r * 0.007);
    }

    private static Point[] Quad(Point center, double angle, double halfW, double halfL)
    {
        var cos = Math.Cos(angle);
        var sin = Math.Sin(angle);
        var fw = new Point(cos * halfL, sin * halfL);
        var sw = new Point(-sin * halfW, cos * halfW);
        return new[]
        {
            new Point(center.X + fw.X + sw.X, center.Y + fw.Y + sw.Y),
            new Point(center.X + fw.X - sw.X, center.Y + fw.Y - sw.Y),
            new Point(center.X - fw.X - sw.X, center.Y - fw.Y - sw.Y),
            new Point(center.X - fw.X + sw.X, center.Y - fw.Y + sw.Y)
        };
    }

    private static Point[] Offset(Point[] pts, double dx, double dy)
    {
        var result = new Point[pts.Length];
        for (var i = 0; i < pts.Length; i++)
        {
            result[i] = new Point(pts[i].X + dx, pts[i].Y + dy);
        }

        return result;
    }

    // ─────────────────────────── 曲目与进度 ───────────────────────────

    private void DrawNowPlaying(DrawingContext ctx)
    {
        var s = _m.TextScale;
        var box = _m.Now;
        var current = _session.Current;

        var eyebrow = T("正 在 播 放", 8.5 * s, A(_skin.InkMuted, 0.88));
        ctx.DrawText(eyebrow, new Point(box.X, box.Y));

        var timeText = new FormattedText($"{Format(_session.Position)} / {Format(_session.Duration)}",
            CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface(MonoFamily, FontStyle.Normal, FontWeight.Normal), 11.5 * s,
            new SolidColorBrush(A(_skin.Ink, 0.80)));
        ctx.DrawText(timeText, new Point(box.Right - timeText.Width, box.Y + 1));

        if (current is null)
        {
            return;
        }

        var titleSize = (Layout == DeckLayout.Phone ? 22 : Layout == DeckLayout.Tablet ? 25 : 29) * s;
        var title = T(current.Title, titleSize, A(_skin.Ink, 0.97), FontWeight.SemiBold,
            TextAlignment.Left, box.Width - 46 * s);
        var titleTop = box.Y + eyebrow.Height + 9 * s;
        ctx.DrawText(title, new Point(box.X, titleTop));

        var meta = T($"{current.Artist} · {current.Album}", 12 * s, A(_skin.InkMuted, 0.94),
            FontWeight.Normal, TextAlignment.Left, box.Width - 46 * s);
        var metaTop = titleTop + Math.Max(title.Height, titleSize * 1.30) + 10 * s;
        ctx.DrawText(meta, new Point(box.X, metaTop));

        var heart = new Point(box.X + meta.Width + 16 * s, metaTop + meta.Height / 2);
        _heartCenter = heart;
        var favored = _session.Library.IsFavorite(current.Id);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.30), null, heart + new Point(0, 2), 14 * s, 14 * s);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#ffffff"), favored ? 0.16 : 0.05),
            new Pen(new SolidColorBrush(A(_skin.Ink, 0.16)), 1), heart, 13 * s, 13 * s);
        var heartText = new FormattedText("♥", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily("DejaVu Sans, Noto Sans Symbols 2"), FontStyle.Normal, FontWeight.Normal), 13 * s,
            new SolidColorBrush(favored ? _skin.Accent : A(_skin.Ink, 0.5)));
        ctx.DrawText(heartText, new Point(heart.X - heartText.Width / 2, heart.Y - heartText.Height / 2 - 1));
    }

    private void DrawSeek(DrawingContext ctx)
    {
        var bar = _m.Seek;
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.5), null, new Rect(bar.X, bar.Y + 1.5, bar.Width, 4), 2, 2);

        var ticks = Layout == DeckLayout.Phone ? 24 : 40;
        for (var i = 0; i <= ticks; i++)
        {
            var x = bar.X + bar.Width * i / ticks;
            var tall = i % 4 == 0;
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Ink, tall ? 0.28 : 0.14)), 1),
                new Point(x, bar.Y + 8), new Point(x, bar.Y + (tall ? 15 : 11)));
        }

        var filled = bar.Width * Progress;
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(_skin.Accent, 0.55), 0),
                new GradientStop(A(_skin.Accent, 1), 1)
            }
        }, null, new Rect(bar.X, bar.Y + 1.5, filled, 4), 2, 2);

        var bead = new Point(bar.X + filled, bar.Y + 3.5);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.4), null, bead + new Point(0, 1.5), 8, 8);
        ctx.DrawEllipse(Metal(_skin.MetalLight, _skin.MetalDark), null, bead, 6, 6);
        ctx.DrawEllipse(new SolidColorBrush(_skin.Accent), null, bead, 2.8, 2.8);
    }

    // ──────────────────────────── 传输键 ────────────────────────────

    private static readonly (string Label, KeyIcon Icon)[] KeyDefs =
    {
        ("回带", KeyIcon.Backward),
        ("播放", KeyIcon.Play),
        ("暂停", KeyIcon.Pause),
        ("停止", KeyIcon.Stop),
        ("前进", KeyIcon.Forward)
    };

    private enum KeyIcon
    {
        Backward,
        Play,
        Pause,
        Stop,
        Forward
    }

    private Rect KeyRect(int index) =>
        new(_m.Keys.X + index * (_m.KeyWidth + _m.KeyGap), _m.Keys.Y, _m.KeyWidth, _m.KeyHeight);

    private void DrawKeys(DrawingContext ctx)
    {
        for (var i = 0; i < KeyDefs.Length; i++)
        {
            DrawKey(ctx, KeyRect(i), KeyDefs[i].Icon, Layout == DeckLayout.Phone ? null : KeyDefs[i].Label);
        }
    }

    private void DrawKey(DrawingContext ctx, Rect rect, KeyIcon icon, string? label)
    {
        var active = icon switch
        {
            KeyIcon.Play => _session.IsPlaying,
            KeyIcon.Pause => !_session.IsPlaying,
            _ => false
        };

        var body = rect.Translate(new Point(0, active ? 2.2 : 0));
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, rect.Translate(new Point(1, 3.5)), 8, 8);

        var top = active ? Darken(_skin.MetalLight, 0.20) : _skin.MetalLight;
        var bottom = active ? Darken(_skin.MetalDark, 0.22) : _skin.MetalDark;
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.6, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(top, 0),
                new GradientStop(bottom, 0.62),
                new GradientStop(Darken(bottom, 0.4), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.42), 1), body, 8, 8);

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), active ? 0.10 : 0.26), 1), body.Deflate(1.5), 7, 7);

        if (!active)
        {
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(Color.Parse("#ffffff"), 0.22), 0),
                    new GradientStop(A(Color.Parse("#ffffff"), 0), 0.42)
                }
            }, null, body.Deflate(2.2), 6, 6);
        }

        var ink = _skin == DeckSkin.Silver ? Color.Parse("#23262a") : A(_skin.Ink, active ? 0.95 : 0.80);
        var c = new Point(body.Center.X, label is null ? body.Center.Y : body.Y + body.Height * 0.40);
        var k = Math.Min(body.Width, body.Height) * 0.105;
        var brush = new SolidColorBrush(ink);

        switch (icon)
        {
            case KeyIcon.Play:
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.55, c.Y - k), new Point(c.X + k * 0.85, c.Y), new Point(c.X - k * 0.55, c.Y + k)));
                break;
            case KeyIcon.Pause:
                ctx.DrawRectangle(brush, null, new Rect(c.X - k * 0.78, c.Y - k, k * 0.62, k * 2), 1, 1);
                ctx.DrawRectangle(brush, null, new Rect(c.X + k * 0.16, c.Y - k, k * 0.62, k * 2), 1, 1);
                break;
            case KeyIcon.Stop:
                ctx.DrawRectangle(brush, null, new Rect(c.X - k * 0.75, c.Y - k * 0.75, k * 1.5, k * 1.5), 1.2, 1.2);
                break;
            case KeyIcon.Backward:
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.95, c.Y), new Point(c.X, c.Y - k), new Point(c.X, c.Y + k)));
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.05, c.Y), new Point(c.X + k * 0.9, c.Y - k), new Point(c.X + k * 0.9, c.Y + k)));
                break;
            case KeyIcon.Forward:
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.95, c.Y - k), new Point(c.X - k * 0.95, c.Y + k), new Point(c.X, c.Y)));
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.05, c.Y - k), new Point(c.X - k * 0.05, c.Y + k), new Point(c.X + k * 0.9, c.Y)));
                break;
        }

        if (label is not null)
        {
            var caption = T(label, 8.5 * _m.TextScale, A(ink, 0.80));
            ctx.DrawText(caption, new Point(body.Center.X - caption.Width / 2, body.Bottom - 15 * _m.TextScale));
        }
    }

    // ───────────────────────────── 曲库 ─────────────────────────────

    private void DrawList(DrawingContext ctx)
    {
        var lib = _m.List;
        var s = _m.TextScale;

        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.42), null,
            new Rect(lib.X + 1, lib.Y + 3, lib.Width, lib.Height), 10, 10);

        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.6, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Darken(_skin.MetalDark, 0.50), 0),
                new GradientStop(Darken(_skin.MetalDark, 0.72), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 1.2), lib, 10, 10);

        var glass = lib.Deflate(8);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#191410"), 0),
                new GradientStop(Color.Parse("#0a0806"), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.10), 1), glass, 6, 6);

        ctx.DrawText(T("曲　库", 11 * s, A(PanelInk, 0.90), FontWeight.SemiBold), new Point(glass.X + 10, glass.Y + 9));
        var count = T($"{_session.Library.Playlist.Count} 首", 9 * s, A(PanelInkMuted, 0.86));
        ctx.DrawText(count, new Point(glass.Right - count.Width - 10, glass.Y + 10));

        ctx.DrawLine(new Pen(new SolidColorBrush(A(PanelInk, 0.12)), 1),
            new Point(glass.X + 8, glass.Y + 30 * s), new Point(glass.Right - 8, glass.Y + 30 * s));

        var top = glass.Y + 34 * s;
        var rowH = (glass.Bottom - top - 4) / _m.Rows;
        var tracks = _session.Library.Playlist;

        using (ctx.PushClip(new Rect(glass.X + 2, top, glass.Width - 4, glass.Height - (top - glass.Y) - 4)))
        {
            for (var i = 0; i < tracks.Count && i < _m.Rows; i++)
            {
                DrawRow(ctx, tracks[i], i, new Rect(glass.X + 4, top + i * rowH, glass.Width - 8, rowH - 2), s);
            }
        }
    }

    private void DrawRow(DrawingContext ctx, Track track, int index, Rect row, double s)
    {
        var playing = _session.CurrentIndex == index;
        if (playing)
        {
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(_skin.Accent, 0.22), 0),
                    new GradientStop(A(_skin.Accent, 0.02), 1)
                }
            }, null, row, 4, 4);
            ctx.DrawRectangle(new SolidColorBrush(_skin.Accent), null, new Rect(row.X, row.Y + 4, 2.4, row.Height - 8), 1.2, 1.2);
        }

        var twoLine = row.Height > 40;
        ctx.DrawText(T($"{index + 1:00}", 8.5 * s, playing ? A(_skin.Accent, 0.95) : A(PanelInkMuted, 0.7)),
            new Point(row.X + 9, row.Y + (twoLine ? 6 : row.Height / 2 - 6)));

        var titleW = row.Width - (twoLine ? 92 : 62);
        ctx.DrawText(T(track.Title, (twoLine ? 12.5 : 11.5) * s, playing ? A(_skin.Accent, 1) : A(PanelInk, 0.90),
                playing ? FontWeight.SemiBold : FontWeight.Normal, TextAlignment.Left, titleW),
            new Point(row.X + 30, row.Y + (twoLine ? 2 : row.Height / 2 - 8)));

        if (twoLine)
        {
            ctx.DrawText(T(track.Artist, 8.5 * s, A(PanelInkMuted, 0.84), FontWeight.Normal, TextAlignment.Left, titleW),
                new Point(row.X + 30, row.Y + 18));
        }

        var dur = T(Format(track.Duration), 8.5 * s, A(PanelInkMuted, 0.68));
        ctx.DrawText(dur, new Point(row.Right - dur.Width - 8, row.Y + (twoLine ? 9 : row.Height / 2 - 5)));
    }

    private int RowAt(Point p)
    {
        var glass = _m.List.Deflate(8);
        var top = glass.Y + 34 * _m.TextScale;
        var rowH = (glass.Bottom - top - 4) / _m.Rows;
        for (var i = 0; i < _m.Rows; i++)
        {
            if (new Rect(glass.X + 4, top + i * rowH, glass.Width - 8, rowH).Contains(p) && i < _session.Library.Playlist.Count)
            {
                return i;
            }
        }

        return -1;
    }


    private void DrawHeaderButton(DrawingContext ctx)
    {
        var center = _m.HeaderButton;
        var radius = _m.HeaderButtonRadius;
        var active = _drawerOpen || _drawer > 0.35;

        // 落地影
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.5), null, center + new Point(1, 4), radius, radius);
        ctx.DrawEllipse(new RadialGradientBrush
        {
            GradientOrigin = new RelativePoint(0.35, 0.22, RelativeUnit.Relative),
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.75, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.75, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#4b3d31"), 0),
                new GradientStop(Color.Parse("#241b16"), 0.62),
                new GradientStop(Color.Parse("#0d0a08"), 1)
            }
        }, new Pen(new SolidColorBrush(active ? A(_skin.Accent, 0.9) : Color.Parse("#c9a86a"), active ? 0.85 : 0.34), 1.2),
            center, radius, radius);

        // 内凹一圈，按钮像嵌在机身上
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.10), 1),
            center, radius - 2.4, radius - 2.4);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.42), 1.6),
            center, radius - 1.2, radius - 1.2);

        // 三横线
        var ink = new SolidColorBrush(active ? _skin.Accent : Color.Parse("#d8c9a4"));
        var w = radius * 0.46;
        var gap = radius * 0.19;
        for (var i = -1; i <= 1; i++)
        {
            ctx.DrawLine(new Pen(ink, radius * 0.075) { LineCap = PenLineCap.Round },
                new Point(center.X - w, center.Y + i * gap), new Point(center.X + w, center.Y + i * gap));
        }
    }

    // ─────────────────────────── 唱片抽屉 ───────────────────────────

    private void DrawDrawer(DrawingContext ctx)
    {
        if (_drawer < 0.02)
        {
            return;
        }

        var s = _m.TextScale;
        var lib = _m.List;
        var fade = Math.Clamp(_drawer, 0, 1);
        var tray = lib.Translate(new Point(0, (1 - fade) * (lib.Height + 26)));

        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.55 * fade), null, tray.Translate(new Point(2, 6)), 10, 10);

        var wood = Textures.Brush(Woods[SkinIndex]);
        ctx.DrawRectangle(wood ?? new SolidColorBrush(_skin.WoodDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.6), 1.4), tray, 10, 10);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.2, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.8, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(_skin.WoodLight, 0.24), 0),
                new GradientStop(A(Darken(_skin.WoodDark, 0.5), 0.52), 1)
            }
        }, null, tray, 10, 10);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.4), 3), tray.Deflate(2.5), 8, 8);

        // 托盘内侧下沉一层，唱片立在里面
        var inner = new Rect(tray.X + 12 * s, tray.Y + 26 * s, tray.Width - 24 * s, tray.Height - 38 * s);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#000000"), 0),
                new GradientStop(Color.Parse("#1b1611"), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 1), inner, 6, 6);
        ctx.DrawRectangle(new SolidColorBrush(A(Color.Parse("#000000"), 0.55)), null,
            new Rect(inner.X + 3, inner.Y + 3, inner.Width - 6, 5), 2, 2);

        const int cols = 2;
        var gap = 9 * s;
        var cw = (inner.Width - gap) / cols;
        var ch = (inner.Height - gap) / 2;

        for (var i = 0; i < 4; i++)
        {
            var card = new Rect(inner.X + i % cols * (cw + gap), inner.Y + i / cols * (ch + gap), cw, ch);
            _sleeves[i] = card;
            DrawSleeve(ctx, card, i, s);
        }

        var handle = new Rect(tray.Center.X - 36 * s, tray.Y + 7 * s, 72 * s, 13 * s);
        ctx.DrawRectangle(Metal(_skin.MetalLight, _skin.MetalDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), 1), handle, 5, 5);
    }

    private void DrawSleeve(DrawingContext ctx, Rect card, int index, double s)
    {
        var tracks = _session.Library.Playlist;
        var title = index < tracks.Count ? tracks[index].Title : string.Empty;
        var playing = index == _session.CurrentIndex;
        var cover = Textures.Image($"covers/{index + 1:00}.webp");

        var side = Math.Min(card.Width, card.Height - 15 * s);
        var art = new Rect(card.Center.X - side / 2, card.Y, side, side);

        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, art.Translate(new Point(1, 3)), 4, 4);
        using (ctx.PushClip(new RoundedRect(art, 4)))
        {
            if (cover is not null)
            {
                ctx.DrawImage(cover, new Rect(0, 0, cover.Size.Width, cover.Size.Height), art);
            }
            else
            {
                ctx.DrawRectangle(new SolidColorBrush(_skin.MetalDark), null, art);
            }

            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.6, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(Color.Parse("#ffffff"), 0.14), 0),
                    new GradientStop(A(Color.Parse("#000000"), 0.26), 1)
                }
            }, null, art);
        }

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(playing ? _skin.Accent : Color.Parse("#000000"), playing ? 1 : 0.6), 1.2), art, 4, 4);

        var caption = T(title, 7.5 * s, playing ? A(_skin.Accent, 0.95) : A(_skin.Ink, 0.78),
            playing ? FontWeight.SemiBold : FontWeight.Normal, TextAlignment.Center, card.Width);
        ctx.DrawText(caption, new Point(card.X, art.Bottom + 2 * s));
    }

    // ─────────────────────────── 设备与铭牌 ───────────────────────────

    private void DrawDevices(DrawingContext ctx)
    {
        if (_m.Devices.Width <= 0)
        {
            return;
        }

        var box = _m.Devices;
        var s = _m.TextScale;

        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.7, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#1d1712"), 0),
                new GradientStop(Color.Parse("#120d09"), 0.78),
                new GradientStop(Color.Parse("#0a0705"), 1)
            }
        }, new Pen(new SolidColorBrush(A(PanelInk, 0.14)), 1), box, 8, 8);

        ctx.DrawText(T("同 步 设 备", 9.5 * s, A(PanelInk, 0.82), FontWeight.SemiBold), new Point(box.X + 12, box.Y + 8));
        var hint = T("进度按最近操作合并", 8 * s, A(PanelInkMuted, 0.74));
        ctx.DrawText(hint, new Point(box.Right - hint.Width - 12, box.Y + 9));

        var rows = new (string Name, string State, string Detail, bool Active)[]
        {
            ("桌面 · " + _skin.Name, "本机", "正在播放", true),
            ("手机", "已同步", "8 秒前接管", false),
            ("浏览器", "已同步", "刚刚", false)
        };

        var rowH = (box.Height - 30 * s) / rows.Length;
        for (var i = 0; i < rows.Length; i++)
        {
            var row = new Rect(box.X + 8, box.Y + 26 * s + i * rowH, box.Width - 16, rowH - 2);
            if (rows[i].Active)
            {
                ctx.DrawRectangle(new LinearGradientBrush
                {
                    StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                    EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                    GradientStops =
                    {
                        new GradientStop(A(_skin.Accent, 0.16), 0),
                        new GradientStop(A(_skin.Accent, 0.01), 1)
                    }
                }, null, row, 4, 4);
            }

            var dot = new Point(row.X + 10, row.Center.Y);
            var dotColor = rows[i].Active ? _skin.Accent : Color.Parse("#8fe89b");
            for (var k = 5; k >= 1; k--)
            {
                ctx.DrawEllipse(new SolidColorBrush(dotColor, 0.06), null, dot, k * 1.1, k * 1.1);
            }

            ctx.DrawEllipse(new SolidColorBrush(dotColor), null, dot, 2.8, 2.8);
            ctx.DrawText(T(rows[i].Name, 11 * s, A(PanelInk, rows[i].Active ? 0.97 : 0.84),
                rows[i].Active ? FontWeight.SemiBold : FontWeight.Normal), new Point(row.X + 22, row.Y + 1));
            ctx.DrawText(T(rows[i].Detail, 8 * s, A(PanelInkMuted, 0.74)), new Point(row.X + 22, row.Y + 15 * s));
            var state = T(rows[i].State, 9 * s, rows[i].Active ? A(_skin.Accent, 0.95) : A(PanelInkMuted, 0.86));
            ctx.DrawText(state, new Point(row.Right - state.Width - 6, row.Y + 6));
        }
    }

    private void DrawNamePlate(DrawingContext ctx)
    {
        var plate = _m.NamePlate;
        var s = _m.TextScale;

        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.42), null,
            new Rect(plate.X + 1, plate.Y + 3, plate.Width, plate.Height), 6, 6);

        var leather = Textures.Brush("tex/leather-cafe.webp");
        if (leather is not null)
        {
            ctx.DrawRectangle(leather, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.5), 1), plate, 6, 6);
        }
        else
        {
            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#3a2417")), null, plate, 6, 6);
        }

        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.4, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#ffffff"), 0.12), 0),
                new GradientStop(A(Color.Parse("#000000"), 0.34), 1)
            }
        }, null, plate, 6, 6);

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#c9a86a"), 0.55), 1)
        {
            DashStyle = new DashStyle(new double[] { 3, 2.4 }, 0)
        }, plate.Deflate(4), 4, 4);

        ctx.DrawText(T("A N L G   M U S I C", 10 * s, Color.Parse("#e0d2b2")),
            new Point(plate.X + 12, plate.Y + 6));
        ctx.DrawText(T("M U L T I - D E C K  0 1", 6.5 * s, Color.Parse("#9c8b6b")),
            new Point(plate.X + 13, plate.Y + 24 * s));
    }

    // ───────────────────────────── 交互 ─────────────────────────────

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        var p = e.GetPosition(this);
        Focus();

        for (var i = 0; i < KeyDefs.Length; i++)
        {
            if (!KeyRect(i).Contains(p))
            {
                continue;
            }

            switch (i)
            {
                case 0: _session.Previous(); break;
                case 1: if (!_session.IsPlaying) _session.TogglePlay(); break;
                case 2: if (_session.IsPlaying) _session.TogglePlay(); break;
                case 3:
                    _session.SeekFraction(0);
                    if (_session.IsPlaying)
                    {
                        _session.TogglePlay();
                    }

                    break;
                case 4: _session.Next(); break;
            }

            e.Handled = true;
            return;
        }

        if (_m.Seek.Inflate(10).Contains(p))
        {
            _session.SeekFraction((p.X - _m.Seek.X) / _m.Seek.Width);
            e.Handled = true;
            return;
        }

        if (Point.Distance(_heartCenter, p) < 18)
        {
            _session.ToggleFavorite();
            e.Handled = true;
            return;
        }

        if (Point.Distance(_m.HeaderButton, p) < _m.HeaderButtonRadius + 6)
        {
            _drawerOpen = !_drawerOpen;
            e.Handled = true;
            return;
        }

        if (_drawer > 0.5)
        {
            for (var i = 0; i < _sleeves.Length; i++)
            {
                if (!_sleeves[i].Contains(p) || i >= _session.Library.Playlist.Count)
                {
                    continue;
                }

                _session.Select(i);
                _drawerOpen = false;
                e.Handled = true;
                return;
            }

            return;
        }

        var row = RowAt(p);
        if (row >= 0)
        {
            _session.Select(row);
            e.Handled = true;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.Key)
        {
            case Key.Space: _session.TogglePlay(); break;
            case Key.Right: _session.Next(); break;
            case Key.Left: _session.Previous(); break;
            case Key.Up: _session.Select(Math.Max(0, _session.CurrentIndex - 1)); break;
            case Key.Down: _session.Select(Math.Min(_session.Library.Playlist.Count - 1, _session.CurrentIndex + 1)); break;
            case Key.T: CycleSkin(); break;
            case Key.D: _drawerOpen = !_drawerOpen; break;
            default: return;
        }

        e.Handled = true;
        InvalidateVisual();
    }

    // ───────────────────────────── 工具 ─────────────────────────────

    private static FormattedText T(string text, double size, Color color,
        FontWeight weight = FontWeight.Normal, TextAlignment align = TextAlignment.Left, double maxWidth = 0)
    {
        var ft = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface(UiFamily, FontStyle.Normal, weight), size, new SolidColorBrush(color));
        if (maxWidth > 0)
        {
            ft.MaxTextWidth = maxWidth;
            ft.TextAlignment = align;
        }

        return ft;
    }

    private static IBrush Metal(Color light, Color dark) =>
        new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.25, 0.1, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.8, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(light, 0),
                new GradientStop(dark, 0.6),
                new GradientStop(Darken(dark, 0.45), 1)
            }
        };

    private static Geometry Poly(params Point[] points)
    {
        var geo = new StreamGeometry();
        using var gc = geo.Open();
        gc.BeginFigure(points[0], true);
        for (var i = 1; i < points.Length; i++)
        {
            gc.LineTo(points[i]);
        }

        gc.EndFigure(true);
        return geo;
    }

    private static void SoftShadow(DrawingContext ctx, Rect rect, double radius, double blur, double alpha)
    {
        for (var i = 10; i >= 1; i--)
        {
            var grow = blur * i / 10.0;
            var r = new Rect(rect.X - grow, rect.Y - grow * 0.4 + 6, rect.Width + grow * 2, rect.Height + grow * 1.2);
            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), alpha / 12), null, r, radius + grow, radius + grow);
        }
    }

    private static Color A(Color c, double alpha) =>
        Color.FromArgb((byte)Math.Clamp(alpha * 255, 0, 255), c.R, c.G, c.B);

    private static Color Darken(Color c, double amount) =>
        Color.FromArgb(c.A, (byte)(c.R * (1 - amount)), (byte)(c.G * (1 - amount)), (byte)(c.B * (1 - amount)));

    private static Color Blend(Color a, Color b, double t) =>
        Color.FromArgb(255,
            (byte)(a.R + (b.R - a.R) * t),
            (byte)(a.G + (b.G - a.G) * t),
            (byte)(a.B + (b.B - a.B) * t));

    private static string Format(TimeSpan t) => $"{(int)t.TotalMinutes:00}:{t.Seconds:00}";
}
