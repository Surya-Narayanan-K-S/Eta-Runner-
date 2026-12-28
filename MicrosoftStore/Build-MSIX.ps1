param(
    [string]$UnityBuildDir = "$PSScriptRoot\..\Build\Windows",
    [string]$OutputMsix = "$PSScriptRoot\EtaHelix.msix"
)

$ErrorActionPreference = "Stop"

$exePath = Join-Path $UnityBuildDir "Eta Helix.exe"
if (-not (Test-Path $exePath)) {
    Write-Error "Unity Windows build not found at '$exePath'. Open the project in Unity 6000.2.6f2 and run: Eta Helix > Build Windows x64 (for MSIX)"
}

$makeAppx = Get-ChildItem "C:\Program Files (x86)\Windows Kits\10\bin\*\x64\makeappx.exe" -ErrorAction SilentlyContinue |
    Sort-Object FullName -Descending |
    Select-Object -First 1 -ExpandProperty FullName

if (-not $makeAppx) {
    Write-Error "makeappx.exe not found under Windows Kits 10. Install the Windows 10/11 SDK."
}

$manifestContent = Get-Content (Join-Path $PSScriptRoot "AppxManifest.xml") -Raw
if ($manifestContent -match "REPLACE_WITH_PARTNER_CENTER_PUBLISHER_ID") {
    Write-Warning "AppxManifest.xml still contains REPLACE_WITH_PARTNER_CENTER_PUBLISHER_ID. Update Identity Name and Publisher from Microsoft Partner Center > Product Identity before submitting to the Store."
}

$stagingDir = Join-Path $PSScriptRoot "Staging"
if (Test-Path $stagingDir) {
    Remove-Item $stagingDir -Recurse -Force
}
New-Item -ItemType Directory -Path $stagingDir | Out-Null

Copy-Item (Join-Path $UnityBuildDir "*") $stagingDir -Recurse -Force
Copy-Item (Join-Path $PSScriptRoot "AppxManifest.xml") (Join-Path $stagingDir "AppxManifest.xml") -Force
Copy-Item (Join-Path $PSScriptRoot "Assets") (Join-Path $stagingDir "Assets") -Recurse -Force

if (Test-Path $OutputMsix) {
    Remove-Item $OutputMsix -Force
}

& $makeAppx pack /d $stagingDir /p $OutputMsix /o
if ($LASTEXITCODE -ne 0) {
    Write-Error "makeappx.exe failed with exit code $LASTEXITCODE"
}

Write-Host "Created Microsoft Store package: $OutputMsix" -ForegroundColor Green
