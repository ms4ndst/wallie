@echo off
REM Recreate the certificate with the default dev password
cd /d "%~dp0"
echo Recreating certificate with default password...
powershell -ExecutionPolicy Bypass -Command "$pass = ConvertTo-SecureString 'Wallie!dev' -AsPlainText -Force; & '.\scripts\create-certificate.ps1' -Password $pass -Subject 'CN=Wallie Developer'"
echo.
echo Certificate recreated. Now run: .\build.bat msix
pause
