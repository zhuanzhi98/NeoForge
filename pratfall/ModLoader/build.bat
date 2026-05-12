@echo off
echo ========================================
echo   Building Pratfall Mod Loader
echo ========================================
echo.

REM Build all projects
dotnet build PratfallMod.sln -c Release
if %ERRORLEVEL% neq 0 (
    echo BUILD FAILED!
    pause
    exit /b 1
)

REM Create output directory
if not exist build\loader\lib mkdir build\loader\lib
if not exist build\loader\mods mkdir build\loader\mods

REM Copy ModLoader
copy /Y ModLoader\bin\Release\net8.0\*.dll build\loader\ >nul
copy /Y ModLoader\bin\Release\net8.0\*.exe build\loader\ >nul
copy /Y ModLoader\bin\Release\net8.0\*.json build\loader\ >nul
copy /Y ModLoader\bin\Release\net8.0\*.deps.json build\loader\ >nul
copy /Y ModLoader\bin\Release\net8.0\*.runtimeconfig.json build\loader\ >nul

REM Copy Harmony DLL
copy /Y ModLoader\bin\Release\net8.0\0Harmony.dll build\loader\lib\ >nul

REM Copy ModAPI DLL
copy /Y ModAPI\bin\Release\net8.0\PratfallModAPI.dll build\loader\lib\ >nul

REM Copy Mod DLLs to mods/
copy /Y ExampleMod\bin\Release\net8.0\ExampleMod.dll build\loader\mods\ >nul
copy /Y CosmeticUnlocker\bin\Release\net8.0\CosmeticUnlocker.dll build\loader\mods\ >nul

echo.
echo ========================================
echo   Build successful!
echo   Output: build\loader\
echo ========================================
echo.
echo To install:
echo   1. Copy build\loader\ to Pratfall game directory
echo   2. Run PratfallModLoader.exe instead of Pratfall.exe
echo.
pause
