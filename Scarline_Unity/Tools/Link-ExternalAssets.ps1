# Enlaza assets CC0 del repo UE hacia Unity (copia si no hay permiso de symlink)
$ErrorActionPreference = 'Stop'
$Root = Split-Path -Parent $PSScriptRoot
$Src = Join-Path (Split-Path -Parent $Root) 'Scarline_UE5\Content\ExternalAssets'
$Dst = Join-Path $Root 'Assets\ExternalAssets'

if (-not (Test-Path $Src)) {
  Write-Host "No encuentro: $Src"
  exit 1
}
New-Item -ItemType Directory -Force -Path (Split-Path $Dst) | Out-Null
if (Test-Path $Dst) {
  Write-Host "Ya existe $Dst — OK"
  exit 0
}
try {
  New-Item -ItemType Junction -Path $Dst -Target $Src | Out-Null
  Write-Host "Junction creado: $Dst -> $Src"
} catch {
  Copy-Item -Recurse -Force $Src $Dst
  Write-Host "Copiado a $Dst"
}