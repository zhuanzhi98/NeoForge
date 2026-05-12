# Restore Original Game DLL
Write-Host "========================================" -ForegroundColor Yellow
Write-Host "  Restoring Original Game DLL" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
Write-Host ""

$gameDllDir = "D:\Steam\steamapps\common\Pratfall\data_Pratfall_windows_x86_64"
$backupPath = "$gameDllDir\Pratfall.dll.bak"
$gameDllPath = "$gameDllDir\Pratfall.dll"

if (Test-Path $backupPath) {
    Write-Host "Found backup: Pratfall.dll.bak" -ForegroundColor Green
    
    Copy-Item $backupPath $gameDllPath -Force
    Write-Host "Restored original Pratfall.dll" -ForegroundColor Green
    
    Remove-Item $backupPath -Force
    Write-Host "Deleted backup file" -ForegroundColor Green
    
    $filesToRemove = @(
        "$gameDllDir\PratfallItemSpawner.dll",
        "$gameDllDir\0Harmony.dll",
        "$gameDllDir\mod_loader.log"
    )
    
    foreach ($file in $filesToRemove) {
        if (Test-Path $file) {
            Remove-Item $file -Force
            Write-Host "  Removed: $(Split-Path $file -Leaf)" -ForegroundColor Gray
        }
    }
    
    Write-Host ""
    Write-Host "Game restored to original state!" -ForegroundColor Green
} else {
    Write-Host "Backup not found!" -ForegroundColor Red
    Write-Host "Game may already be in original state." -ForegroundColor Yellow
}
