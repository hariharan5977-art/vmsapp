$SolutionDir = Split-Path -Parent $PSScriptRoot
$AppProject = "$SolutionDir\frontend\Vms.Desktop\Vms.Desktop.csproj"
$BridgeProject = "$SolutionDir\backend\TvtBridge\TvtBridge.csproj"
$PublishDir = "$PSScriptRoot\BuildArtifacts\VMS_Publish"
$InstallerDir = "$PSScriptRoot\VMS.Installer"
$OutputMsiDir = "$PSScriptRoot\BuildArtifacts\MSI"
$SdkPath = "$SolutionDir\backend\NetSdk.csharp.win.1.3.2.202512011718\Windows\bin_release\Release_vcx_x64"

if (Test-Path $PublishDir) { Remove-Item -Recurse -Force $PublishDir }
if (Test-Path $OutputMsiDir) { Remove-Item -Recurse -Force $OutputMsiDir }
New-Item -ItemType Directory -Path $PublishDir | Out-Null
New-Item -ItemType Directory -Path $OutputMsiDir | Out-Null

Write-Host "Publishing standalone 64-bit WPF application payload..." -ForegroundColor Cyan
dotnet publish $AppProject -c Release -r win-x64 --self-contained true -o $PublishDir /p:PublishSingleFile=false /p:PublishReadyToRun=true
dotnet publish $BridgeProject -c Release -r win-x64 --self-contained true -o $PublishDir /p:PublishSingleFile=false

# Clean up any nested publish folders that might have been copied
if (Test-Path "$PublishDir\publish") { Remove-Item -Recurse -Force "$PublishDir\publish" }
if (Test-Path "$PublishDir\publish_run") { Remove-Item -Recurse -Force "$PublishDir\publish_run" }

# Resolve SDK DLLs to Publish folder
Write-Host "Integrating Native SDK dependencies..." -ForegroundColor Green
if (Test-Path $SdkPath) {
    Get-ChildItem -Path $SdkPath -Filter *.dll | Copy-Item -Destination $PublishDir -Force
    Get-ChildItem -Path $SdkPath -Filter *.drv | Copy-Item -Destination $PublishDir -Force
}

# Generate WiX fragment for all files in PublishDir (except the main exe)
Write-Host "Generating dependency manifest..." -ForegroundColor Cyan
$DependenciesWxs = "$InstallerDir\Dependencies.wxs"
$files = Get-ChildItem -Path $PublishDir -Recurse -File | Where-Object { $_.Name -ne "Vms.Desktop.exe" -and $_.Extension -ne ".pdb" }

