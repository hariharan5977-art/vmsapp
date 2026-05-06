# VmsWanGateway — Windows Service Install Script
# Run as Administrator in PowerShell

$ProjectPath  = "D:\project - Copy\VmsWanGateway\VmsWanGateway.csproj"
$PublishDir   = "D:\project - Copy\VmsWanGateway\publish"
$ServiceName  = "VmsWanGateway"
$DisplayName  = "VMS WAN Gateway"
$Description  = "Secure WAN access layer for VMS — wraps TvtBridge for remote clients"
$ExePath      = "$PublishDir\VmsWanGateway.exe"

Write-Host "=== VmsWanGateway Windows Service Installer ===" -ForegroundColor Cyan

# Step 1: Publish self-contained
Write-Host "`n[1/4] Publishing..." -ForegroundColor Yellow
dotnet publish $ProjectPath `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    --output $PublishDir `
    /p:PublishSingleFile=true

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

# Firewall rule — block external access to TvtBridge
Write-Host "`nAdding firewall rule to block external TvtBridge access..." -ForegroundColor Yellow
netsh advfirewall firewall add rule `
    name="Block TvtBridge External" `
    protocol=TCP `
    dir=in `
    localport=5001 `
    action=block | Out-Null
Write-Host "Firewall rule added: port 5001 blocked from external." -ForegroundColor Green

Write-Host "`n=== Done! VmsWanGateway is running on http://localhost:5002 ===" -ForegroundColor Cyan
Write-Host "Set JWT__Secret env variable in service properties for production!" -ForegroundColor Red
