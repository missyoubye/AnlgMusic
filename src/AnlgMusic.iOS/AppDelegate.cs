using Avalonia;
using Avalonia.iOS;
using Foundation;
using AnlgMusic.Core;
using AnlgMusic.Core.Platform;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.iOS;

[Register("AppDelegate")]
public partial class AppDelegate : AvaloniaAppDelegate<AnlgMusic.App.App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        // iOS 的平台能力同样只在这一处注入：后台音频靠 UIBackgroundModes=audio，
        // 锁屏信息写 MPNowPlayingInfoCenter，共享 UI 完全无感。
        PlatformServices.Use(new PortablePlatformService("ios"));

        // 输出端点先注册，工厂才会挑出 AVAudioEngine 版本的引擎
        AudioSinks.Register(() => Platform.AppleAudioSink.TryCreate());
        AnlgMusic.App.App.Session = new PlayerSession("ios", AnlgMusic.App.Audio.AudioEngineFactory.Create());

        return base.CustomizeAppBuilder(builder);
    }
}
