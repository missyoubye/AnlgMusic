using Avalonia;
using Avalonia.Browser;
using AnlgMusic.Core;
using AnlgMusic.Core.Platform;

namespace AnlgMusic.Browser;

internal static class Program
{
    private static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<AnlgMusic.App.App>()
            .UseBrowser()
            .UseSkia();

    public static async Task Main(string[] args)
    {
        // 浏览器端没有后台服务，媒体会话交给 navigator.mediaSession，
        // 曲库只读、进度照常上报，三端合并规则完全一致。
        PlatformServices.Use(new PortablePlatformService("browser"));
        AnlgMusic.App.App.Session = new PlayerSession("browser");

        await BuildAvaloniaApp().StartBrowserAppAsync("out");
    }
}
