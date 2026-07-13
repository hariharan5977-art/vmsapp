while ($true) {
    $result = aws sts get-caller-identity 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Output "AWS Login Successful!"
        Write-Output "Starting deployment..."
        .\deploy_to_fargate.ps1
        exit 0
    }
    Write-Output "Waiting for AWS login..."
    Start-Sleep -Seconds 5
}
