# Run on Windows from any folder: powershell -ExecutionPolicy Bypass -File packaging\build-windows.ps1
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
dotnet publish "$root\ApiArtichaut.AvaloniaApplication" -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$root\dist\win-x64"
if ($LASTEXITCODE -ne 0) { throw "Publish failed" }

$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (Test-Path $iscc) {
    & $iscc "$PSScriptRoot\installer.iss"
    if ($LASTEXITCODE -ne 0) { throw "Installer build failed" }
    Write-Host "Installer: $root\dist\ArtichautSetup.exe"
} else {
    Write-Host "App published in dist\win-x64. Install Inno Setup 6 to also build the installer."
}
