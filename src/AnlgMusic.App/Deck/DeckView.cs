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
    public required Rect NamePlate { get; init; }
    public required Point BrandAnchor { get; init; }
    public required Point HeaderButton { get; init; }
    public required Rect Drawer { get; init; }
    public required double HeaderButtonRadius { get; init; }
    public required double TextScale { get; init; }

    // 控制区：点阵歌名屏、两颗方形小钮、均衡旋钮、三个小圆钮开关、三个功能圆钮、竖直音量推子。
    // 小屏放不下时就留空（Rect 宽高为 0），绘制侧按 0 跳过。
    public Rect Led { get; init; }
    public Point MiniButtonA { get; init; }
    public Point MiniButtonB { get; init; }
    public double MiniButtonSize { get; init; } = 44;
    public Point KnobCenter { get; init; }
    public double KnobRadius { get; init; }
    public Point[] Toggles { get; init; } = Array.Empty<Point>();
    public double ToggleRadius { get; init; } = 24;
    public Point[] RoundButtons { get; init; } = Array.Empty<Point>();
    public double RoundButtonRadius { get; init; }
    public Rect Fader { get; init; }

    public static readonly DeckMetrics Desk = new()
    {
        Width = 1440,
        Height = 900,
        Chassis = new Rect(70, 60, 1300, 780),
        PlatterCenter = new Point(460, 420),
        PlatterRadius = 300,
        ArmPivot = new Point(838, 288),
        Now = default,
        Seek = new Rect(952, 604, 320, 12),
        Keys = new Rect(952, 510, 320, 70),
        KeyWidth = 100,
        KeyHeight = 70,
        KeyGap = 10,
        List = default,
        Rows = 0,
        NamePlate = new Rect(952, 764, 300, 44),
        BrandAnchor = new Point(206, 82),
        HeaderButton = new Point(140, 104),
        HeaderButtonRadius = 26,
        Drawer = new Rect(70, 60, 640, 780),
        TextScale = 1.0,
        Led = new Rect(944, 100, 258, 88),
        MiniButtonA = new Point(1240, 106),
        MiniButtonB = new Point(1290, 106),
        MiniButtonSize = 44,
        KnobCenter = new Point(1078, 320),
        KnobRadius = 64,
        Toggles = new[] { new Point(1000, 452), new Point(1074, 452), new Point(1148, 452) },
        ToggleRadius = 24,
        RoundButtons = new[] { new Point(1004, 660), new Point(1076, 660), new Point(1148, 660) },
        RoundButtonRadius = 28,
        Fader = new Rect(1326, 300, 14, 340)
    };
    public static readonly DeckMetrics Tablet = new()
    {
        Width = 1024,
        Height = 768,
        Chassis = new Rect(36, 36, 952, 696),
        PlatterCenter = new Point(330, 336),
        PlatterRadius = 200,
        ArmPivot = new Point(615, 235),
        Now = default,
        Seek = new Rect(648, 400, 284, 10),
        Keys = new Rect(648, 336, 284, 52),
        KeyWidth = 88,
        KeyHeight = 52,
        KeyGap = 10,
        List = new Rect(90, 584, 540, 120),
        Rows = 2,
        NamePlate = new Rect(648, 660, 240, 40),
        BrandAnchor = new Point(152, 54),
        HeaderButton = new Point(96, 78),
        HeaderButtonRadius = 23,
        Drawer = new Rect(36, 36, 560, 696),
        TextScale = 0.92,
        Led = new Rect(648, 88, 232, 66),
        MiniButtonA = new Point(900, 88),
        MiniButtonB = new Point(900, 130),
        MiniButtonSize = 32,
        KnobCenter = new Point(752, 214),
        KnobRadius = 40,
        Toggles = new[] { new Point(682, 296), new Point(744, 296), new Point(806, 296) },
        ToggleRadius = 18,
        RoundButtons = new[] { new Point(682, 452), new Point(744, 452), new Point(806, 452) },
        RoundButtonRadius = 20,
        Fader = new Rect(944, 190, 12, 230)
    };
    public static readonly DeckMetrics Phone = new()
    {
        Width = 390,
        Height = 844,
        Chassis = new Rect(10, 10, 370, 824),
        PlatterCenter = new Point(150, 180),
        PlatterRadius = 112,
        ArmPivot = new Point(298, 124),
        Now = default,
        Seek = new Rect(24, 664, 342, 10),
        Keys = new Rect(24, 584, 342, 62),
        KeyWidth = 108,
        KeyHeight = 62,
        KeyGap = 9,
        List = default,
        Rows = 0,
        NamePlate = new Rect(24, 784, 342, 34),
        BrandAnchor = new Point(88, 30),
        HeaderButton = new Point(44, 50),
        HeaderButtonRadius = 19,
        Drawer = new Rect(0, 0, 390, 844),
        TextScale = 0.86,
        Led = new Rect(24, 300, 246, 68),
        MiniButtonA = new Point(300, 26),
        MiniButtonB = new Point(344, 26),
        MiniButtonSize = 34,
        KnobCenter = new Point(100, 446),
        KnobRadius = 46,
        Toggles = new[] { new Point(82, 536), new Point(162, 536), new Point(242, 536) },
        ToggleRadius = 22,
        RoundButtons = new[] { new Point(70, 730), new Point(165, 730), new Point(260, 730) },
        RoundButtonRadius = 26,
        Fader = new Rect(352, 300, 12, 250)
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
    private double _panelT;
    private bool _playlistOpen;
    private Rect _panelBack;
    private Rect _panelSleeve;
    private Rect[] _panelButtons = Array.Empty<Rect>();
    private int _listScroll;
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
        _playlistOpen = open;
        _panelT = open ? 1 : 0;
        InvalidateVisual();
    }

    /// <summary>出图用：直接摆到唱片柜展开的样子。</summary>
    public void SetShelf(bool open)
    {
        _shelfOpen = open;
        if (open)
        {
            _playlistOpen = true;
            _panelT = 1;
        }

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
        _panelT += ((_playlistOpen ? 1 : 0) - _panelT) * 0.20;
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
        DrawLed(ctx);
        DrawSeek(ctx);
        DrawKeys(ctx);
        DrawControls(ctx);
        DrawList(ctx);
        DrawNamePlate(ctx);
        DrawEqPanel(ctx);
        DrawPlaylist(ctx);
        DrawShelf(ctx);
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

    // ─────────────────────────── 唱臂 ───────────────────────────

    /// <summary>
    /// 真九寸臂：有效长度 1.5 个唱片半径，S 形臂管、23° 偏角的唱头、后端配重、
    /// 轴承座与管尾锁扣。针尖按定长圆与沟槽圆求交，从外圈一路走到内圈。
    /// </summary>
    private void DrawTonearm(DrawingContext ctx)
    {
        var c = _m.PlatterCenter;
        var r = _m.PlatterRadius;
        var pivot = _m.ArmPivot;

        var armLen = r * 1.50;
        var stylusRadius = r * (0.80 - 0.38 * Progress);

        // 定长臂 + 针尖落在沟槽上：两圆求交，取屏幕下方那个解
        var d = Point.Distance(pivot, c);
        var ux = (c.X - pivot.X) / d;
        var uy = (c.Y - pivot.Y) / d;
        var a = (armLen * armLen - stylusRadius * stylusRadius + d * d) / (2 * d);
        var h = Math.Sqrt(Math.Max(armLen * armLen - a * a, 0.0001));
        var mid = new Point(pivot.X + a * ux, pivot.Y + a * uy);
        var s1 = new Point(mid.X - h * uy, mid.Y + h * ux);
        var s2 = new Point(mid.X + h * uy, mid.Y - h * ux);
        var stylus = s1.Y > s2.Y ? s1 : s2;

        var armAngle = Math.Atan2(stylus.Y - pivot.Y, stylus.X - pivot.X);
        var ax = Math.Cos(armAngle);
        var ay = Math.Sin(armAngle);
        var nx = -ay;
        var ny = ax;

        // 唱头偏角：真实臂的 23°，唱头轴线不是臂管轴线
        const double offsetAngle = 0.40;
        var headAngle = armAngle + offsetAngle;
        var shellLen = r * 0.135;
        var shellAngled = new Point(stylus.X - Math.Cos(headAngle) * shellLen, stylus.Y - Math.Sin(headAngle) * shellLen);

        // S 形臂管：直段出去，接近唱头处回摆，做成一条平缓的 S
        var tubeStart = new Point(pivot.X + ax * r * 0.045, pivot.Y + ay * r * 0.045);
        var bendA = new Point(tubeStart.X + ax * armLen * 0.42 - nx * r * 0.082,
            tubeStart.Y + ay * armLen * 0.42 - ny * r * 0.082);
        var bendB = new Point(shellAngled.X - ax * armLen * 0.36 + nx * r * 0.072,
            shellAngled.Y - ay * armLen * 0.36 + ny * r * 0.072);

        // 盘面上的投影：整条臂连同唱头都要在唱片上留影
        Geometry Tube(double shiftX, double shiftY, double side)
        {
            var offX = shiftX + nx * side;
            var offY = shiftY + ny * side;
            var geo = new StreamGeometry();
            using (var gc = geo.Open())
            {
                gc.BeginFigure(tubeStart + new Point(offX, offY), false);
                gc.CubicBezierTo(
                    bendA + new Point(offX, offY),
                    bendB + new Point(offX, offY),
                    shellAngled + new Point(offX, offY));
            }

            return geo;
        }

        var tubeWidth = r * 0.052;
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.26), tubeWidth * 1.25)
        {
            LineCap = PenLineCap.Round
        }, Tube(6, 10, 0));

        // 臂管本体：暗底、钢中调、偏上一道镜面高光、下沿一道暗线
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#0a0c0e"), 0.65), tubeWidth * 1.34)
        {
            LineCap = PenLineCap.Round
        }, Tube(0, 0, 0));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.34), tubeWidth)
        {
            LineCap = PenLineCap.Round
        }, Tube(0, 0, 0));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#333a40"), 0.95), tubeWidth * 0.86)
        {
            LineCap = PenLineCap.Round
        }, Tube(0, 0, -tubeWidth * 0.16));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#78838b"), 0.55), tubeWidth * 0.34)
        {
            LineCap = PenLineCap.Round
        }, Tube(0, 0, -tubeWidth * 0.26));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#cfd8de"), 0.55), Math.Max(0.9, tubeWidth * 0.11))
        {
            LineCap = PenLineCap.Round
        }, Tube(0, 0, -tubeWidth * 0.30));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#040507"), 0.55), Math.Max(1, tubeWidth * 0.16))
        {
            LineCap = PenLineCap.Round
        }, Tube(0, 0, tubeWidth * 0.36));

        // 轴承底座：圆铝板 + 车削环 + 一圈极细黄铜边
        var plateR = r * 0.150;
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.42), null, pivot + new Point(3, 10), plateR, plateR);
        ctx.DrawEllipse(Metal(Color.Parse("#8d9298"), Color.Parse("#22262a")),
            new Pen(new SolidColorBrush(Color.Parse("#0a0b0c"), 0.55), 1.4), pivot, plateR, plateR);
        for (var i = 1; i <= 5; i++)
        {
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.10 + i * 0.012), 1),
                pivot, plateR * i / 6, plateR * i / 6);
        }

        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Blend(_skin.Accent, Color.Parse("#f3ddaa"), 0.5), 0.5), 1.1),
            pivot, plateR * 0.74, plateR * 0.74);

        // 配重：管尾的圆柱，末端一块黄铜盖，外加一颗锁紧螺母
        var backDir = new Point(-ax, -ay);
        var cwNear = new Point(pivot.X + backDir.X * armLen * 0.20, pivot.Y + backDir.Y * armLen * 0.20);
        var cwFar = new Point(pivot.X + backDir.X * armLen * 0.30, pivot.Y + backDir.Y * armLen * 0.30);
        var cwR = r * 0.058;

        // 管尾短段：把配重和轴承连起来
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#161a1d")), tubeWidth * 0.80)
        {
            LineCap = PenLineCap.Round
        }, Line(pivot, cwFar));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Blend(_skin.MetalLight, Color.Parse("#ffffff"), 0.15)), tubeWidth * 0.34)
        {
            LineCap = PenLineCap.Round
        }, Line(pivot + new Point(nx * tubeWidth * 0.26, ny * tubeWidth * 0.26),
            cwFar + new Point(nx * tubeWidth * 0.26, ny * tubeWidth * 0.26)));

        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), cwR * 1.5) { LineCap = PenLineCap.Round },
            cwNear + new Point(3, 8), cwFar + new Point(3, 8));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#0f1214")), cwR * 2.0) { LineCap = PenLineCap.Round }, cwNear, cwFar);
        ctx.DrawLine(new Pen(new SolidColorBrush(Darken(_skin.MetalDark, 0.30)), cwR * 1.90) { LineCap = PenLineCap.Round }, cwNear, cwFar);
        ctx.DrawLine(new Pen(new SolidColorBrush(Blend(_skin.MetalLight, Color.Parse("#ffffff"), 0.20)), cwR * 1.15) { LineCap = PenLineCap.Round },
            cwNear + new Point(nx * cwR * 0.22, ny * cwR * 0.22), cwFar + new Point(nx * cwR * 0.22, ny * cwR * 0.22));
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#1b2126"), 0.9), cwR * 0.55) { LineCap = PenLineCap.Round },
            cwNear, cwFar);
        ctx.DrawEllipse(Metal(Blend(_skin.Accent, Color.Parse("#e9cf9a"), 0.5), _skin.Accent),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.35), 1), cwFar, cwR * 0.98, cwR * 0.98);

        // 轴承：黄铜轴座 + 深色轴帽 + 滚花环
        var hubR = r * 0.082;
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.40), null, pivot + new Point(1, 6), hubR * 1.06, hubR * 1.06);
        ctx.DrawEllipse(Metal(Blend(_skin.Accent, Color.Parse("#f0d9a6"), 0.35), Darken(_skin.Accent, 0.42)),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), 1), pivot, hubR, hubR);
        for (var i = 0; i < 40; i++)
        {
            var ang = i * Math.PI * 2 / 40;
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.18), 1),
                ArcPoint(pivot, hubR * 0.66, ang), ArcPoint(pivot, hubR * 0.96, ang));
        }

        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(A(Color.Parse("#fff6de"), 0.30)), 1), pivot, hubR * 0.60, hubR * 0.60);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#221a13")), null, pivot, hubR * 0.34, hubR * 0.34);
        ctx.DrawEllipse(Metal(Color.Parse("#c9a76a"), Color.Parse("#5d4526")), null, pivot, hubR * 0.22, hubR * 0.22);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#f6e9cf"), 0.55), null,
            pivot + new Point(-hubR * 0.07, -hubR * 0.08), hubR * 0.07, hubR * 0.06);

        // 管尾锁扣：黄铜环，交代臂是插进轴承里的
        var collarC = new Point(pivot.X + ax * r * 0.085, pivot.Y + ay * r * 0.085);
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Blend(_skin.Accent, Color.Parse("#f2d8a6"), 0.4)), tubeWidth * 1.30)
        {
            LineCap = PenLineCap.Flat
        }, Line(collarC - new Point(ax * r * 0.016, ay * r * 0.016), collarC + new Point(ax * r * 0.016, ay * r * 0.016)));

        // 唱头：铝托 + 黑色唱头壳 + 两颗固定螺丝 + 侧身指扣
        var shell = Quad(shellAngled, headAngle, r * 0.060, shellLen * 0.56);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#000000"), 0.30), null, Poly(Offset(shell, 5, 8)));
        ctx.DrawGeometry(Metal(Color.Parse("#dfe5ea"), Color.Parse("#4c545a")),
            new Pen(new SolidColorBrush(Color.Parse("#0b0c0d"), 0.8), 1.2), Poly(shell));

        var cartCenter = new Point(shellAngled.X + Math.Cos(headAngle) * shellLen * 0.22,
            shellAngled.Y + Math.Sin(headAngle) * shellLen * 0.22);
        var cart = Quad(cartCenter, headAngle, r * 0.040, shellLen * 0.44);
        ctx.DrawGeometry(new SolidColorBrush(Color.Parse("#14100c")), null, Poly(cart));
        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#6c5f4c"), 0.55), 1), Poly(cart));
        foreach (var screw in cart)
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#cfc7b6"), 0.9), null, screw, r * 0.0062, r * 0.0062);
        }

        // 指扣：唱头侧面的一片黄铜舌
        var liftBase = new Point(shellAngled.X - Math.Sin(headAngle) * r * 0.058,
            shellAngled.Y + Math.Cos(headAngle) * r * 0.058);
        ctx.DrawGeometry(new SolidColorBrush(Blend(_skin.Accent, Color.Parse("#f2d9a4"), 0.45)), null,
            Poly(Quad(liftBase, headAngle, r * 0.006, shellLen * 0.30)));

        // 针：唱头前端伸出的悬臂，针尖正好落在沟槽上
        var cantilever = new Point(shellAngled.X + Math.Cos(headAngle) * shellLen * 0.52,
            shellAngled.Y + Math.Sin(headAngle) * shellLen * 0.52);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#b9b2a2")), Math.Max(1.1, r * 0.008))
        { LineCap = PenLineCap.Round }, cantilever, stylus);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#fff6e2")), null, stylus, Math.Max(1.4, r * 0.010), Math.Max(1.4, r * 0.010));

        // 针尖压在沟槽上的那一点微光
        for (var i = 4; i >= 1; i--)
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#e0b25a"), 0.045), null, stylus, i * r * 0.014, i * r * 0.008);
        }
    }

    private static Geometry Line(Point from, Point to)
    {
        var geo = new StreamGeometry();
        using (var gc = geo.Open())
        {
            gc.BeginFigure(from, false);
            gc.LineTo(to);
        }

        return geo;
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

    // ─────────────────────── 二极管点阵屏 ───────────────────────

    private double _ledScroll;

    /// <summary>
    /// 歌名屏：一块琥珀描边的暗屏，第一行是琥珀色点阵的歌名与歌手，
    /// 第二行居中给时间。歌名比屏宽就走字。
    /// </summary>
    private void DrawLed(DrawingContext ctx)
    {
        var box = _m.Led;
        if (box.Width <= 0 || box.Height <= 0)
        {
            return;
        }

        var s = _m.TextScale;
        var current = _session.Current;
        var lampInk = Color.Parse("#d98a3f");
        var lamp = Blend(lampInk, _skin.Accent, 0.35);

        // 屏框：外沿一圈琥珀辉光，里面是拉丝暗金属
        for (var i = 6; i >= 1; i--)
        {
            ctx.DrawRectangle(new SolidColorBrush(A(lampInk, 0.035)), null,
                box.Inflate(i * 1.6), 9 + i, 9 + i);
        }

        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.8, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#3a322a"), 0),
                new GradientStop(Color.Parse("#221c17"), 0.55),
                new GradientStop(Color.Parse("#100c09"), 1)
            }
        }, new Pen(new SolidColorBrush(A(lampInk, 0.55)), 1.2), box, 10, 10);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 1), box.Deflate(2.6), 8, 8);

        var glass = box.Deflate(8 * s);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#0b0805")), null, glass, 5, 5);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(lampInk, 0.30)), 1), glass.Deflate(0.6), 5, 5);

        var padX = 8 * s;
        var titleSize = Math.Max(13, box.Height * 0.27);
        var timeSize = Math.Max(8, titleSize * 0.56);
        var innerW = glass.Width - padX * 2;

        using (ctx.PushClip(new RoundedRect(glass, 5)))
        {
            // 第一行：歌名 - 歌手，超宽就走字，否则居中
            var line1 = current is null
                ? "— — —"
                : (string.IsNullOrWhiteSpace(current.Artist)
                    ? current.Title
                    : $"{current.Title} - {current.Artist}");
            var ledFace = new Typeface(MonoFamily, FontStyle.Normal, FontWeight.SemiBold);
            var title = new FormattedText(line1, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                ledFace, titleSize, new SolidColorBrush(lamp));
            var overflow = Math.Max(0, title.Width - innerW);
            if (overflow > 0)
            {
                var span = overflow + 36 * s;
                _ledScroll += _session.IsPlaying ? 1.0 : 0.4;
                if (_ledScroll > span)
                {
                    _ledScroll = -14 * s;
                }
            }
            else
            {
                _ledScroll = 0;
            }

            var titleX = glass.X + padX + (overflow > 0 ? -_ledScroll : (innerW - title.Width) / 2);
            DrawLedText(ctx, line1, ledFace, titleSize, new Point(titleX, glass.Y + glass.Height * 0.16), lamp, 4);

            // 第二行：时间居中
            var time = new FormattedText($"{Format(_session.Position)} / {Format(_session.Duration)}",
                CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                new Typeface(MonoFamily, FontStyle.Normal, FontWeight.Normal), timeSize,
                new SolidColorBrush(Color.Parse("#e6ddcd")));
            ctx.DrawText(time, new Point(glass.Center.X - time.Width / 2, glass.Y + glass.Height * 0.62));

            // 点阵栅：一层细网格把字切成一颗一颗，才像点阵屏
            var pitch = Math.Max(1.8, 2.1 * s);
            var grid = new Pen(new SolidColorBrush(Color.Parse("#0b0805"), 0.66), 0.9);
            for (var y = glass.Y + pitch; y < glass.Bottom; y += pitch)
            {
                ctx.DrawLine(grid, new Point(glass.X, y), new Point(glass.Right, y));
            }

            for (var x = glass.X + pitch; x < glass.Right; x += pitch)
            {
                ctx.DrawLine(grid, new Point(x, glass.Y), new Point(x, glass.Bottom));
            }
        }

        // 屏面上的斜反光，交代这是一块玻璃
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.6, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#ffffff"), 0.05), 0),
                new GradientStop(A(Color.Parse("#ffffff"), 0), 0.45)
            }
        }, null, glass, 5, 5);
    }

    /// <summary>点阵字先铺一层同色辉光，才像自己发光的荧光屏。</summary>
    private void DrawLedText(DrawingContext ctx, string text, Typeface face, double size, Point at, Color ink, int layers)
    {
        for (var i = layers; i >= 1; i--)
        {
            var glow = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                face, size, new SolidColorBrush(A(ink, 0.06)));
            ctx.DrawText(glow, at + new Point(0, -i * 0.5));
            ctx.DrawText(glow, at + new Point(0, i * 0.5));
        }

        var core = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            face, size, new SolidColorBrush(ink));
        ctx.DrawText(core, at);
    }

    private void DrawSeek(DrawingContext ctx)
    {
        var bar = _m.Seek;
        var cy = bar.Y + bar.Height / 2;

        // 刻度：细齿排在轨道上方，长齿每五格一根
        var ticks = Layout == DeckLayout.Phone ? 18 : 26;
        for (var i = 0; i <= ticks; i++)
        {
            var x = bar.X + bar.Width * i / ticks;
            var tall = i % 5 == 0;
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Ink, tall ? 0.42 : 0.20)), 1),
                new Point(x, cy - (tall ? 14 : 10)), new Point(x, cy - 6));
        }

        // 凹槽：一条压进机壳的深色轨道
        var groove = new Rect(bar.X, cy - 3, bar.Width, 6);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.55), null, groove, 3, 3);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Ink, 0.10)), 1), groove, 3, 3);

        // 已播部分：黄铜条 + 上沿一道高光
        var filled = Math.Max(2, bar.Width * Progress);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Blend(_skin.Accent, Color.Parse("#fff4d8"), 0.55), 0.95), 0),
                new GradientStop(A(_skin.Accent, 0.95), 0.55),
                new GradientStop(A(Darken(_skin.Accent, 0.45), 0.95), 1)
            }
        }, null, new Rect(bar.X, cy - 3, filled, 6), 3, 3);

        var bead = new Point(bar.X + filled, cy);
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.5), null, bead + new Point(0, 2.5), 10, 10);
        ctx.DrawEllipse(Metal(_skin.MetalLight, _skin.MetalDark), null, bead, 7.5, 7.5);
        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(A(Color.Parse("#ffffff"), 0.35)), 1), bead, 6, 6);
        ctx.DrawEllipse(new SolidColorBrush(_skin.Accent), null, bead, 3, 3);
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

    /// <summary>把面板里的某一行露出来。</summary>
    private void EnsurePanelVisible(int index)
    {
        var rowH = (Layout == DeckLayout.Phone ? 42 : 44) * _m.TextScale;
        var rows = Math.Max(1, (int)((_m.Drawer.Height - 140 * _m.TextScale) / rowH));
        var list = _session.Library.Playlist
            .Select((track, i) => (track, i))
            .Where(pair => _albumFocus is null || pair.track.Album == _albumFocus)
            .ToList();
        var at = list.FindIndex(pair => pair.i == index);
        if (at < 0)
        {
            return;
        }

        if (at < _panelScroll)
        {
            _panelScroll = at;
        }
        else if (at >= _panelScroll + rows)
        {
            _panelScroll = at - rows + 1;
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
        var active = _playlistOpen || _panelT > 0.35;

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

    // ─────────────────────────── 播放列表 ───────────────────────────

    private bool _searchOn;
    private string _searchText = string.Empty;
    private bool _editMode;
    private string? _albumFocus;
    private int _panelScroll;
    private readonly List<(Rect Row, int Index)> _panelRowHits = new();
    private readonly List<(Rect Rect, string Album)> _shelfCards = new();

    /// <summary>
    /// 播放列表：当前专辑的层叠封套、专辑信息、四颗功能圆钮，
    /// 右边是整份当前列表。四颗钮里第二颗才是真的唱片柜。
    /// </summary>
    private void DrawPlaylist(DrawingContext ctx)
    {
        if (_panelT < 0.01)
        {
            return;
        }

        var s = _m.TextScale;
        var fade = Math.Clamp(_panelT, 0, 1);
        var baseRect = _m.Drawer;
        var panel = baseRect.Translate(new Point(-(1 - fade) * (baseRect.Width + 18), 0));

        // 背后压一层幕
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.34 * fade), null, _m.Chassis);

        // 面板右侧投到界面上的影，面板才有厚度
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

        // 左内沿竖排小字，像柜子侧面的刻字（手机上放不下，省掉）
        if (Layout != DeckLayout.Phone)
        {
            const string edge = "唱片资料柜";
            for (var i = 0; i < edge.Length; i++)
            {
                var glyph = T(edge[i].ToString(), 10 * s, A(_skin.Ink, 0.26));
                ctx.DrawText(glyph, new Point(panel.X + 13 * s, panel.Y + 150 * s + i * 15 * s));
            }
        }

        ctx.DrawText(T(Layout == DeckLayout.Phone ? "点左上角 ‹ 收起" : "D 或左上角按钮收起",
                8.5 * s, A(_skin.Ink, 0.34)),
            new Point(panel.X + 24 * s, panel.Bottom - 32 * s));

        var phone = Layout == DeckLayout.Phone;

        // 返回键
        var backCenter = new Point(panel.X + (phone ? 30 : 42) * s, panel.Y + (phone ? 30 : 44) * s);
        var backRadius = (phone ? 21 : 26) * s;
        _panelBack = new Rect(backCenter.X - backRadius, backCenter.Y - backRadius, backRadius * 2, backRadius * 2);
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

        var leftW = panel.Width * (phone ? 0.52 : 0.46);
        var dividerX = panel.X + leftW;
        var album = _albumFocus ?? _session.Current?.Album ?? "—";
        var artist = _session.Current?.Artist ?? "—";
        var count = _session.Library.Playlist.Count(t => t.Album == album);
        var total = TimeSpan.FromTicks(_session.Library.Playlist
            .Where(t => t.Album == album)
            .Sum(t => t.Duration.Ticks));
        var meta = $"{count} 首 · 12 吋黑胶 · {Format(total)}";

        double listX;
        double listW;
        double searchTop;
        if (phone)
        {
            // 手机：封面收成一张小封套，信息排在右边，四颗钮横在下面，曲目列独占下半屏
            var side = Math.Min(108 * s, panel.Width * 0.30);
            var stackX = panel.X + 22 * s;
            var stackY = panel.Y + 84 * s;
            foreach (var offset in new[] { 2, 1, 0 })
            {
                var art = new Rect(stackX + offset * 13 * s, stackY - offset * 14 * s, side, side);
                DrawCover(ctx, art, offset, s);
                if (offset == 0)
                {
                    _panelSleeve = art;
                }
            }

            var infoX = stackX + side + 18 * s;
            var infoW = panel.Right - 22 * s - infoX;
            ctx.DrawText(T(album, 15 * s, A(_skin.Ink, 0.96), FontWeight.SemiBold, TextAlignment.Left, infoW),
                new Point(infoX, stackY + 2 * s));
            ctx.DrawText(T(artist, 9.5 * s, A(PanelInkMuted, 0.90), FontWeight.Normal, TextAlignment.Left, infoW),
                new Point(infoX, stackY + 26 * s));
            ctx.DrawText(T(meta, 8 * s, A(PanelInkMuted, 0.74), FontWeight.Normal, TextAlignment.Left, infoW),
                new Point(infoX, stackY + 46 * s));
            ctx.DrawText(T("ANLG · MULTI-DECK", 7 * s, A(_skin.Accent, 0.50)),
                new Point(infoX, stackY + 68 * s));

            var buttonY = stackY + side + 34 * s;
            var buttonR = 18 * s;
            var buttonStep = buttonR * 2 + 15 * s;
            _panelButtons = new Rect[PanelIcons.Length];
            for (var i = 0; i < PanelIcons.Length; i++)
            {
                var center = new Point(panel.X + 24 * s + buttonR + i * buttonStep, buttonY);
                _panelButtons[i] = new Rect(center.X - buttonR, center.Y - buttonR, buttonR * 2, buttonR * 2);
                var lit = PanelIcons[i] switch
                {
                    PanelIcon.Shelf => _shelfOpen,
                    PanelIcon.Search => _searchOn,
                    PanelIcon.Edit => _editMode,
                    _ => false
                };
                DrawRoundButton(ctx, center, buttonR, lit);
                DrawPanelIcon(ctx, center, buttonR, PanelIcons[i], s, lit);
            }

            var ruleY = buttonY + buttonR + 18 * s;
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), 1.6),
                new Point(panel.X + 22 * s, ruleY), new Point(panel.Right - 22 * s, ruleY));
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Ink, 0.08)), 1),
                new Point(panel.X + 22 * s, ruleY + 1.6), new Point(panel.Right - 22 * s, ruleY + 1.6));

            var titleY = panel.Y + 18 * s;
            ctx.DrawText(T(_albumFocus is null ? "播 放 列 表" : "专 辑 曲 目", 12 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold),
                new Point(panel.X + 66 * s, titleY));
            var headText = _albumFocus is null ? $"{_session.Library.Playlist.Count} 首" : "回全部";
            var head = T(headText, 8 * s, A(PanelInkMuted, 0.76));
            ctx.DrawText(head, new Point(panel.Right - 20 * s - head.Width, titleY + 3 * s));

            listX = panel.X + 22 * s;
            listW = panel.Width - 44 * s;
            searchTop = ruleY + 18 * s;
        }
        else
        {
            // 叠放的封套：后面两张各偏一截、压一层雾，前面一张是当前专辑
            var stackSide = Math.Min(leftW - 74 * s, panel.Height * 0.34);
            var stackX = panel.X + 22 * s;
            var stackY = panel.Y + 96 * s;
            foreach (var offset in new[] { 2, 1, 0 })
            {
                var art = new Rect(stackX + offset * 22 * s, stackY - offset * 24 * s, stackSide, stackSide);
                DrawCover(ctx, art, offset, s);
                if (offset == 0)
                {
                    _panelSleeve = art;
                }
            }

            var infoTop = stackY + stackSide + 30 * s;
            ctx.DrawText(T(album, 20 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold,
                TextAlignment.Left, leftW - 46 * s), new Point(panel.X + 24 * s, infoTop));
            ctx.DrawText(T(artist, 11 * s, A(PanelInkMuted, 0.90), FontWeight.Normal, TextAlignment.Left, leftW - 46 * s),
                new Point(panel.X + 24 * s, infoTop + 29 * s));
            ctx.DrawText(T(meta, 8.5 * s, A(PanelInkMuted, 0.74), FontWeight.Normal, TextAlignment.Left, leftW - 46 * s),
                new Point(panel.X + 24 * s, infoTop + 49 * s));

            // 四颗功能圆钮：搜索、唱片柜、回到唱片、编辑
            var buttonY = Math.Min(infoTop + 100 * s, panel.Bottom - 74 * s);
            var buttonR = 21 * s;
            var buttonStep = buttonR * 2 + 15 * s;
            _panelButtons = new Rect[PanelIcons.Length];
            for (var i = 0; i < PanelIcons.Length; i++)
            {
                var center = new Point(panel.X + 26 * s + buttonR + i * buttonStep, buttonY);
                _panelButtons[i] = new Rect(center.X - buttonR, center.Y - buttonR, buttonR * 2, buttonR * 2);
                var lit = PanelIcons[i] switch
                {
                    PanelIcon.Shelf => _shelfOpen,
                    PanelIcon.Search => _searchOn,
                    PanelIcon.Edit => _editMode,
                    _ => false
                };
                DrawRoundButton(ctx, center, buttonR, lit);
                DrawPanelIcon(ctx, center, buttonR, PanelIcons[i], s, lit);
            }

            // 转速印，压住左栏下缘的空档
            var sealC = new Point(panel.X + 78 * s, panel.Bottom - 108 * s);
            var sealR = 34 * s;
            var sealInk = A(_skin.Accent, 0.66);
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(sealInk, 0.50), 1.2), sealC, sealR, sealR);
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(sealInk, 0.30), 1), sealC, sealR - 5 * s, sealR - 5 * s);
            var rpm = T("33 ⅓", 13 * s, sealInk, FontWeight.SemiBold);
            ctx.DrawText(rpm, new Point(sealC.X - rpm.Width / 2, sealC.Y - 11 * s));
            var rpmSub = T("R P M", 6.5 * s, A(_skin.Accent, 0.48));
            ctx.DrawText(rpmSub, new Point(sealC.X - rpmSub.Width / 2, sealC.Y + 5 * s));

            // 分隔与曲目列
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.55), 2.4),
                new Point(dividerX, panel.Y + 30 * s), new Point(dividerX, panel.Bottom - 30 * s));
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Ink, 0.10)), 1),
                new Point(dividerX + 2.2, panel.Y + 30 * s), new Point(dividerX + 2.2, panel.Bottom - 30 * s));

            listX = dividerX + 20 * s;
            listW = panel.Right - 20 * s - listX;

            ctx.DrawText(T(_albumFocus is null ? "播 放 列 表" : "专 辑 曲 目", 12 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold),
                new Point(listX, panel.Y + 40 * s));
            var headText = _albumFocus is null ? $"{_session.Library.Playlist.Count} 首" : "点标题回到全部";
            var head = T(headText, 8.5 * s, A(PanelInkMuted, 0.76));
            ctx.DrawText(head, new Point(listX + listW - head.Width, panel.Y + 42 * s));

            searchTop = panel.Y + 62 * s;
        }

        // 检索条：常显，点一下进入输入状态
        var field = new Rect(listX, searchTop, listW, (phone ? 26 : 28) * s);
        _searchField = field;
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.42), null, field.Translate(new Point(0, 1.5)), 6, 6);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#0d0a08")),
            new Pen(new SolidColorBrush(A(_skin.Accent, _searchOn ? 0.52 : 0.22)), 1), field, 6, 6);
        if (_searchOn)
        {
            var text = string.IsNullOrEmpty(_searchText) ? "输入歌名 / 歌手 / 专辑" : _searchText;
            ctx.DrawText(T(text, 10 * s, A(string.IsNullOrEmpty(_searchText) ? PanelInkMuted : PanelInk, 0.9),
                    FontWeight.Normal, TextAlignment.Left, field.Width - 50 * s), new Point(field.X + 9 * s, field.Y + 6 * s));
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Accent, 0.9)), 1.2),
                new Point(field.X + 11 * s, field.Y + field.Height - 7 * s),
                new Point(field.X + 13 * s, field.Y + field.Height - 7 * s));
            var close = T("×", 12 * s, A(_skin.InkMuted, 0.8));
            ctx.DrawText(close, new Point(field.Right - close.Width - 9 * s, field.Y + 4 * s));
            _searchClose = new Rect(field.Right - 24 * s, field.Y, 24 * s, field.Height);
        }
        else
        {
            ctx.DrawText(T("检索本专辑歌曲", 9.5 * s, A(PanelInkMuted, 0.62)),
                new Point(field.X + 9 * s, field.Y + 7 * s));
            _searchClose = default;
        }

        var rowsTop = searchTop + 34 * s;
        var limit = panel.Bottom - 34 * s;
        var rowH = (Layout == DeckLayout.Phone ? 48 : 44) * s;
        var rows = Math.Max(1, (int)((limit - rowsTop) / rowH));

        var items = _session.Library.Playlist
            .Select((track, index) => (track, index))
            .Where(pair => _albumFocus is null || pair.track.Album == _albumFocus)
            .Where(pair => !_searchOn || _searchText.Length == 0
                || pair.track.Title.Contains(_searchText, StringComparison.OrdinalIgnoreCase)
                || pair.track.Artist.Contains(_searchText, StringComparison.OrdinalIgnoreCase)
                || pair.track.Album.Contains(_searchText, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var maxScroll = Math.Max(0, items.Count - rows);
        _panelScroll = Math.Clamp(_panelScroll, 0, maxScroll);
        _panelRowHits.Clear();
        _rowKills.Clear();

        using (ctx.PushClip(new Rect(listX - 4, rowsTop - 2, listW + 8, limit - rowsTop + 2)))
        {
            for (var i = 0; i < rows && i + _panelScroll < items.Count; i++)
            {
                var (track, index) = items[i + _panelScroll];
                var row = new Rect(listX, rowsTop + i * rowH, listW, rowH - 4);
                DrawPanelRow(ctx, track, index, i + _panelScroll + 1, row, s);
                _panelRowHits.Add((row, index));
            }

            if (items.Count == 0)
            {
                ctx.DrawText(T("没有匹配的曲目", 10 * s, A(PanelInkMuted, 0.7)), new Point(listX, rowsTop + 8 * s));
            }
        }

        // 细滚动条
        if (items.Count > rows)
        {
            var trackH = limit - rowsTop;
            var thumbH = trackH * rows / items.Count;
            var thumbY = rowsTop + (trackH - thumbH) * _panelScroll / Math.Max(1, maxScroll);
            ctx.DrawRectangle(new SolidColorBrush(A(PanelInk, 0.10)), null,
                new Rect(listX + listW - 2, rowsTop, 2.2, trackH), 1.1, 1.1);
            ctx.DrawRectangle(new SolidColorBrush(A(_skin.Accent, 0.55)), null,
                new Rect(listX + listW - 2, thumbY, 2.2, thumbH), 1.1, 1.1);
        }
    }

    private enum PanelIcon
    {
        Search,
        Shelf,
        Record,
        Edit
    }

    private static readonly PanelIcon[] PanelIcons =
    {
        PanelIcon.Search,
        PanelIcon.Shelf,
        PanelIcon.Record,
        PanelIcon.Edit
    };

    private Rect _searchClose;
    private Rect _searchField;

    private static void DrawPanelIcon(DrawingContext ctx, Point center, double radius, PanelIcon icon, double s, bool lit)
    {
        var brush = new SolidColorBrush(Color.Parse(lit ? "#f0d29a" : "#d8c9a4"));
        var pen = new Pen(brush, Math.Max(1.4, radius * 0.10)) { LineCap = PenLineCap.Round };
        var k = radius * 0.50;

        switch (icon)
        {
            case PanelIcon.Search:
                ctx.DrawEllipse(null, pen, new Point(center.X - k * 0.16, center.Y - k * 0.16), k * 0.62, k * 0.62);
                ctx.DrawLine(pen, new Point(center.X + k * 0.30, center.Y + k * 0.30),
                    new Point(center.X + k * 0.86, center.Y + k * 0.86));
                break;
            case PanelIcon.Shelf:
                // 唱片柜：一只带两层隔板的柜子
                ctx.DrawRectangle(null, pen, new Rect(center.X - k * 0.86, center.Y - k * 0.92, k * 1.72, k * 1.84), 2, 2);
                ctx.DrawLine(pen, new Point(center.X - k * 0.86, center.Y + k * 0.06),
                    new Point(center.X + k * 0.86, center.Y + k * 0.06));
                ctx.DrawLine(pen, new Point(center.X - k * 0.40, center.Y - k * 0.92),
                    new Point(center.X - k * 0.40, center.Y + k * 0.06));
                break;
            case PanelIcon.Record:
                ctx.DrawEllipse(null, pen, center, k * 0.92, k * 0.92);
                ctx.DrawEllipse(brush, null, center, k * 0.24, k * 0.24);
                break;
            default:
                // 铅笔：一根斜杆加笔尖
                ctx.DrawLine(pen, new Point(center.X - k * 0.62, center.Y + k * 0.62),
                    new Point(center.X + k * 0.46, center.Y - k * 0.46));
                ctx.DrawGeometry(brush, null, Poly(
                    new Point(center.X + k * 0.46, center.Y - k * 0.46),
                    new Point(center.X + k * 0.90, center.Y - k * 0.90),
                    new Point(center.X + k * 0.74, center.Y - k * 0.20)));
                ctx.DrawLine(pen, new Point(center.X - k * 0.62, center.Y + k * 0.62),
                    new Point(center.X - k * 0.30, center.Y + k * 0.92));
                break;
        }
    }

    /// <summary>列表的一行：序号、歌名、艺人、时长；编辑模式下右边多一颗移除键。</summary>
    private void DrawPanelRow(DrawingContext ctx, Track track, int index, int order, Rect row, double s)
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
            ctx.DrawRectangle(new SolidColorBrush(_skin.Accent), null, new Rect(row.X, row.Y + 6, 2.2, row.Height - 12), 1.1, 1.1);
        }

        ctx.DrawText(T($"{order:00}", 8.5 * s, playing ? A(_skin.Accent, 0.95) : A(PanelInkMuted, 0.62)),
            new Point(row.X + 4, row.Y + 5 * s));

        var textW = row.Width - (Layout == DeckLayout.Phone ? 74 : 78) * s;
        ctx.DrawText(T(track.Title, (Layout == DeckLayout.Phone ? 11.5 : 12.5) * s, playing ? A(_skin.Accent, 1) : A(PanelInk, 0.92),
                playing ? FontWeight.SemiBold : FontWeight.Normal, TextAlignment.Left, textW),
            new Point(row.X + 26 * s, row.Y + 1));
        ctx.DrawText(T(track.Artist, 8.5 * s, A(PanelInkMuted, 0.80), FontWeight.Normal, TextAlignment.Left, textW),
            new Point(row.X + 26 * s, row.Y + 19 * s));

        if (_editMode)
        {
            var kill = new Rect(row.Right - 26 * s, row.Center.Y - 10 * s, 20 * s, 20 * s);
            ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Accent, 0.55)), 1), kill, 4, 4);
            var cross = T("×", 12 * s, A(_skin.Accent, 0.92));
            ctx.DrawText(cross, new Point(kill.Center.X - cross.Width / 2, kill.Y + 1));
            _rowKills[(index, order)] = kill;
        }
        else
        {
            var dur = T(Format(track.Duration), 8.5 * s, A(PanelInkMuted, 0.68));
            ctx.DrawText(dur, new Point(row.Right - dur.Width - 6, row.Y + 9 * s));
        }
    }

    private readonly Dictionary<(int Index, int Order), Rect> _rowKills = new();

    // ─────────────────────────── 唱片柜 ───────────────────────────

    private bool _shelfOpen;

    /// <summary>
    /// 唱片柜：面板里第二颗钮打开的架子。三张一层，一层一块木隔板，
    /// 点一张唱片就把右栏收窄到这张专辑。
    /// </summary>
    private void DrawShelf(DrawingContext ctx)
    {
        if (!_shelfOpen || _panelT < 0.6)
        {
            return;
        }

        var s = _m.TextScale;
        var area = _m.Drawer.Deflate(18 * s);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, area, 16, 16);

        var board = Textures.Brush(Woods[SkinIndex]);
        ctx.DrawRectangle(board ?? new SolidColorBrush(_skin.WoodDark),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.6), 1.4), area, 16, 16);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.7, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#000000"), 0.30), 0),
                new GradientStop(A(Color.Parse("#000000"), 0.62), 1)
            }
        }, null, area, 16, 16);

        var head = T("唱 片 柜", 13 * s, A(_skin.Ink, 0.95), FontWeight.SemiBold);
        ctx.DrawText(head, new Point(area.X + 26 * s, area.Y + 20 * s));
        var hint = T("点一张唱片收窄右栏 · 点空白处收起", 8.5 * s, A(PanelInkMuted, 0.7));
        ctx.DrawText(hint, new Point(area.X + 26 * s, area.Y + 42 * s));
        var total = T($"{_session.Library.Playlist.Count} 首 · {_session.Library.Playlist.Select(t => t.Album).Distinct().Count()} 张",
            8.5 * s, A(PanelInkMuted, 0.62), FontWeight.Normal, TextAlignment.Right, area.Width - 52 * s);
        ctx.DrawText(total, new Point(area.X + 26 * s, area.Y + 22 * s));

        var albums = _session.Library.Playlist
            .GroupBy(t => t.Album)
            .Select(g => (Album: g.Key, Count: g.Count()))
            .ToList();

        var cols = Layout == DeckLayout.Phone ? 2 : 3;
        var rows = Math.Max(1, (int)Math.Ceiling(albums.Count / (double)cols));
        var gridTop = area.Y + 74 * s;
        var gridBottom = area.Bottom - 26 * s;
        var gapX = 22 * s;
        var cardW = (area.Width - 52 * s - gapX * (cols - 1)) / cols;
        var rowH = (gridBottom - gridTop) / rows;
        var card = Math.Min(cardW, Math.Min(rowH - 38 * s, 214 * s));

        _shelfCards.Clear();
        for (var i = 0; i < albums.Count && i < cols * rows; i++)
        {
            var col = i % cols;
            var row = i / cols;
            var x = area.X + 26 * s + col * (cardW + gapX);
            var y = gridTop + row * rowH;

            var art = new Rect(x, y, card, card);
            var focused = _albumFocus == albums[i].Album;
            DrawCover(ctx, art, 0, s, albums[i].Album);
            if (focused)
            {
                ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Accent, 0.95)), 1.8), art.Inflate(2), 4, 4);
            }

            var name = T(albums[i].Album, 9.5 * s, A(focused ? _skin.Accent : _skin.Ink, focused ? 1 : 0.86),
                FontWeight.Normal, TextAlignment.Left, card);
            ctx.DrawText(name, new Point(x, art.Bottom + 9 * s));
            _shelfCards.Add((art, albums[i].Album));

            // 层板：一条压出厚度的木隔板，压在唱片与说明下面
            var plank = new Rect(area.X + 18 * s, y + card + 28 * s, area.Width - 36 * s, 9 * s);
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(_skin.WoodLight, 0.55), 0),
                    new GradientStop(A(Color.Parse("#000000"), 0.55), 1)
                }
            }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), 1), plank, 2, 2);
            ctx.DrawLine(new Pen(new SolidColorBrush(A(Color.Parse("#ffffff"), 0.10)), 0.9),
                new Point(plank.X + 2, plank.Y + 1), new Point(plank.Right - 2, plank.Y + 1));
        }
    }

    private static readonly (string Top, string Bottom, string Accent)[] CoverPalettes =
    {
        ("#2d3a41", "#0b1216", "#9fd6d0"),
        ("#47221c", "#150a08", "#efa08a"),
        ("#3f3423", "#140f09", "#e9c793"),
        ("#232f22", "#0a100b", "#bdd49a"),
        ("#3a2a3f", "#120b14", "#cfacd8"),
        ("#4a2f14", "#170c05", "#f0b878")
    };

    private void DrawCover(DrawingContext ctx, Rect art, int depth, double s, string? albumName = null)
    {
        var album = albumName ?? _session.Current?.Album ?? string.Empty;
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

            // 印刷底：右侧压一枚唱片印，左上角小字歌手，左下角大字专辑名
            var ringC = new Point(art.X + art.Width * 1.04, art.Y + art.Height * 0.52);
            for (var i = 3; i >= 1; i--)
            {
                ctx.DrawEllipse(null, new Pen(new SolidColorBrush(A(accent, 0.05 + i * 0.03)), 1.1),
                    ringC, art.Width * (0.26 + i * 0.075), art.Width * (0.26 + i * 0.075));
            }

            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(A(accent, 0.16)), 1.4),
                ringC, art.Width * 0.44, art.Width * 0.44);
            ctx.DrawEllipse(new SolidColorBrush(A(accent, 0.10)), null, ringC, art.Width * 0.055, art.Width * 0.055);

            // 印刷网点，压一层纸感
            for (var i = 0; i < 26; i++)
            {
                var y = art.Y + art.Height * (i + 0.5) / 26;
                ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.045), 0.8),
                    new Point(art.X, y), new Point(art.Right, y));
            }

            // 下沿压暗，让字浮起来
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0.42, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(Color.Parse("#000000"), 0), 0),
                    new GradientStop(A(Color.Parse("#000000"), 0.58), 1)
                }
            }, null, art);

            var artist = _session.Library.Playlist.FirstOrDefault(t => t.Album == album)?.Artist
                ?? _session.Current?.Artist ?? string.Empty;
            if (depth == 0)
            {
                var pad = art.Width * 0.075;
                ctx.DrawText(T(artist, Math.Max(5.8, art.Width * 0.040), A(accent, 0.72)),
                    new Point(art.X + pad, art.Y + pad));
                ctx.DrawLine(new Pen(new SolidColorBrush(A(accent, 0.30)), 0.9),
                    new Point(art.X + pad, art.Y + art.Height * 0.685),
                    new Point(art.X + pad + art.Width * 0.20, art.Y + art.Height * 0.685));
                ctx.DrawText(T(album, Math.Max(8.5, art.Width * 0.098), A(Color.Parse("#f2e6cb"), 0.96),
                        FontWeight.SemiBold, TextAlignment.Left, art.Width - pad * 2),
                    new Point(art.X + pad, art.Y + art.Height * 0.70));
                var catalog = T($"ANLG · {Math.Abs(hash) % 900 + 100:000}", Math.Max(5.2, art.Width * 0.031), A(accent, 0.58));
                ctx.DrawText(catalog, new Point(art.X + pad, art.Bottom - pad - catalog.Height));
                var side = T("STEREO · 12 IN", Math.Max(4.8, art.Width * 0.028), A(accent, 0.40));
                ctx.DrawText(side, new Point(art.Right - pad - side.Width, art.Bottom - pad - side.Height));
            }

            if (depth > 0)
            {
                ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#120d09"), 0.46 - depth * 0.10), null, art);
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

    // ─────────────────────────── 铭　牌 ───────────────────────────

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

        if (Point.Distance(_m.HeaderButton, p) < _m.HeaderButtonRadius + 6)
        {
            _playlistOpen = !_playlistOpen;
            _shelfOpen = false;
            _searchOn = false;
            _eqPanelOpen = false;
            e.Handled = true;
            InvalidateVisual();
            return;
        }

        // 唱片柜盖在播放列表上面，先吃点击
        if (_shelfOpen && _panelT > 0.5)
        {
            foreach (var (card, album) in _shelfCards)
            {
                if (!card.Inflate(10).Contains(p))
                {
                    continue;
                }

                _albumFocus = album;
                _shelfOpen = false;
                _panelScroll = 0;
                e.Handled = true;
                InvalidateVisual();
                return;
            }

            _shelfOpen = false;
            e.Handled = true;
            InvalidateVisual();
            return;
        }

        if (_panelT > 0.5)
        {
            if (_panelBack.Contains(p))
            {
                _playlistOpen = false;
                _searchOn = false;
                e.Handled = true;
                InvalidateVisual();
                return;
            }

            var panel = _m.Drawer;
            if (!panel.Contains(p))
            {
                _playlistOpen = false;
                _searchOn = false;
                e.Handled = true;
                InvalidateVisual();
                return;
            }

            for (var i = 0; i < _panelButtons.Length && i < PanelIcons.Length; i++)
            {
                if (!_panelButtons[i].Inflate(4).Contains(p))
                {
                    continue;
                }

                switch (PanelIcons[i])
                {
                    case PanelIcon.Search:
                        _searchOn = !_searchOn;
                        _searchText = string.Empty;
                        _panelScroll = 0;
                        break;
                    case PanelIcon.Shelf:
                        _shelfOpen = true;
                        break;
                    case PanelIcon.Record:
                        _albumFocus = null;
                        _searchOn = false;
                        _searchText = string.Empty;
                        EnsurePanelVisible(_session.CurrentIndex);
                        break;
                    default:
                        _editMode = !_editMode;
                        break;
                }

                e.Handled = true;
                InvalidateVisual();
                return;
            }

            if (_searchOn && _searchClose.Contains(p))
            {
                _searchOn = false;
                _searchText = string.Empty;
                e.Handled = true;
                InvalidateVisual();
                return;
            }

            if (_searchField.Contains(p))
            {
                _searchOn = true;
                e.Handled = true;
                InvalidateVisual();
                return;
            }

            // 编辑模式下的移除键
            foreach (var (key, rect) in _rowKills)
            {
                if (!_editMode || !rect.Inflate(3).Contains(p))
                {
                    continue;
                }

                _session.RemoveAt(key.Index);
                e.Handled = true;
                InvalidateVisual();
                return;
            }

            foreach (var (hitRect, trackIndex) in _panelRowHits)
            {
                if (!hitRect.Contains(p))
                {
                    continue;
                }

                _session.Select(trackIndex);
                _playlistOpen = false;
                _searchOn = false;
                e.Handled = true;
                InvalidateVisual();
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
        if (_panelT > 0.5)
        {
            var step = e.Delta.Y > 0 ? -1 : 1;
            var rowH = (Layout == DeckLayout.Phone ? 42 : 44) * _m.TextScale;
            var rows = Math.Max(1, (int)((_m.Drawer.Height - 140 * _m.TextScale) / rowH));
            var count = _session.Library.Playlist.Count(t => _albumFocus is null || t.Album == _albumFocus);
            _panelScroll = Math.Clamp(_panelScroll + step, 0, Math.Max(0, count - rows));
            InvalidateVisual();
            e.Handled = true;
            return;
        }

        if (_m.List.Width <= 0 || !_m.List.Inflate(6).Contains(e.GetPosition(this)))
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
                _playlistOpen = !_playlistOpen;
                _shelfOpen = false;
                _searchOn = false;
                _eqPanelOpen = false;
                break;
            case Key.Escape:
                if (_shelfOpen)
                {
                    _shelfOpen = false;
                }
                else if (_playlistOpen)
                {
                    _playlistOpen = false;
                    _searchOn = false;
                }
                else if (_eqPanelOpen)
                {
                    _eqPanelOpen = false;
                }

                break;
            case Key.Back:
                if (_searchOn && _searchText.Length > 0)
                {
                    _searchText = _searchText[..^1];
                }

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

    protected override void OnTextInput(TextInputEventArgs e)
    {
        base.OnTextInput(e);
        if (!_searchOn || _panelT < 0.5 || string.IsNullOrEmpty(e.Text))
        {
            return;
        }

        _searchText += e.Text;
        _panelScroll = 0;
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
