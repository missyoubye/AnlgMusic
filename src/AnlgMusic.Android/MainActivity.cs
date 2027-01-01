using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using AnlgMusic.App;
using AvaloniaApp = AnlgMusic.App.App;
using AnlgMusic.Android.Platform;
using AnlgMusic.Core;
using AnlgMusic.Core.Platform;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.Droid;

[Activity(
    Label = "ANLG MUSIC",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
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
        AudioSinks.Register(() => OboeSink.TryCreate() ?? new AudioTrackSink());
        AvaloniaApp.Session = new PlayerSession("android", Audio.AudioEngineFactory.Create());
        base.OnCreate(savedInstanceState);
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        => base.CustomizeAppBuilder(builder);
}
