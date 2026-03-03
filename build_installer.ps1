$root = $PSScriptRoot
$publishDir = Join-Path $root "publish\win-x64"
$isccPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

Write-Host "Starting Konsolidator Build Pipeline..." -ForegroundColor Cyan

# 1. Clean
Write-Host "[1/4] Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path $publishDir) {
    Remove-Item -Path $publishDir -Recurse -Force
}
New-Item -ItemType Directory -Path $publishDir -Force | Out-Null

# 2. Web Build & Sync
Write-Host "[2/4] Building Frontend (SSG)..." -ForegroundColor Yellow
Push-Location "$root\src\web"
npm run build
if ($LASTEXITCODE -ne 0) {
    Write-Error "Frontend build failed."
    Pop-Location
    exit 1
}
Pop-Location

Write-Host "Syncing SSG output to Web API..." -ForegroundColor Yellow
powershell.exe -File "$root\scripts\sync_web.ps1"
if ($LASTEXITCODE -ne 0) {
    Write-Error "Web sync failed."
    exit 1
}

# 3. Dotnet Publish
Write-Host "[3/4] Publishing Backend Applications..." -ForegroundColor Yellow

Write-Host "Publishing Konsolidator.Web.Api..." -ForegroundColor Gray
dotnet publish "$root\src\Konsolidator.Web.Api\Konsolidator.Web.Api.csproj" `
    -c Release `
    -r win-x64 `
    --self-contained false `
    -o $publishDir `
    /p:PublishSingleFile=true `
    /p:IncludeNativeLibrariesForSelfExtract=true

if ($LASTEXITCODE -ne 0) {
    Write-Error "Web API publish failed."
    exit 1
}

Write-Host "Publishing Konsolidator.Cli..." -ForegroundColor Gray
dotnet publish "$root\src\Konsolidator.Cli\Konsolidator.Cli.csproj" `
    -c Release `
    -r win-x64 `
    --self-contained false `
    -o $publishDir `
    /p:PublishSingleFile=true `
    /p:IncludeNativeLibrariesForSelfExtract=true

if ($LASTEXITCODE -ne 0) {
    Write-Error "CLI publish failed."
    exit 1
}

# 4. Installer Generation (Placeholder for now)
Write-Host "[4/4] Installer generation step initialized..." -ForegroundColor Yellow
if (Test-Path $isccPath) {
    Write-Host "Inno Setup Compiler found." -ForegroundColor Green
} else {
    Write-Warning "Inno Setup Compiler (ISCC.exe) not found at $isccPath. Skipping installer generation for now."
}

Write-Host "Build pipeline complete. Artifacts are in $publishDir" -ForegroundColor Green
