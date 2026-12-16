param(
  [int] $Port = 8765
)

$ErrorActionPreference = 'Stop'
$ProjectPath = Split-Path -Parent $PSScriptRoot
$Root = Join-Path $ProjectPath "Builds\WebGL"
if (-not (Test-Path (Join-Path $Root "index.html"))) {
  Write-Error "No hay build WebGL. Ejecuta Build-Scarline-WebGL.bat primero."
}

$url = "http://127.0.0.1:$Port/"
Write-Host "Scarline WebGL en $url"
Write-Host "Ctrl+C para parar."
Start-Process $url

$listener = [System.Net.HttpListener]::new()
$listener.Prefixes.Add($url)
$listener.Start()

function Get-ContentType([string] $path) {
  switch ([IO.Path]::GetExtension($path).ToLowerInvariant()) {
    '.html' { 'text/html; charset=utf-8' }
    '.js' { 'application/javascript' }
    '.wasm' { 'application/wasm' }
    '.data' { 'application/octet-stream' }
    '.br' { 'application/octet-stream' }
    '.json' { 'application/json' }
    '.png' { 'image/png' }
    default { 'application/octet-stream' }
  }
}

try {
  while ($listener.IsListening) {
    $ctx = $listener.GetContext()
    $reqPath = $ctx.Request.Url.LocalPath.TrimStart('/')
    if ([string]::IsNullOrWhiteSpace($reqPath)) { $reqPath = 'index.html' }
    $file = Join-Path $Root ($reqPath -replace '/', [IO.Path]::DirectorySeparatorChar)
    $file = [IO.Path]::GetFullPath($file)
    if (-not $file.StartsWith([IO.Path]::GetFullPath($Root), [StringComparison]::OrdinalIgnoreCase)) {
      $ctx.Response.StatusCode = 403
      $ctx.Response.Close()
      continue
    }
    if (-not (Test-Path $file)) {
      $ctx.Response.StatusCode = 404
      $ctx.Response.Close()
      continue
    }
    $bytes = [IO.File]::ReadAllBytes($file)
    $ctx.Response.ContentType = Get-ContentType $file
    $ctx.Response.ContentLength64 = $bytes.Length
    $ctx.Response.OutputStream.Write($bytes, 0, $bytes.Length)
    $ctx.Response.Close()
  }
}
finally {
  $listener.Stop()
}