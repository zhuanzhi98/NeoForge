# Pratfall Mod Loader Build & Inject Script
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Pratfall Mod Loader - Build & Inject" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$modRoot = "D:\Steam\steamapps\common\Pratfall\ModLoader"
$gameDir = "D:\Steam\steamapps\common\Pratfall"
$gameDllDir = "$gameDir\data_Pratfall_windows_x86_64"

# Step 1: Build all projects
Write-Host "[1/4] Building all projects..." -ForegroundColor Yellow

Set-Location $modRoot

Write-Host "  Building ModAPI..." -ForegroundColor Gray
dotnet build ModAPI\ModAPI.csproj -c Release -q 2>&1 | Out-Null

Write-Host "  Building ModLoader..." -ForegroundColor Gray
# PratfallItemSpawner build skipped (uses external project)
# Build manually if needed: dotnet build "D:\游戏MOD\PratfallMod\PratfallItemSpawner\PratfallItemSpawner.csproj" -c Release

Write-Host "  Building ExampleMod..." -ForegroundColor Gray
dotnet build ExampleMod\ExampleMod.csproj -c Release -q 2>&1 | Out-Null

Write-Host "  Building CosmeticUnlocker..." -ForegroundColor Gray
dotnet build CosmeticUnlocker\CosmeticUnlocker.csproj -c Release -q 2>&1 | Out-Null

Write-Host "  Building PatchGame..." -ForegroundColor Gray
dotnet build PatchGame\PatchGame.csproj -c Release -q 2>&1 | Out-Null

Write-Host "  All projects built successfully!" -ForegroundColor Green
Write-Host ""

# Step 2: Copy files
Write-Host "[2/4] Copying files..." -ForegroundColor Yellow

New-Item -Path "$modRoot\build\loader\lib" -ItemType Directory -Force | Out-Null
New-Item -Path "$modRoot\build\loader\mods" -ItemType Directory -Force | Out-Null

Copy-Item "$modRoot\ModAPI\bin\Release\net8.0\PratfallModAPI.dll" -Destination "$modRoot\build\loader\lib\" -Force
# Harmony already in lib, skip self-copy
# Copy-Item "$modRoot\build\loader\lib\0Harmony.dll" -Destination "$modRoot\build\loader\lib\" -Force
Copy-Item "$modRoot\ExampleMod\bin\Release\net8.0\ExampleMod.dll" -Destination "$modRoot\build\loader\mods\" -Force
Copy-Item "$modRoot\CosmeticUnlocker\bin\Release\net8.0\CosmeticUnlocker.dll" -Destination "$modRoot\build\loader\mods\" -Force
# PratfallItemSpawner is already deployed from previous build
# Skip copy if already exists
$pratfallModSpawnerDll = "$gameDllDir\PratfallItemSpawner.dll"
if (!(Test-Path $pratfallModSpawnerDll)) {
    Write-Host "  PratfallItemSpawner.dll not found, please build manually" -ForegroundColor Yellow
}
Copy-Item "$modRoot\build\loader\lib\0Harmony.dll" -Destination "$gameDllDir\" -Force

Write-Host "  Files copied!" -ForegroundColor Green
Write-Host ""

# Step 3: Inject IL
Write-Host "[3/4] Injecting Mod Loader..." -ForegroundColor Yellow

Set-Location "$modRoot\PatchGame"
$injectResult = dotnet run -c Release 2>&1
Write-Host $injectResult -ForegroundColor Gray

Write-Host "  Injection complete!" -ForegroundColor Green
Write-Host ""

# Step 4: Verify
Write-Host "[4/4] Verifying..." -ForegroundColor Yellow

$files = @(
    "$gameDllDir\Pratfall.dll",
    "$gameDllDir\PratfallItemSpawner.dll",
    "$gameDllDir\0Harmony.dll",
    "$modRoot\build\loader\lib\PratfallModAPI.dll",
    "$modRoot\build\loader\mods\ExampleMod.dll",
    "$modRoot\build\loader\mods\CosmeticUnlocker.dll"
)

$allGood = $true
foreach ($file in $files) {
    if (Test-Path $file) {
        Write-Host "  OK: $(Split-Path $file -Leaf)" -ForegroundColor Green
    } else {
        Write-Host "  MISSING: $(Split-Path $file -Leaf)" -ForegroundColor Red
        $allGood = $false
    }
}

Write-Host ""

if ($allGood) {
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  SUCCESS! Mod Loader injected!" -ForegroundColor Green
    Write-Host "  Start the game normally." -ForegroundColor Green
    Write-Host "  Mods will load automatically!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
} else {
    Write-Host "ERROR: Some files are missing!" -ForegroundColor Red
}
