# TMS PRO Icon Installer
# Resizes the generated icon into all required Android mipmap sizes

$sourcePath = "C:\Users\USER\.gemini\antigravity\brain\92288351-eafb-4c61-9e6e-83824415d80d\tms_pro_icon_1773397777720.png"
$resDir = "android\app\src\main\res"

$sizes = @{
    "mipmap-mdpi"    = 48
    "mipmap-hdpi"    = 72
    "mipmap-xhdpi"   = 96
    "mipmap-xxhdpi"  = 144
    "mipmap-xxxhdpi" = 192
}

Add-Type -AssemblyName System.Drawing

$srcImage = [System.Drawing.Image]::FromFile($sourcePath)

foreach ($folder in $sizes.Keys) {
    $size = $sizes[$folder]
    $destDir = Join-Path $resDir $folder

    $bitmap = New-Object System.Drawing.Bitmap($size, $size)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
    $graphics.DrawImage($srcImage, 0, 0, $size, $size)
    $graphics.Dispose()

    $bitmap.Save("$destDir\ic_launcher.png", [System.Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Save("$destDir\ic_launcher_round.png", [System.Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()

    Write-Host "✅ $folder ($size x $size) done"
}

$srcImage.Dispose()
Write-Host ""
Write-Host "🎉 All icons installed! App name: TMS PRO"
