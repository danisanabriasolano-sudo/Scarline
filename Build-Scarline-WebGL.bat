@echo off
title Scarline - Build WebGL (navegador)
cd /d "%~dp0"

echo Cierra el Unity Editor si tienes Scarline_Unity abierto.
echo Necesitas el modulo WebGL en Unity Hub (Add modules).
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Scarline_Unity\Tools\Build-Unity-WebGL.ps1"
set "ERR=%ERRORLEVEL%"
if %ERR% neq 0 (
  echo.
  echo Build fallo. Revisa Scarline_Unity\Logs\unity-webgl-build.log
  pause
  exit /b %ERR%
)

echo.
echo Listo: Scarline_Unity\Builds\WebGL
echo Para jugar: Jugar-Scarline-Web.bat
pause