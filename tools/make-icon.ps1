$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$assets = Join-Path $root 'assets'
New-Item -ItemType Directory -Force -Path $assets | Out-Null
$out = Join-Path $assets 'app.ico'

$size = 64
$bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
$g.Clear([System.Drawing.Color]::Transparent)

# black rounded square
$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$r = 16
$path.AddArc(2, 2, $r, $r, 180, 90)
$path.AddArc($size - 2 - $r, 2, $r, $r, 270, 90)
$path.AddArc($size - 2 - $r, $size - 2 - $r, $r, $r, 0, 90)
$path.AddArc(2, $size - 2 - $r, $r, $r, 90, 90)
$path.CloseFigure()

$bg = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(11, 11, 11))
$g.FillPath($bg, $path)
$border = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(58, 58, 58), 1.5)
$g.DrawPath($border, $path)

# white monogram "A"
$white = [System.Drawing.Color]::FromArgb(242, 242, 242)
$pen = New-Object System.Drawing.Pen($white, 5.5)
$pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round

$g.DrawLine($pen, 32, 14, 15, 50)
$g.DrawLine($pen, 32, 14, 49, 50)
$g.DrawLine($pen, 22, 39, 42, 39)

$g.Dispose()

# build ICO (32bpp DIB)
$w = $size
$h = $size
$xor = New-Object byte[] ($w * $h * 4)
for ($y = 0; $y -lt $h; $y++) {
    for ($x = 0; $x -lt $w; $x++) {
        $c = $bmp.GetPixel($x, $y)
        $row = $h - 1 - $y
        $off = ($row * $w + $x) * 4
        $xor[$off] = $c.B
        $xor[$off + 1] = $c.G
        $xor[$off + 2] = $c.R
        $xor[$off + 3] = $c.A
    }
}
$bmp.Dispose()

$andRow = [int]([math]::Ceiling($w / 8.0))
if ($andRow % 4 -ne 0) { $andRow += (4 - ($andRow % 4)) }
$andSize = $andRow * $h
$imageSize = 40 + $xor.Length + $andSize

$fs = [System.IO.File]::Create($out)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]1)
$bw.Write([Byte]$w); $bw.Write([Byte]$h); $bw.Write([Byte]0); $bw.Write([Byte]0)
$bw.Write([UInt16]1); $bw.Write([UInt16]32)
$bw.Write([UInt32]$imageSize); $bw.Write([UInt32]22)
$bw.Write([UInt32]40); $bw.Write([Int32]$w); $bw.Write([Int32]($h * 2))
$bw.Write([UInt16]1); $bw.Write([UInt16]32); $bw.Write([UInt32]0)
$bw.Write([UInt32]($xor.Length + $andSize))
$bw.Write([Int32]0); $bw.Write([Int32]0); $bw.Write([UInt32]0); $bw.Write([UInt32]0)
$bw.Write($xor)
$bw.Write((New-Object byte[] $andSize))
$bw.Flush()
$fs.Close()

$icon = New-Object System.Drawing.Icon($out)
Write-Host ("OK: " + $out + " (" + (Get-Item $out).Length + " bytes, " + $icon.Width + "x" + $icon.Height + ")")
$icon.Dispose()
