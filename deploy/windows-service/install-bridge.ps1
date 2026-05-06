# TvtBridge — Windows Service Install Script
# Run as Administrator in PowerShell

$root = $PSScriptRoot
if (-not $root) { $root = Get-Location }

$ProjectPath  = Join-Path $root "..\..\TvtBridge\TvtBridge.csproj"
$PublishDir   = Join-Path $root "..\..\TvtBridge\publish"
$ServiceName  = "TvtBridge"
$DisplayName  = "VMS TVT Bridge"
$Description  = "Core bridge for TVT NVR/IPC integration. Provides local SDK access for the VMS ecosystem."
$ExePath      = "$PublishDir\TvtBridge.exe"

Write-Host "=== TvtBridge Windows Service Installer ===" -ForegroundColor Cyan

# Step 1: Publish
Write-Host "`n[1/4] Publishing..." -ForegroundColor Yellow
dotnet publish $ProjectPath `
    --configuration Release `
    --runtime win-x64 `
    --self-contained false `
    --output $PublishDir

if ($LASTEXITCODE -ne 0) { Write-Error "Publish failed."; exit 1 }
Write-Host "Published to: $PublishDir" -ForegroundColor Green

# Step 2: Remove old service if exists
if (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue)
{
    Write-Host "`n[2/4] Removing old service..." -ForegroundColor Yellow
    Stop-Service -Name $ServiceName -Force -ErrorAction SilentlyContinue
    sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 2
}

# Step 3: Install
Write-Host "`n[3/4] Installing Windows Service..." -ForegroundColor Yellow
New-Service `
    -Name        $ServiceName `
    -BinaryPathName "$ExePath --environment Production" `
    -DisplayName $DisplayName `
    -StartupType Automatic `
    -Description $Description

# Step 4: Start
Write-Host "`n[4/4] Starting service..." -ForegroundColor Yellow
Start-Service -Name $ServiceName
Start-Sleep -Seconds 2

$svc = Get-Service -Name $ServiceName
Write-Host "`nService status: $($svc.Status)" -ForegroundColor $(if ($svc.Status -eq 'Running') { 'Green' } else { 'Red' })

Write-Host "`n=== Done! TvtBridge is running on http://localhost:5001 ===" -ForegroundColor Cyan
Write-Host "Ensure MongoDB URI is configured in: $PublishDir/appsettings.json" -ForegroundColor Red
