$ErrorActionPreference = 'Stop'
$ProjectPath = Split-Path -Parent $PSScriptRoot
$UnityExe = "C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe"
if (-not (Test-Path $UnityExe)) {
  $UnityExe = Get-ChildItem "$env:ProgramFiles\Unity\Hub\Editor\*\Editor\Unity.exe" -ErrorAction SilentlyContinue |
    Sort-Object FullName -Descending | Select-Object -First 1 -ExpandProperty FullName
}
if (-not $UnityExe) { throw "Unity Editor no encontrado." }

$Log = Join-Path $ProjectPath "Logs\unity-player-build.log"
New-Item -ItemType Directory -Force -Path (Split-Path $Log) | Out-Null

& $UnityExe -batchmode -nographics -quit `
  -projectPath $ProjectPath `
  -executeMethod Scarline.Editor.ScarlineProjectSetup.RunAllAndBuildWindows `
  -logFile $Log

if ($LASTEXITCODE -ne 0) {
  Get-Content $Log -Tail 40
  exit $LASTEXITCODE
}

Write-Host "OK: $ProjectPath\Builds\Windows\Scarline.exe"