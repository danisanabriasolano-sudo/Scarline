@echo off
title Scarline - Build Windows (Unity)
cd /d "%~dp0"

echo Cierra el Unity Editor si tienes Scarline_Unity abierto.
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Scarline_Unity\Tools\Build-Unity-Player.ps1"
set "ERR=%ERRORLEVEL%"
if %ERR% neq 0 (
  echo.
  echo Build fallo. Revisa Scarline_Unity\Logs\unity-player-build.log
  pause
  exit /b %ERR%
)

echo.
echo Listo: Scarline_Unity\Builds\Windows\Scarline.exe
pause