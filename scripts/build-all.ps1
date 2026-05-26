<#
.SYNOPSIS
    Full MSIX build pipeline: create cert if missing, then build and sign.
#>

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$pfxPath = Join-Path $repoRoot 'Wallie.pfx'
$cerPath = Join-Path $repoRoot 'Wallie.cer'

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Wallie MSIX Build Pipeline" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# ----- Check certificate ------------------------------------------------------

if (-not (Test-Path $pfxPath)) {
    Write-Host "Certificate not found. Creating..." -ForegroundColor Yellow
    if (-not $env:WALLIE_CERT_PASSWORD) {
        Write-Error "WALLIE_CERT_PASSWORD environment variable not set"
        exit 1
    }
    $pass = ConvertTo-SecureString $env:WALLIE_CERT_PASSWORD -AsPlainText -Force
    & (Join-Path $PSScriptRoot 'create-certificate.ps1') -Password $pass -Subject 'CN=Wallie Developer'
    Write-Host ""
} else {
    Write-Host "Certificate found: $pfxPath" -ForegroundColor Green
    Write-Host ""
}

# ----- Build MSIX -------------------------------------------------------------

Write-Host "Building MSIX package..." -ForegroundColor Cyan
if (-not $env:WALLIE_CERT_PASSWORD) {
    Write-Error "WALLIE_CERT_PASSWORD environment variable not set"
    exit 1
}
$pass = ConvertTo-SecureString $env:WALLIE_CERT_PASSWORD -AsPlainText -Force
& (Join-Path $PSScriptRoot 'build-msix.ps1') -Password $pass

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Build Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "MSIX package: dist\Wallie.msix" -ForegroundColor White
Write-Host "Certificate:  Wallie.cer (distribute to users)" -ForegroundColor White
Write-Host ""
Write-Host "To install on this machine:" -ForegroundColor Cyan
Write-Host "  1. Import-Certificate -FilePath Wallie.cer -CertStoreLocation Cert:\LocalMachine\Root" -ForegroundColor White
Write-Host "  2. Add-AppxPackage -Path dist\Wallie.msix" -ForegroundColor White
