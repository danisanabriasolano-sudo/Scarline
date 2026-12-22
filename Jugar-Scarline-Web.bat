@echo off
title Scarline - Chrome (WebGL)
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Scarline_Unity\Tools\Serve-Scarline-WebGL.ps1" -Port 18888