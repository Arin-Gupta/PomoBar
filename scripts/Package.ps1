param([switch]$IncludeDesktop)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
Push-Location $projectRoot
try {
    & "$PSScriptRoot/Test.ps1" -IncludeDesktop:$IncludeDesktop
    [xml]$project = Get-Content PomoBar.Wpf/PomoBar.Wpf.csproj
    $version = [string]$project.Project.PropertyGroup.Version
    if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Expected a three-part application version.' }
    $name = "PomoBar-$version-win-x64"
    # A fresh folder preserves older builds and prevents stale files entering a ZIP.
    $releaseRoot = Join-Path $projectRoot "artifacts/releases/$name-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
    $package = Join-Path $releaseRoot $name
    New-Item -ItemType Directory -Path $package -ErrorAction Stop | Out-Null
    & dotnet publish PomoBar.Wpf/PomoBar.Wpf.csproj -c Release -p:PublishProfile=WindowsX64 -o $package -warnaserror
    if ($LASTEXITCODE -ne 0) { throw 'Standalone publish failed.' }
    foreach ($document in @('README.md', 'LICENSE', 'THIRD_PARTY_NOTICES.md', 'RELEASE_NOTES.md')) {
        Copy-Item -LiteralPath $document -Destination $package
    }
    New-Item -ItemType Directory -Path (Join-Path $package 'docs') -Force | Out-Null
    Copy-Item -LiteralPath (Join-Path $projectRoot 'docs/images') -Destination (Join-Path $package 'docs') -Recurse
    # Developer guides live in the source repository, not the portable ZIP.
    # Rewrite their relative README links so the extracted copy has usable links.
    $readmePath = Join-Path $package 'README.md'
    $readme = [regex]::Replace((Get-Content -LiteralPath $readmePath -Raw), '\]\(([\w_-]+\.md)\)', {
        param($match)
        $file = $match.Groups[1].Value
        if ($file -in @('README.md', 'THIRD_PARTY_NOTICES.md', 'RELEASE_NOTES.md')) { return $match.Value }
        return "](https://github.com/Arin-Gupta/PomoBar/blob/main/$file)"
    })
    $readme | Set-Content -LiteralPath $readmePath -Encoding UTF8

    # Redistribute the licence/notices shipped in the exact runtime packs used.
    $assets = Get-Content PomoBar.Wpf/obj/project.assets.json -Raw | ConvertFrom-Json
    # Runtime packs are SDK download dependencies, not application PackageReferences.
    $runtimePacks = @($assets.project.frameworks.PSObject.Properties.Value.downloadDependencies |
        Where-Object { $_.name -match '^Microsoft\.(NETCore|WindowsDesktop)\.App\.Runtime\.win-x64$' } |
        ForEach-Object {
            if ($_.version -notmatch '^\[(\d+\.\d+\.\d+),\s*\1\]$') { throw 'Expected an exact runtime-pack version.' }
            $packName = "$($_.name)/$($Matches[1])"
            [pscustomobject]@{ Name = $packName; Path = $packName.ToLowerInvariant() }
        })
    if ($runtimePacks.Count -ne 2) { throw 'Could not identify both bundled .NET runtime packs.' }
    foreach ($pack in $runtimePacks) {
        $source = $null
        foreach ($folder in $assets.packageFolders.PSObject.Properties.Name) {
            $candidate = Join-Path $folder $pack.Path
            if (Test-Path -LiteralPath $candidate) { $source = $candidate; break }
        }
        if (!$source) { throw "Runtime package not found: $($pack.Name)" }
        $destination = Join-Path $package "Notices/$($pack.Name)"
        New-Item -ItemType Directory -Path $destination -Force | Out-Null
        $notices = @(Get-ChildItem -LiteralPath $source -File | Where-Object {
            $_.Name -match 'LICENSE|THIRD.PARTY.NOTICES'
        })
        if ($notices.Count -eq 0) { throw "Runtime licence missing: $($pack.Name)" }
        $notices | Copy-Item -Destination $destination
    }
    $sdk = & dotnet --version
    if ($LASTEXITCODE -ne 0) { throw 'Could not read SDK version.' }
    @{
        Version = $version; Runtime = 'win-x64'; SelfContained = $true
        SingleFile = $true; Sdk = $sdk; RuntimePacks = @($runtimePacks.Name)
    } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $package 'BUILD_INFO.json') -Encoding UTF8

    $exe = Join-Path $package 'PomoBar.Wpf.exe'
    if (!(Test-Path -LiteralPath $exe)) { throw 'Missing standalone executable.' }
    $info = (Get-Item -LiteralPath $exe).VersionInfo
    if ($info.ProductVersion -ne $version) { throw 'Executable version does not match the project.' }
    $unexpected = @(Get-ChildItem -LiteralPath $package -Recurse -File | Where-Object {
        $_.Extension -in @('.pdb', '.dll', '.cs', '.ttf') -or $_.Name -eq 'settings.json'
    })
    if ($unexpected.Count) { throw 'Unexpected debug, loose dependency, source or user settings in distribution.' }
    if (!(Test-Path -LiteralPath (Join-Path $package 'Assets/Fonts/OFL.txt'))) { throw 'Missing font licence.' }
    $exeHash = (Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash.ToLowerInvariant()
    "$exeHash  PomoBar.Wpf.exe" | Set-Content -LiteralPath (Join-Path $package 'SHA256SUMS.txt') -Encoding ASCII
    $zip = Join-Path $releaseRoot "$name.zip"
    Compress-Archive -LiteralPath $package -DestinationPath $zip -CompressionLevel Optimal
    $zipHash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
    @("$exeHash  $name/PomoBar.Wpf.exe", "$zipHash  $name.zip") |
        Set-Content -LiteralPath (Join-Path $releaseRoot 'SHA256SUMS.txt') -Encoding ASCII
    Write-Host "Package: $zip"
    Write-Host "Executable bytes: $((Get-Item -LiteralPath $exe).Length)"
    Write-Host "ZIP bytes: $((Get-Item -LiteralPath $zip).Length)"
    Write-Host "SHA-256 (exe): $exeHash"
    Write-Host "SHA-256 (ZIP): $zipHash"
}
finally { Pop-Location }
