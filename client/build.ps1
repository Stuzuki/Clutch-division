# Compile le client PC Clutch Division et prépare le dossier à distribuer.
# Utilise uniquement le compilateur C# fourni avec Windows (.NET Framework 4).
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repo = Split-Path -Parent $here
$out = Join-Path $repo "Clutch Division Client"
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe" }

# Icône : écusson rouge avec « CD »
Add-Type -AssemblyName System.Drawing
$ico = Join-Path $here "icon.ico"
$sizes = 16, 32, 48, 256
$pngs = @()
foreach ($s in $sizes) {
  $bmp = New-Object System.Drawing.Bitmap $s, $s
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = "AntiAlias"; $g.TextRenderingHint = "AntiAliasGridFit"
  $g.Clear([System.Drawing.Color]::Transparent)
  $r = New-Object System.Drawing.Rectangle 0, 0, ($s - 1), ($s - 1)
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath
  $k = [Math]::Max(2, [int]($s * 0.22))
  $path.AddArc($r.X, $r.Y, $k, $k, 180, 90); $path.AddArc($r.Right - $k, $r.Y, $k, $k, 270, 90)
  $path.AddArc($r.Right - $k, $r.Bottom - $k, $k, $k, 0, 90); $path.AddArc($r.X, $r.Bottom - $k, $k, $k, 90, 90); $path.CloseFigure()
  $g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 70, 85))), $path)
  $font = New-Object System.Drawing.Font "Segoe UI Black", ([float]($s * 0.40)), ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
  $sf = New-Object System.Drawing.StringFormat; $sf.Alignment = "Center"; $sf.LineAlignment = "Center"
  $g.DrawString("CD", $font, [System.Drawing.Brushes]::White, (New-Object System.Drawing.RectangleF 0, ($s * 0.02), $s, $s), $sf)
  $ms = New-Object System.IO.MemoryStream; $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png); $pngs += , $ms.ToArray()
  $g.Dispose(); $bmp.Dispose()
}
$fs = [System.IO.File]::Create($ico); $bw = New-Object System.IO.BinaryWriter $fs
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$sizes.Count)
$off = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) { $s = $sizes[$i]; $bw.Write([byte]($(if ($s -ge 256) { 0 } else { $s }))); $bw.Write([byte]($(if ($s -ge 256) { 0 } else { $s }))); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([uint16]1); $bw.Write([uint16]32); $bw.Write([uint32]$pngs[$i].Length); $bw.Write([uint32]$off); $off += $pngs[$i].Length }
foreach ($p in $pngs) { $bw.Write($p) }
$bw.Close()

# Compilation
New-Item -ItemType Directory -Force $out | Out-Null
$exe = Join-Path $out "ClutchDivision.exe"
& $csc /nologo /target:winexe /optimize+ /codepage:65001 "/out:$exe" "/win32icon:$ico" "/resource:$(Join-Path $here 'cd-boot.js'),cdboot" `
  /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll /reference:System.Web.Extensions.dll `
  (Join-Path $here "ClutchDivision.cs")
if ($LASTEXITCODE -ne 0) { throw "Compilation échouée" }

# Jeu fourni avec le client (installation hors ligne au premier lancement)
$jeu = Join-Path $out "jeu"
if (Test-Path $jeu) { Remove-Item -Recurse -Force $jeu }
New-Item -ItemType Directory -Force (Join-Path $jeu "trophies") | Out-Null
Copy-Item (Join-Path $repo "index.html") (Join-Path $jeu "index.html")
Copy-Item (Join-Path $repo "trophies\*.js") (Join-Path $jeu "trophies")
Copy-Item (Join-Path $here "LISEZMOI.txt") (Join-Path $out "LISEZMOI.txt")

$zip = Join-Path $repo "Clutch-Division-Client.zip"
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($out, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)
# Version légère pour GitHub (lanceur seul : il télécharge le jeu au premier démarrage)
$lite = Join-Path $env:TEMP "cd-lanceur"
if (Test-Path $lite) { Remove-Item -Recurse -Force $lite }
New-Item -ItemType Directory -Force (Join-Path $lite "Clutch Division") | Out-Null
Copy-Item $exe, (Join-Path $here "LISEZMOI.txt") (Join-Path $lite "Clutch Division")
New-Item -ItemType Directory -Force (Join-Path $repo "telechargement") | Out-Null
$liteZip = Join-Path $repo "telechargement\Clutch-Division-Lanceur.zip"
if (Test-Path $liteZip) { Remove-Item $liteZip }
[System.IO.Compression.ZipFile]::CreateFromDirectory((Join-Path $lite "Clutch Division"), $liteZip, [System.IO.Compression.CompressionLevel]::Optimal, $true)
Remove-Item -Recurse -Force $lite
"OK : $exe"
"OK : $liteZip"
"OK : $zip"
