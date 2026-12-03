$ErrorActionPreference = 'Stop'

Write-Output "=== DEBUG: File tree in build workspace ==="
Get-ChildItem -Recurse -File | ForEach-Object { $_.FullName.Replace($pwd.Path, "") }

Write-Output "Publishing and Pushing Bridge container using .NET SDK built-in container support..."
$env:PATH = "C:\dotnet9;" + $env:PATH
$env:DOTNET_ROOT = "C:\dotnet9"
$env:DOTNET_MULTILEVEL_LOOKUP = "0"

C:\dotnet9\dotnet.exe publish TvtBridge/TvtBridge.csproj -c Release -r win-x64 --self-contained true /t:PublishContainer -p:ContainerRegistry=$env:ECR_REGISTRY -p:ContainerRepository=tvt-bridge -p:ContainerImageTag=latest -p:ContainerBaseImage=mcr.microsoft.com/dotnet/runtime:9.0-windowsservercore-ltsc2022

if ($LastExitCode -ne 0) {
    Write-Error "dotnet publish failed with exit code $LastExitCode"
    exit $LastExitCode
}
