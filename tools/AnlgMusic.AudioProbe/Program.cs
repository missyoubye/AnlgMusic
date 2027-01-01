using System.Diagnostics;
using AnlgMusic.Core.Playback;

using AnlgMusic.Core.Playback.Codec;
using AnlgMusic.Core;
using AnlgMusic.Core.Library;
// 音频链路自检：真文件 → 解码 → 引擎 → 端点，全程用实测数字说话。
// 用法：dotnet run --project tools/AnlgMusic.AudioProbe -- <文件或目录…>

var inputs = args.Length > 0 ? args.Where(File.Exists).ToArray() : Array.Empty<string>();

static double SeekError(string path, double seconds)
{
    using var direct = IAudioSource.Open(path);
    using var sequential = IAudioSource.Open(path);
    if (direct is null || sequential is null)
    {
        return -1;
    }

    var frame = (long)(seconds * direct.SampleRate);
    direct.Seek(frame);

    var skip = new float[4096];
    long walked = 0;
    while (walked < frame)
    {
        var want = (int)Math.Min(skip.Length, (frame - walked) * Math.Max(1, sequential.Channels));
        var read = sequential.Read(skip, 0, want);
        if (read <= 0)
        {
            return -1;
        }

        walked += read / Math.Max(1, sequential.Channels);
    }

    var left = new float[4000];
    var right = new float[4000];
    var a = direct.Read(left, 0, left.Length);
    var b = sequential.Read(right, 0, right.Length);
    var count = Math.Min(a, b);
    if (count <= 0)
    {
        return -1;
    }

    double diff = 0, energy = 0;
    for (var i = 0; i < count; i++)
    {
        diff += Math.Abs(left[i] - right[i]);
        energy += Math.Abs(right[i]);
    }

    return energy > 0 ? diff / energy : -1;
}
if (inputs.Length == 0)
{
    Console.WriteLine("没给可读文件，先按 0 退出");
    return;
}

Console.WriteLine($"{"文件",-26}{"采样率",8}{"声道",6}{"时长",9}{"解出帧数",10}{"解码耗时",10}{"峰值",8}{"RMS",8}");
Console.WriteLine(new string('-', 92));

foreach (var path in inputs)
{
    var watch = Stopwatch.StartNew();
    using var source = IAudioSource.Open(path);
    if (source is null)
    {
        Console.WriteLine($"{Path.GetFileName(path),-26}  打不开（格式不支持或文件损坏）");
        continue;
    }

    var buffer = new float[8192];
    long frames = 0;
    double peak = 0, sumSq = 0;
    int read;
    while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
    {
        for (var i = 0; i < read; i++)
        {
            var v = Math.Abs(buffer[i]);
            if (v > peak)
            {
                peak = v;
            }

            if (v > 0.5 && Environment.GetEnvironmentVariable("ANLG_RAW") == "1" && frames * 2 + i < 5_000_000)
            {
                Console.WriteLine($"  大样本 idx={frames * 2 + i} v={v:0.000}");
            }

            sumSq += v * v;
        }

        frames += read / Math.Max(1, source.Channels);
    }

    watch.Stop();
    var rms = frames > 0 ? Math.Sqrt(sumSq / (frames * Math.Max(1, source.Channels))) : 0;
    Console.WriteLine(
        $"{Path.GetFileName(path),-26}{source.SampleRate,8}{source.Channels,6}{source.Duration.TotalSeconds,8:0.00}s" +
        $"{frames,10}{watch.ElapsedMilliseconds,8}ms{peak,8:0.00}{rms,8:0.000}");
}

