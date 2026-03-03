# Track Specification: Installer Generation and Build Automation

## Overview
This track focuses on creating a robust, portable installer for Konsolidator Enterprise using Inno Setup. It includes establishing a unified build pipeline that performs Static Site Generation (SSG) for the Next.js frontend, integrates it into the ASP.NET Core Web API, and packages both the Web API and CLI tools. Additionally, the installer will detect and facilitate the installation of necessary .NET runtimes.

## Functional Requirements
- **Unified Build Script:** A PowerShell script to:
  1. Clean build artifacts.
  2. Perform `npm run build` in `src/web`.
  3. Copy `src/web/out` to `src/Konsolidator.Web.Api/wwwroot`.
  4. Execute `dotnet publish -c Release -r win-x64 --self-contained false` for both Web API and CLI.
- **Portable Inno Setup Script:**
  - Uses relative paths for all file sources.
  - Packages `Konsolidator.Web.Api.exe` and `Konsolidator.Cli.exe`.
  - Configures desktop and start menu shortcuts.
- **Prerequisite Management:**
  - **Detection:** Inno Setup logic to check if the .NET Desktop Runtime 9.0 is installed on the target machine.
  - **Resolution:** If missing, prompt the user to download and install the runtime (optionally provide a direct download link or bundle the bootstrapper).
- **Database Redirection:**
  - Update application logic to store `konsolidator.db` in `%LocalAppData%/Konsolidator/` to ensure write access in production environments.
- **Automated Compilation:**
  - Trigger `ISCC.exe` from the build script to produce the final `.exe`.

## Non-Functional Requirements
- **Portability:** Zero absolute paths in build/setup scripts.
- **User Experience:** Clear messaging if runtimes are missing.

## Acceptance Criteria
- [ ] Build script generates `Konsolidator_Enterprise_Setup.exe`.
- [ ] Installer correctly detects missing .NET 9.0 runtime and warns the user.
- [ ] Installed Web API serves the SSG frontend.
- [ ] Installed CLI is functional.
- [ ] Database is stored in `LocalAppData`.
