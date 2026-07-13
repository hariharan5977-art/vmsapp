$ErrorActionPreference = 'Stop'

Write-Output "Setting up ECR registry authentication..."
$token = aws ecr get-login-password --region $env:TARGET_REGION
$auth = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('AWS:' + $token))
$config = @{ auths = @{ $env:ECR_REGISTRY = @{ auth = $auth } } }
$dockerDir = "$env:USERPROFILE\.docker"
if (-not (Test-Path $dockerDir)) {
    New-Item -ItemType Directory -Path $dockerDir -Force | Out-Null
}
$config | ConvertTo-Json | Out-File -FilePath "$dockerDir\config.json" -Encoding ascii -Force
Write-Output "config.json written successfully."

Write-Output "Downloading FFmpeg..."
$ProgressPreference = 'SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
Invoke-WebRequest -Uri "https://github.com/BtbN/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-win64-gpl.zip" -OutFile ffmpeg.zip

Write-Output "Extracting FFmpeg..."
Expand-Archive ffmpeg.zip -DestinationPath C:\
Move-Item C:\ffmpeg-master-latest-win64-gpl\bin\ffmpeg.exe TvtBridge\ffmpeg.exe -Force
Remove-Item -Recurse -Force C:\ffmpeg-master-latest-win64-gpl, ffmpeg.zip
Write-Output "FFmpeg set up successfully."
