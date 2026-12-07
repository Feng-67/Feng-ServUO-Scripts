@echo off
cd /d "%~dp0"
dotnet build -c Release
echo.
echo Done!
pause