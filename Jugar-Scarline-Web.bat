@echo off
title Scarline - Navegador
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Scarline_Unity\Tools\Serve-Scarline-WebGL.ps1"