using NLayer;

namespace AnlgMusic.Core.Playback.Codec;

/// <summary>
/// MP3 解码走 NLayer（纯托管 MPEG-1/2 Layer III），不依赖任何原生库，
/// 安卓、iOS、桌面同一份代码，AOT 裁剪下也没有反射依赖。
/// </summary>
public sealed class Mp3Source : IAudioSource
{
    private readonly MpegFile _file;
    private readonly long _totalFrames;

    private Mp3Source(MpegFile file)
    {
        _file = file;
        var rate = Math.Max(1, file.SampleRate);
        _totalFrames = (long)Math.Round(file.Duration.TotalSeconds * rate);
        Duration = file.Duration;
    }

    public int SampleRate => _file.SampleRate;
    public int Channels => _file.Channels;
    public TimeSpan Duration { get; }
    public long FramePosition => (long)Math.Round(_file.Time.TotalSeconds * Math.Max(1, SampleRate));

    public static Mp3Source? Open(string path)
    {
        try
        {
            var file = new MpegFile(path);
            return new Mp3Source(file);
        }
        catch
        {
            return null;
        }
    }

    public int Read(float[] buffer, int offset, int count)
    {
        try
        {
            return _file.ReadSamples(buffer, offset, count);
        }
        catch
        {
            return 0;
        }
    }

    public void Seek(long frame) => _file.Time = TimeSpan.FromSeconds(frame / (double)Math.Max(1, SampleRate));

    public void Dispose() => _file.Dispose();
}
