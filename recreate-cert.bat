@echo off
REM Recreate the certificate (password from WALLIE_CERT_PASSWORD env var)
cd /d "%~dp0"
echo Recreating certificate...
powershell -ExecutionPolicy Bypass -Command "if (-not $env:WALLIE_CERT_PASSWORD) { Write-Error 'WALLIE_CERT_PASSWORD environment variable not set'; exit 1 }; $pass = ConvertTo-SecureString $env:WALLIE_CERT_PASSWORD -AsPlainText -Force; & '.\scripts\create-certificate.ps1' -Password $pass -Subject 'CN=Wallie Developer'"
echo.
echo Certificate recreated. Now run: .\build.bat msix
pause
