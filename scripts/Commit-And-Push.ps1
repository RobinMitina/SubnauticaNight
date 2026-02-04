param(
    # Commit message. If not set, uses a default with timestamp.
    [string]$Message = "",
    # Remote name (default: origin)
    [string]$Remote = "origin",
    # Branch to push (default: current branch)
    [string]$Branch = ""
)

$ErrorActionPreference = "Stop"
$scriptDir   = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectRoot = Split-Path -Parent $scriptDir

Set-Location $projectRoot

# Ensure we're in a git repo
if (!(Test-Path ".git")) {
    Write-Error "Not a git repository: $projectRoot"
    exit 1
}

# Default commit message if not provided
if ([string]::IsNullOrWhiteSpace($Message)) {
    $Message = "Update: $(Get-Date -Format 'yyyy-MM-dd HH:mm')"
}

# Get current branch if Branch not specified
if ([string]::IsNullOrWhiteSpace($Branch)) {
    $Branch = git rev-parse --abbrev-ref HEAD
}

Write-Host "Staging all changes..."
git add -A
$status = git status --short
if ([string]::IsNullOrWhiteSpace($status)) {
    Write-Host "Nothing to commit (working tree clean)."
    exit 0
}

Write-Host "Committing: $Message"
git commit -m $Message
if ($LASTEXITCODE -ne 0) {
    Write-Error "Commit failed."
    exit $LASTEXITCODE
}

Write-Host "Pushing to $Remote/$Branch..."
git push $Remote $Branch
if ($LASTEXITCODE -ne 0) {
    Write-Error "Push failed."
    exit $LASTEXITCODE
}

Write-Host "Done. Committed and pushed to $Remote/$Branch"
