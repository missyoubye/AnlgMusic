using AnlgMusic.Core.Playback;

namespace AnlgMusic.App.Audio;

/// <summary>
/// 引擎工厂。NAudio 只覆盖 Windows，安卓/iOS 需要各自的解码器实现，
/// 所以这里按平台选，而不是硬绑一家。
/// </summary>
public static class AudioEngineFactory
{
    public static IAudioEngine Create()
    {
        if (OperatingSystem.IsWindows())
        {
            try
            {
                return new NAudioEngine();
            }
            catch
            {
                // 没有可用输出设备时直接退回模拟引擎，界面不至于打不开。
            }
        }

        return new SimulatedEngine();
    }
}
