using System.Globalization;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.App.Deck;

/// <summary>
/// 控制区：两颗方形小钮（沉浸全屏、均衡面板）、均衡旋钮、三个拨动开关、
/// 三个圆钮（喜欢、曲库、波形）、竖直音量推子，以及 8 段均衡的浮层。
/// 材质与传输键同一套：机壳凹槽 + 黄铜细边 + 暗色渐变。
/// </summary>
public sealed partial class DeckView
{
    private const int SwitchCount = 3;
    private const int RoundButtonCount = 3;

    private bool _eqPanelOpen;
    private bool _lyricsOn;
    private bool _waveOn;
    private bool _dragFader;
    private int _eqDragIndex = -1;
    private double _volume = 0.72;
    private bool _volumeLoaded;
    private double[] _eqDraft = EqLibrary.At(1).Copy();

    private readonly Rect[] _eqSliders = new Rect[EqLibrary.Bands.Length];
    private Rect _eqPanelRect;
    private Rect _eqResetRect;
    private Rect[] _switchUnits = Array.Empty<Rect>();
    private Rect[] _switchCapsules = Array.Empty<Rect>();
    private Rect[] _miniRects = Array.Empty<Rect>();

    /// <summary>沉浸全屏请求，窗口侧接到后切 WindowState。</summary>
    public event Action? FullscreenRequested;

    public bool WaveEnabled => _waveOn;

    /// <summary>出图用：直接摆到某个控制状态，省得脚本去点。</summary>
    public void SetEqPanel(bool open)
    {
        _eqPanelOpen = open;
        _eqDraft = (double[])_session.EqGains.Clone();
        InvalidateVisual();
    }

    public void SetWave(bool on)
    {
        _waveOn = on;
        InvalidateVisual();
    }

    private void DrawControls(DrawingContext ctx)
    {
        if (_m.KnobRadius <= 0)
        {
            return;
        }

        DrawMiniButtons(ctx);
        DrawEqKnob(ctx);
        DrawSwitchStack(ctx);
        DrawRoundButtons(ctx);
        DrawFader(ctx);

        if (_waveOn)
        {
            DrawLevelRing(ctx);
        }
    }

    // ───────────────────────── 两颗方形小钮 ─────────────────────────

