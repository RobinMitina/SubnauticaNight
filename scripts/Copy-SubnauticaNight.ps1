param(
    # Path to Subnautica game folder (where Subnautica.exe is)
    [string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Subnautica",
    # Launch Subnautica in Steam after copying the mod
    [switch]$Launch
)

$scriptDir   = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptDir   # go one level up from /scripts
$dllPath     = Join-Path $projectRoot "bin\Release\SubnauticaNight.dll"
$pluginsDir  = Join-Path $GameDir "BepInEx\plugins"

# Step 1: If Subnautica is running, close it (so the mod DLL can be overwritten)
$subnautica = Get-Process -Name "Subnautica" -ErrorAction SilentlyContinue
if ($subnautica) {
    Write-Host "Subnautica is running. Closing..."
    $subnautica | Stop-Process -Force
    Start-Sleep -Seconds 2
}

# Step 2: Build the project
Write-Host "Building project (Release)..."
$projectFile = Join-Path $projectRoot "SubnauticaNight.csproj"
& dotnet build $projectFile -c Release --nologo -v minimal
if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed."
    exit $LASTEXITCODE
}

if (!(Test-Path $dllPath)) {
    Write-Error "Mod DLL not found after build: $dllPath"
    exit 1
}

if (!(Test-Path $pluginsDir)) {
    # Create BepInEx\plugins folder chain if it doesn't exist
    New-Item -ItemType Directory -Path $pluginsDir -Force | Out-Null
}

# Subfolder for the mod (can be renamed if desired)
$modDir = Join-Path $pluginsDir "SubnauticaNight"
if (!(Test-Path $modDir)) {
    New-Item -ItemType Directory -Path $modDir | Out-Null
}

$targetDll = Join-Path $modDir "SubnauticaNight.dll"
Copy-Item $dllPath $targetDll -Force

Write-Host "Mod copied to: $targetDll"

if ($Launch) {
    Write-Host "Launching Subnautica in Steam..."
    Start-Process "steam://rungameid/264710"
}

