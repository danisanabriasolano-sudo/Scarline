@echo off
title SCARLINE - MainRace (Unity 6000.6.12f1)
set "PROJECT=C:\Users\Dynabook\Projects\Scarline\Scarline_Unity"
set "UNITY=C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe"
if not exist "%UNITY%" (
  echo Instala Unity 6000.6.12f1 desde Hub.
  pause
  exit /b 1
)
echo Abriendo Scarline_Unity...
start "" "%UNITY%" -projectPath "%PROJECT%"
echo.
echo Cuando cargue: escena MainRace -^> Play.
echo Los arreglos de hoy estan en el Editor, NO en Scarline.exe de Builds\Windows.
pause