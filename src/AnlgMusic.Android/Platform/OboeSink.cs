using System.Runtime.InteropServices;
using AnlgMusic.Core.Playback;

namespace AnlgMusic.Android.Platform;

/// <summary>
/// 安卓主输出端点：走 Oboe（AAudio / OpenSL ES 自适应），float 直出、低延迟模式优先。
/// 原生库 liboboe_bridge.so 由 native/ 目录用 NDK 编出来；库不在时 TryCreate 返回 null，
/// 上层自动退到 AudioTrackSink。
/// </summary>
public sealed class OboeSink : IAudioSink
{
    private const string Library = "oboe_bridge";

    private int _channels = 2;
    private int _sampleRate = 48000;
    private bool _opened;
    private float[] _staging = new float[8192];

    public static OboeSink? TryCreate()
    {
        if (!OperatingSystem.IsAndroid())
        {
            return null;
        }

        try
        {
            // 库没编进来会抛 DllNotFoundException，这里直接判定不可用
            return NativeVersion() > 0 ? new OboeSink() : null;
        }
        catch (DllNotFoundException)
        {
            return null;
        }
        catch (EntryPointNotFoundException)
        {
            return null;
        }
    }

    public bool IsRunning => _opened;

    public long BufferedFrames
    {
        get
        {
            if (!_opened)
            {
                return 0;
            }

            var written = NativeFramesWritten();
            var played = NativeFramesPlayed();
            return Math.Max(0, written - played);
        }
    }

    public void Start(int sampleRate, int channels)
    {
        Stop();
        _sampleRate = Math.Max(8000, sampleRate);
        _channels = Math.Clamp(channels, 1, 2);
        var burst = Math.Max(96, _sampleRate / 100 * 2);

        var result = NativeOpen(_sampleRate, _channels, burst);
        if (result != 0)
        {
            throw new InvalidOperationException($"Oboe 打开失败，返回 {result}");
        }

        _opened = true;
    }

    public void Write(ReadOnlySpan<float> interleaved)
    {
        if (!_opened)
        {
            return;
        }

        if (_staging.Length < interleaved.Length)
        {
            _staging = new float[interleaved.Length];
        }

        interleaved.CopyTo(_staging);
        NativeWrite(_staging, interleaved.Length / Math.Max(1, _channels));
    }

    public void Pause() => NativeSetPlaying(false);

    public void Resume() => NativeSetPlaying(true);

    public void Stop()
    {
        if (_opened)
        {
            NativeClose();
            _opened = false;
        }
    }

    public void Dispose() => Stop();

    [DllImport(Library, EntryPoint = "anlg_oboe_version")]
    private static extern int NativeVersion();

    [DllImport(Library, EntryPoint = "anlg_oboe_open")]
    private static extern int NativeOpen(int sampleRate, int channels, int framesPerBurst);

    [DllImport(Library, EntryPoint = "anlg_oboe_write")]
    private static extern int NativeWrite(float[] data, int frames);

    [DllImport(Library, EntryPoint = "anlg_oboe_set_playing")]
    private static extern void NativeSetPlaying(bool playing);

    [DllImport(Library, EntryPoint = "anlg_oboe_close")]
    private static extern void NativeClose();

    [DllImport(Library, EntryPoint = "anlg_oboe_frames_written")]
    private static extern long NativeFramesWritten();

    [DllImport(Library, EntryPoint = "anlg_oboe_frames_played")]
    private static extern long NativeFramesPlayed();
}
