@echo off
:: uninstall_startup.bat
:: Removes the Wallie startup shortcut so it no longer launches at login.

setlocal

set "SHORTCUT=%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\Wallie.lnk"

if exist "%SHORTCUT%" (
    del "%SHORTCUT%"
    echo Wallie removed from Windows startup.
) else (
    echo Wallie startup shortcut was not found. Nothing to remove.
)

echo.
pause
endlocal
