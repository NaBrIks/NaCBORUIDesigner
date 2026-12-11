param(
    [string]$OutputDir,
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release'
)
$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    if (![string]::IsNullOrWhiteSpace($env:NACBORUI_NUGET_FEED)) {
        $OutputDir = $env:NACBORUI_NUGET_FEED
    } else {
        $workspaceNuget = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\local\nuget'))
        if (Test-Path -LiteralPath $workspaceNuget -PathType Container) {
            $OutputDir = $workspaceNuget
        } else {
            $OutputDir = Join-Path $PSScriptRoot '.artifacts\nuget'
        }
    }
}
Push-Location $PSScriptRoot
try {
    New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
    foreach ($proj in @(
        'src\NaCBORUI.Designer.Abstractions\NaCBORUI.Designer.Abstractions.csproj',
        'src\NaCBORUI.Designer.Core\NaCBORUI.Designer.Core.csproj'
    )) {
        & dotnet pack $proj -c $Configuration -o $OutputDir
        if ($LASTEXITCODE) { throw "dotnet pack failed for $proj ($LASTEXITCODE)" }
    }
} finally {
    Pop-Location
}
