# ANLG MUSIC · ANLG MUSIC

一台同时存在于桌面、手机和浏览器里的拟物音乐播放器。形态是一台开盘录音机：木壳、铝面板、两个走带的卷盘、一块指针 VU 表。

和漆音（LacquerMusic）没有关系——不同仓库、不同形态、不同技术栈。漆音走黑胶路线，ANLG MUSIC走带式介质路线。

## 现在能跑什么

- 桌面端可编译运行，界面是 Avalonia 自绘的整块拟物面板，三套皮肤（深胡桃 / 石墨黑 / 雪花砂）按 `T` 键或改 `DeckView.Skin` 切换。
- 交互已连通：传输键、曲库点选、进度拖动、红心收藏、键盘（空格 / 左右 / 上下）。
- 播放状态机、变更日志（oplog）、CRDT 曲库合并都在 `Engrave.Core` 里跑，界面只是它的投影。
- 音频引擎有两套实现：Windows 上的 NAudio，以及其他平台的模拟引擎；接口一致，接真解码器时不用改上层。
- 无头截图器 `tools/Engrave.Capture` 用 Avalonia 自己的 Skia 渲染管线出图，不依赖窗口系统，CI 里能跑。

## 技术栈

| 层 | 选型 |
|---|---|
| 外壳 | Avalonia 11.3 + .NET 8 |
| 渲染 | Windows AngleEgl / X11 Vulkan / macOS Metal，逐级回退到软渲染 |
| 界面 | 单 Control 自绘（`DeckView`），固定 1440×900 设计坐标 + Viewbox 等比缩放 |
| 音频 | NAudio（Windows）/ 平台原生（Android、iOS）/ 模拟引擎（开发期） |
| 数据 | oplog 为唯一真源，SQLite 落盘，LWW 合并 |
| 同步 | 自建 `sync-server`，AES-GCM 信封，服务端只见密文 |


## 唱盘与唱片抽屉

唱臂按九寸臂的比例布置：支点在盘心右后方 1.4 倍盘半径处，臂长 0.98 倍盘半径，针尖由两圆求交落在唱片沟槽上，随播放进度从外圈（0.78 盘半径）走到标签边（0.42 盘半径）。臂管由深灰底层、金属中调、偏上高光和下沿暗线四道叠成，配重、轴承座（带滚花与黄铜轴帽）、唱头壳、唱针各自独立绘制。

机身左上角是一枚圆形三横线按钮；抽屉从机身左侧横向抽出，由返回键或点击面板外区域收起

## 目录

```
src/
  Engrave.Core/      曲库、队列、播放状态、oplog、同步协议、平台接口
  Engrave.App/       共享 UI（DeckView）、皮肤、音频引擎
  Engrave.Desktop/   桌面启动入口
  Engrave.Android/   MainActivity + 前台服务 + MediaSession
  Engrave.iOS/       AppDelegate + Info.plist（后台音频）
  Engrave.Browser/   WebAssembly 入口
tools/
  Engrave.Capture/   无头截图器
docs/               方案、截图
```

## 跑起来

```bash
# 桌面
dotnet run --project src/Engrave.Desktop

# 三套皮肤截图
dotnet run --project tools/Engrave.Capture -- ./docs/screenshots
```

移动端需要先装工作负载，并且 iOS 只能在 Mac 上出包：

```bash
dotnet workload install android wasm-tools
dotnet publish src/Engrave.Android -c Release -r android-arm64
dotnet publish src/Engrave.Browser  -c Release
```

## 还没做

真解码与音频输出（Android 侧用 Oboe、iOS 侧用 AVAudioEngine）、Subsonic/WebDAV 音源、同步服务端、设备配对界面、以及跨端接管的手势。

## 音频链路

解码、引擎、输出三段分开，核心与界面都不出现平台判断。

