# Fase 1 SCARLINE — descarga CC0 (Kenney vía OpenGameArt, Poly Haven directo).
# Sin login. Solo assets redistribuibles (CC0).

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$ext = Join-Path $root "Assets\ExternalAssets"
New-Item -ItemType Directory -Force -Path `
  "$ext\CarKenney", "$ext\RoadKenney", "$ext\NatureKenney", "$ext\PolyHaven\Textures", "$ext\PolyHaven\HDRI" | Out-Null

$zips = @(
  @{ Url = "https://opengameart.org/sites/default/files/kenney_car-kit_3.1.zip"; Out = "$ext\CarKenney\kenney_car-kit.zip" },
  @{ Url = "https://opengameart.org/sites/default/files/kenney_city-kit-roads_2.2.zip"; Out = "$ext\RoadKenney\kenney_city-kit-roads.zip" },
  @{ Url = "https://opengameart.org/sites/default/files/Nature%20Kit%20(2.1).zip"; Out = "$ext\NatureKenney\kenney_nature-kit.zip" }
)

foreach ($z in $zips) {
  if ((Test-Path $z.Out) -and (Get-Item $z.Out).Length -gt 100000) { Write-Host "OK zip $($z.Out)"; continue }
  Write-Host "Downloading $($z.Url)"
  Invoke-WebRequest -Uri $z.Url -OutFile $z.Out -UseBasicParsing
}

Add-Type -AssemblyName System.IO.Compression.FileSystem
function Expand-To($zip, $dest) {
  if (-not (Test-Path $zip)) { return }
  if (Test-Path $dest) { return }
  [System.IO.Compression.ZipFile]::ExtractToDirectory($zip, $dest)
}
Expand-To "$ext\CarKenney\kenney_car-kit.zip" "$ext\CarKenney\Models"
Expand-To "$ext\RoadKenney\kenney_city-kit-roads.zip" "$ext\RoadKenney\Models"
Expand-To "$ext\NatureKenney\kenney_nature-kit.zip" "$ext\NatureKenney\Models"

$ph = @(
  @{ Url = "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/asphalt_02/asphalt_02_diff_2k.jpg"; Out = "asphalt_02_diff_2k.jpg" },
  @{ Url = "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/asphalt_02/asphalt_02_nor_gl_2k.jpg"; Out = "asphalt_02_nor_gl_2k.jpg" },
  @{ Url = "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/asphalt_02/asphalt_02_rough_2k.jpg"; Out = "asphalt_02_rough_2k.jpg" },
  @{ Url = "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/concrete_floor_01/concrete_floor_01_diff_2k.jpg"; Out = "concrete_floor_01_diff_2k.jpg" },
  @{ Url = "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/concrete_floor_01/concrete_floor_01_nor_gl_2k.jpg"; Out = "concrete_floor_01_nor_gl_2k.jpg" },
  @{ Url = "https://dl.polyhaven.org/file/ph-assets/Textures/jpg/2k/concrete_floor_01/concrete_floor_01_rough_2k.jpg"; Out = "concrete_floor_01_rough_2k.jpg" }
)
foreach ($t in $ph) {
  $out = Join-Path "$ext\PolyHaven\Textures" $t.Out
  if (-not (Test-Path $out)) { Invoke-WebRequest $t.Url -OutFile $out -UseBasicParsing }
}

$hdrOut = "$ext\PolyHaven\HDRI\kloofendal_48d_partly_cloudy_puresky_2k.hdr"
if (-not (Test-Path $hdrOut)) {
  Invoke-WebRequest "https://dl.polyhaven.org/file/ph-assets/HDRIs/hdr/2k/kloofendal_48d_partly_cloudy_puresky_2k.hdr" -OutFile $hdrOut -UseBasicParsing
}

@"
Poly Haven assets — CC0 (https://polyhaven.com/license)
Kenney packs — CC0 via OpenGameArt mirrors (credit Kenney.nl optional)
"@ | Set-Content -Encoding UTF8 "$ext\PolyHaven\LICENSE.txt"

Write-Host "Listo. En Unity: Scarline / Phase 1 / Import All"