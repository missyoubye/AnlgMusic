using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;
using AnlgMusic.App;
using AnlgMusic.Android.Platform;
using AnlgMusic.Core;
using AnlgMusic.Core.Platform;

namespace AnlgMusic.Android;

[Activity(
    Label = "同轴",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity<App>
{
    protected override void OnCreate(Android.OS.Bundle? savedInstanceState)
    {
        // 平台能力在这里注入一次，之后共享 UI 与核心代码完全不知道自己在安卓上。
        PlatformServices.Use(new AndroidPlatformService(this));
        App.Session = new PlayerSession("android", Audio.AudioEngineFactory.Create());
        base.OnCreate(savedInstanceState);
    }

    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
        => base.CustomizeAppBuilder(builder);
}
