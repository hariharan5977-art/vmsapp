$ErrorActionPreference = "Stop"

$builderStackName = "vms-bridge-builder-stack"
$zipFile = "vms-source.zip"
$tempDir = "tmp_deploy"

# 1. Retrieve Stack Outputs from us-east-1
Write-Output "Step 1: Querying builder stack outputs in us-east-1..."
$builderOutputs = aws cloudformation describe-stacks --stack-name $builderStackName --region us-east-1 --query "Stacks[0].Outputs" --output json | ConvertFrom-Json
$s3BucketUsEast1 = ($builderOutputs | Where-Object { $_.OutputKey -eq "S3BucketName" }).OutputValue

if (-not $s3BucketUsEast1) {
    Write-Error "Could not retrieve S3 bucket name from builder stack outputs!"
    exit 1
}
Write-Output "Target S3 Bucket (us-east-1): $s3BucketUsEast1"

# 2. Package Source Code
Write-Output "Step 2: Preparing source zip file..."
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
Copy-Item -Path "*.ps1" -Destination $tempDir -Force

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

# 3. Upload to S3 in us-east-1
Write-Output "Step 3: Uploading source code to us-east-1 S3 buckets..."
aws s3 cp $zipFile "s3://vms-build-source-us-east-1-923520717095/vms-bridge-source.zip" --region us-east-1
aws s3 cp $zipFile "s3://$s3BucketUsEast1/vms-bridge-source.zip" --region us-east-1
Remove-Item -Force $zipFile

# 4. Trigger CodeBuild for Bridge
Write-Output "Step 4: Triggering cloud build for Bridge in AWS CodeBuild (us-east-1)..."
$bridgeBuildJson = aws codebuild start-build --project-name vms-bridge-builder --region us-east-1 --output json | ConvertFrom-Json
$bridgeBuildId = $bridgeBuildJson.build.id
Write-Output "Bridge Build Started (us-east-1): $bridgeBuildId"

# 5. Monitor Build Progress
Write-Output "Step 5: Monitoring build progress..."
$bridgeDone = $false

while (-not $bridgeDone) {
    Start-Sleep -Seconds 20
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

Write-Output "Bridge Redeployed Successfully!"

# 6. Force ECS service to use the new image
Write-Output "Step 6: Forcing ECS service redeployment to pick up new image..."
$ecsCluster = "vms-cluster"
$ecsService = "tvt-bridge-service"
aws ecs update-service --cluster $ecsCluster --service $ecsService --force-new-deployment --region ap-south-1 | Out-Null

# Wait for the new task to reach RUNNING
Write-Output "Waiting for new ECS task to become RUNNING (up to 5 minutes)..."
$maxWait = 60   # 60 x 5s = 5 minutes
$waited = 0
$prevTaskArn = ""
$newTaskArn = ""

# Grab current task ARN before redeployment settles
$currentTasks = aws ecs list-tasks --cluster $ecsCluster --family tvt-bridge-task --desired-status RUNNING --region ap-south-1 --query "taskArns" --output json | ConvertFrom-Json
if ($currentTasks.Count -gt 0) { $prevTaskArn = $currentTasks[0] }

while ($waited -lt $maxWait) {
    Start-Sleep -Seconds 5
    $waited++

    $runningTasks = aws ecs list-tasks --cluster $ecsCluster --family tvt-bridge-task --desired-status RUNNING --region ap-south-1 --query "taskArns" --output json | ConvertFrom-Json
    foreach ($arn in $runningTasks) {
        if ($arn -ne $prevTaskArn) {
            $newTaskArn = $arn
            break
        }
    }

    if ($newTaskArn) {
        $taskId = ($newTaskArn -split "/")[-1]
        $taskInfo = aws ecs describe-tasks --cluster $ecsCluster --tasks $taskId --region ap-south-1 --query "tasks[0].{Status:lastStatus,Image:containers[0].imageDigest}" --output json | ConvertFrom-Json
        Write-Output "  New task $taskId started! Status=$($taskInfo.Status) Image=$($taskInfo.Image)"
        break
    } else {
        Write-Output "  [$waited/$maxWait] Waiting for new task... ($([int]($waited*5))s elapsed)"
    }
}

if (-not $newTaskArn) {
    Write-Warning "New task did not appear within timeout. Check ECS console."
} else {
    Write-Output "Full deploy complete! New bridge task is RUNNING."
}

