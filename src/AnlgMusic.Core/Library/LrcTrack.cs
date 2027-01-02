using System.Globalization;

namespace AnlgMusic.Core.Library;

/// <summary>
/// 一条 LRC 歌词：与音频同名的 .lrc 就地读取，不联网、不建索引。
/// 面板上的「歌词」开关打开后，取当前位置最近的一行显示。
/// </summary>
public sealed class LrcTrack
{
    private readonly List<(TimeSpan At, string Text)> _lines = new();

    public bool HasLines => _lines.Count > 0;

    public string SourcePath { get; private init; } = "";

    public static LrcTrack? Load(string? audioPath)
    {
        if (string.IsNullOrWhiteSpace(audioPath))
        {
            return null;
        }

        string lrc;
        try
        {
            var guess = Path.ChangeExtension(audioPath, ".lrc");
            if (!File.Exists(guess))
            {
                var upper = Path.ChangeExtension(audioPath, ".LRC");
                if (!File.Exists(upper))
                {
                    return null;
                }

                guess = upper;
            }

            lrc = File.ReadAllText(guess);
            return Parse(lrc, guess);
        }
        catch
        {
            return null;
        }
    }

    public static LrcTrack Parse(string text, string sourcePath = "")
    {
        var track = new LrcTrack { SourcePath = sourcePath };
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] != '[')
            {
                continue;
            }

            var stamps = new List<TimeSpan>();
            var cursor = 0;
            while (cursor < line.Length && line[cursor] == '[')
            {
                var close = line.IndexOf(']', cursor);
                if (close < 0)
                {
                    break;
                }

                var body = line.Substring(cursor + 1, close - cursor - 1);
                if (TryParseStamp(body, out var at))
                {
                    stamps.Add(at);
                }

                cursor = close + 1;
            }

            if (stamps.Count == 0 || cursor >= line.Length)
            {
                continue;
            }

            var content = line[cursor..].Trim();
            if (content.Length == 0)
            {
                continue;
            }

            foreach (var at in stamps)
            {
                track._lines.Add((at, content));
            }
        }

        track._lines.Sort((a, b) => a.At.CompareTo(b.At));
        return track;
    }

    /// <summary>取当前位置正在唱的那一行；还没到第一行时给第一行。</summary>
    public string? LineAt(TimeSpan position)
    {
        if (_lines.Count == 0)
        {
            return null;
        }

        var index = -1;
        for (var i = 0; i < _lines.Count; i++)
        {
            if (_lines[i].At <= position)
            {
                index = i;
            }
            else
            {
                break;
            }
        }

        return _lines[Math.Max(0, index)].Text;
    }

    private static bool TryParseStamp(string body, out TimeSpan at)
    {
        at = TimeSpan.Zero;
        var colon = body.IndexOf(':');
        if (colon <= 0)
        {
            return false;
        }

        if (!int.TryParse(body[..colon], NumberStyles.Integer, CultureInfo.InvariantCulture, out var minutes))
        {
            return false;
        }

        var rest = body[(colon + 1)..];
        var dot = rest.IndexOfAny(new[] { '.', ':' });
        string secondsPart;
        string fractionPart;
        if (dot < 0)
        {
            secondsPart = rest;
            fractionPart = "0";
        }
        else
        {
            secondsPart = rest[..dot];
            fractionPart = rest[(dot + 1)..];
        }

        if (!int.TryParse(secondsPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds))
        {
            return false;
        }

        if (!int.TryParse(fractionPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out var fraction))
        {
            fraction = 0;
        }

        var ms = fractionPart.Length switch
        {
            1 => fraction * 100,
            2 => fraction * 10,
            3 => fraction,
            _ => 0
        };

        at = TimeSpan.FromSeconds(minutes * 60 + seconds) + TimeSpan.FromMilliseconds(ms);
        return true;
    }
}
