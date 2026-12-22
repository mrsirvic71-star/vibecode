param(
  [ValidateSet('tui', 'web', 'all')]
  [string]$Mode = 'tui',
  [int]$Port = 4096
)

$ErrorActionPreference = 'Stop'
$root = 'D:\my-opencode'
$exe = Join-Path $root 'packages\cli\dist\cli-windows-x64\bin\vibecode.exe'
$env:OPENCODE_LOCAL = '1'
$env:TMP = 'D:\tmp'
$env:TEMP = 'D:\tmp'
$env:XDG_CONFIG_HOME = Join-Path $root '.config'

# Ensure the local model router is running.
$tcp = New-Object System.Net.Sockets.TcpClient
try {
  $conn = $tcp.BeginConnect('127.0.0.1', 3001, $null, $null)
  if (-not ($conn.AsyncWaitHandle.WaitOne(700) -and $tcp.Connected)) {
    Start-Process node -ArgumentList 'server/dist/index.js' -WorkingDirectory 'C:\Users\alex_\freellmapi' -WindowStyle Hidden
    Start-Sleep -Seconds 3
  }
} finally { $tcp.Close() }

Set-Location $root

if ($Mode -eq 'web' -or $Mode -eq 'all') {
  $log = Join-Path $root 'web-server.log'
  Start-Process -FilePath $exe -ArgumentList @('serve', '--hostname', '127.0.0.1', '--port', "$Port") `
    -WorkingDirectory $root -WindowStyle Hidden -RedirectStandardOutput $log
  Write-Host "Web/API: http://127.0.0.1:$Port" -ForegroundColor Green
}

if ($Mode -eq 'tui' -or $Mode -eq 'all') {
  & $exe @args
}
