$ErrorActionPreference = 'Stop'
$ProjectPath = Split-Path -Parent $PSScriptRoot
$RepoRoot = Split-Path $ProjectPath -Parent
$WebRoot = Join-Path $ProjectPath "Builds\WebGL"
$Index = Join-Path $WebRoot "index.html"

if (-not (Test-Path $Index)) {
  throw "Compila antes: Build-Scarline-WebGL.bat"
}

$OutDir = Join-Path $ProjectPath "Builds"
$Zip = Join-Path $OutDir "Scarline-Horizon-Web.zip"
if (Test-Path $Zip) { Remove-Item $Zip -Force }

Compress-Archive -Path (Join-Path $WebRoot '*') -DestinationPath $Zip

Write-Host "ZIP para itch.io: $Zip"
Write-Host "En itch.io: Kind = HTML, marca 'This file will be played in the browser', sube el zip."