@echo off
title Scarline Contact Racing ? Demo CC0
cd /d "C:\Users\Dynabook\Projects\Scarline\prototype\desktop\dist\playtest"
start "Scarline Server" powershell -NoExit -ExecutionPolicy Bypass -NoProfile -File "C:\Users\Dynabook\Projects\Scarline\prototype\desktop\dist\playtest\serve.ps1"
timeout /t 3 /nobreak >nul
start "" "http://127.0.0.1:49521/index.html?quality=high"
