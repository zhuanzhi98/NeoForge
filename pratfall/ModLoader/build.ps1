# Build Pratfall Mod Loader
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Building Pratfall Mod Loader" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Build
dotnet build PratfallMod.sln -c Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "BUILD FAILED!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

# Create output
New-Item -ItemType Directory -Force -Path "build\loader\lib" | Out-Null
New-Item -ItemType Directory -Force -Path "build\loader\mods" | Out-Null

# Copy files
Copy-Item -Force "ModLoader\bin\Release\net8.0\*" "build\loader\" -Include "*.dll","*.exe","*.json"
Copy-Item -Force "ModLoader\bin\Release\net8.0\0Harmony.dll" "build\loader\lib\"
Copy-Item -Force "ModAPI\bin\Release\net8.0\PratfallModAPI.dll" "build\loader\lib\"
Copy-Item -Force "ExampleMod\bin\Release\net8.0\ExampleMod.dll" "build\loader\mods\"
Copy-Item -Force "CosmeticUnlocker\bin\Release\net8.0\CosmeticUnlocker.dll" "build\loader\mods\"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Build successful!" -ForegroundColor Green
Write-Host "  Output: build\loader\" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "To install:" -ForegroundColor Yellow
Write-Host "  1. Copy build\loader\ to Pratfall game directory"
Write-Host "  2. Run PratfallModLoader.exe instead of Pratfall.exe"
Write-Host ""
Read-Host "Press Enter to exit"
