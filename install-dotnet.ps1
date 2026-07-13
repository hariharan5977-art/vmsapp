$ErrorActionPreference = 'Stop'

Write-Output "Installing .NET 9.0 SDK..."
$ProgressPreference = 'SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$scriptPath = Join-Path $env:TEMP "dotnet-install.ps1"
Write-Output "Downloading dotnet-install.ps1 to $scriptPath"
Invoke-WebRequest -Uri "https://dot.net/v1/dotnet-install.ps1" -OutFile $scriptPath

Write-Output "Running dotnet-install.ps1..."
& $scriptPath -Channel 9.0 -InstallDir "C:\dotnet9"
Write-Output ".NET 9.0 SDK installed successfully."
