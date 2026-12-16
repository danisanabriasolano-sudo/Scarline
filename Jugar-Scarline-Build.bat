@echo off
title Scarline Contact Racing
set "EXE=%~dp0Scarline_Unity\Builds\Windows\Scarline.exe"
if exist "%EXE%" (
  cd /d "%~dp0Scarline_Unity\Builds\Windows"
  start "" "Scarline.exe"
  exit /b 0
)
echo No existe el build. Ejecuta Build-Scarline-Unity.bat en la raiz del repo (o Scarline -^> Build Windows Player en Unity).
pause