using Android.Media;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.Droid.Platform;

/// <summary>
/// 安卓兜底输出端点：直接用平台的 AudioTrack 推 IEEE float PCM。
/// 没有编进 Oboe 原生库时走这条，锁屏、后台、焦点都还归 PlaybackService 管。
/// </summary>
public sealed class AudioTrackSink : IAudioSink
{
    private AudioTrack? _track;
    private int _channels = 2;
    private int _sampleRate = 48000;
    private long _framesWritten;

    public static bool IsAvailable => OperatingSystem.IsAndroid();

    public bool IsRunning { get; private set; }

    public long BufferedFrames
    {
        get
        {
            var track = _track;
            if (track is null)
            {
                return 0;
            }

            try
            {
                return Math.Max(0, _framesWritten - track.PlaybackHeadPosition);
            }
            catch
            {
                return 0;
            }
        }
    }

    public void Start(int sampleRate, int channels)
    {
        Stop();
        _sampleRate = Math.Max(8000, sampleRate);
        _channels = Math.Clamp(channels, 1, 2);
        _framesWritten = 0;

        var channelMask = _channels == 1 ? ChannelOut.Mono : ChannelOut.Stereo;
        var bufferBytes = _sampleRate * _channels * 4 / 5; // 200ms 的 float 缓冲
        _track = new AudioTrack(
            Android.Media.Stream.Music,
            _sampleRate,
            channelMask,
            Encoding.PcmFloat,
            Math.Max(bufferBytes, 4096),
            AudioTrackMode.Stream);
        _track.Play();
        IsRunning = true;
    }

    public void Write(ReadOnlySpan<float> interleaved)
    {
        var track = _track;
        if (track is null || interleaved.IsEmpty)
        {
            return;
        }

        var samples = interleaved.ToArray();
        var offset = 0;
        while (offset < samples.Length)
        {
            var written = track.Write(samples, offset, samples.Length - offset, WriteMode.Blocking);
            if (written <= 0)
            {
                break;
            }

            offset += written;
        }

        _framesWritten += samples.Length / Math.Max(1, _channels);
    }

    public void Pause()
    {
        try
        {
            _track?.Pause();
        }
        catch
        {
            // 忽略
        }
    }

    public void Resume()
    {
        try
        {
            _track?.Play();
        }
        catch
        {
            // 忽略
        }
    }

    public void Stop()
    {
        IsRunning = false;
        try
        {
            _track?.Pause();
            _track?.Flush();
            _track?.Release();
        }
        catch
        {
            // 忽略
        }

        _track?.Dispose();
        _track = null;
    }

    public void Dispose() => Stop();
}
