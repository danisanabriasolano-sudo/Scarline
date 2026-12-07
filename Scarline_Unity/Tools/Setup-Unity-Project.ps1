# Instala Unity CLI + Editor (si falta) y prepara Scarline_Unity en batch mode
$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$ProjectPath = $ProjectRoot
$Log = Join-Path $ProjectRoot 'Logs\unity-setup.log'
New-Item -ItemType Directory -Force -Path (Split-Path $Log) | Out-Null

function Find-UnityEditor {
  $candidates = @(
    "$env:ProgramFiles\Unity\Hub\Editor\*\Editor\Unity.exe",
    "$env:LOCALAPPDATA\Programs\Unity\Hub\Editor\*\Editor\Unity.exe"
  )
  foreach ($pat in $candidates) {
    $hit = Get-Item $pat -ErrorAction SilentlyContinue | Sort-Object FullName -Descending | Select-Object -First 1
    if ($hit) { return $hit.FullName }
  }
  return $null
}

Write-Host "1) Enlazando ExternalAssets..."
& (Join-Path $PSScriptRoot 'Link-ExternalAssets.ps1')

$UnityExe = Find-UnityEditor
if (-not $UnityExe) {
  Write-Host "2) Unity Editor no detectado. Instalando Unity CLI (requiere internet)..."
  if (-not (Get-Command unity -ErrorAction SilentlyContinue)) {
    Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force
    irm https://unity.com/install.ps1 | iex
  }
  $UnityCli = "$env:LOCALAPPDATA\Unity\bin\unity.exe"
  if (-not (Test-Path $UnityCli)) {
    Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force
    irm https://unity.com/install.ps1 | iex
    $UnityCli = "$env:LOCALAPPDATA\Unity\bin\unity.exe"
  }
  Write-Host "3) Instalando Unity 6000.3.30f1 (puede tardar 15-40 min)..."
  & $UnityCli install 6000.3.30f1 -y --accept-eula --set-default --cm
  $UnityExe = Find-UnityEditor
}

if (-not $UnityExe) {
  Write-Host ""
  Write-Host "No pude instalar el Editor automáticamente."
  Write-Host "Abre Unity Hub -> Installs -> Install Editor (6000.x o 2022.3 LTS con URP)."
  Write-Host "Luego vuelve a ejecutar este script."
  Start-Process "unityhub://"
  exit 1
}

Write-Host "Unity: $UnityExe"
Write-Host "4) Importando paquetes y setup Scarline (batchmode)..."
& $UnityExe -batchmode -nographics -quit `
  -projectPath $ProjectPath `
  -executeMethod Scarline.Editor.ScarlineProjectSetup.RunAll `
  -logFile $Log

if ($LASTEXITCODE -ne 0) {
  Write-Host "Batch mode terminó con código $LASTEXITCODE. Log: $Log"
  Get-Content $Log -Tail 40 -ErrorAction SilentlyContinue
  exit $LASTEXITCODE
}

Write-Host "Listo. Abriendo proyecto en Unity Hub..."
Start-Process "unityhub://project/$ProjectPath"
Write-Host "En Unity: pulsa Play en MainRace."