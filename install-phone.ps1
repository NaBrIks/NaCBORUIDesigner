param([Parameter(Mandatory)][string]$Serial,[string]$Adb = 'adb',[string]$Apk)
$ErrorActionPreference = 'Stop'
if (!$Apk) {
    $parentLocal = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\local'))
    $artifactsRoot = if (Test-Path -LiteralPath $parentLocal -PathType Container) {
        Join-Path $parentLocal 'builds\NaCBORUIDesigner'
    } else {
        Join-Path $PSScriptRoot '.artifacts'
    }
    $appBin = Join-Path $artifactsRoot 'bin\NaCBORUI.Designer.App'
    if (Test-Path -LiteralPath $appBin -PathType Container) {
        $candidate = Get-ChildItem -Path $appBin -Recurse -Filter '*-Signed.apk' -ErrorAction SilentlyContinue |
            Sort-Object LastWriteTimeUtc -Descending |
            Select-Object -First 1
        if (!$candidate) {
            $candidate = Get-ChildItem -Path $appBin -Recurse -Filter '*.apk' -ErrorAction SilentlyContinue |
                Sort-Object LastWriteTimeUtc -Descending |
                Select-Object -First 1
        }
        if ($candidate) { $Apk = $candidate.FullName }
    }
}
if (!$Apk -or !(Test-Path -LiteralPath $Apk -PathType Leaf)) {
    throw 'Build the AndroidPhone target first (.\build.ps1 -Target AndroidPhone ...) or supply -Apk.'
}
$abi = (& $Adb -s $Serial shell getprop ro.product.cpu.abi) -join ''
if ($LASTEXITCODE -or $abi.Trim() -ne 'arm64-v8a') { throw 'This APK requires an explicitly selected arm64 Android device.' }
& $Adb -s $Serial install -r $Apk
if ($LASTEXITCODE) { throw 'APK install failed' }
& $Adb -s $Serial shell monkey -p org.nacborui.designer -c android.intent.category.LAUNCHER 1
if ($LASTEXITCODE) { throw 'App launch failed' }
