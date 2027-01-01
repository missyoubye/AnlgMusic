using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using AnlgMusic.App;
using AvaloniaApp = AnlgMusic.App.App;
using AnlgMusic.Droid.Platform;
using AnlgMusic.Core;
using AnlgMusic.Core.Platform;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.Droid;

[Activity(
    Label = "ANLG MUSIC",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<AvaloniaApp>
{
    protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
    {
        // 平台能力在这里注入一次，之后共享 UI 与核心代码完全不知道自己在安卓上。
        PlatformServices.Use(new AndroidPlatformService(this));

        // 优先 Oboe 低延迟，原生库没编进来就退到 AudioTrack，两者都是 float 直出
        AudioSinks.Register(() => (IAudioSink?)OboeSink.TryCreate() ?? new AudioTrackSink());
        // 首次启动把打包的示例音轨释放到私有目录，装好就有声音可听。
        AvaloniaApp.Session = new PlayerSession(
            "android",
            AnlgMusic.App.Audio.AudioEngineFactory.Create(),
            DemoAssets.Seeds());
        base.OnCreate(savedInstanceState);
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        => base.CustomizeAppBuilder(builder);
}
