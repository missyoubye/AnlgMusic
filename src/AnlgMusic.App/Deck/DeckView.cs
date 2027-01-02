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
    public required Rect Drawer { get; init; }
    public required double HeaderButtonRadius { get; init; }
    public required Point ChipAnchor { get; init; }
    public required double TextScale { get; init; }

    // 控制区：两颗方形小钮、均衡旋钮、三个拨动开关、三个圆钮、竖直音量推子。
    // 小屏放不下时就留空（Rect 宽高为 0），绘制侧按 0 跳过。
    public Point MiniButtonA { get; init; }
    public Point MiniButtonB { get; init; }
    public double MiniButtonSize { get; init; } = 44;
    public Point KnobCenter { get; init; }
    public double KnobRadius { get; init; }
    public Rect SwitchStack { get; init; }
    public double SwitchUnitHeight { get; init; } = 44;
    public Point[] RoundButtons { get; init; } = Array.Empty<Point>();
    public double RoundButtonRadius { get; init; }
    public Rect Fader { get; init; }

    public static readonly DeckMetrics Desk = new()
    {
        Width = 1440,
        Height = 900,
        Chassis = new Rect(70, 60, 1300, 780),
        PlatterCenter = new Point(1000, 344),
        PlatterRadius = 252,
        ArmPivot = new Point(1291, 206),
        Now = new Rect(130, 148, 390, 132),
        Seek = new Rect(130, 296, 390, 12),
        Keys = new Rect(130, 320, 390, 74),
        KeyWidth = 122,
        KeyHeight = 74,
        KeyGap = 12,
        List = new Rect(130, 410, 390, 370),
        Rows = 7,
        Devices = new Rect(748, 616, 402, 148),
        NamePlate = new Rect(748, 782, 300, 44),
        BrandAnchor = new Point(206, 82),
        HeaderButton = new Point(140, 104),
        HeaderButtonRadius = 26,
        Drawer = new Rect(70, 60, 620, 780),
        ChipAnchor = new Point(1340, 92),
        TextScale = 1.0,
        MiniButtonA = new Point(546, 166),
        MiniButtonB = new Point(600, 166),
        MiniButtonSize = 44,
        KnobCenter = new Point(596, 296),
        KnobRadius = 58,
        SwitchStack = new Rect(534, 384, 196, 128),
        SwitchUnitHeight = 40,
        RoundButtons = new[] { new Point(566, 548), new Point(626, 548), new Point(686, 548) },
        RoundButtonRadius = 27,
        Fader = new Rect(1304, 330, 16, 330)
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
        KeyWidth = 146,
        KeyHeight = 58,
        KeyGap = 11,
        List = new Rect(618, 456, 330, 210),
        Rows = 5,
        Devices = default,
        NamePlate = new Rect(90, 682, 260, 40),
        BrandAnchor = new Point(152, 54),
        HeaderButton = new Point(96, 78),
        HeaderButtonRadius = 23,
        Drawer = new Rect(36, 36, 520, 696),
        ChipAnchor = new Point(956, 62),
        TextScale = 0.92,
        MiniButtonA = new Point(752, 96),
        MiniButtonB = new Point(806, 96),
        MiniButtonSize = 36,
        KnobCenter = new Point(802, 180),
        KnobRadius = 42,
        SwitchStack = new Rect(740, 252, 180, 120),
        SwitchUnitHeight = 38,
        RoundButtons = new[] { new Point(774, 400), new Point(830, 400), new Point(886, 400) },
        RoundButtonRadius = 20,
        Fader = new Rect(952, 120, 12, 240)
    };

    public static readonly DeckMetrics Phone = new()
    {
        Width = 390,
        Height = 844,
        Chassis = new Rect(10, 10, 370, 824),
        PlatterCenter = new Point(168, 186),
        PlatterRadius = 112,
        ArmPivot = new Point(282, 92),
        Now = new Rect(26, 710, 338, 74),
        Seek = new Rect(26, 692, 338, 10),
        Keys = new Rect(26, 624, 322, 60),
        KeyWidth = 102,
        KeyHeight = 60,
        KeyGap = 8,
        List = default,
        Rows = 0,
        Devices = default,
        NamePlate = default,
        BrandAnchor = new Point(88, 32),
        HeaderButton = new Point(48, 52),
        HeaderButtonRadius = 19,
        Drawer = new Rect(10, 10, 336, 824),
        ChipAnchor = new Point(362, 44),
        TextScale = 0.86,
        MiniButtonA = new Point(186, 320),
        MiniButtonB = new Point(228, 320),
        MiniButtonSize = 34,
        KnobCenter = new Point(78, 344),
        KnobRadius = 42,
        SwitchStack = new Rect(30, 416, 300, 128),
        SwitchUnitHeight = 40,
        RoundButtons = new[] { new Point(66, 586), new Point(158, 586), new Point(250, 586) },
        RoundButtonRadius = 24,
        Fader = new Rect(352, 300, 12, 230)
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
public sealed partial class DeckView : Control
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
    private Rect _drawerBack;
    private Rect _drawerSleeve;
    private Rect[] _drawerButtons = Array.Empty<Rect>();
    private readonly List<(Rect Row, int Index)> _drawerRows = new();
    private int _listScroll;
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
        _drawer += ((_drawerOpen ? 1 : 0) - _drawer) * 0.20;
        PushWaveSample(playing ? _session.Engine.Level(3) : 0);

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
        DrawControls(ctx);
        DrawList(ctx);
        DrawDevices(ctx);
        DrawNamePlate(ctx);
        DrawEqPanel(ctx);
        DrawDrawer(ctx);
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
        var discR = r * 0.94;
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
                new GradientStop(A(Color.Parse("#fff2d2"), 0.30), 0),
                new GradientStop(A(Color.Parse("#8d6a3c"), 0.26), 0.55),
                new GradientStop(A(Color.Parse("#1d1108"), 0.38), 1)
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

        // 盘沿金刻度：一圈短金线，整点位置加长，和机壳上的黄铜呼应
        for (var i = 0; i < 96; i++)
        {
            var a0 = i * Math.PI * 2 / 96 - Math.PI / 2;
            var major = i % 8 == 0;
            var outer = discR - 1.2;
            var inner = discR - (major ? 6.2 : 3.4);
            var tick = new Pen(new SolidColorBrush(A(Color.Parse("#d8b57a"), major ? 0.78 : 0.45)), major ? 1.6 : 1.1)
            {
                LineCap = PenLineCap.Round
            };
            ctx.DrawLine(tick, ArcPoint(c, inner, a0), ArcPoint(c, outer, a0));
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
        var pivot = new Point(c.X + Math.Cos(pivotAngle) * r * 1.30, c.Y + Math.Sin(pivotAngle) * r * 1.30);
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

        // 支点底座：一块压在木壳上的圆铝板，带车削环与一圈极细黄铜边
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.42), null, pivot + new Point(3, 9), r * 0.160, r * 0.160);
        ctx.DrawEllipse(Metal(Color.Parse("#8d9298"), Color.Parse("#22262a")),
            new Pen(new SolidColorBrush(Color.Parse("#0a0b0c"), 0.55), 1.4), pivot, r * 0.152, r * 0.152);
        for (var i = 1; i <= 5; i++)
        {
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.10 + i * 0.012), 1),
                pivot, r * 0.152 * i / 6, r * 0.152 * i / 6);
        }

        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Blend(_skin.Accent, Color.Parse("#f3ddaa"), 0.5), 0.55), 1.1),
            pivot, r * 0.112, r * 0.112);

        // 配重：支点后方的圆柱，末端一块黄铜盖
        var cw = r * 0.062;
        var cwBack = new Point(pivot.X - Math.Cos(armAngle) * armLen * 0.24, pivot.Y - Math.Sin(armAngle) * armLen * 0.24);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#0b0d0f"), 0.45), cw * 1.5) { LineCap = PenLineCap.Round },
            pivot + new Point(3, 7), cwBack + new Point(3, 7));
        ctx.DrawLine(new Pen(new SolidColorBrush(Darken(_skin.MetalDark, 0.45)), cw * 1.32) { LineCap = PenLineCap.Round }, pivot, cwBack);
        ctx.DrawLine(new Pen(new SolidColorBrush(_skin.MetalLight), cw) { LineCap = PenLineCap.Round }, pivot, cwBack);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#20262b"), 0.85), cw * 0.55) { LineCap = PenLineCap.Round },
            pivot + new Point(0, 0), cwBack + new Point(0, 0));
        var cwHi = new Point(-Math.Sin(armAngle) * cw * 0.30, Math.Cos(armAngle) * cw * 0.30);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#e8eef3"), 0.55), cw * 0.16) { LineCap = PenLineCap.Round },
            pivot + cwHi, cwBack + cwHi);
        ctx.DrawEllipse(Metal(Blend(_skin.Accent, Color.Parse("#e9cf9a"), 0.5), _skin.Accent),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.35), 1), cwBack, cw * 0.60, cw * 0.60);

        // 轴承：黄铜轴座 + 一颗深色轴帽，滚花环压在铝板上
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.40), null, pivot + new Point(1, 5), r * 0.088, r * 0.088);
        ctx.DrawEllipse(Metal(Blend(_skin.Accent, Color.Parse("#f0d9a6"), 0.35), Darken(_skin.Accent, 0.42)),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), 1), pivot, r * 0.080, r * 0.080);
        for (var i = 0; i < 36; i++)
        {
            var ang = i * Math.PI / 18;
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.16), 1),
                ArcPoint(pivot, r * 0.058, ang), ArcPoint(pivot, r * 0.078, ang));
        }

        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#221a13")), null, pivot, r * 0.030, r * 0.030);
        ctx.DrawEllipse(Metal(Color.Parse("#c9a76a"), Color.Parse("#5d4526")), null, pivot, r * 0.020, r * 0.020);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#f6e9cf"), 0.55), null, pivot + new Point(-r * 0.006, -r * 0.007), r * 0.006, r * 0.005);

        // 臂管：细长的钢制圆管，暗底、钢中调、偏上一道镜面高光、下沿一道暗线
        var nx = -Math.Sin(armAngle);
        var ny = Math.Cos(armAngle);
        var armW = r * 0.040;
        var tubeStart = new Point(pivot.X + Math.Cos(armAngle) * r * 0.020, pivot.Y + Math.Sin(armAngle) * r * 0.020);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#050607"), 0.40), armW * 1.45) { LineCap = PenLineCap.Round },
            tubeStart + new Point(5, 9), stylus + new Point(5, 9));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#101316")), armW * 1.16) { LineCap = PenLineCap.Round }, tubeStart, stylus);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#2b3136")), armW) { LineCap = PenLineCap.Round }, tubeStart, stylus);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#5d666c")), armW * 0.66) { LineCap = PenLineCap.Round },
            tubeStart + new Point(nx * armW * 0.14, ny * armW * 0.14), stylus + new Point(nx * armW * 0.14, ny * armW * 0.14));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#aeb7be"), 0.75), armW * 0.15) { LineCap = PenLineCap.Round },
            tubeStart + new Point(nx * armW * 0.26, ny * armW * 0.26), stylus + new Point(nx * armW * 0.26, ny * armW * 0.26));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#040506"), 0.55), armW * 0.20) { LineCap = PenLineCap.Round },
            tubeStart - new Point(nx * armW * 0.34, ny * armW * 0.34), stylus - new Point(nx * armW * 0.34, ny * armW * 0.34));

        // 管尾的黄铜锁扣，交代臂是插进轴承里的
        var collarC = new Point(pivot.X + Math.Cos(armAngle) * r * 0.085, pivot.Y + Math.Sin(armAngle) * r * 0.085);
        ctx.DrawLine(new Pen(new SolidColorBrush(Blend(_skin.Accent, Color.Parse("#f2d8a6"), 0.4)), armW * 1.55) { LineCap = PenLineCap.Flat },
            new Point(collarC.X - Math.Cos(armAngle) * r * 0.018, collarC.Y - Math.Sin(armAngle) * r * 0.018),
            new Point(collarC.X + Math.Cos(armAngle) * r * 0.018, collarC.Y + Math.Sin(armAngle) * r * 0.018));

        // 唱头：黑色壳坐在铝托上，侧面一颗黄铜指扣
        var headAngle = armAngle + 0.34;
        var headCenter = new Point(stylus.X - Math.Cos(armAngle) * r * 0.062, stylus.Y - Math.Sin(armAngle) * r * 0.062);
        var shell = Quad(headCenter, headAngle, r * 0.046, r * 0.070);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#000000"), 0.34), null, Poly(Offset(shell, 4, 6)));
        ctx.DrawGeometry(Metal(Color.Parse("#dfe5ea"), Color.Parse("#4c545a")),
            new Pen(new SolidColorBrush(Color.Parse("#0b0c0d"), 0.8), 1.2), Poly(shell));

        var cartCenter = new Point(headCenter.X + Math.Cos(headAngle) * r * 0.006, headCenter.Y + Math.Sin(headAngle) * r * 0.006);
        var cart = Quad(cartCenter, headAngle, r * 0.033, r * 0.048);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#15110d")), null, Poly(cart));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#6c5f4c"), 0.55), 1), Poly(cart));
        foreach (var screw in cart)
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#cfc7b6"), 0.9), null, screw, r * 0.0055, r * 0.0055);
        }

        var lift = Quad(new Point(headCenter.X - Math.Sin(headAngle) * r * 0.056, headCenter.Y + Math.Cos(headAngle) * r * 0.056),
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

        var metaText = string.Equals(current.Artist, current.Album, StringComparison.Ordinal)
            ? current.Artist
            : $"{current.Artist} · {current.Album}";
        var meta = T(metaText, 12 * s, A(_skin.InkMuted, 0.94),
            FontWeight.Normal, TextAlignment.Left, box.Width - 46 * s);
        var metaTop = titleTop + Math.Max(title.Height, titleSize * 1.30) + 10 * s;
        ctx.DrawText(meta, new Point(box.X, metaTop));

        if (_lyricsOn && (Layout != DeckLayout.Phone || box.Height > 80))
        {
            var line = _session.Lyrics?.LineAt(_session.Position)
                       ?? "无歌词 · 与音频同名放一份 .lrc 即可";
            var lyric = T(line, 13 * s, A(_skin.Accent, 0.92), FontWeight.Normal, TextAlignment.Left, box.Width - 8);
            ctx.DrawText(lyric, new Point(box.X, metaTop + meta.Height + 9 * s));
        }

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
        ("上一首", KeyIcon.Previous),
        ("播放", KeyIcon.PlayPause),
        ("下一首", KeyIcon.Next)
    };

    private enum KeyIcon
    {
        Previous,
        PlayPause,
        Next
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
        var playing = _session.IsPlaying;
        var active = icon == KeyIcon.PlayPause && playing;

        var body = rect.Translate(new Point(0, active ? 2.2 : 0));
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, rect.Translate(new Point(1, 3.5)), 8, 8);

        var top = active ? Color.Parse("#2c2118") : Color.Parse("#3a2c21");
        var bottom = active ? Color.Parse("#120c08") : Color.Parse("#1a120c");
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

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Accent, active ? 0.55 : 0.30)), 1), body.Deflate(1.5), 7, 7);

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

        var ink = _skin == DeckSkin.Silver ? Color.Parse("#23262a") : A(_skin.Ink, active ? 0.95 : 0.88);
        var c = new Point(body.Center.X, label is null ? body.Center.Y : body.Y + body.Height * 0.42);
        var k = Math.Min(body.Width, body.Height) * 0.115;
        var brush = new SolidColorBrush(ink);

        switch (icon)
        {
            case KeyIcon.PlayPause when playing:
                ctx.DrawRectangle(brush, null, new Rect(c.X - k * 0.82, c.Y - k, k * 0.62, k * 2), 1, 1);
                ctx.DrawRectangle(brush, null, new Rect(c.X + k * 0.20, c.Y - k, k * 0.62, k * 2), 1, 1);
                break;
            case KeyIcon.PlayPause:
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.58, c.Y - k), new Point(c.X + k * 0.90, c.Y), new Point(c.X - k * 0.58, c.Y + k)));
                break;
            case KeyIcon.Previous:
                ctx.DrawRectangle(brush, null, new Rect(c.X - k * 0.98, c.Y - k * 0.92, k * 0.34, k * 1.84), 1, 1);
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X + k * 0.92, c.Y - k * 0.92),
                    new Point(c.X + k * 0.92, c.Y + k * 0.92),
                    new Point(c.X - k * 0.42, c.Y)));
                break;
            case KeyIcon.Next:
                ctx.DrawRectangle(brush, null, new Rect(c.X + k * 0.64, c.Y - k * 0.92, k * 0.34, k * 1.84), 1, 1);
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(c.X - k * 0.92, c.Y - k * 0.92),
                    new Point(c.X + k * 0.42, c.Y),
                    new Point(c.X - k * 0.92, c.Y + k * 0.92)));
                break;
        }

        if (label is not null)
        {
            var caption = T(label, 8.5 * _m.TextScale, A(ink, 0.78));
            ctx.DrawText(caption, new Point(body.Center.X - caption.Width / 2, body.Bottom - 15 * _m.TextScale));
        }
    }

    // ───────────────────────────── 曲库 ─────────────────────────────

    private void DrawList(DrawingContext ctx)
    {
        if (_m.List.Width <= 0 || _m.Rows <= 0)
        {
            return;
        }

        var lib = _m.List;
        var s = _m.TextScale;
        var tracksCount = _session.Library.Playlist.Count;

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

        if (tracksCount > _m.Rows)
        {
            var trackTop = glass.Y + 34 * s;
            var trackH = glass.Bottom - trackTop - 4;
            var thumbH = trackH * _m.Rows / tracksCount;
            var thumbY = trackTop + (trackH - thumbH) * _listScroll / (tracksCount - _m.Rows);
            ctx.DrawRectangle(new SolidColorBrush(A(PanelInk, 0.10)), null,
                new Rect(glass.Right - 4, trackTop, 2.4, trackH), 1.2, 1.2);
            ctx.DrawRectangle(new SolidColorBrush(A(_skin.Accent, 0.55)), null,
                new Rect(glass.Right - 4, thumbY, 2.4, thumbH), 1.2, 1.2);
        }

        ctx.DrawLine(new Pen(new SolidColorBrush(A(PanelInk, 0.12)), 1),
            new Point(glass.X + 8, glass.Y + 30 * s), new Point(glass.Right - 8, glass.Y + 30 * s));

        var top = glass.Y + 34 * s;
        var rowH = (glass.Bottom - top - 4) / _m.Rows;
        var tracks = _session.Library.Playlist;

        using (ctx.PushClip(new Rect(glass.X + 2, top, glass.Width - 4, glass.Height - (top - glass.Y) - 4)))
        {
            var from = Math.Clamp(_listScroll, 0, Math.Max(0, tracks.Count - _m.Rows));
            for (var i = from; i < tracks.Count && i < from + _m.Rows; i++)
            {
                DrawRow(ctx, tracks[i], i, new Rect(glass.X + 4, top + (i - from) * rowH, glass.Width - 8, rowH - 2), s);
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

    private void EnsureVisible(int index)
    {
        var total = _session.Library.Playlist.Count;
        var maxScroll = Math.Max(0, total - _m.Rows);
        if (index < _listScroll)
        {
            _listScroll = Math.Clamp(index, 0, maxScroll);
        }
        else if (index >= _listScroll + _m.Rows)
        {
            _listScroll = Math.Clamp(index - _m.Rows + 1, 0, maxScroll);
        }
    }

    private int RowAt(Point p)
    {
        if (_m.List.Width <= 0 || _m.Rows <= 0)
        {
            return -1;
        }

        var glass = _m.List.Deflate(8);
        var top = glass.Y + 34 * _m.TextScale;
        var rowH = (glass.Bottom - top - 4) / _m.Rows;
        var from = Math.Clamp(_listScroll, 0, Math.Max(0, _session.Library.Playlist.Count - _m.Rows));
        for (var i = 0; i < _m.Rows; i++)
        {
            if (new Rect(glass.X + 4, top + i * rowH, glass.Width - 8, rowH).Contains(p) && from + i < _session.Library.Playlist.Count)
            {
                return from + i;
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
        if (_drawer < 0.01)
        {
            return;
        }

        var s = _m.TextScale;
        var fade = Math.Clamp(_drawer, 0, 1);
        var baseRect = _m.Drawer;
        var panel = baseRect.Translate(new Point(-(1 - fade) * (baseRect.Width + 18), 0));

        // 背后压一层幕
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.30 * fade), null, _m.Chassis);

        // 面板右侧投到界面上的影，抽屉才有厚度
        for (var i = 8; i >= 1; i--)
        {
            var shade = new Rect(panel.Right - 4, panel.Y + 12, 8 + i * 5, panel.Height - 24);
            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.035 * fade), null, shade, 8, 8);
        }

        var wood = Textures.Brush(Woods[SkinIndex]);
        ctx.DrawRectangle(wood ?? new SolidColorBrush(_skin.WoodDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 1.4), panel, 22, 22);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.9, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(_skin.WoodLight, 0.18), 0),
                new GradientStop(A(Darken(_skin.WoodDark, 0.55), 0.58), 1)
            }
        }, null, panel, 22, 22);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Ink, 0.10)), 1), panel.Deflate(6), 18, 18);

        // 左内沿竖排小字，像柜子侧面的刻字
        var edge = "唱片资料柜";
        for (var i = 0; i < edge.Length; i++)
        {
            var glyph = T(edge[i].ToString(), 10 * s, A(_skin.Ink, 0.26));
            ctx.DrawText(glyph, new Point(panel.X + 13 * s, panel.Y + 118 * s + i * 15 * s));
        }

        ctx.DrawText(T("D 或左上角按钮收起", 8.5 * s, A(_skin.Ink, 0.34)),
            new Point(panel.X + 24 * s, panel.Bottom - 34 * s));

        // 返回键
        var backCenter = new Point(panel.X + 42 * s, panel.Y + 44 * s);
        var backRadius = 26 * s;
        _drawerBack = new Rect(backCenter.X - backRadius, backCenter.Y - backRadius, backRadius * 2, backRadius * 2);
        DrawRoundButton(ctx, backCenter, backRadius, false);
        var chevron = new StreamGeometry();
        using (var gc = chevron.Open())
        {
            gc.BeginFigure(new Point(backCenter.X + backRadius * 0.22, backCenter.Y - backRadius * 0.34), false);
            gc.LineTo(new Point(backCenter.X - backRadius * 0.20, backCenter.Y));
            gc.LineTo(new Point(backCenter.X + backRadius * 0.22, backCenter.Y + backRadius * 0.34));
            gc.EndFigure(false);
        }

        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#d8c9a4")), 2.2 * s) { LineCap = PenLineCap.Round }, chevron);

        var leftW = panel.Width * (Layout == DeckLayout.Phone ? 0.56 : 0.55);
        var dividerX = panel.X + leftW;

        // 叠放的封套：后面两张偏一截、压一层雾，前面一张是当前专辑
        var stackSide = Math.Min(leftW - 76 * s, panel.Height * 0.40);
        var stackX = panel.X + 20 * s;
        var stackY = panel.Y + 98 * s;
        var covers = new[] { 2, 1, 0 };
        foreach (var offset in covers)
        {
            var art = new Rect(stackX + offset * 24 * s, stackY - offset * 26 * s, stackSide, stackSide);
            DrawCover(ctx, art, offset, s);
            if (offset == 0)
            {
                _drawerSleeve = art;
            }
        }

        // 专辑信息
        var album = _session.Current?.Album ?? "—";
        var artist = _session.Current?.Artist ?? "—";
        var infoTop = stackY + stackSide + 34 * s;
        ctx.DrawText(T(album, 21 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold,
            TextAlignment.Left, leftW - 44 * s), new Point(panel.X + 24 * s, infoTop));
        ctx.DrawText(T(artist, 11.5 * s, A(PanelInkMuted, 0.90), FontWeight.Normal, TextAlignment.Left, leftW - 44 * s),
            new Point(panel.X + 24 * s, infoTop + 30 * s));

        var count = _session.Library.Playlist.Count(t => t.Album == album);
        ctx.DrawText(T($"{count} 首 · 33 ⅓ RPM", 9 * s, A(PanelInkMuted, 0.78)),
            new Point(panel.X + 24 * s, infoTop + 50 * s));

        // 版面信息：介质、总时长，和参考图的封套说明同一层
        var total = TimeSpan.FromTicks(_session.Library.Playlist
            .Where(t => t.Album == album)
            .Sum(t => t.Duration.Ticks));
        ctx.DrawText(T($"12 吋黑胶 · 共 {Format(total)}", 8.5 * s, A(PanelInkMuted, 0.62)),
            new Point(panel.X + 24 * s, infoTop + 68 * s));


        // 面板下缘的转速印，压住左栏的空档
        var sealC = new Point(panel.X + 92 * s, panel.Bottom - 120 * s);
        var sealR = 40 * s;
        var sealInk = A(_skin.Accent, 0.72);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(sealInk, 0.55), 1.2), sealC, sealR, sealR);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(sealInk, 0.35), 1), sealC, sealR - 5.5 * s, sealR - 5.5 * s);
        var rpm = T("33 ⅓", 15 * s, sealInk, FontWeight.SemiBold);
        ctx.DrawText(rpm, new Point(sealC.X - rpm.Width / 2, sealC.Y - 12 * s));
        var rpmSub = T("R P M", 7 * s, A(_skin.Accent, 0.52));
        ctx.DrawText(rpmSub, new Point(sealC.X - rpmSub.Width / 2, sealC.Y + 6 * s));
        var rpmFoot = T("ANLG PRESS", 5.5 * s, A(_skin.Accent, 0.42));
        ctx.DrawText(rpmFoot, new Point(sealC.X - rpmFoot.Width / 2, sealC.Y + 20 * s));

        // 底部四枚圆钮：播放整张、收藏、回到正在播放、收起，和参考图一样挂在封套信息下面
        var buttonY = Math.Min(infoTop + 120 * s, panel.Bottom - 64 * s);
        var buttonR = 21 * s;
        var buttonStep = buttonR * 2 + 20 * s;
        var buttonX = panel.X + 30 * s;
        _drawerButtons = new Rect[DrawerIcons.Length];
        for (var i = 0; i < DrawerIcons.Length; i++)
        {
            var center = new Point(buttonX + buttonR + i * buttonStep, buttonY);
            _drawerButtons[i] = new Rect(center.X - buttonR, center.Y - buttonR, buttonR * 2, buttonR * 2);
            var lit = i == 1 && _session.Current is { } cur && _session.Library.IsFavorite(cur.Id);
            DrawRoundButton(ctx, center, buttonR, lit);
            DrawDrawerIcon(ctx, center, buttonR, DrawerIcons[i], s, lit);
        }

        // 分隔与曲目列
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 2.4),
            new Point(dividerX, panel.Y + 30 * s), new Point(dividerX, panel.Bottom - 30 * s));
        ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Ink, 0.10)), 1),
            new Point(dividerX + 2.2, panel.Y + 30 * s), new Point(dividerX + 2.2, panel.Bottom - 30 * s));
        for (var i = 1; i <= 6; i++)
        {
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.05 - i * 0.007), 2.2),
                new Point(dividerX + 2.2 + i * 3, panel.Y + 30 * s), new Point(dividerX + 2.2 + i * 3, panel.Bottom - 30 * s));
        }

        var listX = dividerX + 22 * s;
        var listW = panel.Right - 22 * s - listX;

        // 右栏表头：专辑名、曲目数，然后是这张专辑的曲目
        ctx.DrawText(T(album, 15 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold, TextAlignment.Left, listW),
            new Point(listX, panel.Y + 38 * s));
        ctx.DrawText(T($"{count} 首 · 点按切歌", 8.5 * s, A(PanelInkMuted, 0.74)),
            new Point(listX, panel.Y + 60 * s));
        ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Ink, 0.13)), 1),
            new Point(listX, panel.Y + 78 * s), new Point(panel.Right - 22 * s, panel.Y + 78 * s));

        var rowH = 46 * s;
        var limit = panel.Bottom - 46 * s;
        var y = panel.Y + 90 * s;
        _drawerRows.Clear();

        var albumItems = _session.Library.Playlist
            .Select((track, index) => (track, index))
            .Where(pair => pair.track.Album == album)
            .ToList();
        var otherItems = _session.Library.Playlist
            .Select((track, index) => (track, index))
            .Where(pair => pair.track.Album != album)
            .ToList();

        var order = 1;
        foreach (var (track, index) in albumItems)
        {
            if (y + rowH > limit)
            {
                break;
            }

            var row = new Rect(listX, y, listW, rowH - 4);
            DrawDrawerRow(ctx, track, index, order++, row, s);
            _drawerRows.Add((row, index));
            y += rowH;
        }

        // 这张专辑曲目少，下面续上柜里其它唱片，右栏不留空
        if (otherItems.Count > 0 && y + rowH + 16 * s <= limit)
        {
            y += 8 * s;
            ctx.DrawText(T("其 它 曲 目", 8.5 * s, A(PanelInkMuted, 0.64)), new Point(listX, y));
            y += 20 * s;
            order = 1;
            foreach (var (track, index) in otherItems)
            {
                if (y + rowH > limit)
                {
                    break;
                }

                var row = new Rect(listX, y, listW, rowH - 4);
                DrawDrawerRow(ctx, track, index, order++, row, s);
                _drawerRows.Add((row, index));
                y += rowH;
            }
        }
    }


    private enum DrawerIcon
    {
        PlayAlbum,
        Favorite,
        Locate,
        Collapse
    }

    private static readonly DrawerIcon[] DrawerIcons =
    {
        DrawerIcon.PlayAlbum,
        DrawerIcon.Favorite,
        DrawerIcon.Locate,
        DrawerIcon.Collapse
    };

    private static void DrawDrawerIcon(DrawingContext ctx, Point center, double radius, DrawerIcon icon, double s, bool lit)
    {
        var brush = new SolidColorBrush(Color.Parse(lit ? "#f0d29a" : "#d8c9a4"));
        var k = radius * 0.52;
        switch (icon)
        {
            case DrawerIcon.PlayAlbum:
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(center.X - k * 0.55, center.Y - k),
                    new Point(center.X + k * 0.85, center.Y),
                    new Point(center.X - k * 0.55, center.Y + k)));
                break;
            case DrawerIcon.Favorite:
                var heart = new StreamGeometry();
                using (var gc = heart.Open())
                {
                    gc.BeginFigure(new Point(center.X, center.Y + k * 0.80), true);
                    gc.CubicBezierTo(
                        new Point(center.X - k * 1.20, center.Y + k * 0.02),
                        new Point(center.X - k * 0.62, center.Y - k * 1.00),
                        new Point(center.X, center.Y - k * 0.32));
                    gc.CubicBezierTo(
                        new Point(center.X + k * 0.62, center.Y - k * 1.00),
                        new Point(center.X + k * 1.20, center.Y + k * 0.02),
                        new Point(center.X, center.Y + k * 0.80));
                    gc.EndFigure(true);
                }

                ctx.DrawGeometry(lit ? brush : null, new Pen(brush, 1.5), heart);
                break;
            case DrawerIcon.Locate:
                ctx.DrawEllipse(null, new Pen(brush, 1.5), center, k * 0.92, k * 0.92);
                ctx.DrawEllipse(brush, null, center, k * 0.34, k * 0.34);
                break;
            case DrawerIcon.Collapse:
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(center.X - k, center.Y - k * 0.34),
                    new Point(center.X, center.Y + k * 0.60),
                    new Point(center.X + k, center.Y - k * 0.34)));
                break;
        }
    }

    private void DrawDrawerRow(DrawingContext ctx, Track track, int index, int order, Rect row, double s)
    {
        var playing = index == _session.CurrentIndex;
        if (playing)
        {
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(_skin.Accent, 0.18), 0),
                    new GradientStop(A(_skin.Accent, 0.01), 1)
                }
            }, null, row, 4, 4);
        }

        ctx.DrawText(T($"{order + 1:00}", 9 * s, playing ? A(_skin.Accent, 0.95) : A(PanelInkMuted, 0.62)),
            new Point(row.X + 2, row.Y + 6 * s));
        ctx.DrawText(T(track.Title, 13 * s, playing ? A(_skin.Accent, 1) : A(PanelInk, 0.92),
                playing ? FontWeight.SemiBold : FontWeight.Normal, TextAlignment.Left, row.Width - 70 * s),
            new Point(row.X + 26 * s, row.Y + 1));
        ctx.DrawText(T(track.Artist, 8.5 * s, A(PanelInkMuted, 0.80), FontWeight.Normal, TextAlignment.Left, row.Width - 70 * s),
            new Point(row.X + 26 * s, row.Y + 19 * s));

        var dur = T(Format(track.Duration), 8.5 * s, A(PanelInkMuted, 0.70));
        ctx.DrawText(dur, new Point(row.Right - dur.Width - 4, row.Y + 4 * s));
    }

    private static readonly (string Top, string Bottom, string Accent)[] CoverPalettes =
    {
        ("#3a2417", "#120c08", "#e8b877"),
        ("#1b2b30", "#0a1216", "#8fd2cb"),
        ("#2a1c33", "#120b17", "#caa2d6"),
        ("#3a1512", "#150807", "#e59a86"),
        ("#232a18", "#0c1008", "#c3d68e")
    };

    private void DrawCover(DrawingContext ctx, Rect art, int depth, double s)
    {
        var album = _session.Current?.Album ?? string.Empty;
        var hash = 17;
        foreach (var ch in album)
        {
            hash = hash * 31 + ch;
        }

        hash = Math.Abs(hash);
        var palette = CoverPalettes[hash % CoverPalettes.Length];
        var accent = Color.Parse(palette.Accent);

        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.45 - depth * 0.08), null,
            art.Translate(new Point(2, 4)), 3, 3);

        using (ctx.PushClip(new RoundedRect(art, 3)))
        {
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.9, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse(palette.Top), 0),
                    new GradientStop(Color.Parse(palette.Bottom), 1)
                }
            }, null, art);

            // 三种母题轮换，同一张专辑永远是同一版封套
            switch (hash % 3)
            {
                case 0:
                {
                    for (var i = 0; i < 3; i++)
                    {
                        var band = new Rect(art.X, art.Y + art.Height * (0.30 + i * 0.14), art.Width, art.Height * 0.035);
                        ctx.DrawRectangle(new SolidColorBrush(accent, 0.55 - i * 0.13), null, band);
                    }

                    ctx.DrawEllipse(new SolidColorBrush(accent, 0.85), null,
                        new Point(art.X + art.Width * 0.72, art.Y + art.Height * 0.35), art.Width * 0.11, art.Width * 0.11);
                    break;
                }

                case 1:
                {
                    var c2 = new Point(art.X + art.Width * 0.5, art.Y + art.Height * 0.46);
                    for (var i = 6; i >= 1; i--)
                    {
                        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(accent, 0.10 + i * 0.10), 1.4),
                            c2, art.Width * (0.06 + i * 0.058), art.Width * (0.06 + i * 0.058));
                    }

                    ctx.DrawEllipse(new SolidColorBrush(accent, 0.75), null, c2, art.Width * 0.055, art.Width * 0.055);
                    break;
                }

                default:
                {
                    var geo = new StreamGeometry();
                    using (var gc = geo.Open())
                    {
                        gc.BeginFigure(new Point(art.X, art.Y + art.Height * 0.78), true);
                        gc.LineTo(new Point(art.X + art.Width * 0.55, art.Y + art.Height * 0.16));
                        gc.LineTo(new Point(art.X + art.Width * 0.78, art.Y + art.Height * 0.16));
                        gc.LineTo(new Point(art.X + art.Width * 0.23, art.Y + art.Height * 0.78));
                        gc.EndFigure(true);
                    }

                    ctx.DrawGeometry(new SolidColorBrush(accent, 0.42), null, geo);
                    ctx.DrawRectangle(new SolidColorBrush(accent, 0.72), null,
                        new Rect(art.X + art.Width * 0.68, art.Y + art.Height * 0.66, art.Width * 0.20, art.Height * 0.018));
                    break;
                }
            }

            // 封套下沿压暗 + 书名
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.50, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(Color.Parse("#000000"), 0), 0),
                    new GradientStop(A(Color.Parse("#000000"), 0.62), 1)
                }
            }, null, art);

            if (depth == 0)
            {
                ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(accent, 0.28)), 1), art.Deflate(art.Width * 0.05), 2, 2);
                ctx.DrawText(T(album, Math.Max(7, art.Width * 0.075), A(accent, 0.95), FontWeight.SemiBold,
                    TextAlignment.Left, art.Width - art.Width * 0.16), new Point(art.X + art.Width * 0.08, art.Y + art.Height * 0.74));
                ctx.DrawText(T("ANLG MUSIC", Math.Max(5.5, art.Width * 0.032), A(accent, 0.62)),
                    new Point(art.X + art.Width * 0.08, art.Y + art.Height * 0.87));
            }

            if (depth > 0)
            {
                ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#120d09"), 0.50 - depth * 0.10), null, art);
            }
        }

        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 1), art, 3, 3);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.10), 0.8), art.Deflate(1), 2, 2);
    }

    private void DrawRoundButton(DrawingContext ctx, Point center, double radius, bool active)
    {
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
        }, new Pen(new SolidColorBrush(active ? A(_skin.Accent, 0.9) : Color.Parse("#c9a86a"), active ? 0.85 : 0.36), 1.2),
            center, radius, radius);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#ffffff"), 0.10), 1),
            center, radius - 2.4, radius - 2.4);
    }

    // ─────────────────────────── 设备与铭牌 ───────────────────────────    // ─────────────────────────── 设备与铭牌 ───────────────────────────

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
        if (plate.Width <= 0 || plate.Height <= 0)
        {
            return;
        }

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
                case 1: _session.TogglePlay(); break;
                default: _session.Next(); break;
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
            _eqPanelOpen = false;
            e.Handled = true;
            return;
        }

        if (_drawer > 0.5)
        {
            if (_drawerBack.Contains(p))
            {
                _drawerOpen = false;
                e.Handled = true;
                return;
            }

            var panel = _m.Drawer;
            if (!panel.Contains(p))
            {
                _drawerOpen = false;
                e.Handled = true;
                return;
            }

            for (var i = 0; i < _drawerButtons.Length; i++)
            {
                if (!_drawerButtons[i].Inflate(4).Contains(p))
                {
                    continue;
                }

                switch (DrawerIcons[i])
                {
                    case DrawerIcon.PlayAlbum:
                        var albumName = _session.Current?.Album;
                        var first = _session.Library.Playlist
                            .Select((track, index) => (track, index))
                            .FirstOrDefault(pair => albumName is not null && pair.track.Album == albumName);
                        if (first.track is not null)
                        {
                            _session.Select(first.index);
                        }

                        _drawerOpen = false;
                        break;
                    case DrawerIcon.Favorite:
                        _session.ToggleFavorite();
                        break;
                    default:
                        _drawerOpen = false;
                        break;
                }

                e.Handled = true;
                InvalidateVisual();
                return;
            }

            foreach (var (hitRect, trackIndex) in _drawerRows)
            {
                if (!hitRect.Contains(p))
                {
                    continue;
                }

                _session.Select(trackIndex);
                _drawerOpen = false;
                e.Handled = true;
                return;
            }

            return;
        }

        if (HandleControlPress(p))
        {
            e.Handled = true;
            InvalidateVisual();
            return;
        }

        var row = RowAt(p);
        if (row >= 0)
        {
            _session.Select(row);
            EnsureVisible(row);
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (_drawer > 0.01 || !_m.List.Inflate(6).Contains(e.GetPosition(this)))
        {
            return;
        }

        var total = _session.Library.Playlist.Count;
        var maxScroll = Math.Max(0, total - _m.Rows);
        var delta = e.Delta.Y > 0 ? -1 : 1;
        var next = Math.Clamp(_listScroll + delta, 0, maxScroll);
        if (next != _listScroll)
        {
            _listScroll = next;
            InvalidateVisual();
        }

        e.Handled = true;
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
            case Key.D:
                _drawerOpen = !_drawerOpen;
                _eqPanelOpen = false;
                break;
            case Key.G: _session.ToggleRepeat(); break;
            case Key.R: _session.ToggleShuffle(); break;
            case Key.F: _lyricsOn = !_lyricsOn; break;
            case Key.E: _waveOn = !_waveOn; break;
            case Key.D4:
            case Key.NumPad4:
                _eqPanelOpen = !_eqPanelOpen;
                break;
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
            ft.Trimming = TextTrimming.CharacterEllipsis;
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
