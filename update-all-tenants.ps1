$ErrorActionPreference = "Continue"
Set-Location $PSScriptRoot

Write-Host "==================================================" -ForegroundColor Yellow
Write-Host "  ExwhyzeeSP - Update All Tenant Databases" -ForegroundColor Yellow
Write-Host "==================================================" -ForegroundColor Yellow
Write-Host ""

$envFile = Join-Path $PSScriptRoot "src\ExwhyzeeSP.Web\.env"
if (-not (Test-Path $envFile)) {
    Write-Host "ERROR: .env file not found at $envFile" -ForegroundColor Red
    exit 1
}

Write-Host "Building ExwhyzeeSP.Master once..." -ForegroundColor Cyan
dotnet build src/ExwhyzeeSP.Master
if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed. Aborting database updates." -ForegroundColor Red
    exit 1
}

$tenants = Get-Content $envFile | Where-Object { $_ -match '^TENANT_\d+_CONNECTION=' }
if (-not $tenants) {
    Write-Host "No TENANT_n_CONNECTION entries found in .env" -ForegroundColor Yellow
    exit 0
}

$passed = 0
$failed = 0

foreach ($line in $tenants) {
    $parts = $line -split '=', 2
    $name = $parts[0]
    $conn = $parts[1].Trim().Trim('"')

    Write-Host ""
    Write-Host "=== Updating $name ===" -ForegroundColor Cyan
    dotnet ef database update --no-build --project src/ExwhyzeeSP.Data --startup-project src/ExwhyzeeSP.Master --context ApplicationDbContext --connection "$conn"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "[OK] $name updated successfully." -ForegroundColor Green
        $passed++
    } else {
        Write-Host "[FAILED] $name failed to update." -ForegroundColor Red
        $failed++
    }
}

Write-Host ""
Write-Host "==================================================" -ForegroundColor Yellow
Write-Host "  Finished! Succeeded: $passed | Failed: $failed" -ForegroundColor Yellow
Write-Host "==================================================" -ForegroundColor Yellow
