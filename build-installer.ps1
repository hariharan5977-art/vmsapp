$SolutionDir = Get-Location
$AppProject = "$SolutionDir\VmsDesktopSolution\Vms.Desktop\Vms.Desktop.csproj"
$BridgeProject = "$SolutionDir\TvtBridge\TvtBridge.csproj"
$PublishDir = "$SolutionDir\BuildArtifacts\VMS_Publish"
$InstallerDir = "$SolutionDir\VMS.Installer"
$OutputMsiDir = "$SolutionDir\BuildArtifacts\MSI"
$SdkPath = "$SolutionDir\NetSdk.csharp.win.1.3.2.202512011718\Windows\bin_release\Release_vcx_x64"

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

# 2. Define components in their respective directories
foreach ($file in $files) {
    if ($file.Name -eq "Vms.Desktop.exe") { continue } # Handled in Package.wxs
    
    $relPath = $file.FullName.Replace($PublishDir + "\", "")
    $relDir = Split-Path $relPath
    $dirId = Get-DirId $relDir
    
    $id = "file_" + $relPath.Replace("\", "_").Replace("-", "_").Replace(".", "_").Replace(" ", "_")
    $guid = [Guid]::NewGuid().ToString("B")
    
    $xml += "      <Component Bitness='always64' Guid='$guid' Directory='$dirId'>"
    $xml += "<File Id='$id' Source='`$(var.PublishPath)\$relPath' KeyPath='yes'/></Component>`n"
}

$xml += "    </ComponentGroup>`n  </Fragment>`n</Wix>"
$xml | Out-File -FilePath "$SolutionDir\VMS.Installer\Dependencies.wxs" -Encoding utf8

Write-Host "Compiling standalone WiX deployment bundle..." -ForegroundColor Cyan
Set-Location $InstallerDir
dotnet build -c Release /p:PublishPath=$PublishDir /p:OutputPath=$OutputMsiDir

Write-Host "--- Deployment Package Ready in $OutputMsiDir ---" -ForegroundColor Green
Set-Location $SolutionDir
