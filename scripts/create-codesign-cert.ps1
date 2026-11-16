$CertDir = "$PSScriptRoot\..\BuildArtifacts\Certificate"
if (-not (Test-Path $CertDir)) { New-Item -ItemType Directory -Path $CertDir | Out-Null }

$CertName = "ColorOn VMS Enterprise"
$ExistingCert = Get-ChildItem -Path Cert:\CurrentUser\My -CodeSigningCert | Where-Object { $_.Subject -match $CertName } | Select-Object -First 1

if (-not $ExistingCert) {
    Write-Host "Creating Code Signing Certificate for '$CertName'..." -ForegroundColor Cyan
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject "CN=$CertName, O=ColorOn Technologies, C=IN" -CertStoreLocation "Cert:\CurrentUser\My" -NotAfter (Get-Date).AddYears(10) -KeyUsage DigitalSignature -FriendlyName "ColorOn VMS Enterprise Code Signing"
} else {
    $cert = $ExistingCert
    Write-Host "Using existing certificate: $($cert.Thumbprint)" -ForegroundColor Green
}

# Export Public Certificate (.cer)
$CerPath = "$CertDir\ColorOn_Certificate.cer"
Export-Certificate -Cert $cert -FilePath $CerPath -Force | Out-Null
Write-Host "Exported public certificate to: $CerPath" -ForegroundColor Green

# Create 1-Click Batch Installer for client machines
$BatContent = @"
@echo off
:: Batch script to trust ColorOn VMS Enterprise certificate
echo =======================================================
echo   Installing ColorOn VMS Enterprise Trusted Certificate
echo =======================================================
echo.

:: Check for Administrator permissions
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo [!] Administrator privileges required.
    echo Right-click this file and select 'Run as Administrator'.
    echo.
    pause
    exit /b 1
)

echo Adding certificate to Trusted Root and Trusted Publisher stores...
certutil -addstore -f "Root" "%~dp0ColorOn_Certificate.cer"
certutil -addstore -f "TrustedPublisher" "%~dp0ColorOn_Certificate.cer"

echo.
echo =======================================================
echo   Certificate Successfully Installed!
echo   You can now run VMS Setup and Vms.Desktop safely.
echo =======================================================
echo.
pause
"@

$BatPath = "$CertDir\Install_Certificate.bat"
Set-Content -Path $BatPath -Value $BatContent -Encoding ASCII

# Also copy to Output MSI Directory
$MsiCertDir = "$PSScriptRoot\..\BuildArtifacts\MSI"
if (Test-Path $MsiCertDir) {
    Copy-Item $CerPath -Destination $MsiCertDir -Force
    Copy-Item $BatPath -Destination $MsiCertDir -Force
}

Write-Host "Certificate creation and helper batch scripts ready." -ForegroundColor Cyan
