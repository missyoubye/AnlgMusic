using Android.Media;
using Android.Media.Session;
using AnlgMusic.Core.Platform;

namespace AnlgMusic.Droid.Platform;

/// <summary>安卓媒体会话与通知栏控制。命令回调统一成 MediaCommand。</summary>
public sealed class AndroidMediaSession : IMediaSessionService, IDisposable
{
    private MediaSession? _session;
    private Action<MediaCommand, TimeSpan?>? _handler;

    public AndroidMediaSession(Activity activity)
    {
        // 令牌在这里创建，其他端（桌面/浏览器）各自实现，接口不变。
    }

    public bool IsAvailable => true;

    public void Bind(Action<MediaCommand, TimeSpan?> handler)
    {
        _handler = handler;
        _session ??= new MediaSession(Android.App.Application.Context, "anlgmusic");
        _session.SetCallback(new Callback(this));
        _session.Active = true;
    }

    public void Update(MediaSessionInfo info)
    {
        _session ??= new MediaSession(Android.App.Application.Context, "anlgmusic");
        var metadata = new MediaMetadata.Builder()
            .PutString(MediaMetadata.MetadataKeyTitle, info.Title)
            .PutString(MediaMetadata.MetadataKeyArtist, info.Artist)
            .PutString(MediaMetadata.MetadataKeyAlbum, info.Album)
            .PutLong(MediaMetadata.MetadataKeyDuration, (long)info.Duration.TotalMilliseconds)
            .Build()!;

        _session.SetMetadata(metadata);
        var state = info.IsPlaying ? PlaybackStateCode.Playing : PlaybackStateCode.Paused;
        // 动作位掩码直接用 Android 定义的常量值，避免绑定名差异：
        // STOP 1、PAUSE 2、PLAY 4、SKIP_TO_NEXT 16、SKIP_TO_PREVIOUS 32、SEEK_TO 256。
        const long actions = 1L | 2L | 4L | 16L | 32L | 256L;
        var playback = new PlaybackState.Builder()
            .SetActions(actions)
            .SetState(state, (long)info.Position.TotalMilliseconds, 1f)
            .Build()!;
        _session.SetPlaybackState(playback);
    }

    public void Clear()
    {
        if (_session is not null)
        {
            _session.Active = false;
        }
        _session?.Dispose();
        _session = null;
    }

    public void Dispose() => Clear();

    private sealed class Callback : MediaSession.Callback
    {
        private readonly AndroidMediaSession _owner;

        public Callback(AndroidMediaSession owner) => _owner = owner;

        public override void OnPlay() => _owner._handler?.Invoke(MediaCommand.Play, null);
        public override void OnPause() => _owner._handler?.Invoke(MediaCommand.Pause, null);
        public override void OnSkipToNext() => _owner._handler?.Invoke(MediaCommand.Next, null);
        public override void OnSkipToPrevious() => _owner._handler?.Invoke(MediaCommand.Previous, null);
        public override void OnStop() => _owner._handler?.Invoke(MediaCommand.Stop, null);

        public override void OnSeekTo(long pos)
            => _owner._handler?.Invoke(MediaCommand.SeekTo, TimeSpan.FromMilliseconds(pos));
    }
}
