$root = Get-Item $PSScriptRoot\..
$webOut = Join-Path $root.FullName "src\web\out"
$wwwroot = Join-Path $root.FullName "src\Konsolidator.Web.Api\wwwroot"

Write-Host "Syncing Web SSG output..." -ForegroundColor Cyan

if (Test-Path $wwwroot) {
    Write-Host "Cleaning wwwroot..."
    Remove-Item -Path "$wwwroot\*" -Recurse -Force -ErrorAction SilentlyContinue
} else {
    Write-Host "Creating wwwroot..."
    New-Item -ItemType Directory -Path $wwwroot
}

if (Test-Path $webOut) {
    Write-Host "Copying files from $webOut to $wwwroot..."
    Copy-Item -Path "$webOut\*" -Destination $wwwroot -Recurse -Force
    Write-Host "Sync complete." -ForegroundColor Green
} else {
    Write-Error "Web output directory not found at $webOut. Run 'npm run build' in src/web first."
    exit 1
}
