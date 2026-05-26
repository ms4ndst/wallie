<#
.SYNOPSIS
    Generate placeholder MSIX asset images.
#>

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$assetsDir = Join-Path $repoRoot 'Wallie.App\Assets'

if (-not (Test-Path $assetsDir)) {
    New-Item -ItemType Directory -Path $assetsDir | Out-Null
}

Write-Host "Generating placeholder assets in $assetsDir" -ForegroundColor Cyan

# Catppuccin Mocha colors
$base = [System.Drawing.Color]::FromArgb(30, 30, 46)      # #1e1e2e
$mauve = [System.Drawing.Color]::FromArgb(203, 166, 247)  # #cba6f7
$text = [System.Drawing.Color]::FromArgb(205, 214, 244)   # #cdd6f4

function New-PlaceholderImage {
    param([int]$width, [int]$height, [string]$path, [string]$label)
    
    Add-Type -AssemblyName System.Drawing
    $bmp = New-Object System.Drawing.Bitmap($width, $height)
    $graphics = [System.Drawing.Graphics]::FromImage($bmp)
    
    # Background
    $brush = New-Object System.Drawing.SolidBrush($base)
    $graphics.FillRectangle($brush, 0, 0, $width, $height)
    
    # Border
    $pen = New-Object System.Drawing.Pen($mauve, 4)
    $graphics.DrawRectangle($pen, 2, 2, $width - 4, $height - 4)
    
    # Text
    $font = New-Object System.Drawing.Font("Segoe UI", [Math]::Max(12, $width / 15), [System.Drawing.FontStyle]::Bold)
    $textBrush = New-Object System.Drawing.SolidBrush($text)
    $format = New-Object System.Drawing.StringFormat
    $format.Alignment = [System.Drawing.StringAlignment]::Center
    $format.LineAlignment = [System.Drawing.StringAlignment]::Center
    $rect = New-Object System.Drawing.RectangleF(0, 0, $width, $height)
    $graphics.DrawString($label, $font, $textBrush, $rect, $format)
    
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $graphics.Dispose()
    $bmp.Dispose()
    
    Write-Host "  Created: $path" -ForegroundColor Gray
}

New-PlaceholderImage 44 44 (Join-Path $assetsDir 'Square44x44Logo.png') 'W'
New-PlaceholderImage 150 150 (Join-Path $assetsDir 'Square150x150Logo.png') 'Wallie'
New-PlaceholderImage 310 150 (Join-Path $assetsDir 'Wide310x150Logo.png') 'Wallie'
New-PlaceholderImage 50 50 (Join-Path $assetsDir 'StoreLogo.png') 'W'
New-PlaceholderImage 620 300 (Join-Path $assetsDir 'SplashScreen.png') 'Wallie'

Write-Host ""
Write-Host "Asset generation complete!" -ForegroundColor Green
