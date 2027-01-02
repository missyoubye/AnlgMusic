# ANLG MUSIC

一台同时活在桌面、手机里的拟物黑胶播放器。木壳、黄铜盘沿、九寸唱臂、唱片资料柜，
材质沿用漆音（LacquerMusic）那套实拍素材；解码与输出是真的，不是动画。

和漆音是两个仓库：漆音是 Tauri + 前端，ANLG MUSIC 是 Avalonia + C#，单仓库多端。

## 下载体验

| 平台 | 包 | 说明 |
| --- | --- | --- |
| Windows x64 | [anlgmusic-win-x64.zip](https://github.com/missyoubye/AnlgMusic/releases/download/win-latest/anlgmusic-win-x64.zip) | 解压双击 `AnlgMusic.Desktop.exe`，自带三条示例音轨 |
| Android | [anlgmusic.apk](https://github.com/missyoubye/AnlgMusic/releases/download/android-latest/anlgmusic.apk) | 侧载安装，示例音轨打在包内，首次启动释放到私有目录 |

两个包都由 GitHub Actions 在每次推送 main 时重建，发布页分别是
[win-latest](https://github.com/missyoubye/AnlgMusic/releases/tag/win-latest) 与
[android-latest](https://github.com/missyoubye/AnlgMusic/releases/tag/android-latest)。

想听自己的歌：把 wav / mp3 放进 `%USERPROFILE%\Music\ANLG Music`，或设环境变量
`ANLGMUSIC_DIR` 指向任意目录，重启即扫描。

## 现在能跑什么

- 桌面端可编译运行，Avalonia 自绘整块拟物面板，三套皮肤（深胡桃 / 石墨黑 / 雪花砂）按 `T` 键切换。
- 左右分工：唱盘与唱臂占左半张脸，右半是控制台——二极管点阵屏（歌名、播放时间）、均衡旋钮、
  循环/随机/歌词三颗小圆钮、上一首/播放/下一首三键、进度条、喜欢/曲库/波形三颗圆钮、竖直音量推子。
  平板、手机各一套坐标。
- 播放列表从机身左侧横向抽出，入口是左上角圆形三横线按钮：左栏三层错位封套 + 专辑信息 + 四颗功能圆钮
  （检索 / 唱片柜 / 回到唱片 / 编辑），右栏是全量曲目；唱片柜在它之上摊开成一层层木隔板。
- 真解码真输出：WAV（8/16/24/32 位整数、float32/64、EXTENSIBLE）与 MP3 全部输出交错 float，
  位置来自输出端点的播放头，不再由定时器估算。
- 播放状态机、变更日志（oplog）、CRDT 曲库合并在 `AnlgMusic.Core` 里跑，界面只是它的投影。

## 技术栈

| 层 | 选型 |
|---|---|
| 外壳 | Avalonia 11.3 + .NET 8，单仓库多端 |
| 渲染 | Windows AngleEgl / X11 Vulkan / macOS Metal，逐级回退到软渲染 |
| 界面 | 单 Control 自绘（`DeckView`），1440×900 设计坐标 + 等比缩放 |
| 音频 | NAudio（Windows）/ Oboe 或 AudioTrack（Android）/ AVAudioEngine（iOS） |
| 数据 | oplog 为唯一真源，SQLite 落盘，LWW 合并 |

## 唱盘、唱臂与点阵屏

唱臂按真实九寸 S 形臂做：支点在盘心右后方 1.4 倍盘半径处，有效臂长 1.5 倍盘半径，
针尖由「支点为心、臂长为半径」与「盘心为心、沟槽为半径」两圆求交，取靠盘心一侧的解，
随播放进度从外圈（0.78 盘半径）走到标签边（0.42 盘半径）。臂管走一条 S 形贝塞尔，
横向偏移 ±0.08 盘半径，叠投影、暗底、中调、上亮、镜面高光、下沿暗线六层描边；配重是管尾圆柱加黄铜端盖，
轴承座带滚花与黄铜轴帽，唱头按 23° 偏角挂在臂前端，带两颗螺丝、黄铜指扣、悬臂与针尖。

歌名不走普通文字，走二极管点阵屏：琥珀描边外框、六层同色辉光、深色玻璃、一层细网格把文字切成点阵，
第一行「歌名 - 歌手」（超宽时慢慢走字），第二行居中「已播 / 总长」。

机身左上角是圆形三横线按钮；播放列表从机身左侧横向抽出，面板内返回键、`D` 键或点击面板外区域收起。

## 控制区

面板上的每一件都能按：旋钮换档、开关拨到位、推子直接拖。

| 控件 | 位置 | 行为 |
| --- | --- | --- |
| 四角外扩方钮 | 控制区顶部左 | 沉浸全屏，再按回普通窗口 |
| 三推杆方钮 | 控制区顶部右 | 展开 8 段均衡浮层（再按收起） |
| 均衡旋钮 | 控制区中部 | 点一下换一档：0 平直 / 1 清澈人声 / 2 现场 / 3 低音增强，右侧四颗灯标出当前档 |
| 循环圆钮 | 三颗小圆钮第一颗 | 单击在「关 → 列表循环 → 单曲循环」间轮转，钮下小字显示当前档，右上角小灯亮起 |
| 随机圆钮 | 第二颗 | 开着手动切歌与自然播完都跳着走 |
| 歌词圆钮 | 第三颗 | 打开后盘面环形区出一行歌词，读音频同目录的同名 `.lrc` |
| 喜欢 | 三颗大圆钮第一颗 | 收藏/取消，与标题旁的红心同一状态 |
| 曲库 | 第二颗 | 抽出播放列表（等于左上角三横线按钮） |
| 波形 | 第三颗 | 盘面下半圈画出最近五秒的电平起伏 |
| 音量推子 | 机壳右缘 | 竖直拖动，H / 75 / M / 25 / L 刻度，直接改引擎输出增益 |

均衡是真滤波：8 段 RBJ 峰值型双二阶串在解码线程里，增益变化只在档位或自定义取值变动时重算系数，
播放时每块只跑差分方程。实测（44100Hz 正弦，量稳态 RMS）：

| 档位 | 1kHz 实测 | 设计值 |
| --- | --- | --- |
| 0 平直 | 0.00 dB | 0 dB |
| 1 清澈人声 | +7.38 dB | 1k +5 dB（与 500Hz +4、2k +4 叠在一起） |
| 2 现场 | +0.54 dB | 1k 0 dB（2k +3 抬上来的部分） |
| 3 低音增强 | −0.99 dB | −1 dB |
| 3 低音增强 @62Hz | +8.61 dB | 62Hz +7 dB（与 125Hz +5 叠加） |

循环与随机在 `PlayerSession` 里：自然播完走 `Advance(natural:true)`，不循环就停在这一张；
单曲循环回到 0 秒重放；随机切歌排除当前这首。`G` 循环、`R` 随机、`F` 歌词、`E` 波形、`4` 均衡浮层。

## 目录

```
src/
  AnlgMusic.Core/      曲库、队列、播放状态、oplog、同步协议、平台接口、真解码
  AnlgMusic.App/       共享 UI（DeckView）、皮肤、材质、引擎工厂与 NAudio 输出
  AnlgMusic.Desktop/   桌面启动入口
  AnlgMusic.Android/   MainActivity、前台服务、MediaSession、Oboe/AudioTrack 输出
  AnlgMusic.iOS/       AppDelegate、Info.plist、AVAudioEngine 输出
tools/
  AnlgMusic.Capture/   无头截图器，出三套皮肤、播放列表、唱片柜与均衡浮层
  AnlgMusic.AudioProbe/ 解码自检，出帧数、峰值、定位误差
docs/                  截图与方案
```

## 跑起来

```bash
# 桌面
dotnet run --project src/AnlgMusic.Desktop

# 截图（不需要窗口系统）
dotnet run --project tools/AnlgMusic.Capture -- ./docs/screenshots

# 安卓出包
dotnet workload install android
dotnet publish src/AnlgMusic.Android -c Release -f net8.0-android34.0 -p:AndroidPackageFormat=apk
```

iOS 只能在 Mac 上出包：`dotnet publish src/AnlgMusic.iOS -c Release -r ios-arm64`，
`Info.plist` 已配 `UIBackgroundModes=audio`，签好证书即可上架。

## 还没做

iOS 工程尚未在真机编译过（需要 Mac + Xcode）；Oboe 原生桥需要在带 NDK 的环境里编一次
`liboboe_bridge.so`，没编时自动走 AudioTrack；Subsonic/WebDAV 音源、同步服务端、
唱片上的放射状歌词扇面（现在只出一行歌词）还没接。

## 音频链路

解码、引擎、输出三段分开，核心与界面都不出现平台判断。

| 层 | 位置 | 做什么 |
| --- | --- | --- |
| 解码 | `Core/Playback/Codec` | WAV 手写解析（PCM 8/16/24/32 位、float 32/64、WAVE_FORMAT_EXTENSIBLE），MP3 走 NLayer 纯托管解码，全部输出交错 float |
| 引擎 | `Core/Playback/PcmAudioEngine` | 解码线程按块读 PCM、压音量、过 8 段均衡（`EqChain`）、算三频段包络，推给输出端点；播放位置 = 已推帧数 − 端点缓冲帧数 |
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
