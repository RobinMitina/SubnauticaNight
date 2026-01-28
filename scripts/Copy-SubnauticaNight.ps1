param(
    # Path to Subnautica game folder (where Subnautica.exe is)
    [string]$GameDir = "C:\Program Files (x86)\Steam\steamapps\common\Subnautica"
)

$scriptDir   = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptDir   # go one level up from /scripts
$dllPath     = Join-Path $projectRoot "bin\Release\SubnauticaNight.dll"
$pluginsDir  = Join-Path $GameDir "BepInEx\plugins"

if (!(Test-Path $dllPath)) {
    Write-Error "Mod DLL not found: $dllPath. Build the project in Release configuration first."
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

