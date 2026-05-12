@echo off
echo ================================================
echo  Pratfall Native Trainer - Build Script
echo ================================================
echo.

mkdir build
cd build

echo [1/3] Configuring CMake...
cmake .. -G "Visual Studio 17 2022" -A x64
if %ERRORLEVEL% NEQ 0 (
    echo [!] CMake configure failed!
    pause
    exit /b 1
)

echo [2/3] Building...
cmake --build . --config Release
if %ERRORLEVEL% NEQ 0 (
    echo [!] Build failed!
    pause
    exit /b 1
)

echo [3/3] Done!
echo.
echo NativeTrainer.dll: build\bin\Release\NativeTrainer.dll
echo Injector.exe:      build\Injector\Release\Injector.exe
echo.
echo Usage: Injector\Release\Injector.exe NativeTrainer.dll
pause
