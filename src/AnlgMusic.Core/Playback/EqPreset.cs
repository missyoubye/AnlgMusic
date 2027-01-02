namespace AnlgMusic.Core.Playback;

/// <summary>一档均衡预设：8 段中心频率的增益，单位 dB。</summary>
public sealed record EqPreset(string Key, string Name, double[] Gains)
{
    public double[] Copy() => (double[])Gains.Clone();
}

/// <summary>
/// 8 段图示均衡的档位表：面板旋钮的 0..3 四档对上这里的前四档。
/// 频率取自 LacquerMusic 的同一套分段，两边的听感保持一致。
/// </summary>
public static class EqLibrary
{
    public static readonly double[] Bands = { 62, 125, 250, 500, 1000, 2000, 4000, 8000 };

    public static readonly EqPreset[] Presets =
    {
        new("flat", "平直", new double[] { 0, 0, 0, 0, 0, 0, 0, 0 }),
        new("vocal", "清澈人声", new double[] { -3, -1, 1, 4, 5, 4, 1, -2 }),
        new("live", "现场", new double[] { 3, 2, 0, -1, 0, 2, 3, 4 }),
        new("bass", "低音增强", new double[] { 7, 5, 3, 0, -1, -1, 0, 1 })
    };

    public static int Slots => Presets.Length;

    public static EqPreset At(int slot) => Presets[Math.Clamp(slot, 0, Presets.Length - 1)];

    public static bool IsFlat(IReadOnlyList<double> gains)
    {
        for (var i = 0; i < gains.Count; i++)
        {
            if (Math.Abs(gains[i]) > 0.05)
            {
                return false;
            }
        }

        return true;
    }
}
