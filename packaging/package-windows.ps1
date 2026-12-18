#!/usr/bin/env pwsh
# Windows packaging script for AHP application
# Creates ZIP and MSIX package

param(
    [Parameter(Mandatory=$true)]
    [string]$PublishDir,
    
    [Parameter(Mandatory=$true)]
    [string]$AssetName
)

$OutputDir = "./packaging/output"
$ErrorActionPreference = "Stop"

Write-Host "Packaging $AssetName from $PublishDir"

# Create output directory
if (-not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
}

# Create ZIP
$ZipPath = "$OutputDir/${AssetName}.zip"
Compress-Archive -Path "$PublishDir/*" -DestinationPath $ZipPath -Force
Write-Host "Created $ZipPath"

# Create MSIX package (requires MSIX Packaging Tool / Windows SDK)
# This is a simplified version - in production you'd use MakeAppx or MSIX Packaging Tool
$MsixDir = "$OutputDir/${AssetName}_MSIX"
if (Test-Path $MsixDir) {
    Remove-Item -Recurse -Force $MsixDir
}
New-Item -ItemType Directory -Path $MsixDir | Out-Null

# Copy published files to MSIX structure
$AppDir = "$MsixDir/App"
New-Item -ItemType Directory -Path $AppDir | Out-Null
Copy-Item -Path "$PublishDir/*" -Destination $AppDir -Recurse -Force

# Create AppxManifest.xml
$ManifestPath = "$MsixDir/AppxManifest.xml"
$Manifest = @"
<?xml version="1.0" encoding="utf-8"?>
<Package xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
         xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
         xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"
         IgnorableNamespaces="uap rescap">
  <Identity Name="AHP.DecisionAnalysis" Version="1.0.0.0" Publisher="CN=AHP" ProcessorArchitecture="x64" />
  <Properties>
    <DisplayName>AHP Decision Analysis</DisplayName>
    <PublisherDisplayName>AHP</PublisherDisplayName>
    <Description>Analytic Hierarchy Process / Analytic Network Process Decision Analysis</Description>
    <Logo>Assets\StoreLogo.png</Logo>
  </Properties>
  <Dependencies>
    <TargetDeviceFamily Name="Windows.Desktop" MinVersion="10.0.17763.0" MaxVersionTested="10.0.19041.0" />
  </Dependencies>
  <Resources>
    <Resource Language="en-us" />
  </Resources>
  <Applications>
    <Application Id="AHP" Executable="AHP.Presentation.exe" EntryPoint="Windows.FullTrustApplication">
      <uap:VisualElements DisplayName="AHP Decision Analysis" 
                          Square150x150Logo="Assets\Square150x150Logo.png"
                          Square44x44Logo="Assets\Square44x44Logo.png"
                          Description="Analytic Hierarchy Process / Analytic Network Process Decision Analysis"
                          BackgroundColor="#1976D2">
        <uap:DefaultTile Wide310x150Logo="Assets\Wide310x150Logo.png" />
      </uap:VisualElements>
    </Application>
  </Applications>
  <Capabilities>
    <rescap:Capability Name="runFullTrust" />
  </Capabilities>
</Package>
"@
$Manifest | Set-Content -Path $ManifestPath -Encoding UTF8

# Create placeholder assets
$AssetsDir = "$MsixDir/Assets"
New-Item -ItemType Directory -Path $AssetsDir | Out-Null

# Create simple placeholder images (1x1 pixel PNGs)
$PngBytes = [Convert]::FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==")
[IO.File]::WriteAllBytes("$AssetsDir/StoreLogo.png", $PngBytes)
[IO.File]::WriteAllBytes("$AssetsDir/Square150x150Logo.png", $PngBytes)
[IO.File]::WriteAllBytes("$AssetsDir/Square44x44Logo.png", $PngBytes)
[IO.File]::WriteAllBytes("$AssetsDir/Wide310x150Logo.png", $PngBytes)

# Try to create MSIX with MakeAppx (if available)
if (Get-Command "MakeAppx.exe" -ErrorAction SilentlyContinue) {
    $MsixPath = "$OutputDir/${AssetName}.msix"
    MakeAppx.exe pack /d "$MsixDir" /p "$MsixPath" /l
    Write-Host "Created $MsixPath"
} else {
    Write-Host "MakeAppx not found, skipping MSIX creation. MSIX structure available at $MsixDir"
}

Write-Host "Windows packaging complete"