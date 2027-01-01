// Oboe 输出桥：给 C# 提供 open / write / close 三个动作，float 交错帧直推。
// 编译为 liboboe_bridge.so，C# 侧用 DllImport("oboe_bridge") 调。
#include <oboe/Oboe.h>
#include <cstdint>
#include <memory>

namespace {
std::shared_ptr<oboe::AudioStream> gStream;
long gFramesWritten = 0;
bool gPlaying = true;
}

extern "C" {

int anlg_oboe_version() { return 1; }

int anlg_oboe_open(int sampleRate, int channels, int framesPerBurst) {
    if (gStream) {
        return 0;
    }

    oboe::AudioStreamBuilder builder;
    builder.setDirection(oboe::Direction::Output)
           ->setFormat(oboe::AudioFormat::Float)
           ->setChannelCount(channels)
           ->setSampleRate(sampleRate)
           ->setFramesPerDataCallback(framesPerBurst)
           ->setPerformanceMode(oboe::PerformanceMode::LowLatency)
           ->setSharingMode(oboe::SharingMode::Exclusive);

    oboe::Result result = builder.openStream(gStream);
    if (result != oboe::Result::OK) {
        // 独占模式在部分机型上会被拒，退到共享模式再试一次
        builder.setSharingMode(oboe::SharingMode::Shared);
        result = builder.openStream(gStream);
    }

    if (result != oboe::Result::OK || !gStream) {
        gStream.reset();
        return static_cast<int>(result);
    }

    gStream->requestStart();
    gFramesWritten = 0;
    gPlaying = true;
    return 0;
}

// 阻塞写：缓冲满了就在这里等，解码线程自然降速，不会丢帧。
int anlg_oboe_write(const float* data, int frames) {
    if (!gStream) {
        return -1;
    }

    auto result = gStream->write(data, frames, 2000000000LL);
    if (!result) {
        return static_cast<int>(result.error());
    }

    gFramesWritten += frames;
    return result.value();
}

void anlg_oboe_set_playing(bool playing) {
    if (!gStream) {
        return;
    }

    if (playing) {
        gStream->requestStart();
    } else {
        gStream->requestPause();
    }
    gPlaying = playing;
}

void anlg_oboe_close() {
    if (!gStream) {
        return;
    }

    gStream->stop();
    gStream->close();
    gStream.reset();
    gFramesWritten = 0;
}

long anlg_oboe_frames_written() { return gFramesWritten; }

long anlg_oboe_frames_played() {
    return gStream ? static_cast<long>(gStream->getFramesRead()) : 0;
}

}
