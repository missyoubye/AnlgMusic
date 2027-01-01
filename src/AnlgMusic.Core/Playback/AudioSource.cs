using AnlgMusic.Core.Playback.Codec;

namespace AnlgMusic.Core.Playback;

/// <summary>解码后的 PCM 源，统一成交错 float，输出端点拿到就能播。</summary>
public interface IAudioSource : IDisposable
{
    int SampleRate { get; }
    int Channels { get; }
    TimeSpan Duration { get; }
    long FramePosition { get; }

    /// <summary>读交错 float 样本，返回实际读到的样本数（不是帧数），0 表示放完了。</summary>
    int Read(float[] buffer, int offset, int count);

    void Seek(long frame);

    /// <summary>按扩展名挑解码器；不认识的返回 null，交给上层退回时钟推进。</summary>
    static IAudioSource? Open(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        var ext = Path.GetExtension(path).ToLowerInvariant();
        return ext switch
        {
            ".wav" or ".wave" => WavSource.Open(path),
            ".mp3" => Mp3Source.Open(path),
            _ => null
        };
    }

    /// <summary>这版能解的格式，界面上可以照这个提示用户。</summary>
    static readonly string[] SupportedExtensions = [".wav", ".mp3"];
}
