using Avalonia;
using Avalonia.Headless;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using AnlgMusic.App.Deck;
using AnlgMusic.Core;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.Capture;

/// <summary>
/// 无头截图器：用 Avalonia 自己的 Skia 渲染管线把真界面画出来，
/// 不是拼图也不是 AI 生成图，CI 里也能跑。
/// </summary>
internal static class Program
{
    public static int Main(string[] args)
    {
        var outDir = args.Length > 0 ? args[0] : "out";
        Directory.CreateDirectory(outDir);

        AnlgMusic.App.App.Session = new PlayerSession("desktop", new SimulatedEngine());

        AppBuilder.Configure<AnlgMusic.App.App>()
            .UseSkia()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
            .SetupWithoutStarting();

        // 让播放跑起来，指针和卷盘才不是静止的。
        var session = AnlgMusic.App.App.Session;
        session.Select(1, autoPlay: true);
        for (var i = 0; i < 8; i++)
        {
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
            Thread.Sleep(40);
        }

        var shots = new (DeckLayout Layout, DeckSkin Skin, string Name)[]
        {
            (DeckLayout.Desk, DeckSkin.Walnut, "desk-深胡桃"),
            (DeckLayout.Desk, DeckSkin.Graphite, "desk-石墨黑"),
            (DeckLayout.Desk, DeckSkin.Silver, "desk-雪花砂"),
            (DeckLayout.Tablet, DeckSkin.Walnut, "tablet-深胡桃"),
            (DeckLayout.Phone, DeckSkin.Walnut, "phone-深胡桃"),
            (DeckLayout.Desk, DeckSkin.Walnut, "desk-深胡桃-抽屉打开"),
            (DeckLayout.Desk, DeckSkin.Walnut, "desk-深胡桃-均衡浮层"),
            (DeckLayout.Desk, DeckSkin.Walnut, "desk-深胡桃-波形"),
            (DeckLayout.Desk, DeckSkin.Walnut, "desk-深胡桃-唱片柜"),
            (DeckLayout.Tablet, DeckSkin.Walnut, "tablet-深胡桃-播放列表"),
            (DeckLayout.Phone, DeckSkin.Walnut, "phone-深胡桃-播放列表"),
            (DeckLayout.Phone, DeckSkin.Walnut, "phone-深胡桃-唱片柜")
        };

        foreach (var shot in shots)
        {
            var window = new AnlgMusic.App.DeckWindow(shot.Layout);
            window.Show();
            Dispatcher.UIThread.RunJobs();

            var deck = window.DeckControl!;
            deck.Skin = shot.Skin;
            if (shot.Name.Contains("唱片柜"))
            {
                deck.SetShelf(true);
            }
            else if (shot.Name.Contains("抽屉") || shot.Name.Contains("播放列表"))
            {
                deck.SetDrawer(true);
            }

            if (shot.Name.Contains("均衡"))
            {
                deck.SetEqPanel(true);
            }

            if (shot.Name.Contains("波形"))
            {
                deck.SetWave(true);
            }
            for (var i = 0; i < 10; i++)
            {
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                Dispatcher.UIThread.RunJobs();
            }

            var frame = window.CaptureRenderedFrame();
            if (frame is null)
            {
                Console.WriteLine($"capture failed: {shot.Name}");
                continue;
            }

            var path = Path.Combine(outDir, $"{shot.Name}.png");
            frame.Save(path);
            Console.WriteLine($"{path}  {frame.PixelSize.Width}x{frame.PixelSize.Height}");
            window.Close();
        }

        return 0;
    }
}
