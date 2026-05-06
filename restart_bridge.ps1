# Stop any existing Bridge processes
Get-Process -Name "TvtBridge" -ErrorAction SilentlyContinue | Stop-Process -Force
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowTitle -like "*TvtBridge*" } | Stop-Process -Force

# Small delay to ensure port 5001 is free
Start-Sleep -Seconds 2

# Navigate and Start Bridge in background
cd "TvtBridge"
Start-Process dotnet "run" -NoNewWindow
