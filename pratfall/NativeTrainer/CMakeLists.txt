cmake_minimum_required(VERSION 3.20)
project(NativeTrainer VERSION 1.0.0 LANGUAGES C CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# ===== Use already-cloned deps from build/_deps =====
set(minhook_SOURCE_DIR "${CMAKE_BINARY_DIR}/_deps/minhook-src")
set(imgui_SOURCE_DIR   "${CMAKE_BINARY_DIR}/_deps/imgui-src")

# ===== ImGui Source Files (DX11 backend, not Vulkan) =====
set(IMGUI_SOURCES
    ${imgui_SOURCE_DIR}/imgui.cpp
    ${imgui_SOURCE_DIR}/imgui_draw.cpp
    ${imgui_SOURCE_DIR}/imgui_tables.cpp
    ${imgui_SOURCE_DIR}/imgui_widgets.cpp
    ${imgui_SOURCE_DIR}/imgui_demo.cpp
    ${imgui_SOURCE_DIR}/backends/imgui_impl_win32.cpp
    ${imgui_SOURCE_DIR}/backends/imgui_impl_dx11.cpp
)

# ===== Trainer Source Files =====
set(TRAINER_SOURCES
    src/dllmain.cpp
    src/menu.cpp
)

# ===== NativeTrainer DLL =====
add_library(NativeTrainer SHARED
    ${TRAINER_SOURCES}
    ${IMGUI_SOURCES}
)

target_include_directories(NativeTrainer PRIVATE
    src
    ${imgui_SOURCE_DIR}
    ${imgui_SOURCE_DIR}/backends
    ${minhook_SOURCE_DIR}/include
)

target_link_libraries(NativeTrainer PRIVATE
    minhook
    d3d11 dxgi
    user32 gdi32 shell32
)

target_compile_definitions(NativeTrainer PRIVATE
    NOMINMAX
    WIN32_LEAN_AND_MEAN
    _CRT_SECURE_NO_WARNINGS
)

# MSVC: force UTF-8 for Chinese strings in source
if(MSVC)
    target_compile_options(NativeTrainer PRIVATE /utf-8)
endif()

# ===== MinHook static lib =====
add_library(minhook STATIC
    ${minhook_SOURCE_DIR}/src/buffer.c
    ${minhook_SOURCE_DIR}/src/hde/hde32.c
    ${minhook_SOURCE_DIR}/src/hde/hde64.c
    ${minhook_SOURCE_DIR}/src/hook.c
    ${minhook_SOURCE_DIR}/src/trampoline.c
)
target_include_directories(minhook PRIVATE ${minhook_SOURCE_DIR}/src)
target_include_directories(minhook PUBLIC  ${minhook_SOURCE_DIR}/include)

# ===== Injector =====
add_executable(Injector Injector/Injector.cpp)
target_compile_definitions(Injector PRIVATE _CRT_SECURE_NO_WARNINGS)

# ===== Minimal Test DLL (no deps, for injection verification) =====
add_library(TestInject SHARED src/test_inject.cpp)
target_compile_definitions(TestInject PRIVATE WIN32_LEAN_AND_MEAN _CRT_SECURE_NO_WARNINGS)

# ===== Standalone Trainer EXE (external overlay, no injection needed) =====
add_executable(TrainerExe WIN32
    src/trainer_main.cpp
    src/memory.cpp
    src/features.cpp
    src/items.cpp
    ${IMGUI_SOURCES}
)
target_include_directories(TrainerExe PRIVATE
    src
    ${imgui_SOURCE_DIR}
    ${imgui_SOURCE_DIR}/backends
)
target_link_libraries(TrainerExe PRIVATE d3d11 dxgi psapi)
target_compile_definitions(TrainerExe PRIVATE NOMINMAX WIN32_LEAN_AND_MEAN _CRT_SECURE_NO_WARNINGS)

# MSVC UTF-8
if(MSVC)
    target_compile_options(TrainerExe PRIVATE /utf-8)
endif()
