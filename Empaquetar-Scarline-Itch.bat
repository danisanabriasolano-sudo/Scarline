@echo off
title Scarline - ZIP itch.io
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Scarline_Unity\Tools\Package-Scarline-Itch.ps1"
pause