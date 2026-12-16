@echo off
title Scarline - Publicar WebGL en GitHub Pages
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Scarline_Unity\Tools\Publish-Scarline-WebGL-GitHubPages.ps1" %*
if %ERRORLEVEL% neq 0 pause