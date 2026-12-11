param(
    [ValidateSet('Windows', 'AndroidEmulator', 'AndroidPhone')][string]$Target = 'Windows',
    [string]$AndroidSdkDirectory = $env:ANDROID_HOME,
    [string]$JavaSdkDirectory = $env:JAVA_HOME
)
$ErrorActionPreference = 'Stop'
$project = 'src\NaCBORUI.Designer.App\NaCBORUI.Designer.App.csproj'
$arguments = @('build', $project, '-c', 'Debug')
if ($Target -eq 'Windows') {
    $arguments += @('-f', 'net11.0-windows10.0.19041.0', '-p:DesignerPlatform=Windows')
} else {
    if (!$AndroidSdkDirectory -or !(Test-Path -LiteralPath $AndroidSdkDirectory -PathType Container)) { throw 'Supply -AndroidSdkDirectory with Android API 37 and its build tools.' }
    if (!$JavaSdkDirectory -or !(Test-Path -LiteralPath $JavaSdkDirectory -PathType Container)) { throw 'Supply -JavaSdkDirectory with JDK 21.' }
    $rid = if ($Target -eq 'AndroidPhone') { 'android-arm64' } else { 'android-x64' }
    $arguments += @('-f', 'net11.0-android', "-p:RuntimeIdentifier=$rid", '-p:AndroidPackageFormats=apk', '-p:EmbedAssembliesIntoApk=true', "-p:AndroidSdkDirectory=$AndroidSdkDirectory", "-p:JavaSdkDirectory=$JavaSdkDirectory")
}
Push-Location $PSScriptRoot
try {
    & dotnet @arguments
    if ($LASTEXITCODE) { throw "Build failed ($LASTEXITCODE)" }
} finally {
    Pop-Location
}
