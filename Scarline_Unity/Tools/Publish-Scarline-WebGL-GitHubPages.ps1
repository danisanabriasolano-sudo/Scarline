param(
  [switch] $SkipBuild
)

$ErrorActionPreference = 'Stop'
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path

$BuildBat = Join-Path $RepoRoot "Build-Scarline-WebGL.bat"
$WebRoot = Join-Path $RepoRoot "Scarline_Unity\Builds\WebGL"
$Index = Join-Path $WebRoot "index.html"

if (-not $SkipBuild) {
  Write-Host "Compilando WebGL..."
  cmd /c "`"$BuildBat`""
  if ($LASTEXITCODE -ne 0) { throw "Build WebGL falló." }
}

if (-not (Test-Path $Index)) {
  throw "No existe $Index — ejecuta Build-Scarline-WebGL.bat."
}

$Worktree = Join-Path $RepoRoot ".gh-pages-worktree"
if (Test-Path $Worktree) {
  git -C $RepoRoot worktree remove -f $Worktree 2>$null
}

$hasGhPages = git -C $RepoRoot show-ref --verify --quiet refs/heads/gh-pages; $LASTEXITCODE -eq 0
if ($hasGhPages) {
  git -C $RepoRoot worktree add $Worktree gh-pages
} else {
  New-Item -ItemType Directory -Force -Path $Worktree | Out-Null
  git -C $Worktree init
  git -C $Worktree checkout -b gh-pages
  $remote = git -C $RepoRoot remote get-url origin
  git -C $Worktree remote add origin $remote
}

Get-ChildItem $Worktree -Force | Where-Object { $_.Name -ne '.git' } | Remove-Item -Recurse -Force
Copy-Item -Path (Join-Path $WebRoot '*') -Destination $Worktree -Recurse -Force

git -C $Worktree add -A
git -C $Worktree commit -m "Deploy Scarline Horizon WebGL $(Get-Date -Format 'yyyy-MM-dd HH:mm')" --allow-empty

Write-Host "Publicando rama gh-pages..."
git -C $Worktree push -f origin gh-pages

git -C $RepoRoot worktree remove -f $Worktree

Write-Host "Listo. En GitHub: Settings → Pages → Source: branch gh-pages, carpeta / (root)."