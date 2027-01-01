using System.Buffers.Binary;

namespace AnlgMusic.Core.Playback.Codec;

/// <summary>
/// 手写 WAV 解析：PCM 8/16/24/32 位与 IEEE float 32/64 位，含 WAVE_FORMAT_EXTENSIBLE。
/// 只做解码与定位，不碰系统 API，安卓/iOS/桌面同一份实现。
/// </summary>
public sealed class WavSource : IAudioSource
{
    private readonly FileStream _stream;
    private readonly long _dataStart;
    private readonly long _dataBytes;
    private readonly int _format;
    private readonly int _blockAlign;
    private readonly int _bitsPerSample;
    private readonly byte[] _pending = new byte[16];
    private int _leftover;

    private WavSource(FileStream stream, int sampleRate, int channels, int format, int bitsPerSample,
        int blockAlign, long dataStart, long dataBytes)
    {
        _stream = stream;
        SampleRate = sampleRate;
        Channels = channels;
        _format = format;
        _bitsPerSample = bitsPerSample;
        _blockAlign = blockAlign;
        _dataStart = dataStart;
        _dataBytes = dataBytes;

        var frames = blockAlign > 0 ? dataBytes / blockAlign : 0;
        Duration = TimeSpan.FromSeconds(SampleRate > 0 ? frames / (double)SampleRate : 0);
    }

    public int SampleRate { get; }
    public int Channels { get; }
    public TimeSpan Duration { get; }
    public long FramePosition => _blockAlign > 0 ? Math.Max(0, (_stream.Position - _dataStart) / _blockAlign) : 0;

    public static WavSource? Open(string path)
    {
        try
        {
            var stream = File.OpenRead(path);
            var header = new byte[12];
            if (stream.Read(header, 0, 12) != 12 ||
                !header.AsSpan(0, 4).SequenceEqual("RIFF"u8) ||
                !header.AsSpan(8, 4).SequenceEqual("WAVE"u8))
            {
                stream.Dispose();
                return null;
            }

            var chunk = new byte[8];
            var scratch = new byte[64];
            int sampleRate = 0, channels = 0, format = 0, bits = 0, blockAlign = 0;
            long dataStart = -1, dataBytes = 0;

            while (stream.Position + 8 <= stream.Length)
            {
                if (stream.Read(chunk, 0, 8) != 8)
                {
                    break;
                }

                var id = chunk.AsSpan(0, 4);
                var size = BinaryPrimitives.ReadUInt32LittleEndian(chunk.AsSpan(4, 4));
                var next = stream.Position + size + (size % 2);

                if (id.SequenceEqual("fmt "u8))
                {
                    var read = (int)Math.Min(size, (uint)scratch.Length);
                    stream.ReadExactly(scratch, 0, read);
                    format = BinaryPrimitives.ReadUInt16LittleEndian(scratch.AsSpan(0, 2));
                    channels = BinaryPrimitives.ReadUInt16LittleEndian(scratch.AsSpan(2, 2));
                    sampleRate = (int)BinaryPrimitives.ReadUInt32LittleEndian(scratch.AsSpan(4, 4));
                    blockAlign = BinaryPrimitives.ReadUInt16LittleEndian(scratch.AsSpan(12, 2));
                    bits = BinaryPrimitives.ReadUInt16LittleEndian(scratch.AsSpan(14, 2));

                    // EXTENSIBLE：真正的编码在 SubFormat 的头两个字节里
                    if (format == 0xFFFE && read >= 26)
                    {
                        format = BinaryPrimitives.ReadUInt16LittleEndian(scratch.AsSpan(24, 2));
                    }
                }
                else if (id.SequenceEqual("data"u8))
                {
                    dataStart = stream.Position;
                    dataBytes = size == 0 || size == uint.MaxValue ? stream.Length - dataStart : size;
                    if (sampleRate > 0)
                    {
                        break;
                    }
                }

                stream.Position = Math.Min(next, stream.Length);
            }

            if (dataStart < 0 || sampleRate <= 0 || channels <= 0 || blockAlign <= 0)
            {
                stream.Dispose();
                return null;
            }

            stream.Position = dataStart;
            return new WavSource(stream, sampleRate, channels, format, bits, blockAlign, dataStart, dataBytes);
        }
        catch
        {
            return null;
        }
    }

    public int Read(float[] buffer, int offset, int count)
    {
        if (count <= 0)
        {
            return 0;
        }

        var bps = Math.Max(1, _blockAlign / Math.Max(1, Channels));
        var want = Math.Min(count, 8192) * bps;
        var bytes = new byte[want + _blockAlign];
        var total = 0;

        // 上一次读剩下的半帧先接上
        if (_leftover > 0)
        {
            Array.Copy(_pending, 0, bytes, 0, _leftover);
            total = _leftover;
            _leftover = 0;
        }

        while (total < want)
        {
            var remaining = _dataStart + _dataBytes - _stream.Position;
            if (remaining <= 0)
            {
                break;
            }

            var take = (int)Math.Min(remaining, bytes.Length - total);
            var got = _stream.Read(bytes, total, take);
            if (got <= 0)
            {
                break;
            }

            total += got;
        }

        // 只按整帧交给解码，尾巴留到下次，避免半个样本把后面全部读歪
        var limitFrames = count / Math.Max(1, Channels);
        var usable = Math.Min(total, limitFrames * _blockAlign);
        usable -= usable % _blockAlign;
        _leftover = total - usable;
        if (_leftover > 0)
        {
            Array.Copy(bytes, usable, _pending, 0, _leftover);
        }

        return usable > 0 ? Convert(bytes, usable, buffer, offset) : 0;
    }

    private int Convert(byte[] bytes, int length, float[] target, int offset)
    {
        var bps = _bitsPerSample / 8;
        var samples = bps > 0 ? length / bps : 0;
        var isFloat = _format == 3;

        for (var i = 0; i < samples && offset + i < target.Length; i++)
        {
            var span = bytes.AsSpan(i * bps, bps);
            target[offset + i] = (isFloat, bps) switch
            {
                (true, 4) => BinaryPrimitives.ReadSingleLittleEndian(span),
                (true, 8) => (float)BinaryPrimitives.ReadDoubleLittleEndian(span),
                (_, 1) => (span[0] - 128) / 128f,
                (_, 2) => BinaryPrimitives.ReadInt16LittleEndian(span) / 32768f,
                // 24 位要按有符号整数还原：高字节带符号位时整段减 2^24 才是负值
                (_, 3) => ((span[0] | (span[1] << 8) | (span[2] << 16)) / 8388608f) -
                          (span[2] >= 0x80 ? 2f : 0f),
                (_, 4) => BinaryPrimitives.ReadInt32LittleEndian(span) / 2147483648f,
                _ => 0f
            };
        }

        return samples;
    }

    public void Seek(long frame)
    {
        _leftover = 0;
        var target = _dataStart + Math.Max(0, frame) * _blockAlign;
        _stream.Position = Math.Min(target, _dataStart + _dataBytes);
    }

    public void Dispose() => _stream.Dispose();
}
