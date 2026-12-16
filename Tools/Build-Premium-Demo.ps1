# Demo Windows: assets CC0 + ejecutable (playtest BUILD 2.x) — no requiere UE para jugar
$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $PSScriptRoot
$Playtest = Join-Path $Root 'prototype\playtest'
$Desk = Join-Path $Root 'prototype\desktop'
$Dist = Join-Path $Desk 'dist'
$Assets = Join-Path $Playtest 'assets'

Write-Host 'Descargando assets CC0 (Poly Haven + vehiculo)...'
New-Item -ItemType Directory -Force -Path $Assets\textures, $Assets\vehicles, $Assets\hdri | Out-Null
$urls = @{
  'textures/clean_asphalt_diff_2k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/clean_asphalt/clean_asphalt_diff_2k.jpg'
  'textures/clean_asphalt_nor_gl_2k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/clean_asphalt/clean_asphalt_nor_gl_2k.jpg'
  'textures/clean_asphalt_rough_2k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/clean_asphalt/clean_asphalt_rough_2k.jpg'
  'textures/clean_asphalt_ao_2k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/clean_asphalt/clean_asphalt_ao_2k.jpg'
  'textures/grass_diff_1k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/ground_grey_lyngby_ground/ground_grey_lyngby_ground_diff_1k.jpg'
  'textures/grass_nor_gl_1k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/ground_grey_lyngby_ground/ground_grey_lyngby_ground_nor_gl_1k.jpg'
  'textures/grass_rough_1k.jpg' = 'https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/ground_grey_lyngby_ground/ground_grey_lyngby_ground_rough_1k.jpg'
  'hdri/sky_1k.hdr' = 'https://dl.polyhaven.org/file/ph-assets/HDRIs/hdr/1k/venice_sunset_1k.hdr'
}
foreach ($e in $urls.GetEnumerator()) {
  $dest = Join-Path $Assets $e.Key
  if (-not (Test-Path $dest) -or (Get-Item $dest).Length -lt 8KB) {
    Write-Host "  $($e.Key)"
    Invoke-WebRequest -Uri $e.Value -OutFile $dest -UseBasicParsing
  }
}
$glb = Join-Path $Assets 'vehicles/Spectral_GT_RS_CC0.glb'
if (-not (Test-Path $glb)) {
  Invoke-WebRequest -Uri 'https://jaronkbragg7337.github.io/spectral-gt-rs/spectral_gt_rs_game_ready.glb' -OutFile $glb -UseBasicParsing
}

& (Join-Path $Desk 'Build-ScarlineExe.ps1')

$DemoExe = Join-Path $Dist 'Scarline-Contact-Racing.exe'
Copy-Item (Join-Path $Dist 'Scarline.exe') $DemoExe -Force
@'
@echo off
title Scarline Contact Racing — Demo CC0
cd /d "%~dp0playtest"
start "Scarline Server" powershell -NoExit -ExecutionPolicy Bypass -NoProfile -File "%~dp0playtest\serve.ps1"
timeout /t 3 /nobreak >nul
if exist "%~dp0playtest\.scarline-port" (set /p PORT=<"%~dp0playtest\.scarline-port') & start "" "http://127.0.0.1:%PORT%/index.html?quality=high"
else start "" "http://127.0.0.1:49521/index.html?quality=high"
'@ | Set-Content -Encoding ASCII (Join-Path $Dist 'Scarline-Contact-Racing-Demo.bat')

$DeskOut = Join-Path $env:USERPROFILE 'Desktop'
if (Test-Path $DeskOut) {
  Copy-Item $DemoExe (Join-Path $DeskOut 'Scarline-Contact-Racing.exe') -Force -ErrorAction SilentlyContinue
  Copy-Item (Join-Path $Dist 'Scarline-Contact-Racing-Demo.bat') (Join-Path $DeskOut 'Scarline-Contact-Racing-Demo.bat') -Force -ErrorAction SilentlyContinue
}
Write-Host ""
Write-Host "DEMO LISTA (assets CC0 + launcher):"
Write-Host "  $DemoExe"
Write-Host "  $Dist\Scarline-Contact-Racing-Demo.bat"
Write-Host ""
Write-Host "Esto es DEMO pulida, no AAA de consola. AAA = empaquetar UE (Tools\Build-Scarline.ps1)."