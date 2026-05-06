# VmsWanGateway — Local Integration Test Script
# Run this PowerShell script to validate the full WAN stack end-to-end
# Prerequisites: TvtBridge must be running on http://localhost:5001
#                VmsWanGateway must be running on http://localhost:5002

param(
    [string]$GatewayUrl  = "http://localhost:5002",
    [string]$BridgeUrl   = "http://localhost:5001",
    [string]$Username    = "admin",
    [string]$Password    = "123456"
)

$pass = 0; $fail = 0; $token = $null

function Assert($msg, $cond) {
    if ($cond) { Write-Host "  ✅ $msg" -ForegroundColor Green; $script:pass++ }
    else        { Write-Host "  ❌ $msg" -ForegroundColor Red;   $script:fail++ }
}

function TryGet($url, $hdrs = @{}) {
    try { return Invoke-WebRequest -Uri $url -Headers $hdrs -UseBasicParsing -TimeoutSec 8 }
    catch { return $_.Exception.Response }
}

function TryPost($url, $body, $hdrs = @{}) {
    try { return Invoke-WebRequest -Uri $url -Method POST -Body ($body | ConvertTo-Json) `
            -ContentType "application/json" -Headers $hdrs -UseBasicParsing -TimeoutSec 10 }
    catch { return $_.Exception.Response }
}

Write-Host "`n═══════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  VmsWanGateway Integration Test Suite" -ForegroundColor Cyan
Write-Host "═══════════════════════════════════════════════" -ForegroundColor Cyan

# ────────────────────────────────────────────────
Write-Host "`n[1] Bridge Health" -ForegroundColor Yellow
$r = TryGet "$BridgeUrl/api/health"
Assert "TvtBridge /api/health returns 200" ($r.StatusCode -eq 200)

# ────────────────────────────────────────────────
Write-Host "`n[2] Gateway Health" -ForegroundColor Yellow
$r = TryGet "$GatewayUrl/wan/health"
Assert "VmsWanGateway /wan/health returns 200"  ($r.StatusCode -eq 200)
$h = $r.Content | ConvertFrom-Json
Assert "Health body has status=ok"              ($h.status -eq "ok")
Assert "Health body service=VmsWanGateway"      ($h.service -eq "VmsWanGateway")

# ────────────────────────────────────────────────
Write-Host "`n[3] Auth — protected endpoints require JWT" -ForegroundColor Yellow
$r = TryGet "$GatewayUrl/wan/device/list"
Assert "GET /wan/device/list without JWT → 401" ($r.StatusCode -eq 401)

# ────────────────────────────────────────────────
Write-Host "`n[4] Auth — bad credentials rejected" -ForegroundColor Yellow
$r = TryPost "$GatewayUrl/wan/auth/login" @{ username="nobody"; password="wrong" }
Assert "Login with invalid creds → 401"         ($r.StatusCode -eq 401)

# ────────────────────────────────────────────────
Write-Host "`n[5] Auth — valid login" -ForegroundColor Yellow
$r = TryPost "$GatewayUrl/wan/auth/login" @{ username=$Username; password=$Password }
Assert "Login with valid creds → 200"           ($r.StatusCode -eq 200)

if ($r.StatusCode -eq 200) {
    $body = $r.Content | ConvertFrom-Json
    Assert "Response has accessToken"           (-not [string]::IsNullOrEmpty($body.accessToken))
    Assert "Response has refreshToken"          (-not [string]::IsNullOrEmpty($body.refreshToken))
    Assert "ExpiresIn is positive"              ($body.expiresIn -gt 0)
    $token = $body.accessToken
    $refreshToken = $body.refreshToken
    Write-Host "  Token: $($token.Substring(0,40))..." -ForegroundColor DarkGray
}

# ────────────────────────────────────────────────
Write-Host "`n[6] Device APIs (requires valid token)" -ForegroundColor Yellow
if ($token) {
    $authHdr = @{ Authorization = "Bearer $token" }
    
    $r = TryGet "$GatewayUrl/wan/device/list" $authHdr
    Assert "GET /wan/device/list with JWT → 200"  ($r.StatusCode -eq 200)
    
    if ($r.StatusCode -eq 200) {
        $devices = $r.Content | ConvertFrom-Json
        Assert "Device list returns array"          ($devices -is [array])
        Write-Host "  Devices found: $($devices.Count)" -ForegroundColor DarkGray
        
        if ($devices.Count -gt 0) {
            $devId = $devices[0].id
            $r2 = TryGet "$GatewayUrl/wan/device/$devId/status" $authHdr
            Assert "GET /wan/device/{id}/status → 200"  ($r2.StatusCode -eq 200)
        }
    }
} else {
    Write-Host "  ⚠️  Skipped (no token from step 5)" -ForegroundColor DarkYellow
    $fail += 2
}

# ────────────────────────────────────────────────
Write-Host "`n[7] Token refresh" -ForegroundColor Yellow
if ($refreshToken) {
    $r = TryPost "$GatewayUrl/wan/auth/refresh" @{ refreshToken=$refreshToken }
    Assert "POST /wan/auth/refresh → 200"        ($r.StatusCode -eq 200)
    if ($r.StatusCode -eq 200) {
        $body = $r.Content | ConvertFrom-Json
        Assert "Refresh returns new accessToken" (-not [string]::IsNullOrEmpty($body.accessToken))
        Assert "Refresh rotates refreshToken"    ($body.refreshToken -ne $refreshToken)
    }
} else {
    Write-Host "  ⚠️  Skipped (no refresh token from step 5)" -ForegroundColor DarkYellow
}

# ────────────────────────────────────────────────
Write-Host "`n[8] Alarm API (requires TvtBridge)" -ForegroundColor Yellow
if ($token) {
    $authHdr = @{ Authorization = "Bearer $token" }
    # Proxy: gateway should forward to bridge /api/alarms/since/0
    # We check the bridge directly too
    $r = TryGet "$BridgeUrl/api/alarms/since/0"
    Assert "TvtBridge GET /api/alarms/since/0 → 200"  ($r.StatusCode -eq 200)
    $alarms = $r.Content | ConvertFrom-Json
    Assert "Alarms response is array"                  ($alarms -is [array])
}

# ────────────────────────────────────────────────
Write-Host "`n═══════════════════════════════════════════════" -ForegroundColor Cyan
$total = $pass + $fail
$color = if ($fail -eq 0) { "Green" } else { "Yellow" }
Write-Host "  Results: $pass/$total passed, $fail failed" -ForegroundColor $color
Write-Host "═══════════════════════════════════════════════`n" -ForegroundColor Cyan

if ($fail -gt 0) { exit 1 } else { exit 0 }
