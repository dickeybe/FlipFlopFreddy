param(
    [Parameter(Mandatory = $true)]
    [string]$SourceImage,

    [Parameter(Mandatory = $true)]
    [string]$OutputDirectory
)

Add-Type -AssemblyName System.Drawing

$source = [System.Drawing.Bitmap]::FromFile($SourceImage)
try {
    [System.IO.Directory]::CreateDirectory($OutputDirectory) | Out-Null

    $crops = @(
        @{ Name = 'color-front.png';     X = 510; Y = 20;  W = 145; H = 355 },
        @{ Name = 'color-three-quarter.png'; X = 642; Y = 20;  W = 145; H = 355 },
        @{ Name = 'color-side.png';      X = 778; Y = 20;  W = 145; H = 355 },
        @{ Name = 'color-back.png';      X = 914; Y = 20;  W = 145; H = 355 },
        @{ Name = 'wire-front.png';      X = 510; Y = 390; W = 145; H = 315 },
        @{ Name = 'wire-three-quarter.png'; X = 642; Y = 390; W = 145; H = 315 },
        @{ Name = 'wire-side.png';       X = 778; Y = 390; W = 145; H = 315 },
        @{ Name = 'wire-back.png';       X = 914; Y = 390; W = 145; H = 315 }
    )

    foreach ($crop in $crops) {
        $bounds = [System.Drawing.Rectangle]::new($crop.X, $crop.Y, $crop.W, $crop.H)
        $result = $source.Clone($bounds, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        try {
            $target = Join-Path $OutputDirectory $crop.Name
            $result.Save($target, [System.Drawing.Imaging.ImageFormat]::Png)
        }
        finally {
            $result.Dispose()
        }
    }
}
finally {
    $source.Dispose()
}