    private void DrawMiniButtons(DrawingContext ctx)
    {
        var size = _m.MiniButtonSize;
        _miniRects = new[]
        {
            new Rect(_m.MiniButtonA.X - size / 2, _m.MiniButtonA.Y - size / 2, size, size),
            new Rect(_m.MiniButtonB.X - size / 2, _m.MiniButtonB.Y - size / 2, size, size)
        };

        for (var i = 0; i < _miniRects.Length; i++)
        {
            var rect = _miniRects[i];
            var lit = i == 1 && _eqPanelOpen;
            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.46), null,
                rect.Translate(new Point(1, 3)), 8, 8);
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0.15, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0.7, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(lit ? Color.Parse("#33261b") : Color.Parse("#3a2c21"), 0),
                    new GradientStop(Color.Parse("#1a120c"), 0.66),
                    new GradientStop(Color.Parse("#0d0806"), 1)
                }
            }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.45), 1), rect, 8, 8);

            ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Accent, lit ? 0.75 : 0.32)), 1),
                rect.Deflate(1.6), 7, 7);

            var ink = new SolidColorBrush(lit ? _skin.Accent : A(_skin.Ink, 0.86));
            var c = rect.Center;
            var k = size * 0.26;

            if (i == 0)
            {
                // 四角外扩 = 沉浸全屏
                var corners = new[]
                {
                    new Point(-1, -1), new Point(1, -1), new Point(-1, 1), new Point(1, 1)
                };
                foreach (var corner in corners)
                {
                    var tip = new Point(c.X + corner.X * k, c.Y + corner.Y * k);
                    var pen = new Pen(ink, Math.Max(1.4, size * 0.045)) { LineCap = PenLineCap.Round };
                    ctx.DrawLine(pen, tip, new Point(tip.X - corner.X * k * 0.62, tip.Y));
                    ctx.DrawLine(pen, tip, new Point(tip.X, tip.Y - corner.Y * k * 0.62));
                }
            }
            else
            {
                // 三根带推杆的竖线 = 均衡面板
                var hand = new[] { -0.30, 0.34, -0.05 };
                for (var b = -1; b <= 1; b++)
                {
                    var x = c.X + b * k * 0.68;
                    ctx.DrawLine(new Pen(ink, Math.Max(1.2, size * 0.038)) { LineCap = PenLineCap.Round },
                        new Point(x, c.Y - k * 0.92), new Point(x, c.Y + k * 0.92));
                    ctx.DrawEllipse(ink, null, new Point(x, c.Y + hand[b + 1] * k), k * 0.30, k * 0.22);
                }
            }
        }
    }

    // ───────────────────────── 均衡旋钮 ─────────────────────────

    private void DrawEqKnob(DrawingContext ctx)
    {
        var c = _m.KnobCenter;
        var r = _m.KnobRadius;
        var slot = Math.Clamp(_session.EqSlot, 0, EqLibrary.Slots - 1);

        // 刻度圈：36 根细刻线，每三根加长
        for (var i = 0; i < 36; i++)
        {
            var a = -Math.PI * 0.75 + i * Math.PI * 1.5 / 36;
            var major = i % 3 == 0;
            var outer = r * 1.17;
            var inner = r * (major ? 1.06 : 1.11);
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.Accent, major ? 0.62 : 0.30)), major ? 1.4 : 1)
            { LineCap = PenLineCap.Round }, ArcPoint(c, inner, a), ArcPoint(c, outer, a));
        }

        // 底座凹槽
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.55), null, c + new Point(1, 4), r * 1.03, r * 1.03);

        // 滚花外环
        ctx.DrawEllipse(Metal(Color.Parse("#7c6552"), Color.Parse("#201610")),
            new Pen(new SolidColorBrush(Color.Parse("#0a0705"), 0.6), 1.2), c, r * 0.94, r * 0.94);
        for (var i = 0; i < 84; i++)
        {
            var a = i * Math.PI * 2 / 84;
            ctx.DrawLine(new Pen(new SolidColorBrush(i % 2 == 0 ? A(Color.Parse("#ffffff"), 0.10) : A(Color.Parse("#000000"), 0.26)), 1),
                ArcPoint(c, r * 0.86, a), ArcPoint(c, r * 0.935, a));
        }

        // 黄铜盘面
        var face = Textures.Brush("tex/brass-flat.webp");
        ctx.DrawEllipse(face ?? Metal(Blend(_skin.Accent, Color.Parse("#f3e0b6"), 0.35), Darken(_skin.Accent, 0.42)),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.5), 1.1), c, r * 0.84, r * 0.84);

        ctx.DrawEllipse(new RadialGradientBrush
        {
            GradientOrigin = new RelativePoint(0.34, 0.22, RelativeUnit.Relative),
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.78, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.78, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#fff6de"), 0.26), 0),
                new GradientStop(A(Color.Parse("#8d6a3c"), 0.16), 0.62),
                new GradientStop(A(Color.Parse("#1d1108"), 0.30), 1)
            }
        }, null, c, r * 0.84, r * 0.84);

        ctx.DrawEllipse(null, new Pen(new SolidColorBrush(A(Color.Parse("#fff6de"), 0.28)), 1.1), c, r * 0.845, r * 0.845);

        // 车削同心环
        for (var i = 1; i <= 10; i++)
        {
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.06), 0.8),
                c, r * 0.84 * i / 11, r * 0.84 * i / 11);
        }

        // 指针：从盘心指向摆位
        var angle = (-Math.PI * 0.75) + slot * (Math.PI * 1.5 / Math.Max(1, EqLibrary.Slots - 1));
        var tip = ArcPoint(c, r * 0.70, angle);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#2a1c0e"), 0.85), r * 0.055)
        { LineCap = PenLineCap.Round }, ArcPoint(c, r * 0.22, angle), tip);
        ctx.DrawLine(new Pen(new SolidColorBrush(A(Color.Parse("#fff2d0"), 0.55)), r * 0.018)
        { LineCap = PenLineCap.Round }, ArcPoint(c, r * 0.24, angle - 0.02), ArcPoint(c, r * 0.66, angle - 0.02));

        // 中心帽
        ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, c + new Point(0, 1.5), r * 0.30, r * 0.30);
        ctx.DrawEllipse(Metal(Blend(_skin.Accent, Color.Parse("#f6e7c4"), 0.45), Darken(_skin.Accent, 0.40)),
            new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.4), 1), c, r * 0.28, r * 0.28);
        ctx.DrawEllipse(new RadialGradientBrush
        {
            GradientOrigin = new RelativePoint(0.35, 0.25, RelativeUnit.Relative),
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(A(Color.Parse("#ffffff"), 0.36), 0),
                new GradientStop(A(Color.Parse("#ffffff"), 0.02), 0.7)
            }
        }, null, c, r * 0.24, r * 0.24);

        // 刻字沿下缘弧排
        DrawArcText(ctx, c, r * (Layout == DeckLayout.Phone ? 1.22 : 1.30), "E Q U A L I Z E R",
            Math.Max(6.2, r * 0.125), A(_skin.InkMuted, 0.92), 0.92);

        // 四颗档位灯 + 数字
        var ledX = c.X + r + 20;
        for (var i = 0; i < EqLibrary.Slots; i++)
        {
            var y = c.Y - (EqLibrary.Slots - 1) * 13 + i * 26;
            var lit = i == slot;
            var dot = new Point(ledX, y);
            if (lit)
            {
                var lamp = Blend(_skin.Accent, Color.Parse("#ff7a4a"), 0.35);
                for (var k = 4; k >= 1; k--)
                {
                    ctx.DrawEllipse(new SolidColorBrush(lamp, 0.10), null, dot, k * 2.2, k * 2.2);
                }

                ctx.DrawEllipse(new SolidColorBrush(lamp), null, dot, 3.6, 3.6);
                ctx.DrawEllipse(new SolidColorBrush(A(Color.Parse("#fff3d0"), 0.75)), null, dot + new Point(-0.8, -0.8), 1.4, 1.4);
            }
            else
            {
                ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, dot, 3.6, 3.6);
                ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#2b241b")), null, dot, 2.8, 2.8);
            }

            var num = T(i.ToString(CultureInfo.InvariantCulture), Math.Max(6, r * 0.13),
                A(lit ? _skin.Accent : _skin.InkMuted, lit ? 0.95 : 0.55));
            ctx.DrawText(num, new Point(ledX + 9, y - num.Height / 2));
        }
    }

    private void DrawArcText(DrawingContext ctx, Point c, double radius, string text, double size, Color ink, double span)
    {
        var mid = Math.PI / 2;
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (ch == ' ')
            {
                continue;
            }

            var a = mid + span / 2 - span * (i + 0.5) / text.Length;
            var at = ArcPoint(c, radius, a);
            var ft = T(ch.ToString(), size, ink);
            using (ctx.PushTransform(Matrix.CreateTranslation(-ft.Width / 2, -ft.Height / 2)
                       * Matrix.CreateRotation(a - Math.PI / 2)
                       * Matrix.CreateTranslation(at.X, at.Y)))
            {
                ctx.DrawText(ft, new Point(0, 0));
            }
        }
    }

    // ───────────────────────── 三个拨动开关 ─────────────────────────

    private static readonly string[] SwitchLabels = { "循 环", "随 机", "歌 词" };

    private void DrawSwitchStack(DrawingContext ctx)
    {
        var stack = _m.SwitchStack;
        var unitH = _m.SwitchUnitHeight;
        var gap = (stack.Height - unitH * SwitchCount) / Math.Max(1, SwitchCount - 1);
        var s = _m.TextScale;

        _switchUnits = new Rect[SwitchCount];
        _switchCapsules = new Rect[SwitchCount];

        for (var i = 0; i < SwitchCount; i++)
        {
            var unit = new Rect(stack.X, stack.Y + i * (unitH + gap), stack.Width, unitH);
            _switchUnits[i] = unit;

            var on = i switch
            {
                0 => _session.Repeat,
                1 => _session.Shuffle,
                _ => _lyricsOn
            };

            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#000000"), 0.42),
                    new GradientStop(Color.Parse("#000000"), 0.10)
                }
            }, null, unit, 6, 6);
            ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.InkMuted, 0.14)), 1), unit.Deflate(0.5), 6, 6);

            var iconCenter = new Point(unit.X + 22 * s, unit.Center.Y);
            DrawSwitchIcon(ctx, iconCenter, i, 15 * s, A(on ? _skin.Accent : _skin.Ink, on ? 0.95 : 0.72));

            var label = T(SwitchLabels[i], 10 * s, A(on ? _skin.Accent : _skin.InkMuted, on ? 0.92 : 0.78),
                on ? FontWeight.SemiBold : FontWeight.Normal);
            ctx.DrawText(label, new Point(iconCenter.X + 15 * s, unit.Center.Y - label.Height / 2));

            if (i == 0)
            {
                // 循环打开时，右侧小字标出「单曲 / 列表」
                var mode = T(_session.RepeatOne ? "单曲" : "列表", 8.5 * s,
                    A(_session.RepeatOne ? _skin.Accent : _skin.InkMuted, _session.Repeat ? 0.9 : 0.5));
                ctx.DrawText(mode, new Point(unit.X + 96 * s, unit.Center.Y - mode.Height / 2));
            }

            // 胶囊拨动开关
            var capW = 54 * (unit.Width / 196.0);
            var capH = 22;
            var capsule = new Rect(unit.Right - capW - 14, unit.Center.Y - capH / 2, capW, capH);
            _switchCapsules[i] = capsule;
            DrawToggle(ctx, capsule, on);
        }
    }

    private void DrawToggle(DrawingContext ctx, Rect capsule, bool on)
    {
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.55), null, capsule.Translate(new Point(0, 1.5)), capsule.Height / 2, capsule.Height / 2);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#0a0806"), 0),
                new GradientStop(Color.Parse("#191310"), 0.62),
                new GradientStop(Color.Parse("#241b16"), 1)
            }
        }, new Pen(new SolidColorBrush(A(_skin.Accent, on ? 0.55 : 0.22)), 1), capsule,
            capsule.Height / 2, capsule.Height / 2);

        // 灯：开着亮黄铜，关着只剩一颗暗玻璃
        var lamp = new Point(capsule.X + capsule.Height * 0.52, capsule.Center.Y);
        if (on)
        {
            var lit = Blend(_skin.Accent, Color.Parse("#ffd79a"), 0.5);
            for (var k = 4; k >= 1; k--)
            {
                ctx.DrawEllipse(new SolidColorBrush(lit, 0.09), null, lamp, k * 1.9, k * 1.9);
            }

            ctx.DrawEllipse(new SolidColorBrush(lit), null, lamp, 3.1, 3.1);
        }
        else
        {
            ctx.DrawEllipse(new SolidColorBrush(Color.Parse("#3a3128")), null, lamp, 3.1, 3.1);
            ctx.DrawEllipse(null, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.5), 1), lamp, 3.1, 3.1);
        }

        // 拨杆
        var knobW = capsule.Height * 1.05;
        var knobH = capsule.Height * 0.72;
        var knobX = on ? capsule.Right - knobW - 3 : capsule.X + capsule.Height * 0.85;
        var knob = new Rect(knobX, capsule.Center.Y - knobH / 2, knobW, knobH);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.45), null, knob.Translate(new Point(0, 1.5)), 4, 4);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.6, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Blend(_skin.MetalLight, Color.Parse("#ffffff"), 0.25), 0),
                new GradientStop(_skin.MetalDark, 0.68),
                new GradientStop(Darken(_skin.MetalDark, 0.5), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#0a0705"), 0.5), 0.8), knob, 4, 4);

        // 拨杆上的细纹，让它像一颗真能捏住的滚花件
        for (var i = 1; i <= 3; i++)
        {
            var x = knob.X + knob.Width * i / 4.0;
            ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.28), 0.8),
                new Point(x, knob.Y + 2.5), new Point(x, knob.Bottom - 2.5));
        }
    }

    private void DrawSwitchIcon(DrawingContext ctx, Point c, int kind, double size, Color ink)
    {
        var pen = new Pen(new SolidColorBrush(ink), Math.Max(1.1, size * 0.11)) { LineCap = PenLineCap.Round };
        var r = size * 0.42;

        switch (kind)
        {
            case 0:
                // 循环：两段弧各带一个箭头，首尾相接成环
                DrawArrowArc(ctx, c, r, Math.PI * 1.10, Math.PI * 0.78, pen, ink, size * 0.22);
                DrawArrowArc(ctx, c, r, Math.PI * 0.10, Math.PI * 0.78, pen, ink, size * 0.22);
                break;
            case 1:
            {
                // 随机：两根交叉的线，右端各一个箭头
                var a = new Point(c.X - r * 0.95, c.Y - r * 0.72);
                var b = new Point(c.X + r * 0.55, c.Y + r * 0.62);
                var d = new Point(c.X - r * 0.95, c.Y + r * 0.72);
                var e = new Point(c.X + r * 0.55, c.Y - r * 0.62);
                ctx.DrawLine(pen, a, b);
                ctx.DrawLine(pen, d, e);
                DrawArrowHead(ctx, b, e.X - a.X, e.Y - a.Y, ink, size * 0.26);
                DrawArrowHead(ctx, e, b.X - d.X, b.Y - d.Y, ink, size * 0.26);
                break;
            }
            default:
                // 歌词：一个音符
                ctx.DrawEllipse(new SolidColorBrush(ink), null, new Point(c.X - r * 0.28, c.Y + r * 0.62), r * 0.38, r * 0.30);
                ctx.DrawLine(pen, new Point(c.X + r * 0.08, c.Y + r * 0.56), new Point(c.X + r * 0.08, c.Y - r * 0.86));
                ctx.DrawGeometry(new SolidColorBrush(ink), null, Poly(
                    new Point(c.X + r * 0.08, c.Y - r * 0.86),
                    new Point(c.X + r * 0.86, c.Y - r * 0.55),
                    new Point(c.X + r * 0.60, c.Y - r * 0.40)));
                break;
        }
    }

    private static void DrawArrowHead(DrawingContext ctx, Point tip, double dx, double dy, Color ink, double size)
    {
        var len = Math.Sqrt(dx * dx + dy * dy);
        if (len < 0.001)
        {
            return;
        }

        var tx = dx / len;
        var ty = dy / len;
        var nx = -ty;
        var ny = tx;
        var back = new Point(tip.X - tx * size, tip.Y - ty * size);
        ctx.DrawGeometry(new SolidColorBrush(ink), null, Poly(tip,
            new Point(back.X + nx * size * 0.58, back.Y + ny * size * 0.58),
            new Point(back.X - nx * size * 0.58, back.Y - ny * size * 0.58)));
    }

    private static void DrawArrowArc(DrawingContext ctx, Point c, double r, double from, double sweep, Pen pen, Color ink, double size)
    {
        DrawArcStroke(ctx, c, r, from, sweep, pen);
        var a = from + sweep;
        var p = ArcPoint(c, r, a);
        var dir = a + (sweep >= 0 ? Math.PI / 2 : -Math.PI / 2);
        DrawArrowHead(ctx, new Point(p.X + Math.Cos(dir) * size, p.Y + Math.Sin(dir) * size), Math.Cos(dir), Math.Sin(dir), ink, size * 1.6);
    }

    private static void DrawArcStroke(DrawingContext ctx, Point c, double r, double from, double sweep, Pen pen)
    {
        var geo = new StreamGeometry();
        using (var gc = geo.Open())
        {
            gc.BeginFigure(ArcPoint(c, r, from), false);
            for (var i = 1; i <= 14; i++)
            {
                gc.LineTo(ArcPoint(c, r, from + sweep * i / 14.0));
            }
        }

        ctx.DrawGeometry(null, pen, geo);
    }

    // ───────────────────────── 三个圆钮 ─────────────────────────

    private void DrawRoundButtons(DrawingContext ctx)
    {
        if (_m.RoundButtons.Length < RoundButtonCount)
        {
            return;
        }

        var r = _m.RoundButtonRadius;
        var s = _m.TextScale;

        for (var i = 0; i < RoundButtonCount; i++)
        {
            var c = _m.RoundButtons[i];
            var active = i switch
            {
                0 => _session.Current is { } track && _session.Library.IsFavorite(track.Id),
                1 => _drawerOpen || _drawer > 0.35,
                _ => _waveOn
            };

            DrawRoundButton(ctx, c, r, active);
            var ink = new SolidColorBrush(active ? _skin.Accent : A(_skin.Ink, 0.82));

            switch (i)
            {
                case 0:
                {
                    var heart = new FormattedText("♥", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                        new Typeface(new FontFamily("DejaVu Sans, Noto Sans Symbols 2"), FontStyle.Normal, FontWeight.Normal),
                        r * 0.86, ink);
                    ctx.DrawText(heart, new Point(c.X - heart.Width / 2, c.Y - heart.Height / 2 - r * 0.04));
                    break;
                }
                case 1:
                    for (var b = -1; b <= 1; b++)
                    {
                        ctx.DrawLine(new Pen(ink, r * 0.10) { LineCap = PenLineCap.Round },
                            new Point(c.X - r * 0.42, c.Y + b * r * 0.30), new Point(c.X + r * 0.42, c.Y + b * r * 0.30));
                    }

                    break;
                default:
                {
                    var heights = new[] { 0.30, 0.58, 0.86, 0.46 };
                    for (var b = 0; b < heights.Length; b++)
                    {
                        var x = c.X - r * 0.54 + b * r * 0.36;
                        var h = r * 0.95 * heights[b];
                        ctx.DrawLine(new Pen(ink, r * 0.13) { LineCap = PenLineCap.Round },
                            new Point(x, c.Y + r * 0.42), new Point(x, c.Y + r * 0.42 - h));
                    }

                    break;
                }
            }

            if (Layout != DeckLayout.Phone)
            {
                var caption = T(new[] { "喜 欢", "曲 库", "波 形" }[i], 8.5 * s,
                    A(active ? _skin.Accent : _skin.InkMuted, 0.72));
                ctx.DrawText(caption, new Point(c.X - caption.Width / 2, c.Y + r + 4));
            }
        }
    }

    // ───────────────────────── 音量推子 ─────────────────────────

    private void DrawFader(DrawingContext ctx)
    {
        var track = _m.Fader;
        if (track.Width <= 0 || track.Height <= 0)
        {
            return;
        }

        if (!_volumeLoaded)
        {
            _volume = _session.Volume;
            _volumeLoaded = true;
        }

        var s = _m.TextScale;
        var groove = new Rect(track.X, track.Y, track.Width, track.Height);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.5), null,
            groove.Translate(new Point(0, 1.5)), track.Width / 2, track.Width / 2);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#0a0806"), 0),
                new GradientStop(Color.Parse("#241b16"), 0.5),
                new GradientStop(Color.Parse("#0a0806"), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#000000"), 0.6), 0.8), groove, track.Width / 2, track.Width / 2);

        var value = Math.Clamp(_volume, 0, 1);
        var fillH = track.Height * value;
        if (fillH > 1)
        {
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
                EndPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(A(_skin.Accent, 0.35), 0),
                    new GradientStop(A(_skin.Accent, 0.95), 1)
                }
            }, null, new Rect(track.X, track.Bottom - fillH, track.Width, fillH), track.Width / 2, track.Width / 2);
        }

        // 刻度：H / 75 / M / 25 / L
        var marks = new (double Frac, string Text)[] { (1.0, "H"), (0.75, "75"), (0.5, "M"), (0.25, "25"), (0.0, "L") };
        foreach (var (frac, text) in marks)
        {
            var y = track.Bottom - track.Height * frac;
            var tickW = frac is 1.0 or 0.5 or 0.0 ? track.Width * 0.95 : track.Width * 0.55;
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.InkMuted, 0.45)), 1),
                new Point(track.Right + 3, y), new Point(track.Right + 3 + tickW, y));

            var caption = T(text, Math.Max(6.5, 9 * s), A(_skin.InkMuted, 0.72));
            ctx.DrawText(caption, new Point(track.X - caption.Width - 7, y - caption.Height / 2));
        }

        var volLabel = T("V O L", Math.Max(6.5, 8.5 * s), A(_skin.InkMuted, 0.66));
        ctx.DrawText(volLabel, new Point(track.X + track.Width / 2 - volLabel.Width / 2, track.Y - volLabel.Height - 8));

        // 推子帽
        var handleH = Math.Max(14, track.Width * 1.15);
        var handleW = Math.Max(22, track.Width * 1.85);
        var hy = track.Bottom - track.Height * value;
        var handle = new Rect(track.Center.X - handleW / 2, hy - handleH / 2, handleW, handleH);
        ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.5), null, handle.Translate(new Point(0, 2)), 4, 4);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.15, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.7, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Blend(_skin.MetalLight, Color.Parse("#ffffff"), 0.3), 0),
                new GradientStop(_skin.MetalDark, 0.62),
                new GradientStop(Darken(_skin.MetalDark, 0.45), 1)
            }
        }, new Pen(new SolidColorBrush(Color.Parse("#0a0705"), 0.55), 0.9), handle, 4, 4);
        ctx.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#1a120c"), 0.75), 1.4),
            new Point(handle.X + handle.Width / 2, handle.Y + 3), new Point(handle.X + handle.Width / 2, handle.Bottom - 3));
    }

    // ─────────────────────── 波形（电平环） ───────────────────────

    private const int WaveSamples = 168;

    private readonly double[] _waveHistory = new double[WaveSamples];
    private int _waveHead;
    private bool _wavePrimed;

    /// <summary>每帧把当前 RMS 推进历史，波形环才有时间轴上的实体。</summary>
    private void PushWaveSample(double level)
    {
        _waveHistory[_waveHead] = Math.Clamp(level, 0, 1);
        _waveHead = (_waveHead + 1) % WaveSamples;
    }

    private void DrawLevelRing(DrawingContext ctx)
    {
        if (!_wavePrimed)
        {
            for (var i = 0; i < WaveSamples; i++)
            {
                _waveHistory[i] = 0;
            }

            _wavePrimed = true;
        }

        var c = _m.PlatterCenter;
        var r = _m.PlatterRadius;
        var baseR = r * 0.62;
        var amp = r * 0.10;
        var from = Math.PI * 0.14;
        var span = Math.PI * 0.72;

        // 基准线：一条很淡的弧，波形贴着它起伏
        DrawArcStroke(ctx, c, baseR, from, span,
            new Pen(new SolidColorBrush(A(Color.Parse("#d8b57a"), 0.16)), 1) { LineCap = PenLineCap.Round });

        // 按窗口内峰值归一：任何曲目都能看出起伏，不会缩成一条平线
        var peak = 0.05;
        for (var i = 0; i < WaveSamples; i++)
        {
            peak = Math.Max(peak, _waveHistory[i]);
        }

        // 上下两条对称曲线围出一条带子：静音是细线，有信号就鼓成一道波形带
        var upper = new Point[WaveSamples];
        var lower = new Point[WaveSamples];
        for (var i = 0; i < WaveSamples; i++)
        {
            var sample = Math.Clamp(_waveHistory[(_waveHead + i) % WaveSamples] / peak, 0, 1);
            var a = from + span * i / (WaveSamples - 1);
            upper[i] = ArcPoint(c, baseR + sample * amp, a);
            lower[i] = ArcPoint(c, baseR - sample * amp * 0.55, a);
        }

        var band = new StreamGeometry();
        using (var gc = band.Open())
        {
            gc.BeginFigure(upper[0], true);
            for (var i = 1; i < upper.Length; i++)
            {
                gc.LineTo(upper[i]);
            }

            for (var i = lower.Length - 1; i >= 0; i--)
            {
                gc.LineTo(lower[i]);
            }

            gc.EndFigure(true);
        }

        ctx.DrawGeometry(new SolidColorBrush(A(Blend(_skin.Accent, Color.Parse("#ffe6bb"), 0.3), 0.22)), null, band);

        var geo = new StreamGeometry();
        using (var gc = geo.Open())
        {
            gc.BeginFigure(upper[0], false);
            for (var i = 1; i < upper.Length; i++)
            {
                gc.LineTo(upper[i]);
            }
        }

        var gold = Blend(_skin.Accent, Color.Parse("#ffe6bb"), 0.35);
        for (var k = 3; k >= 1; k--)
        {
            ctx.DrawGeometry(null,
                new Pen(new SolidColorBrush(A(gold, 0.05 * k)), 1 + k * 2.4) { LineCap = PenLineCap.Round }, geo);
        }

        ctx.DrawGeometry(null, new Pen(new SolidColorBrush(A(gold, 0.92)), Math.Max(1.2, r * 0.008))
        {
            LineCap = PenLineCap.Round,
            LineJoin = PenLineJoin.Round
        }, geo);
    }

    // ─────────────────────── 8 段均衡浮层 ───────────────────────

    private Rect EqPanelRect()
    {
        if (Layout == DeckLayout.Phone)
        {
            return new Rect(18, 96, _m.Width - 36, 320);
        }

        var c = _m.PlatterCenter;
        var r = _m.PlatterRadius;
        var w = Math.Min(r * 1.66, 440);
        var h = Math.Min(r * 1.30, 350);
        return new Rect(c.X - w / 2, c.Y - h / 2, w, h);
    }

    private void DrawEqPanel(DrawingContext ctx)
    {
        _eqPanelRect = EqPanelRect();
        if (!_eqPanelOpen)
        {
            return;
        }

        var panel = _eqPanelRect;
        var s = _m.TextScale;

        SoftShadow(ctx, panel, 14, 16, 0.55);
        ctx.DrawRectangle(new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0.1, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0.8, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#241a13"), 0),
                new GradientStop(Color.Parse("#150f0b"), 0.6),
                new GradientStop(Color.Parse("#0c0806"), 1)
            }
        }, new Pen(new SolidColorBrush(A(_skin.Accent, 0.42)), 1.2), panel, 14, 14);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Accent, 0.16)), 1), panel.Deflate(6), 10, 10);

        ctx.DrawText(T("8 段 均 衡", 12.5 * s, A(_skin.Ink, 0.94), FontWeight.SemiBold),
            new Point(panel.X + 22, panel.Y + 16));

        var slotName = EqLibrary.At(_session.EqSlot).Name;
        var custom = !SameGains(_eqDraft, EqLibrary.At(_session.EqSlot).Gains);
        var note = T($"档位 {_session.EqSlot} · {(custom ? "自定义" : slotName)}", 9.5 * s,
            A(custom ? _skin.Accent : _skin.InkMuted, 0.86));
        ctx.DrawText(note, new Point(panel.Right - note.Width - 22, panel.Y + 19));

        var padX = 26 * s;
        var top = panel.Y + 54;
        var bottom = panel.Bottom - 44;
        var colW = (panel.Width - padX * 2) / EqLibrary.Bands.Length;

        for (var i = 0; i < EqLibrary.Bands.Length; i++)
        {
            var track = new Rect(panel.X + padX + i * colW + colW / 2 - 4, top, 8, bottom - top);
            _eqSliders[i] = track;

            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.60), null, track.Inflate(2), 5, 5);
            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.55), null, track, 4, 4);
            ctx.DrawRectangle(new LinearGradientBrush
            {
                StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
                EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.Parse("#0a0806"), 0),
                    new GradientStop(Color.Parse("#231a14"), 0.5),
                    new GradientStop(Color.Parse("#0a0806"), 1)
                }
            }, null, track, 8, 8);

            var mid = track.Center.Y;
            ctx.DrawLine(new Pen(new SolidColorBrush(A(_skin.InkMuted, 0.35)), 1),
                new Point(track.X - 4, mid), new Point(track.Right + 4, mid));

            var gain = Math.Clamp(_eqDraft[i], -12, 12);
            var y = mid - gain / 12.0 * (track.Height / 2 - 4);
            var fillTop = Math.Min(mid, y);
            var fillBottom = Math.Max(mid, y);
            if (fillBottom - fillTop > 0.5)
            {
                ctx.DrawRectangle(new SolidColorBrush(A(_skin.Accent, 0.85)), null,
                    new Rect(track.X + 1, fillTop, track.Width - 2, fillBottom - fillTop), 3, 3);
            }

            var handle = new Rect(track.Center.X - colW * 0.28, y - 4, colW * 0.56, 8);
            ctx.DrawRectangle(new SolidColorBrush(Color.Parse("#000000"), 0.5), null, handle.Translate(new Point(0, 1.2)), 3, 3);
            ctx.DrawRectangle(Metal(Blend(_skin.Accent, Color.Parse("#f6e7c4"), 0.4), Darken(_skin.Accent, 0.35)),
                new Pen(new SolidColorBrush(Color.Parse("#0a0705"), 0.5), 0.8), handle, 3, 3);

            var gainText = T((gain > 0 ? "+" : "") + gain.ToString("0.0", CultureInfo.InvariantCulture),
                8 * s, A(Math.Abs(gain) > 0.05 ? _skin.Accent : _skin.InkMuted, 0.82));
            ctx.DrawText(gainText, new Point(track.Center.X - gainText.Width / 2, top - gainText.Height - 2));

            var band = EqLibrary.Bands[i];
            var freq = band >= 1000
                ? (band / 1000.0).ToString("0.#", CultureInfo.InvariantCulture) + "k"
                : band.ToString(CultureInfo.InvariantCulture);
            var freqText = T(freq, 8 * s, A(_skin.InkMuted, 0.78));
            ctx.DrawText(freqText, new Point(track.Center.X - freqText.Width / 2, bottom + 6));
        }

        var reset = T("复 位", 10 * s, A(_skin.Accent, 0.9));
        _eqResetRect = new Rect(panel.X + 20, panel.Bottom - 30 * s, reset.Width + 16, 22);
        ctx.DrawRectangle(null, new Pen(new SolidColorBrush(A(_skin.Accent, 0.35)), 1), _eqResetRect, 5, 5);
        ctx.DrawText(reset, new Point(_eqResetRect.X + 8, _eqResetRect.Center.Y - reset.Height / 2));

        var hint = T("拖动滑块调整 · 点空白处收起", 9 * s, A(_skin.InkMuted, 0.66));
        ctx.DrawText(hint, new Point(panel.Right - hint.Width - 20, panel.Bottom - 26 * s));
    }

    private static bool SameGains(IReadOnlyList<double> a, IReadOnlyList<double> b)
    {
        if (a.Count != b.Count)
        {
            return false;
        }

        for (var i = 0; i < a.Count; i++)
        {
            if (Math.Abs(a[i] - b[i]) > 0.05)
            {
                return false;
            }
        }

        return true;
    }

    // ───────────────────────── 命中与拖动 ─────────────────────────

    private bool HandleControlPress(Point p)
    {
        if (_eqPanelOpen)
        {
            if (_eqPanelRect.Contains(p))
            {
                if (_eqResetRect.Contains(p))
                {
                    _eqDraft = EqLibrary.At(_session.EqSlot).Copy();
                    _session.ApplyEq(_eqDraft);
                    _eqDragIndex = -1;
                    return true;
                }

                for (var i = 0; i < _eqSliders.Length; i++)
                {
                    var track = _eqSliders[i].Inflate(10);
                    if (track.Contains(p))
                    {
                        _eqDragIndex = i;
                        ApplyEqFromPointer(i, p.Y);
                        return true;
                    }
                }

                return true;
            }

            _eqPanelOpen = false;
        }

        for (var i = 0; i < _miniRects.Length; i++)
        {
            if (!_miniRects[i].Contains(p))
            {
                continue;
            }

            if (i == 0)
            {
                FullscreenRequested?.Invoke();
            }
            else
            {
                _eqPanelOpen = !_eqPanelOpen;
                _eqDraft = (double[])_session.EqGains.Clone();
            }

            return true;
        }

        if (Point.Distance(_m.KnobCenter, p) <= _m.KnobRadius * 1.05)
        {
            _session.SelectEqSlot((_session.EqSlot + 1) % EqLibrary.Slots);
            _eqDraft = (double[])_session.EqGains.Clone();
            return true;
        }

        for (var i = 0; i < _switchCapsules.Length; i++)
        {
            if (!_switchUnits[i].Inflate(4).Contains(p))
            {
                continue;
            }

            var capsule = _switchCapsules[i];
            if (i == 0 && !capsule.Contains(p))
            {
                _session.ToggleRepeatOne();
                return true;
            }

            switch (i)
            {
                case 0: _session.ToggleRepeat(); break;
                case 1: _session.ToggleShuffle(); break;
                default: _lyricsOn = !_lyricsOn; break;
            }

            return true;
        }

        for (var i = 0; i < RoundButtonCount && i < _m.RoundButtons.Length; i++)
        {
            if (Point.Distance(_m.RoundButtons[i], p) > _m.RoundButtonRadius + 4)
            {
                continue;
            }

            switch (i)
            {
                case 0:
                    _session.ToggleFavorite();
                    break;
                case 1:
                    _drawerOpen = true;
                    _eqPanelOpen = false;
                    break;
                default:
                    _waveOn = !_waveOn;
                    break;
            }

            return true;
        }

        if (_m.Fader.Inflate(_m.Fader.Width).Contains(p))
        {
            _dragFader = true;
            SetVolumeFromY(p.Y);
            return true;
        }

        return false;
    }

    private void ApplyEqFromPointer(int index, double y)
    {
        var track = _eqSliders[index];
        var mid = track.Center.Y;
        var half = track.Height / 2 - 4;
        var gain = Math.Clamp((mid - y) / Math.Max(1, half) * 12, -12, 12);
        _eqDraft[index] = Math.Round(gain * 2) / 2;
        _session.ApplyEq(_eqDraft);
    }

    private void SetVolumeFromY(double y)
    {
        var track = _m.Fader;
        var value = Math.Clamp((track.Bottom - y) / Math.Max(1, track.Height), 0, 1);
        _volume = value;
        _session.Volume = value;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        // 拖拽期间丢过释放事件时，按当前按键状态收尾，别让滑块跟着光标乱跑
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _dragFader = false;
            _eqDragIndex = -1;
            return;
        }

        if (_eqDragIndex >= 0 && _eqPanelOpen)
        {
            ApplyEqFromPointer(_eqDragIndex, e.GetPosition(this).Y);
            InvalidateVisual();
            return;
        }

        if (!_dragFader)
        {
            return;
        }

        SetVolumeFromY(e.GetPosition(this).Y);
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        _dragFader = false;
        _eqDragIndex = -1;
    }
}
