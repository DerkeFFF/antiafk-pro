$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe not found: $csc" }

$src = Join-Path $root 'src\AntiAFKPro.cs'
$out = Join-Path $root 'AntiAFK-Pro.exe'
$icon = Join-Path $root 'assets\app.ico'

$iconArgs = @()
if (Test-Path $icon) { $iconArgs = @('/win32icon:' + $icon) }

& $csc /nologo /target:winexe /platform:anycpu /optimize+ /debug- /codepage:65001 `
    /r:System.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    $iconArgs `
    /out:$out $src

if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }
Write-Host ("OK: " + $out + " (" + [math]::Round((Get-Item $out).Length / 1KB, 1) + " KB)")
