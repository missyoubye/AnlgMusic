using Avalonia;
using AnlgMusic.Core;
using AnlgMusic.Core.Library;

namespace AnlgMusic.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // 会话先建好，App 与窗口都从它取数据；引擎按平台选。
        var scanner = new FolderScanner(AnlgMusic.Core.Library.LocalLibraryPaths.MusicRoot());
        var seed = scanner.HasAudio ? scanner.Enumerate().ToArray() : null;
        AnlgMusic.App.App.Session = new PlayerSession(
            "desktop",
            AnlgMusic.App.Audio.AudioEngineFactory.Create(),
            seed);

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<AnlgMusic.App.App>()
            .UsePlatformDetect()
            .LogToTrace();

        // 渲染后端优先 Vulkan，其次 EGL/Metal，最后软渲染兜底。
        // Vulkan 只在 X11 后端暴露，Windows 用 AngleEgl（比 WGL 稳），安卓/iOS 走 GLES / Metal。
        builder = builder.With(new X11PlatformOptions
        {
            RenderingMode = new[] { X11RenderingMode.Vulkan, X11RenderingMode.Egl, X11RenderingMode.Software }
        });

        builder = builder.With(new Win32PlatformOptions
        {
            RenderingMode = new[] { Win32RenderingMode.AngleEgl, Win32RenderingMode.Wgl, Win32RenderingMode.Software }
        });

        builder = builder.With(new AvaloniaNativePlatformOptions
        {
            RenderingMode = new[]
            {
                AvaloniaNativeRenderingMode.Metal,
                AvaloniaNativeRenderingMode.OpenGl,
                AvaloniaNativeRenderingMode.Software
            }
        });

        return builder;
    }
}