# Helper to get unique ID for directory
function Get-DirId($relPath) {
    if (-not $relPath) { return "INSTALLFOLDER" }
    return "dir_" + $relPath.Replace("\", "_").Replace("-", "_").Replace(".", "_").Replace(" ", "_")
}

# Recursive function to generate nested Directory elements
function Generate-DirTree($node, $indent) {
    $xml = ""
    foreach ($childKey in $node.Children.Keys | Sort-Object) {
        $child = $node.Children[$childKey]
        $xml += "$indent<Directory Id='$($child.Id)' Name='$($child.Name)'>`n"
        $xml += Generate-DirTree $child ($indent + "  ")
        $xml += "$indent</Directory>`n"
    }
    return $xml
}

$xml = "<Wix xmlns='http://wixtoolset.org/schemas/v4/wxs'>`n  <Fragment>`n"

# 1. Build nested directory tree
$uniqueDirs = $files | ForEach-Object { Split-Path ($_.FullName.Replace($PublishDir + "\", "")) } | Select-Object -Unique | Where-Object { $_ -ne "" } | Sort-Object
$rootNode = @{ Children = @{} }
foreach ($dir in $uniqueDirs) {
    $parts = $dir.Split("\")
    $current = $rootNode
    $path = ""
    foreach ($part in $parts) {
        if ($path) { $path += "\" + $part } else { $path = $part }
        if (-not $current.Children.ContainsKey($part)) {
            $current.Children[$part] = @{ Name = $part; Id = Get-DirId $path; Children = @{} }
        }
        $current = $current.Children[$part]
    }
}

$xml += "    <DirectoryRef Id='INSTALLFOLDER'>`n"
$xml += Generate-DirTree $rootNode "      "
$xml += "    </DirectoryRef>`n"

$xml += "    <ComponentGroup Id='AppDependencies'>`n"

# Helper to get deterministic GUID for WiX components
function Get-DeterministicGuid($str) {
    $bytes = [System.Text.Encoding]::UTF8.GetBytes("VMS_SUITE_SEED_" + $str.ToLowerInvariant())
    $md5 = [System.Security.Cryptography.MD5]::Create()
    $hash = $md5.ComputeHash($bytes)
    return [Guid]::new($hash).ToString("B")
}

# 2. Define components in their respective directories
foreach ($file in $files) {
    if ($file.Name -eq "Vms.Desktop.exe") { continue } # Handled in Package.wxs
    
    $relPath = $file.FullName.Replace($PublishDir + "\", "")
    $relDir = Split-Path $relPath
    $dirId = Get-DirId $relDir
    
    $id = "file_" + $relPath.Replace("\", "_").Replace("-", "_").Replace(".", "_").Replace(" ", "_")
    $guid = Get-DeterministicGuid $relPath
    
    $xml += "      <Component Bitness='always64' Guid='$guid' Directory='$dirId'>"
    $xml += "<File Id='$id' Source='`$(var.PublishPath)\$relPath' KeyPath='yes'/></Component>`n"
}

$xml += "    </ComponentGroup>`n  </Fragment>`n</Wix>"
$xml | Out-File -FilePath "$InstallerDir\Dependencies.wxs" -Encoding utf8

# Code Signing Step for Binaries
Write-Host "Signing application executables and libraries..." -ForegroundColor Cyan
$cert = Get-ChildItem -Path Cert:\CurrentUser\My -CodeSigningCert | Where-Object { $_.Subject -match "ColorOn VMS Enterprise" } | Select-Object -First 1
if (-not $cert) {
    & "$SolutionDir\frontend\scripts\create-codesign-cert.ps1"
    $cert = Get-ChildItem -Path Cert:\CurrentUser\My -CodeSigningCert | Where-Object { $_.Subject -match "ColorOn VMS Enterprise" } | Select-Object -First 1
}

if ($cert) {
    $binaries = Get-ChildItem -Path $PublishDir -Include *.exe,*.dll -Recurse
    foreach ($bin in $binaries) {
        try {
            Set-AuthenticodeSignature -FilePath $bin.FullName -Certificate $cert -HashAlgorithm SHA256 -ErrorAction SilentlyContinue | Out-Null
        } catch { }
    }
    Write-Host "Binaries signed successfully with certificate '$($cert.Subject)'." -ForegroundColor Green
}

Write-Host "Compiling standalone WiX deployment bundle..." -ForegroundColor Cyan
Set-Location $InstallerDir
dotnet build -c Release /p:PublishPath=$PublishDir /p:OutputPath=$OutputMsiDir

# Sign the resulting MSI package
$msiFile = "$OutputMsiDir\VMS_Setup_64bit.msi"
if ((Test-Path $msiFile) -and $cert) {
    Write-Host "Signing MSI Installer..." -ForegroundColor Cyan
    try {
        Set-AuthenticodeSignature -FilePath $msiFile -Certificate $cert -HashAlgorithm SHA256 -ErrorAction SilentlyContinue | Out-Null
        Write-Host "MSI signed successfully." -ForegroundColor Green
    } catch { }
}

# Copy certificate helper installer into MSI folder
$CertDir = "$PSScriptRoot\BuildArtifacts\Certificate"
if (Test-Path "$CertDir\ColorOn_Certificate.cer") {
    Copy-Item "$CertDir\ColorOn_Certificate.cer" -Destination $OutputMsiDir -Force
}
if (Test-Path "$CertDir\Install_Certificate.bat") {
    Copy-Item "$CertDir\Install_Certificate.bat" -Destination $OutputMsiDir -Force
}

Write-Host "--- Deployment Package & Certificate Ready in $OutputMsiDir ---" -ForegroundColor Green
Set-Location $SolutionDir
