param(
  [ValidateSet('tui', 'web', 'all')]
  [string]$Mode = 'tui',
  [int]$Port = 4096
)

$ErrorActionPreference = 'Stop'
$bun = 'C:\Users\alex_\AppData\Roaming\npm\node_modules\bun\bin\bun.exe'
$env:BUN_INSTALL_CACHE_DIR = 'D:\bun-cache'
$env:TMP = 'D:\tmp'
$env:TEMP = 'D:\tmp'
$env:BUN_TMPDIR = 'D:\tmp'
$env:OPENCODE_LOCAL = '1'

# Read the unified key from the local FreeLLMAPI router DB without printing it.
$db = 'C:\Users\alex_\freellmapi\server\data\freeapi.db'
if (Test-Path $db) {
  $env:FREELLMAPI_KEY = node -e "const D=require('C:/Users/alex_/freellmapi/node_modules/better-sqlite3'); const d=new D('C:/Users/alex_/freellmapi/server/data/freeapi.db',{readonly:true}); const r=d.prepare('SELECT value FROM settings WHERE key = ?').get('unified_api_key'); process.stdout.write(r?r.value:'')"
}

# Ensure the local model router is running.
$tcp = New-Object System.Net.Sockets.TcpClient
try {
  $conn = $tcp.BeginConnect('127.0.0.1', 3001, $null, $null)
  if (-not ($conn.AsyncWaitHandle.WaitOne(700) -and $tcp.Connected)) {
    Start-Process node -ArgumentList 'server/dist/index.js' -WorkingDirectory 'C:\Users\alex_\freellmapi' -WindowStyle Hidden
    Start-Sleep -Seconds 3
  }
} finally { $tcp.Close() }

Set-Location 'D:\my-opencode'

if ($Mode -eq 'web' -or $Mode -eq 'all') {
  Start-Process -FilePath $bun -ArgumentList @('run', 'dev', 'serve', '--hostname', '127.0.0.1', '--port', "$Port") `
    -WorkingDirectory 'D:\my-opencode' -WindowStyle Hidden
  Write-Host "Web/API server: http://127.0.0.1:$Port" -ForegroundColor Green
}

if ($Mode -eq 'tui' -or $Mode -eq 'all') {
  & $bun run dev
}
