# Building Wallie MSIX

This document explains the MSIX build process for Wallie.

---

## Overview

The MSIX packaging pipeline consists of:

1. **Certificate creation** — Generate a self-signed code-signing certificate
2. **Asset generation** — Create placeholder MSIX assets (icons, splash screen)
3. **Publishing** — Compile and publish the app as self-contained
4. **Staging** — Prepare the package layout with manifest and assets
5. **Packaging** — Use `makeappx.exe` to create the `.msix` file
6. **Signing** — Sign the package with `signtool.exe`

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Windows 10/11 SDK](https://developer.microsoft.com/windows/downloads/windows-sdk/)
  - Includes `makeappx.exe` and `signtool.exe`

---

## Quick Start

### First-Time Build

```batch
build.bat msix
```

This automatically:
- Creates a self-signed certificate (`Wallie.pfx`, `Wallie.cer`)
- Generates placeholder assets
- Builds and signs `dist\Wallie.msix`

### Subsequent Builds

```batch
build-msix-quick.bat
```

Uses the existing certificate without prompting.

---

## Certificate Management

### Default Certificate

The first MSIX build creates a certificate with:
- **Subject**: `CN=Wallie Developer`
- **Password**: `Wallie!dev`
- **Validity**: 3 years

Files:
- `Wallie.pfx` — Private key (gitignored, keep secret)
- `Wallie.cer` — Public certificate (distribute to users)

### Recreate Certificate

```batch
# Set the certificate password environment variable first
set WALLIE_CERT_PASSWORD=YourSecurePassword
recreate-cert.bat
```

Or manually:
```powershell
# Use environment variable for security
$pass = ConvertTo-SecureString $env:WALLIE_CERT_PASSWORD -AsPlainText -Force
.\scripts\create-certificate.ps1 -Password $pass -Subject 'CN=Your Publisher'
```

**Important**: 
- The `Publisher` in `Wallie.App\Package.appxmanifest` must match the certificate subject exactly.
- Never commit the certificate password to source control. Use the `WALLIE_CERT_PASSWORD` environment variable.

---

## Installation

### Trust Certificate (First-Time, Admin Required)

```powershell
Import-Certificate -FilePath Wallie.cer -CertStoreLocation Cert:\LocalMachine\Root
```

### Install MSIX

```powershell
Add-AppxPackage -Path dist\Wallie.msix
```

### Uninstall

```powershell
Get-AppxPackage Wallie | Remove-AppxPackage
```

---

## Build Scripts

### `build.bat`

Main build wrapper:
- `build.bat` or `build.bat debug` — Debug build
- `build.bat release` — Release build
- `build.bat clean` — Clean all build artifacts
- `build.bat msix` — Full MSIX pipeline

### `recreate-cert.bat`

Deletes and recreates the certificate with default password.

### `build-msix-quick.bat`

Rebuilds MSIX using existing certificate (no prompts).

### `scripts\build-all.ps1`

Full pipeline:
1. Check for certificate, create if missing
2. Generate assets if needed
3. Build and sign MSIX

### `scripts\build-msix.ps1`

Core MSIX build script:
- Publishes app with `dotnet publish`
- Stages files and manifest
- Runs `makeappx.exe` to create package
- Signs with `signtool.exe`

### `scripts\create-certificate.ps1`

Creates a self-signed code-signing certificate:
```powershell
.\scripts\create-certificate.ps1 -Password $pass -Subject 'CN=Publisher Name'
```

### `scripts\generate-assets.ps1`

Generates placeholder MSIX assets (Square44x44Logo, Square150x150Logo, etc.) with Catppuccin Mocha colors.

---

## Manifest Configuration

Edit `Wallie.App\Package.appxmanifest` to customize:

- **Identity Name** — Package identifier
- **Publisher** — Must match certificate subject
- **Version** — Package version (increment for updates)
- **DisplayName** — App name in Start menu
- **Description** — App description

---

## Troubleshooting

### `makeappx.exe` or `signtool.exe` not found

Install the Windows SDK. The scripts search common install locations.

### Certificate subject mismatch

Ensure `<Identity Publisher="..."/>` in `Package.appxmanifest` matches the certificate subject exactly:
```powershell
# Check certificate subject
$cert = Get-PfxCertificate -FilePath Wallie.pfx
$cert.Subject
```

### SignTool fails with "algorithm not supported"

Update Windows SDK to a recent version.

### Users can't install: "certificate chain" error

Users must trust the certificate first:
```powershell
# Run as Administrator
Import-Certificate -FilePath Wallie.cer -CertStoreLocation Cert:\LocalMachine\Root
```

---

## Distribution

To distribute Wallie:

1. **Build the MSIX**: `build.bat msix`
2. **Distribute both files**:
   - `dist\Wallie.msix` — Installer
   - `Wallie.cer` — Certificate

Users must:
1. Trust the certificate (admin)
2. Install the MSIX

---

## Production Signing

For production releases, obtain a trusted code-signing certificate from a Certificate Authority (CA) instead of using a self-signed certificate. This eliminates the need for users to manually trust the certificate.

Replace the self-signed certificate:
```powershell
# Sign with production certificate
.\scripts\build-msix.ps1 -Pfx "path\to\production.pfx" -Password $securePass
```

---

## References

- [MSIX Packaging](https://docs.microsoft.com/windows/msix/)
- [MakeAppx.exe](https://docs.microsoft.com/windows/msix/package/create-app-package-with-makeappx-tool)
- [SignTool.exe](https://docs.microsoft.com/windows/win32/seccrypto/signtool)
- [Self-signed certificates](https://docs.microsoft.com/windows/msix/package/create-certificate-package-signing)
