@echo off
REM Quick rebuild of MSIX using existing certificate
cd /d "%~dp0"
echo Building MSIX package (assuming cert exists)...
powershell -ExecutionPolicy Bypass -NoProfile -File "%~dp0scripts\build-msix.ps1"
pause
