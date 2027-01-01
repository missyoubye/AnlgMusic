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

曲库右下沿挂一段黄铜拉手「唱片抽屉」，点一下把木托盘抽出来，里面排四张唱片封套，选中即切曲并自动收抽屉。键盘 D 键同样可以开合。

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
