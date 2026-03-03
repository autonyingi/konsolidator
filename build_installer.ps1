param(
    [Parameter(Mandatory=$false)]
    [switch]$Web,
    
    [Parameter(Mandatory=$false)]
    [switch]$Api,
    
    [Parameter(Mandatory=$false)]
    [switch]$Cli,
    
    [Parameter(Mandatory=$false)]
    [switch]$Setup,
    
    [Parameter(Mandatory=$false)]
    [switch]$Clean
)

$root = $PSScriptRoot
$publishDir = Join-Path $root "publish\win-x64"
$isccPath = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"

# Interactive Selection if no flags are passed
$noFlags = -not ($Web -or $Api -or $Cli -or $Setup -or $Clean)

if ($noFlags) {
    Write-Host "--- Konsolidator Build Selection ---" -ForegroundColor Cyan
    $choice = Read-Host "No flags detected. Build EVERYTHING? (y/n)"
    if ($choice -eq 'y' -or $choice -eq 'Y' -or $choice -eq '') {
        $Web = $Api = $Cli = $Setup = $Clean = $true
    } else {
        $Web = (Read-Host "Build Frontend (Web)? (y/n)") -eq 'y'
        $Api = (Read-Host "Build Backend API? (y/n)") -eq 'y'
        $Cli = (Read-Host "Build CLI Tool? (y/n)") -eq 'y'
        $Setup = (Read-Host "Generate Installer (Inno Setup)? (y/n)") -eq 'y'
        $Clean = (Read-Host "Clean publish directory first? (y/n)") -eq 'y'
    }
}

# Final check: if still nothing selected, exit
if (-not ($Web -or $Api -or $Cli -or $Setup -or $Clean)) {
    Write-Host "Nothing selected. Exiting." -ForegroundColor Yellow
    exit 0
}

Write-Host "`nStarting Konsolidator Build Pipeline..." -ForegroundColor Cyan

# 1. Clean
if ($Clean) {
    Write-Host "[1/4] Cleaning previous builds..." -ForegroundColor Yellow
    if (Test-Path $publishDir) {
        Remove-Item -Path $publishDir -Recurse -Force
    }
    New-Item -ItemType Directory -Path $publishDir -Force | Out-Null
}

# 2. Web Build & Sync
if ($Web) {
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
}

# 3. Dotnet Publish
if ($Api -or $Cli) {
    Write-Host "[3/4] Publishing Backend Applications..." -ForegroundColor Yellow

    if ($Api) {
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
    }

    if ($Cli) {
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
    }
}

# 4. Installer Generation
if ($Setup) {
    Write-Host "[4/4] Generating Installer..." -ForegroundColor Yellow
    if (Test-Path $isccPath) {
        Write-Host "Compiling installer script..." -ForegroundColor Gray
        & $isccPath "$root\installer.iss"
        if ($LASTEXITCODE -ne 0) {
            Write-Error "Installer generation failed."
            exit 1
        }
        Write-Host "Installer generated successfully." -ForegroundColor Green
    } else {
        Write-Warning "Inno Setup Compiler (ISCC.exe) not found at $isccPath. Skipping installer generation."
    }
}

Write-Host "Build pipeline complete." -ForegroundColor Green
if (Test-Path $publishDir) {
    Write-Host "Artifacts are in $publishDir" -ForegroundColor Gray
}
