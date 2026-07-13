$ErrorActionPreference = "Stop"

$stackName = "vms-fargate-stack"
$templateFile = "vms-fargate.yaml"
$zipFile = "vms-source.zip"
$tempDir = "tmp_deploy"

# 1. Query main stack outputs
Write-Output "Querying main stack outputs..."
$outputs = aws cloudformation describe-stacks --stack-name $stackName --region ap-south-1 --query "Stacks[0].Outputs" --output json | ConvertFrom-Json

$s3Bucket = ($outputs | Where-Object { $_.OutputKey -eq "S3BucketName" }).OutputValue
$albDns = ($outputs | Where-Object { $_.OutputKey -eq "ALBDNSName" }).OutputValue

if (-not $s3Bucket) {
    Write-Error "Could not retrieve S3 bucket name from stack outputs!"
    exit 1
}
Write-Output "Target S3 Bucket: $s3Bucket"
Write-Output "Target ALB DNS: http://$albDns"

# 2. Package Source Code (Excluding unnecessary files)
Write-Output "Preparing source zip file..."
if (Test-Path $tempDir) { Remove-Item -Recurse -Force $tempDir }
if (Test-Path $zipFile) { Remove-Item -Force $zipFile }

New-Item -ItemType Directory -Path $tempDir | Out-Null
New-Item -ItemType Directory -Path "$tempDir/TvtBridge" | Out-Null
New-Item -ItemType Directory -Path "$tempDir/VmsWanGateway" | Out-Null
New-Item -ItemType Directory -Path "$tempDir/TvtVms" | Out-Null

Copy-Item -Path "TvtBridge/*" -Destination "$tempDir/TvtBridge" -Recurse -Exclude "bin","obj","publish","publish_run" -Force
Copy-Item -Path "VmsWanGateway/*" -Destination "$tempDir/VmsWanGateway" -Recurse -Exclude "bin","obj","publish","publish_run" -Force
Copy-Item -Path "TvtVms/*" -Destination "$tempDir/TvtVms" -Recurse -Exclude "bin","obj","publish","publish_run" -Force

$sdkTargetDir = "$tempDir/NetSdk.csharp.win.1.3.2.202512011718/Windows/bin_release/Release_vcx_x64"
New-Item -ItemType Directory -Path $sdkTargetDir -Force | Out-Null
Copy-Item -Path "NetSdk.csharp.win.1.3.2.202512011718/Windows/bin_release/Release_vcx_x64/*.dll" -Destination $sdkTargetDir -Force
Copy-Item -Path "NetSdk.csharp.win.1.3.2.202512011718/Windows/bin_release/Release_vcx_x64/*.drv" -Destination $sdkTargetDir -Force
Copy-Item -Path "docker-compose.yml" -Destination "$tempDir/docker-compose.yml" -Force

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$sourcePath = (Resolve-Path $tempDir).Path
$archive = [System.IO.Compression.ZipFile]::Open($zipFile, [System.IO.Compression.ZipArchiveMode]::Create)
Get-ChildItem -Path $sourcePath -Recurse | Where-Object { -not $_.PSIsContainer } | ForEach-Object {
    $relativeName = $_.FullName.Substring($sourcePath.Length + 1).Replace("\", "/")
    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $_.FullName, $relativeName)
}
$archive.Dispose()
Remove-Item -Recurse -Force $tempDir

Write-Output "Source code packaged successfully ($zipFile)."

# 3. Upload to S3
Write-Output "Uploading source code to regional S3 bucket..."
Write-Output "Uploading to ap-south-1 bucket '$s3Bucket'..."
aws s3 cp $zipFile "s3://$s3Bucket/vms-source.zip" --region ap-south-1
Remove-Item -Force $zipFile

# 4. Trigger CodeBuild Builds
Write-Output "Triggering cloud build for Gateway in AWS CodeBuild..."
$gatewayBuildJson = aws codebuild start-build --project-name vms-gateway-builder --region ap-south-1 --output json | ConvertFrom-Json
$gatewayBuildId = $gatewayBuildJson.build.id
Write-Output "Gateway Build Started (ap-south-1): $gatewayBuildId"

# 5. Monitor Build
Write-Output "Monitoring build progress..."
$gatewayDone = $false

while (-not $gatewayDone) {
    Start-Sleep -Seconds 15
    $statusJson = aws codebuild batch-get-builds --ids $gatewayBuildId --region ap-south-1 --output json | ConvertFrom-Json
    $status = $statusJson.builds[0].buildStatus
    Write-Output "  Gateway Build Status: $status"
    if ($status -eq "SUCCEEDED") {
        $gatewayDone = $true
        Write-Output "  Gateway Build completed successfully!"
    } elseif ($status -eq "FAILED" -or $status -eq "FAULT" -or $status -eq "STOPPED") {
        Write-Error "Gateway Build failed with status: $status"
        exit 1
    }
}

Write-Output "Forcing ECS service redeployment to pick up new Gateway image..."
aws ecs update-service --cluster "vms-cluster" --service "vms-wan-gateway-service" --force-new-deployment --region ap-south-1 | Out-Null

Write-Output "Gateway Redeployed Successfully!"
