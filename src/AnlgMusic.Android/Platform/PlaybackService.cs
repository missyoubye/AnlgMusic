using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;

namespace AnlgMusic.Android.Platform;

/// <summary>
/// 媒体前台服务。2026 起 Android 14+ 要求 foregroundServiceType=mediaPlayback，
/// 通知必须是 MediaStyle，否则锁屏控制栏不出现。
/// </summary>
[Service(
    Name = "anlgmusic.playback.PlaybackService",
    Exported = false,
    ForegroundServiceType = Android.Content.PM.ForegroundService.TypeMediaPlayback)]
public sealed class PlaybackService : Service
{
    private const int NotificationId = 1001;
    private const string ChannelId = "anlgmusic.playback";

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        CreateChannel();
        StartForeground(NotificationId, BuildNotification(isPlaying: true));
        return StartCommandResult.Sticky;
    }

    public override void OnDestroy()
    {
        StopForeground(StopForegroundFlags.Remove);
        base.OnDestroy();
    }

    private void CreateChannel()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O)
        {
            return;
        }

        var manager = (NotificationManager?)GetSystemService(NotificationService);
        if (manager is null || manager.GetNotificationChannel(ChannelId) is not null)
        {
            return;
        }

        var channel = new NotificationChannel(ChannelId, "播放控制", NotificationImportance.Low)
        {
            Description = "锁屏与通知栏的播放控制"
        };
        channel.SetShowBadge(false);
        manager.CreateNotificationChannel(channel);
    }

    private Notification BuildNotification(bool isPlaying)
    {
        var builder = new NotificationCompat.Builder(this, ChannelId)
            .SetContentTitle(AnlgMusic.App.App.Session?.Current?.Title ?? "ANLG MUSIC")
            .SetContentText(AnlgMusic.App.App.Session?.Current is { } track
                ? $"{track.Artist} · {track.Album}"
                : "正在播放")
            .SetSmallIcon(global::Android.Resource.Drawable.IcMediaPlay)
            .SetOngoing(isPlaying)
            .SetOnlyAlertOnce(true)
            .SetVisibility(NotificationCompat.VisibilityPublic);

        // MediaStyle + MediaSession 令牌挂上，锁屏才会出现完整的进度与按键。
        var style = new AndroidX.Media.App.NotificationCompat.MediaStyle()
            .SetShowActionsInCompactView(0, 1, 2);
        builder.SetStyle(style);

        return builder.Build()!;
    }
}
