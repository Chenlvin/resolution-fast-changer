Add-Type -AssemblyName System.Drawing
$frames=@()
foreach($size in @(16,24,32,48,64,128,256)) {
 $bmp=New-Object Drawing.Bitmap($size,$size)
 $g=[Drawing.Graphics]::FromImage($bmp);$g.SmoothingMode='AntiAlias';$g.ScaleTransform(($size/256.0),($size/256.0));$g.Clear([Drawing.Color]::Transparent)
 $path=New-Object Drawing.Drawing2D.GraphicsPath
 $path.AddArc(8,8,64,64,180,90);$path.AddArc(184,8,64,64,270,90);$path.AddArc(184,184,64,64,0,90);$path.AddArc(8,184,64,64,90,90);$path.CloseFigure()
 $brush=New-Object Drawing.Drawing2D.LinearGradientBrush([Drawing.Point]::new(0,0),[Drawing.Point]::new(256,256),[Drawing.Color]::FromArgb(46,117,245),[Drawing.Color]::FromArgb(26,68,178));$g.FillPath($brush,$path)
 $white=New-Object Drawing.Pen([Drawing.Color]::White,12);$white.LineJoin='Round';$white.StartCap='Round';$white.EndCap='Round'
 $g.DrawRectangle($white,48,57,160,112);$g.DrawLine($white,128,171,128,195);$g.DrawLine($white,99,198,157,198)
 $arrow=New-Object Drawing.Pen([Drawing.Color]::FromArgb(165,241,255),10);$arrow.StartCap='Round';$arrow.EndCap='Round';$arrow.LineJoin='Round'
 $g.DrawLine($arrow,79,98,176,98);$g.DrawLine($arrow,160,83,176,98);$g.DrawLine($arrow,160,113,176,98)
 $g.DrawLine($white,176,132,79,132);$g.DrawLine($white,95,117,79,132);$g.DrawLine($white,95,147,79,132)
 $ms=New-Object IO.MemoryStream;$bmp.Save($ms,[Drawing.Imaging.ImageFormat]::Png);$frames+=,@{Size=$size;Bytes=$ms.ToArray()}
 if($size -eq 256){$bmp.Save((Join-Path $PWD 'assets\app-icon.png'),[Drawing.Imaging.ImageFormat]::Png)}
 $ms.Dispose();$g.Dispose();$bmp.Dispose();$white.Dispose();$arrow.Dispose();$brush.Dispose();$path.Dispose()
}
$stream=[IO.File]::Create((Join-Path $PWD 'assets\app.ico'));$writer=New-Object IO.BinaryWriter($stream)
$writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$frames.Count);$offset=6+16*$frames.Count
foreach($f in $frames){$dimension=if($f.Size -eq 256){0}else{$f.Size};$writer.Write([byte]$dimension);$writer.Write([byte]$dimension);$writer.Write([byte]0);$writer.Write([byte]0);$writer.Write([uint16]1);$writer.Write([uint16]32);$writer.Write([uint32]$f.Bytes.Length);$writer.Write([uint32]$offset);$offset+=$f.Bytes.Length}
foreach($f in $frames){$writer.Write([byte[]]$f.Bytes)};$writer.Dispose()
