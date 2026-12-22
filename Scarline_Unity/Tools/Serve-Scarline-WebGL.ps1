param(
  [int] $Port = 18888
)

$ErrorActionPreference = 'Stop'
$ProjectPath = Split-Path -Parent $PSScriptRoot
$Root = Join-Path $ProjectPath "Builds\WebGL"
if (Test-Path (Join-Path $Root "index.html\index.html")) {
  $Root = Join-Path $Root "index.html"
}
$Index = Join-Path $Root "index.html"
if (-not (Test-Path $Index)) {
  Write-Error "No hay build WebGL. Ejecuta Build-Scarline-WebGL.bat primero."
}

Write-Host "Servidor Node + Chrome (puerto $Port)…"
Write-Host "Ctrl+C para parar."
& node (Join-Path $PSScriptRoot "Serve-Scarline-WebGL.mjs") $Port $Root