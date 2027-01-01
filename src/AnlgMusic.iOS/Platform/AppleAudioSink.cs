using System.Runtime.InteropServices;
using AVFoundation;
using AnlgMusic.Core.Playback;
using CoreMedia;

namespace AnlgMusic.iOS.Platform;

/// <summary>
/// iOS 输出端点：AVAudioEngine + AVAudioPlayerNode，按缓冲排期推送 float32 PCM。
/// 后台播放靠 AVAudioSession 的 Playback 类别与 Info.plist 的 UIBackgroundModes=audio，
/// 与安卓那边一样，核心代码只看到 IAudioSink。
/// </summary>
public sealed class AppleAudioSink : IAudioSink
{
    private AVAudioEngine? _engine;
    private AVAudioPlayerNode? _player;
    private AVAudioFormat? _format;
    private int _channels = 2;
    private long _bufferedFrames;
    private bool _sessionActive;

    public static AppleAudioSink? TryCreate()
    {
        try
        {
            var session = AVAudioSession.SharedInstance();
            session.SetCategory(AVAudioSessionCategory.Playback);
            return new AppleAudioSink();
        }
        catch
        {
            return null;
        }
    }

    public bool IsRunning { get; private set; }

    public long BufferedFrames => Interlocked.Read(ref _bufferedFrames);

    public void Start(int sampleRate, int channels)
    {
        Stop();
        _channels = Math.Clamp(channels, 1, 2);

        var session = AVAudioSession.SharedInstance();
        session.SetCategory(AVAudioSessionCategory.Playback);
        session.SetActive(true);
        _sessionActive = true;

        _format = new AVAudioFormat(AVAudioCommonFormat.Float32, sampleRate, (uint)_channels, false);
        _engine = new AVAudioEngine();
        _player = new AVAudioPlayerNode();
        _engine.AttachNode(_player);
        _engine.Connect(_player, _engine.MainMixerNode, _format);

        if (!_engine.StartAndReturnError(out var error))
        {
            throw new InvalidOperationException($"AVAudioEngine 启动失败：{error?.LocalizedDescription}");
        }

        _player.Play();
        Interlocked.Exchange(ref _bufferedFrames, 0);
        IsRunning = true;
    }

    public void Write(ReadOnlySpan<float> interleaved)
    {
        var player = _player;
        var format = _format;
        if (player is null || format is null || !IsRunning)
        {
            return;
        }

        var frames = (uint)(interleaved.Length / Math.Max(1, _channels));
        if (frames == 0)
        {
            return;
        }

        var buffer = new AVAudioPCMBuffer(format, frames);

        var data = buffer.FloatChannelData;
        if (data is null || data.Length == 0)
        {
            return;
        }

        // 交错格式：通道数据都在第一根指针里，长度 = 帧数 * 通道数
        unsafe
        {
            var destination = new Span<float>((void*)data[0], interleaved.Length);
            interleaved.CopyTo(destination);
        }

        buffer.FrameLength = frames;
        Interlocked.Add(ref _bufferedFrames, frames);
        player.ScheduleBuffer(buffer, () => Interlocked.Add(ref _bufferedFrames, -frames));
    }

    public void Pause()
    {
        _player?.Pause();
    }

    public void Resume()
    {
        _player?.Play();
    }

    public void Stop()
    {
        IsRunning = false;
        try
        {
            _player?.Stop();
            _engine?.Stop();
            _engine?.Dispose();
        }
        catch
        {
            // 忽略
        }

        _player = null;
        _engine = null;
        _format = null;
        Interlocked.Exchange(ref _bufferedFrames, 0);

        if (_sessionActive)
        {
            try
            {
                AVAudioSession.SharedInstance().SetActive(false);
            }
            catch
            {
                // 忽略
            }

            _sessionActive = false;
        }
    }

    public void Dispose() => Stop();
}
