using AnlgMusic.Core.Playback;

namespace AnlgMusic.App.Audio;

/// <summary>
/// 引擎工厂。输出端点由各端先注册（安卓 Oboe/AudioTrack、iOS AVAudioEngine、
/// Windows NAudio），这里只挑第一个可用的，挑不到就退回时钟推进。
/// </summary>
public static class AudioEngineFactory
{
    public static IAudioEngine Create()
    {
        var sink = AudioSinks.TryCreate();
        if (sink is null && NAudioSink.IsAvailable)
        {
            sink = new NAudioSink();
        }

        if (sink is not null)
        {
            return new PcmAudioEngine(sink);
        }

        return new SimulatedEngine();
    }
}
