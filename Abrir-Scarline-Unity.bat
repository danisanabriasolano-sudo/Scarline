@echo off
title Abrir SCARLINE (Unity 6000.6.12f1)
set "PROJECT=C:\Users\Dynabook\Projects\Scarline\Scarline_Unity"
set "REQUIRED=6000.6.12f1"
set "UNITY=C:\Program Files\Unity\Hub\Editor\%REQUIRED%\Editor\Unity.exe"

if not exist "%PROJECT%\Assets\Scarline\Scenes\MainRace.unity" (
  echo No encuentro MainRace en:
  echo   %PROJECT%
  echo Abre esta carpeta en Unity Hub manualmente.
  pause
  exit /b 1
)

if not exist "%PROJECT%\ProjectSettings\ProjectVersion.txt" (
  echo Falta ProjectSettings\ProjectVersion.txt
  pause
  exit /b 1
)

findstr /C:"m_EditorVersion: %REQUIRED%" "%PROJECT%\ProjectSettings\ProjectVersion.txt" >nul
if errorlevel 1 (
  echo AVISO: el proyecto pide otra version de Unity.
  type "%PROJECT%\ProjectSettings\ProjectVersion.txt"
  echo Debe abrirse con %REQUIRED%.
)

if not exist "%UNITY%" (
  echo No esta instalado Unity %REQUIRED%.
  echo Cierra cualquier Unity 6000.0.x y instala %REQUIRED% desde Hub.
  echo Proyecto: %PROJECT%
  start "" "unityhub://"
  pause
  exit /b 1
)

echo Cierra cualquier Editor Unity abierto con otra version.
echo Abriendo %PROJECT%
echo Editor: %REQUIRED%
start "" "%UNITY%" -projectPath "%PROJECT%"
echo Luego en Unity: abre Assets/Scarline/Scenes/MainRace.unity y pulsa Play.
