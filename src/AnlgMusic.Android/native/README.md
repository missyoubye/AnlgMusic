# liboboe_bridge.so 构建

Oboe 不属于 .NET Android 的默认工具链，所以这层原生桥需要单独用 NDK 编一次，产物丢回
`native/libs/<abi>/`，csproj 会自动把它打进 APK。库不在时，`OboeSink.TryCreate()` 返回 null，
`MainActivity` 里的注册会自动退到 `AudioTrackSink`（同样是 float 直出，只是延迟略高）。

## 步骤

```bash
# 1. 拿 Oboe（prefab 需要 AAR，或把源码放 third_party/oboe 后改 CMakeLists 用 add_subdirectory）
mvn install:install-file -Dfile=oboe-1.9.0.aar ... # 或者从 Maven 拿 com.google.oboe:oboe:1.9.0

# 2. 用 NDK 编 arm64（如还要 32 位就换 ANDROID_ABI）
cmake -S . -B build/arm64 \
      -DANDROID_ABI=arm64-v8a \
      -DANDROID_PLATFORM=android-24 \
      -DCMAKE_TOOLCHAIN_FILE=$ANDROID_NDK/build/cmake/android.toolchain.cmake \
      -DCMAKE_FIND_ROOT_PATH=$PWD/../oboe_prefab
cmake --build build/arm64 -j

# 3. 放回工程
mkdir -p libs/arm64-v8a && cp build/arm64/libanlg_oboe_bridge.so libs/arm64-v8a/
```

## 说明

- 音频格式固定 `oboe::AudioFormat::Float`，与 C# 侧 `IAudioSink.Write` 的交错 float 帧一致，
  中间不做任何格式转换。
- 打开时先试 `Exclusive + LowLatency`，被拒再退 `Shared`，这两步失败才返回错误码给 C#，
  C# 那边接不住就退回 `AudioTrackSink`。
- `anlg_oboe_write` 是阻塞写：硬件缓冲满时解码线程会等，所以不会丢帧，也不会撑爆内存。
