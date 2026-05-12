cmake_minimum_required(VERSION 3.20)
project(Injector)

add_executable(Injector Injector.cpp)
target_compile_definitions(Injector PRIVATE _CRT_SECURE_NO_WARNINGS)
