param(
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    [switch]$IncludeDesktop
)

$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    # Every external command is checked: a failed suite must fail the whole script.
    & dotnet build PomoBar.Console/PomoBar.Console.csproj -c $Configuration -warnaserror
    if ($LASTEXITCODE -ne 0) { throw 'Console build failed.' }
    & dotnet build PomoBar.Wpf.Checks/PomoBar.Wpf.Checks.csproj -c $Configuration -warnaserror
    if ($LASTEXITCODE -ne 0) { throw 'WPF/checks build failed.' }
    $suites = @('--settings', '--phase3', '', '--protocol')
    if ($IncludeDesktop) { $suites += @('--docking', '--phase3-docking') }
    foreach ($suite in $suites) {
        $arguments = @('run', '--no-build', '-c', $Configuration, '--project',
            'PomoBar.Wpf.Checks/PomoBar.Wpf.Checks.csproj')
        if ($suite) { $arguments += @('--', $suite) }
        & dotnet @arguments
        if ($LASTEXITCODE -ne 0) { throw "Check suite '$suite' failed." }
    }
    Write-Host 'All requested checks passed.'
}
finally { Pop-Location }
