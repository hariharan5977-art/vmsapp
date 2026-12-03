Stop-Process -Name dotnet -Force -ErrorAction SilentlyContinue
cd "d:\project - Copy\backend\TvtBridge"
$sdkSource = "d:\project - Copy\backend\NetSdk.csharp.win.1.3.2.202512011718\Windows\bin_release\Release_vcx_x64"
$sdkDest1 = "d:\project - Copy\backend\TvtBridge\bin\Debug\net9.0-windows"
$sdkDest2 = "d:\project - Copy\backend\TvtBridge\bin\Debug\net9.0-windows\win-x64"

New-Item -ItemType Directory -Path $sdkDest2 -Force | Out-Null
Write-Host "Copying SDK files from $sdkSource to directories"
Copy-Item -Path "$sdkSource\*" -Destination $sdkDest1 -Recurse -Force -ErrorAction Continue
Copy-Item -Path "$sdkSource\*" -Destination $sdkDest2 -Recurse -Force -ErrorAction Continue

dotnet run
