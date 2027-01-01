cmake_minimum_required(VERSION 3.22)
project(anlg_oboe_bridge CXX)

set(CMAKE_CXX_STANDARD 17)

# Oboe 用 prefab 引入（Gradle 侧 com.google.oboe:oboe:1.9.0），
# 或者把 Oboe 源码放到 third_party/oboe 自行 add_subdirectory。
find_package(oboe REQUIRED CONFIG)

add_library(anlg_oboe_bridge SHARED oboe_bridge.cpp)
target_link_libraries(anlg_oboe_bridge oboe::oboe log)
