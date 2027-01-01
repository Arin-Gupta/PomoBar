param(
    [Parameter(Mandatory)][string]$PackageDir,
    [Parameter(Mandatory)][string]$Compiler
)
$ErrorActionPreference = 'Stop'
$package = (Resolve-Path -LiteralPath $PackageDir).Path
$compilerPath = (Resolve-Path -LiteralPath $Compiler).Path
$release = Split-Path $package -Parent
$exe = Join-Path $package 'PomoBar.Wpf.exe'
if ((Get-Item -LiteralPath $exe).VersionInfo.ProductVersion -ne '1.0.0') { throw 'Installer expects application version 1.0.0.' }
$expected = ((Get-Content (Join-Path $package 'SHA256SUMS.txt')) -split '  ')[0]
if ((Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant() -ne $expected) {
    throw 'Portable executable checksum mismatch.'
}
& $compilerPath "/DPackageDir=$package" "/DReleaseDir=$release" (Join-Path $PSScriptRoot '../installer/PomoBar.iss')
if ($LASTEXITCODE -ne 0) { throw 'Installer compilation failed.' }
$setup = Join-Path $release 'PomoBar-1.0.0-win-x64-setup.exe'
$checksum = (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash.ToLowerInvariant()
$manifest = Join-Path $release 'SHA256SUMS.txt'
$lines = @(Get-Content -LiteralPath $manifest | Where-Object { $_ -notmatch '  PomoBar-1.0.0-win-x64-setup.exe$' })
@($lines; "$checksum  PomoBar-1.0.0-win-x64-setup.exe") | Set-Content -LiteralPath $manifest -Encoding ASCII
Write-Output "Installer: $setup"
Write-Output "SHA-256: $checksum"
