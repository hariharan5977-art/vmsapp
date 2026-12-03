# deploy_to_fargate.ps1
# Automates the cloud build and deployment to AWS ECS Fargate using a dual-region strategy

$ErrorActionPreference = "Stop"

$stackName = "vms-fargate-stack"
$builderStackName = "vms-bridge-builder-stack"
$templateFile = "vms-fargate.yaml"
$builderTemplateFile = "vms-bridge-builder.yaml"
$zipFile = "vms-source.zip"
$tempDir = "tmp_deploy"

# 1. Deploy CloudFormation Stack in ap-south-1 (Mumbai)
Write-Output "Step 1: Deploying main AWS CloudFormation stack '$stackName' in ap-south-1..."
aws cloudformation deploy `
  --template-file $templateFile `
  --stack-name $stackName `
  --capabilities CAPABILITY_NAMED_IAM `
  --region ap-south-1

# 2. Retrieve Stack Outputs
Write-Output "Step 2: Querying main stack outputs..."
$outputs = aws cloudformation describe-stacks --stack-name $stackName --region ap-south-1 --query "Stacks[0].Outputs" --output json | ConvertFrom-Json

$s3Bucket = ($outputs | Where-Object { $_.OutputKey -eq "S3BucketName" }).OutputValue
$albDns = ($outputs | Where-Object { $_.OutputKey -eq "ALBDNSName" }).OutputValue

if (-not $s3Bucket) {
    Write-Error "Could not retrieve S3 bucket name from stack outputs!"
    exit 1
}
Write-Output "Target S3 Bucket: $s3Bucket"
Write-Output "Target ALB DNS: http://$albDns"

# 3. Deploy CodeBuild Stack in us-east-1 (N. Virginia)
Write-Output "Step 3: Deploying Windows CodeBuild stack '$builderStackName' in us-east-1..."
aws cloudformation deploy `
  --template-file $builderTemplateFile `
  --stack-name $builderStackName `
  --parameter-overrides S3BucketName=$s3Bucket `
  --capabilities CAPABILITY_NAMED_IAM `
  --region us-east-1

Write-Output "Windows Builder stack deployed successfully in us-east-1."

# Retrieve Builder Stack Outputs
Write-Output "Querying builder stack outputs..."
$builderOutputs = aws cloudformation describe-stacks --stack-name $builderStackName --region us-east-1 --query "Stacks[0].Outputs" --output json | ConvertFrom-Json
$s3BucketUsEast1 = ($builderOutputs | Where-Object { $_.OutputKey -eq "S3BucketName" }).OutputValue

if (-not $s3BucketUsEast1) {
    Write-Error "Could not retrieve S3 bucket name from builder stack outputs!"
    exit 1
}
Write-Output "Target S3 Bucket (us-east-1): $s3BucketUsEast1"


# 4. Package Source Code (Excluding unnecessary files)
Write-Output "Step 4: Preparing source zip file..."
if (Test-Path $tempDir) { Remove-Item -Recurse -Force $tempDir }
if (Test-Path $zipFile) { Remove-Item -Force $zipFile }

New-Item -ItemType Directory -Path $tempDir | Out-Null
New-Item -ItemType Directory -Path "$tempDir/TvtBridge" | Out-Null
New-Item -ItemType Directory -Path "$tempDir/VmsWanGateway" | Out-Null
New-Item -ItemType Directory -Path "$tempDir/TvtVms" | Out-Null

# Copy source folders (excluding bin/obj/publish/publish_run to keep size small)
Copy-Item -Path "TvtBridge/*" -Destination "$tempDir/TvtBridge" -Recurse -Exclude "bin","obj","publish","publish_run" -Force
Copy-Item -Path "VmsWanGateway/*" -Destination "$tempDir/VmsWanGateway" -Recurse -Exclude "bin","obj","publish","publish_run" -Force
Copy-Item -Path "TvtVms/*" -Destination "$tempDir/TvtVms" -Recurse -Exclude "bin","obj","publish","publish_run" -Force

# Create SDK target dir and copy ONLY the necessary DLLs to prevent document file locks
$sdkTargetDir = "$tempDir/NetSdk.csharp.win.1.3.2.202512011718/Windows/bin_release/Release_vcx_x64"
New-Item -ItemType Directory -Path $sdkTargetDir -Force | Out-Null
Copy-Item -Path "NetSdk.csharp.win.1.3.2.202512011718/Windows/bin_release/Release_vcx_x64/*.dll" -Destination $sdkTargetDir -Force
Copy-Item -Path "NetSdk.csharp.win.1.3.2.202512011718/Windows/bin_release/Release_vcx_x64/*.drv" -Destination $sdkTargetDir -Force
Copy-Item -Path "docker-compose.yml" -Destination "$tempDir/docker-compose.yml" -Force
Copy-Item -Path "*.ps1" -Destination $tempDir -Force

# Zip it (with forward slashes for Linux compatibility)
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

# 5. Upload to S3
Write-Output "Step 5: Uploading source code to regional S3 buckets..."
Write-Output "Uploading to ap-south-1 bucket '$s3Bucket'..."
aws s3 cp $zipFile "s3://$s3Bucket/vms-source.zip" --region ap-south-1
Write-Output "Uploading to us-east-1 buckets..."
aws s3 cp $zipFile "s3://vms-build-source-us-east-1-923520717095/vms-bridge-source.zip" --region us-east-1
aws s3 cp $zipFile "s3://$s3BucketUsEast1/vms-bridge-source.zip" --region us-east-1
Remove-Item -Force $zipFile

# 6. Trigger CodeBuild Builds
Write-Output "Step 6: Triggering cloud builds in AWS CodeBuild..."
$gatewayBuildJson = aws codebuild start-build --project-name vms-gateway-builder --region ap-south-1 --output json | ConvertFrom-Json
$bridgeBuildJson = aws codebuild start-build --project-name vms-bridge-builder --region us-east-1 --output json | ConvertFrom-Json

$gatewayBuildId = $gatewayBuildJson.build.id
$bridgeBuildId = $bridgeBuildJson.build.id

Write-Output "Gateway Build Started (ap-south-1): $gatewayBuildId"
Write-Output "Bridge Build Started (us-east-1): $bridgeBuildId"

# 7. Monitor Builds
Write-Output "Step 7: Monitoring build progress (this will take several minutes)..."
$gatewayDone = $false
$bridgeDone = $false

while (-not ($gatewayDone -and $bridgeDone)) {
    Start-Sleep -Seconds 20

    if (-not $gatewayDone) {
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

    if (-not $bridgeDone) {
        $statusJson = aws codebuild batch-get-builds --ids $bridgeBuildId --region us-east-1 --output json | ConvertFrom-Json
        $status = $statusJson.builds[0].buildStatus
        Write-Output "  Bridge Build Status: $status"
        if ($status -eq "SUCCEEDED") {
            $bridgeDone = $true
            Write-Output "  Bridge Build completed successfully!"
        } elseif ($status -eq "FAILED" -or $status -eq "FAULT" -or $status -eq "STOPPED") {
            Write-Error "Bridge Build failed with status: $status"
            exit 1
        }
    }
}

Write-Output "Deployment Finished!"
Write-Output "Public API Gateway Health Check Endpoint: http://$albDns/wan/health"
Write-Output "If your mobile carrier blocks Port 80, try Port 8080: http://$albDns:8080/wan/health"
Write-Output "Toggle 'WAN/REMOTE ACCESS' in your desktop client and enter: $albDns or $albDns:8080"
