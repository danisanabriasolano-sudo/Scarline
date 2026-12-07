@echo off
title Scarline Contact Racing (Unity)
set "PROJECT=%~dp0Scarline_Unity"
set "UNITY=C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe"
if exist "%UNITY%" (
  start "" "%UNITY%" -projectPath "%PROJECT%"
  exit /b 0
)
start "" "unityhub://project/%PROJECT%"
echo Si no abre, en Unity Hub: Add -^> %PROJECT%
pause