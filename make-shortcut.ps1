$ErrorActionPreference = 'Stop'
$desktop = [Environment]::GetFolderPath('Desktop')
$shortcut = Join-Path $desktop 'Vibecode.lnk'
$target = 'D:\my-opencode\launch.ps1'
$ws = New-Object -ComObject WScript.Shell
$sc = $ws.CreateShortcut($shortcut)
$sc.TargetPath = 'powershell.exe'
$sc.Arguments = "-ExecutionPolicy Bypass -File `"$target`" -Mode tui"
$sc.WorkingDirectory = 'D:\my-opencode'
$sc.Description = 'Vibecode - AI coding agent'
$sc.IconLocation = 'D:\my-opencode\packages\cli\dist\cli-windows-x64\bin\vibecode.exe,0'
$sc.Save()
Write-Host "Shortcut created: $shortcut"
