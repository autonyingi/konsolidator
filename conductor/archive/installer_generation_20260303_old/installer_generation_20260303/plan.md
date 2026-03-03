# Implementation Plan: Installer Generation and Build Automation

## Phase 1: Application Hardening (Data Persistence) [checkpoint: 68ff20e]
Ensure the application follows Windows best practices for data storage to avoid permission issues when installed in `Program Files`.

- [x] Task: Update `src/Konsolidator.Web.Api/Program.cs` to store `konsolidator.db` in `%LocalAppData%/Konsolidator/`. c4f5427, f15b5fb
- [x] Task: Update `src/Konsolidator.Cli/Program.cs` to store `konsolidator.db` in the same `%LocalAppData%/Konsolidator/` directory for shared history. c4f5427, f15b5fb
- [x] Task: Verify that both applications automatically create the directory if it doesn't exist. c4f5427
- [x] Task: Conductor - User Manual Verification 'Phase 1: Data Persistence' (Protocol in workflow.md) 68ff20e

## Phase 2: Frontend SSG Integration [checkpoint: 6e3f310]
Prepare the Next.js application for static serving by the Web API.

- [x] Task: Run `npm install` and `npm run build` in `src/web` to verify SSG output. 670d882
- [x] Task: Create a PowerShell helper script `scripts/sync_web.ps1` to clean `src/Konsolidator.Web.Api/wwwroot` and copy the `src/web/out` content. 670d882
- [x] Task: Update `src/Konsolidator.Web.Api/wwwroot` `.gitignore` if necessary to ensure build artifacts are not committed but are available for publish. 670d882, 5f7aa75
- [x] Task: Conductor - User Manual Verification 'Phase 2: Frontend SSG' (Protocol in workflow.md) 6e3f310


## Phase 3: Build Automation [checkpoint: f5eaac6]
Create a single command build pipeline.

- [x] Task: Create `build_installer.ps1` in the project root. 3f93d43
- [x] Task: Implement "Clean" step (delete `publish/` folder). 3f93d43
- [x] Task: Implement "Web Build & Sync" step (calling the Phase 2 script). 3f93d43
- [x] Task: Implement "Dotnet Publish" step for both CLI and Web.Api (targeting `win-x64`, framework-dependent). 3f93d43
- [x] Task: Conductor - User Manual Verification 'Phase 3: Build Pipeline' (Protocol in workflow.md) f5eaac6


## Phase 4: Installer Scripting (Inno Setup) [ ]
Overhaul the installer logic for portability and prerequisite checks.

- [x] Task: Rewrite `installer.iss` using relative paths pointing to the `publish/` directory. 6e3f310, 0f33da5, 64f96e8
- [x] Task: Add both `Konsolidator.Web.Api.exe` and `Konsolidator.Cli.exe` to the `[Files]` section. 6e3f310, 0f33da5, 64f96e8
- [x] Task: Implement `[Code]` section in `installer.iss` to detect .NET 9.0 Desktop Runtime. 0f33da5, 64f96e8
- [x] Task: Add a custom wizard page or message box to guide users to the .NET download page if the runtime is missing. 0f33da5, 64f96e8
- [x] Task: Add task to `build_installer.ps1` to invoke `ISCC.exe` automatically. 0f33da5, 64f96e8
- [x] Task: Conductor - User Manual Verification 'Phase 4: Installer logic' (Protocol in workflow.md) 64f96e8


## Phase 5: Validation and Finalization [ ]
End-to-end testing of the generated setup.

- [x] Task: Run the full `build_installer.ps1` script. 64f96e8
- [~] Task: Install the generated `Konsolidator_Enterprise_Setup.exe` on the local machine.
- [ ] Task: Verify the Web Dashboard opens and correctly serves the UI.
- [ ] Task: Verify the CLI tool runs from its installed location.
- [ ] Task: Verify `konsolidator.db` is created in `%LocalAppData%`.
- [ ] Task: Conductor - User Manual Verification 'Phase 5: Final Validation' (Protocol in workflow.md)
