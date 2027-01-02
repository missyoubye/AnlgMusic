namespace AnlgMusic.Core.Playback;

/// <summary>
/// RBJ 峰值型（peaking EQ）双二阶一节的实现。
/// 系数按采样率与目标频率重算，处理时只跑一条差分方程，托管侧足够快。
/// </summary>
public sealed class PeakingBiquad
{
    private double _b0 = 1, _b1, _b2, _a1, _a2;
    private double _x1, _x2, _y1, _y2;

    public bool Bypass { get; set; } = true;

    public void Configure(double rate, double freq, double gainDb, double q = 1.05)
    {
        if (Math.Abs(gainDb) < 0.05 || rate <= 0 || freq <= 10 || freq >= rate * 0.45)
        {
            Bypass = true;
            return;
        }

        var a = Math.Pow(10, gainDb / 40.0);
        var w0 = 2 * Math.PI * freq / rate;
        var cos = Math.Cos(w0);
        var alpha = Math.Sin(w0) / (2 * q);
        var a0 = 1 + alpha / a;

        _b0 = (1 + alpha * a) / a0;
        _b1 = -2 * cos / a0;
        _b2 = (1 - alpha * a) / a0;
        _a1 = -2 * cos / a0;
        _a2 = (1 - alpha / a) / a0;
        Bypass = false;
    }

    public void Reset()
    {
        _x1 = _x2 = _y1 = _y2 = 0;
    }

    public float Process(float x)
    {
        if (Bypass)
        {
            return x;
        }

        var y = _b0 * x + _b1 * _x1 + _b2 * _x2 - _a1 * _y1 - _a2 * _y2;
        _x2 = _x1;
        _x1 = x;
        _y2 = _y1;
        _y1 = y;
        return (float)y;
    }
}

/// <summary>
/// 一条 8 段串联网。每声道独立一套状态，混着算会让声场糊掉。
/// 增益或采样率变了才重算系数，稳定播放时每块只做乘法。
/// </summary>
public sealed class EqChain
{
    private readonly PeakingBiquad[][] _sections;

    private int _channels;
    private int _rate;
    private int _version = -1;

    public EqChain(int maxChannels = 2, int bands = 8)
    {
        _sections = new PeakingBiquad[Math.Max(1, maxChannels)][];
        for (var ch = 0; ch < _sections.Length; ch++)
        {
            _sections[ch] = new PeakingBiquad[Math.Max(1, bands)];
            for (var i = 0; i < _sections[ch].Length; i++)
            {
                _sections[ch][i] = new PeakingBiquad();
            }
        }
    }

    public bool Active { get; private set; }

    public void Configure(int rate, int channels, double[] gainsDb, int version)
    {
        channels = Math.Clamp(channels, 1, _sections.Length);
        var bands = Math.Min(gainsDb.Length, _sections[0].Length);
        var active = !EqLibrary.IsFlat(gainsDb);

        if (version == _version && rate == _rate && channels == _channels)
        {
            return;
        }

        _version = version;
        _rate = rate;
        _channels = channels;
        Active = active;

        for (var ch = 0; ch < channels; ch++)
        {
            for (var i = 0; i < bands; i++)
            {
                var section = _sections[ch][i];
                if (active)
                {
                    section.Configure(rate, EqLibrary.Bands[i], gainsDb[i]);
                }
                else
                {
                    section.Bypass = true;
                }

                section.Reset();
            }
        }
    }

    public void Process(float[] buffer, int count, int channels)
    {
        if (!Active)
        {
            return;
        }

        channels = Math.Clamp(channels, 1, _sections.Length);
        var frames = count / channels;
        for (var f = 0; f < frames; f++)
        {
            var baseIndex = f * channels;
            for (var ch = 0; ch < channels; ch++)
            {
                var sections = _sections[ch];
                var value = buffer[baseIndex + ch];
                for (var i = 0; i < sections.Length; i++)
                {
                    value = sections[i].Process(value);
                }

                buffer[baseIndex + ch] = value;
            }
        }
    }
}