| 层 | 位置 | 做什么 |
| --- | --- | --- |
| 解码 | `Core/Playback/Codec` | WAV 手写解析（PCM 8/16/24/32 位、float 32/64、WAVE_FORMAT_EXTENSIBLE），MP3 走 NLayer 纯托管解码，全部输出交错 float |
| 引擎 | `Core/Playback/PcmAudioEngine` | 解码线程按块读 PCM、压音量、算三频段包络，推给输出端点；播放位置 = 已推帧数 − 端点缓冲帧数 |
| 输出 | `IAudioSink` 各端实现 | Windows 用 NAudio（`WaveOutEvent` + 阻塞式环形缓冲），安卓优先 Oboe 原生桥、缺库时退 `AudioTrack`，iOS 用 `AVAudioEngine` + `AVAudioPlayerNode` |

播放位置不再由定时器估算。暂停时位置定住，定位后先冲刷端点缓冲再重新填。

本地曲库默认读 `ANLGMUSIC_DIR`，没有该变量时读 `~/Music/ANLG Music`，扫 wav / mp3 并取真实时长；目录为空才回落到示例曲库（出图与界面演示用）。

安卓的 Oboe 是原生层，`src/AnlgMusic.Android/native/` 里给了 `oboe_bridge.cpp` 与 CMake 工程，构建步骤见该目录 README。没编原生库时自动走 `AudioTrackSink`，功能一致、延迟略高。

音频链路自检：

```bash
dotnet run --project tools/AnlgMusic.AudioProbe -- /path/to/song.wav /path/to/folder
```

会打印采样率、声道、时长、解出帧数、解码耗时、峰值与 RMS，再用不出声的端点跑一遍引擎，验证进度推进、暂停冻结、定位。

实测（44100Hz 立体声正弦，ffmpeg 生成）：

| 文件 | 采样率 | 声道 | 时长 | 解出帧数 | 解码耗时 | 峰值 |
| --- | --- | --- | --- | --- | --- | --- |
| 16bit WAV | 44100 | 2 | 6.00s | 264600 | 14ms | 0.09 |
| 24bit WAV | 44100 | 2 | 5.00s | 220500 | 14ms | 0.09 |
| MP3 192k | 48000 | 2 | 5.00s | 240000 | 170ms | 0.09 |
| 单声道 float WAV | 22050 | 1 | 4.00s | 88200 | 2ms | 0.12 |

解出帧数与时长完全对得上，峰值与 ffmpeg 的 volumedetect 一致（−21.1 dB ≈ 0.088）。

格式与定位的一致性检查（同一批用 ffmpeg 生成的样本，基准取 volumedetect）：

| 用例 | 解出帧数 | 峰值 | ffmpeg 基准 | 定位相对误差（1.5s） |
| --- | --- | --- | --- | --- |
| PCM u8 | 132300 / 3.00s | 0.09 | −20.6 dB | 0.0000 |
| PCM s16 | 132300 / 3.00s | 0.09 | −21.1 dB | 0.0000 |
| PCM s24 | 132300 / 3.00s | 0.09 | −21.1 dB | 0.0000 |
| PCM s32 | 132300 / 3.00s | 0.09 | −21.1 dB | 0.0000 |
| float32 | 132300 / 3.00s | 0.09 | −21.1 dB | 0.0000 |
| float64 | 132300 / 3.00s | 0.09 | −21.1 dB | 0.0000 |
| 96kHz 单声道 | 288000 / 3.00s | 0.12 | −18.1 dB | 0.0000 |
| MP3 320k | 132300 / 3.00s | 0.09 | −21.1 dB | 0.0000 |
| MP3 64k 22kHz 单声道 | 66150 / 3.00s | 0.12 | −18.5 dB | 0.0000 |
| MP3 60 秒长文件 | 2646000 / 60.00s | 0.09 | −21.3 dB | 0.0000 |

自然播完后自动切下一首也已验证：定位到结尾播放，索引从 0 跳到 1 且保持播放。
