$base = "http://localhost:5001/api/device"
$body = Get-Content "test_login.json" -Raw

try {
    Write-Host "Logging in..."
    $login = Invoke-RestMethod -Uri "$base/login" -Method Post -Body $body -ContentType "application/json"
    $sess = $login.Data.SessionId
    Write-Host "Session: $sess"

    if ($sess) {
        Write-Host "Getting Info (Triggers GetChannelConfigs)..."
        try {
            $info = Invoke-RestMethod -Uri "$base/info?sessionId=$sess" -Method Get
            Write-Host "Info Success: $($info.Success)"
            
            # Check Channels
            $time = Get-Date
            Write-Host "Channels for session $sess at $time"
            $info.Data.Channels | Format-Table ChannelId, IpAddress, Port, Online, ChannelName
            
            # Specifically check ID 1
            $channel1 = $info.Data.Channels | Where-Object { $_.ChannelId -eq 1 }
            if ($channel1) {
                Write-Host "Channel 1 is PRESENT. Online: $($channel1.Online)"
            }
            else {
                Write-Host "Channel 1 is MISSING from Bridge response."
            }

        }
        catch {
            Write-Host "Get Info Failed: $_"
        }
    }
}
catch {
    Write-Host "Login Failed: $_"
}
