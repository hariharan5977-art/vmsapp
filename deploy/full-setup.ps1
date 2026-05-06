# ==============================================================================
# UNIFIED VMS SETUP & DEPLOYMENT SCRIPT
# ==============================================================================

$root = $PSScriptRoot
if (-not $root) { $root = Get-Location }
$dist = Join-Path $root "..\dist"

Write-Host "STARTING BUILD PROCESS..." -ForegroundColor Cyan

# 1. Clean and Create Dist Folder
if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item $dist -ItemType Directory | Out-Null
New-Item (Join-Path $dist "Bridge") -ItemType Directory | Out-Null
New-Item (Join-Path $dist "Desktop") -ItemType Directory | Out-Null
New-Item (Join-Path $dist "Gateway") -ItemType Directory | Out-Null
New-Item (Join-Path $dist "Bridge\sdk") -ItemType Directory | Out-Null

# 2. Build TvtBridge (Backend)
Write-Host "BUILDING TVTBRIDGE..." -ForegroundColor DarkCyan
Set-Location (Join-Path $root "..\TvtBridge")
dotnet publish -c Release -o (Join-Path $dist "Bridge") --self-contained false

# 3. Build Vms.Desktop (Client)
Write-Host "BUILDING VMS.DESKTOP..." -ForegroundColor DarkCyan
Set-Location (Join-Path $root "..\VmsDesktopSolution\Vms.Desktop")
dotnet publish -c Release -o (Join-Path $dist "Desktop") --self-contained false

# 4. Build VmsWanGateway (Optional Proxy)
Write-Host "BUILDING VMSWANGATEWAY..." -ForegroundColor DarkCyan
Set-Location (Join-Path $root "..\VmsWanGateway")
dotnet publish -c Release -o (Join-Path $dist "Gateway") --self-contained false

# 5. Copy SDK DLLs for Portability
Write-Host "PACKAGING TVT SDK DLLS..." -ForegroundColor DarkCyan
$sdkSource = Join-Path $root "..\NetSdk.csharp.win.1.3.2.202512011718\Windows\bin_release\Release_vcx_x64"
if (Test-Path $sdkSource) {
    Copy-Item (Join-Path $sdkSource "*.dll") (Join-Path $dist "Bridge\sdk") -Force
    Copy-Item (Join-Path $sdkSource "*.dll") (Join-Path $dist "Desktop") -Force
}

# 6. Update Bridge appsettings for relative SDK path
Write-Host "CONFIGURING PORTABILITY..." -ForegroundColor DarkCyan
$bridgeConfigPath = Join-Path $dist "Bridge\appsettings.json"
if (Test-Path $bridgeConfigPath) {
    Try {
        $json = Get-Content $bridgeConfigPath -Raw | ConvertFrom-Json
        $json.TvtBridge.SdkDllPath = "sdk"
        $json | ConvertTo-Json -Depth 10 | Set-Content $bridgeConfigPath
    } Catch {
        Write-Warning "Could not update appsettings automatically."
    }
}

# 7. Create Launchers
Write-Host "CREATING LAUNCHERS..." -ForegroundColor DarkCyan
$b = "@echo off`ntitle TVT Bridge Service`necho Starting TvtBridge...`ncd Bridge`nTvtBridge.exe`npause"
$b | Set-Content (Join-Path $dist "Start_Bridge.bat")

$d = "@echo off`ntitle VMS Desktop Client`necho Starting VMS Desktop...`ncd Desktop`nstart Vms.Desktop.exe"
$d | Set-Content (Join-Path $dist "Launch_Vms.bat")

# 8. Create Setup Instructions
Write-Host "CREATING README..." -ForegroundColor DarkCyan
$r = "VMS UNIFIED SETUP GUIDE`n`n1. Prerequisites`n- MongoDB: Ensure your URI is in Bridge/appsettings.json`n- .NET 9 Runtime: Required for the client`n`n2. Setup`n- Run Start_Bridge.bat on NVR side`n- Run Launch_Vms.bat on client side"
$r | Set-Content (Join-Path $dist "README.md")

Set-Location $root
Write-Host "SETUP COMPLETE! Package is in: $dist" -ForegroundColor Green
