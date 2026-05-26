<#
.SYNOPSIS
    Generate a simple .ico file for the tray icon.
#>

param()

$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$assetsDir = Join-Path $repoRoot 'Wallie.App\Assets'
$icoPath = Join-Path $assetsDir 'wallie.ico'

if (-not (Test-Path $assetsDir)) {
    New-Item -ItemType Directory -Path $assetsDir | Out-Null
}

Write-Host "Generating wallie.ico..." -ForegroundColor Cyan

Add-Type -AssemblyName System.Drawing

# Catppuccin Mocha colors
$base = [System.Drawing.Color]::FromArgb(30, 30, 46)      # #1e1e2e
$mauve = [System.Drawing.Color]::FromArgb(203, 166, 247)  # #cba6f7
$text = [System.Drawing.Color]::FromArgb(205, 214, 244)   # #cdd6f4

# Create 32x32 icon (standard tray icon size)
$bmp = New-Object System.Drawing.Bitmap(32, 32)
$graphics = [System.Drawing.Graphics]::FromImage($bmp)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias

# Background
$brush = New-Object System.Drawing.SolidBrush($base)
$graphics.FillRectangle($brush, 0, 0, 32, 32)

# Draw "W" letter
$font = New-Object System.Drawing.Font("Segoe UI", 18, [System.Drawing.FontStyle]::Bold)
$textBrush = New-Object System.Drawing.SolidBrush($mauve)
$format = New-Object System.Drawing.StringFormat
$format.Alignment = [System.Drawing.StringAlignment]::Center
$format.LineAlignment = [System.Drawing.StringAlignment]::Center
$rect = New-Object System.Drawing.RectangleF(0, 0, 32, 32)
$graphics.DrawString("W", $font, $textBrush, $rect, $format)

# Save as icon
$memStream = New-Object System.IO.MemoryStream
$bmp.Save($memStream, [System.Drawing.Imaging.ImageFormat]::Png)
$memStream.Position = 0

# Create ICO file manually
$icoStream = New-Object System.IO.FileStream($icoPath, [System.IO.FileMode]::Create)
$writer = New-Object System.IO.BinaryWriter($icoStream)

# ICO header
$writer.Write([UInt16]0)      # Reserved
$writer.Write([UInt16]1)      # Type: 1 = ICO
$writer.Write([UInt16]1)      # Number of images

# Image directory entry
$writer.Write([byte]32)       # Width
$writer.Write([byte]32)       # Height
$writer.Write([byte]0)        # Color palette
$writer.Write([byte]0)        # Reserved
$writer.Write([UInt16]1)      # Color planes
$writer.Write([UInt16]32)     # Bits per pixel
$pngData = $memStream.ToArray()
$writer.Write([UInt32]$pngData.Length)  # Size of image data
$writer.Write([UInt32]22)     # Offset to image data (6 + 16)

# Image data
$writer.Write($pngData)

$writer.Close()
$icoStream.Close()
$memStream.Close()

$graphics.Dispose()
$bmp.Dispose()

Write-Host "Created: $icoPath" -ForegroundColor Green
