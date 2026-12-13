$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$assets = Join-Path $root 'assets'
New-Item -ItemType Directory -Force -Path $assets | Out-Null
$out = Join-Path $assets 'app.ico'

function New-RoundedPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = $r * 2
    $path.AddArc($x, $y, $d, $d, 180, 90)
    $path.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $path.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $path.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $path.CloseFigure()
    return $path
}

function New-MarkPath([float]$size) {
    # Same normalized geometry as LogoArt in src\AntiAFKPro.cs
    $s = [float]$size
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath

    $path.StartFigure()
    $path.AddLine(0.575 * $s, 0.265 * $s, 0.468 * $s, 0.487 * $s)

    $path.StartFigure()
    $path.AddBezier(
        0.575 * $s, 0.265 * $s,
        0.632 * $s, 0.397 * $s,
        0.724 * $s, 0.642 * $s,
        0.800 * $s, 0.775 * $s)

    $path.StartFigure()
    $path.AddBezier(
        0.365 * $s, 0.500 * $s,
        0.245 * $s, 0.470 * $s,
        0.178 * $s, 0.565 * $s,
        0.225 * $s, 0.645 * $s)
    $path.AddBezier(
        0.225 * $s, 0.645 * $s,
        0.258 * $s, 0.717 * $s,
        0.352 * $s, 0.700 * $s,
        0.432 * $s, 0.655 * $s)
    $path.AddBezier(
        0.432 * $s, 0.655 * $s,
        0.545 * $s, 0.598 * $s,
        0.665 * $s, 0.668 * $s,
        0.800 * $s, 0.775 * $s)
    return $path
}

function New-LogoBitmap([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([System.Drawing.Color]::Transparent)

    # black rounded tile
    $pad = 0.5
    $tile = New-RoundedPath $pad $pad ($size - 1) ($size - 1) ([math]::Max(2, $size * 0.22))
    $bg = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb(11, 11, 14))
    $g.FillPath($bg, $tile)
    if ($size -ge 24) {
        $border = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(48, 48, 60), 1.0)
        $g.DrawPath($border, $tile)
    }

    # white swash "A"
    $mark = New-MarkPath ([float]$size)
    $white = [System.Drawing.Color]::FromArgb(247, 247, 251)
    $pen = New-Object System.Drawing.Pen($white, [math]::Max(1.5, $size * 0.092))
    $pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    $g.DrawPath($pen, $mark)

    $pen.Dispose()
    $mark.Dispose()
    $bg.Dispose()
    $tile.Dispose()
    $g.Dispose()
    return $bmp
}

function Get-IconData([System.Drawing.Bitmap]$bmp) {
    $w = $bmp.Width
    $h = $bmp.Height
    $xor = New-Object byte[] ($w * $h * 4)
    for ($y = 0; $y -lt $h; $y++) {
        $row = $h - 1 - $y
        for ($x = 0; $x -lt $w; $x++) {
            $c = $bmp.GetPixel($x, $y)
            $off = ($row * $w + $x) * 4
            $xor[$off] = $c.B
            $xor[$off + 1] = $c.G
            $xor[$off + 2] = $c.R
            $xor[$off + 3] = $c.A
        }
    }

    $andRow = [int]([math]::Ceiling($w / 8.0))
    if ($andRow % 4 -ne 0) { $andRow += (4 - ($andRow % 4)) }
    $andSize = $andRow * $h
    $imageSize = 40 + $xor.Length + $andSize

    $ms = New-Object System.IO.MemoryStream
    $bw = New-Object System.IO.BinaryWriter($ms)
    $bw.Write([UInt32]40)
    $bw.Write([Int32]$w)
    $bw.Write([Int32]($h * 2))
    $bw.Write([UInt16]1)
    $bw.Write([UInt16]32)
    $bw.Write([UInt32]0)
    $bw.Write([UInt32]($xor.Length + $andSize))
    $bw.Write([Int32]0)
    $bw.Write([Int32]0)
    $bw.Write([UInt32]0)
    $bw.Write([UInt32]0)
    $bw.Write($xor)
    $bw.Write((New-Object byte[] $andSize))
    $bw.Flush()
    $data = $ms.ToArray()
    $bw.Dispose()
    $ms.Dispose()
    return ,$data
}

$sizes = @(16, 24, 32, 48, 64, 128, 256)
$images = @()
foreach ($s in $sizes) {
    $bmp = New-LogoBitmap $s
    $images += ,(Get-IconData $bmp)
    $bmp.Dispose()
}

$count = $sizes.Count
$offset = 6 + 16 * $count

$fs = [System.IO.File]::Create($out)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([UInt16]0)
$bw.Write([UInt16]1)
$bw.Write([UInt16]$count)

for ($i = 0; $i -lt $count; $i++) {
    $s = $sizes[$i]
    $data = $images[$i]
    $dim = if ($s -ge 256) { 0 } else { $s }
    $bw.Write([Byte]$dim)
    $bw.Write([Byte]$dim)
    $bw.Write([Byte]0)
    $bw.Write([Byte]0)
    $bw.Write([UInt16]1)
    $bw.Write([UInt16]32)
    $bw.Write([UInt32]$data.Length)
    $bw.Write([UInt32]$offset)
    $offset += $data.Length
}

foreach ($data in $images) {
    $bw.Write($data)
}

$bw.Flush()
$bw.Dispose()
$fs.Close()

$icon = New-Object System.Drawing.Icon($out)
Write-Host ("OK: " + $out + " (" + (Get-Item $out).Length + " bytes, " + $icon.Width + "x" + $icon.Height + ", " + $count + " sizes)")
$icon.Dispose()