// 再走一遍真引擎：用不出声端点跑 1.2 秒，看位置与三频段电平是不是真在动
var first = inputs[0];
using var sink = new HeadlessSink();
using var engine = new PcmAudioEngine(sink);
engine.Load(first, TimeSpan.Zero);
Console.WriteLine();
Console.WriteLine($"引擎接管：{Path.GetFileName(first)} → {(engine.HasSource ? "真解码" : "时钟退避")}");
engine.Play();
var started = Stopwatch.StartNew();
var samples = new List<string>();
while (started.Elapsed < TimeSpan.FromSeconds(1.2))
{
    Thread.Sleep(300);
    samples.Add($"t={engine.Position.TotalSeconds:0.00}s 电平 {engine.Level(0):0.00}/{engine.Level(1):0.00}/{engine.Level(2):0.00}/{engine.Level(3):0.00}");
}

foreach (var line in samples)
{
    Console.WriteLine("  " + line);
}

engine.Pause();
var pausedAt = engine.Position;
Thread.Sleep(300);
Console.WriteLine($"  暂停后位置冻结：{pausedAt.TotalSeconds:0.00}s → {engine.Position.TotalSeconds:0.00}s");

engine.Seek(TimeSpan.FromSeconds(2));
engine.Play();
Thread.Sleep(300);
Console.WriteLine($"  定位到 2.00s 后继续播放：{engine.Position.TotalSeconds:0.00}s");

// 定位精度：从 1.5s 处定位 vs 从头顺序读到 1.5s，比较后续样本的相对误差
Console.WriteLine();
Console.WriteLine("定位精度（相对误差，越小越好）：");
foreach (var path in inputs)
{
    var error = SeekError(path, 1.5);
    Console.WriteLine($"  {Path.GetFileName(path),-24}{(error < 0 ? "不支持定位" : error.ToString("0.0000"))}");
}

// 自然播完：定位到结尾，看是否自动下一首
if (inputs.Length > 0)
{
    using var autoSink = new HeadlessSink();
    using var autoEngine = new PcmAudioEngine(autoSink);
    var two = inputs.Take(2).ToArray();
    using var autoSession = new PlayerSession("probe-auto", autoEngine,
        two.Select(Path.GetFileName).Select((name, i) => new AnlgMusic.Core.Models.Track(
            $"auto-{i}", Path.GetFileNameWithoutExtension(name), "probe", "probe",
            (int)(IAudioSource.Open(two[i])?.Duration.TotalMilliseconds ?? 3000), null, two[i])));
    autoSession.Select(0, autoPlay: true);
    autoSession.Engine.Seek(TimeSpan.FromSeconds(2.9));
    autoSession.Engine.Play();
    Thread.Sleep(900);
    Console.WriteLine();
    Console.WriteLine($"播完自动下一首：当前 {autoSession.Current?.Title}（索引 {autoSession.CurrentIndex}），播放中 {autoSession.IsPlaying}");
}

// 会话级：本地目录 → 曲库 → 选中 → 播放，走的是和桌面完全一样的路径
var folder = args.FirstOrDefault(a => Directory.Exists(a));
if (folder is not null)
{
    var scanner = new FolderScanner(folder);
    var tracks = scanner.Enumerate().ToArray();
    Console.WriteLine();
    Console.WriteLine($"目录曲库：{scanner.DisplayName} 扫到 {tracks.Length} 首");

    foreach (var t in tracks.Take(2))
    {
        Console.WriteLine($"  · {t.Title} | {t.DurationMs}ms | {t.SourceId}");
    }

    using var sessionSink = new HeadlessSink();
    using var session = new PlayerSession("probe", new PcmAudioEngine(sessionSink), tracks);
    Console.WriteLine($"  会话曲库条数：{session.Library.Playlist.Count}");
    session.Select(0, autoPlay: true);
    Thread.Sleep(600);
    Console.WriteLine($"  当前曲目：{session.Current?.Title} ({session.Current?.Artist}) " +
                      $"时长 {session.Duration.TotalSeconds:0.0}s 位置 {session.Position.TotalSeconds:0.0}s 播放中 {session.IsPlaying}");
    session.Next();
    Thread.Sleep(300);
    Console.WriteLine($"  下一首：{session.Current?.Title} 位置 {session.Position.TotalSeconds:0.0}s 播放中 {session.IsPlaying}");
}
