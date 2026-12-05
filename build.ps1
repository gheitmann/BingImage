param(
    [string]$MediaPortalPath = "C:\Program Files\Team MediaPortal\MediaPortal",
    [string]$Output = "dist"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$source = Join-Path $root "Source"
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    throw "C# compiler not found: $csc"
}

$core = Join-Path $MediaPortalPath "Core.dll"
$utils = Join-Path $MediaPortalPath "Utils.dll"
$commonUtils = Join-Path $MediaPortalPath "Common.Utils.dll"
$dialogs = Join-Path $MediaPortalPath "plugins\Windows\Dialogs.dll"
foreach ($file in @($core, $utils, $commonUtils, $dialogs)) {
    if (-not (Test-Path $file)) {
        throw "MediaPortal assembly not found: $file"
    }
}

if (-not (Test-Path $Output)) {
    New-Item -ItemType Directory -Path $Output | Out-Null
}

$dll = Join-Path $Output "BingImage.dll"
$arguments = @(
    "/nologo",
    "/target:library",
    "/platform:anycpu",
    "/optimize+",
    "/warn:0",
    "/out:$dll",
    "/reference:$core",
    "/reference:$utils",
    "/reference:$commonUtils",
    "/reference:$dialogs",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Windows.Forms.dll",
    "/reference:System.Web.Extensions.dll",
    (Join-Path $source "BingImageWindow.cs"),
    (Join-Path $source "BingImageDownloader.cs"),
    (Join-Path $source "BingImageSettings.cs"),
    (Join-Path $source "BingImageSetupForm.cs"),
    (Join-Path $source "Properties\AssemblyInfo.cs")
)

& $csc $arguments
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed."
}

Write-Host "Built $dll"

$stage = Join-Path $Output "package"
if (Test-Path $stage) {
    Remove-Item $stage -Recurse -Force
}
New-Item -ItemType Directory -Path (Join-Path $stage "Plugins\Windows") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "Skins\Backdrop") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "Skins\DefaultWideHD") -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $stage "Source") -Force | Out-Null

Copy-Item $dll (Join-Path $stage "Plugins\Windows\BingImage.dll")
Copy-Item (Join-Path $root "Skins\Backdrop\BingImage.xml") (Join-Path $stage "Skins\Backdrop\BingImage.xml")
Copy-Item (Join-Path $root "Skins\DefaultWideHD\BingImage.xml") (Join-Path $stage "Skins\DefaultWideHD\BingImage.xml")
Copy-Item (Join-Path $root "README.md") (Join-Path $stage "README.md")
Copy-Item (Join-Path $root "LICENSE") (Join-Path $stage "LICENSE")
Copy-Item (Join-Path $source "*.cs") (Join-Path $stage "Source")
Copy-Item (Join-Path $source "Properties\AssemblyInfo.cs") (Join-Path $stage "Source")

$zip = Join-Path $Output "BingImage-1.0.1-AnyCPU.zip"
if (Test-Path $zip) {
    Remove-Item $zip -Force
}
Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zip -CompressionLevel Optimal
$hash = (Get-FileHash $zip -Algorithm SHA256).Hash.ToLower()
"$hash  BingImage-1.0.1-AnyCPU.zip" | Set-Content "$zip.sha256" -NoNewline
Write-Host "Packaged $zip"
Write-Host "SHA256: $hash"
