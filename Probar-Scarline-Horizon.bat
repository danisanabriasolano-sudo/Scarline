@echo off
title Scarline Horizon — probar ahora
cd /d "%~dp0"

set "EXE=%~dp0Scarline_Unity\Builds\Windows\Scarline.exe"
set "WEB=%~dp0Scarline_Unity\Builds\WebGL\index.html\index.html"
if not exist "%WEB%" set "WEB=%~dp0Scarline_Unity\Builds\WebGL\index.html"

echo.
echo  [1] Windows (.exe)   [2] Navegador (WebGL)   [3] Ambos
echo.
choice /c 123 /n /m "Elige: "
if errorlevel 3 goto both
if errorlevel 2 goto web
goto win

:win
if not exist "%EXE%" (
  echo Falta el .exe. Ejecuta Build-Scarline-Unity.bat
  pause
  exit /b 1
)
cd /d "%~dp0Scarline_Unity\Builds\Windows"
start "" "Scarline.exe"
exit /b 0

:web
if not exist "%WEB%" (
  echo Falta WebGL. Ejecuta Build-Scarline-WebGL.bat
  pause
  exit /b 1
)
start "" cmd /c "%~dp0Jugar-Scarline-Web.bat"
exit /b 0

:both
call :win
call :web
exit /b 0