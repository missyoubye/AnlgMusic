using Android.Content;
using Android.OS;
using AnlgMusic.Core.Platform;

namespace AnlgMusic.Android.Platform;

/// <summary>
/// 安卓侧的平台能力组装：媒体通知、前台服务、路径。共享 UI 只看到三个接口。
/// </summary>
public sealed class AndroidPlatformService : IPlatformService
{
    public AndroidPlatformService(Activity activity)
    {
        Paths = new AndroidPaths();
        MediaSession = new AndroidMediaSession(activity);
        BackgroundAudio = new AndroidForegroundAudio(activity);
    }

    public string Name => "android";
    public IMediaSessionService MediaSession { get; }
    public IBackgroundAudioHost BackgroundAudio { get; }
    public IPlatformPaths Paths { get; }
}

public sealed class AndroidPaths : IPlatformPaths
{
    public AndroidPaths()
    {
        var root = System.IO.Path.Combine(
            Android.App.Application.Context.FilesDir!.AbsolutePath, "anlgmusic");
        Directory.CreateDirectory(root);
        DatabasePath = System.IO.Path.Combine(root, "anlgmusic.db");
        CacheDirectory = System.IO.Path.Combine(root, "cache");
        Directory.CreateDirectory(CacheDirectory);
    }

    public string DatabasePath { get; }
    public string CacheDirectory { get; }
}

/// <summary>
/// 前台服务：没有它，锁屏后几秒系统就会掐掉解码线程。
/// 服务本身只托管播放器与通知，UI 线程不需要知道服务存在。
/// </summary>
public sealed class AndroidForegroundAudio : IBackgroundAudioHost
{
    private readonly Activity _activity;

    public AndroidForegroundAudio(Activity activity) => _activity = activity;

    public bool IsSupported => true;

    public void Acquire(string reason)
    {
        var intent = new Intent(_activity, typeof(AnlgMusic.Android.Platform.PlaybackService));
        intent.PutExtra("reason", reason);
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            _activity.StartForegroundService(intent);
        }
        else
        {
            _activity.StartService(intent);
        }
    }

    public void Release()
    {
        _activity.StopService(new Intent(_activity, typeof(AnlgMusic.Android.Platform.PlaybackService)));
    }
}
