# Implementation Plan: Installer Generation and Build Automation

## Phase 1: Application Hardening (Data Persistence) [ ]
Ensure the application follows Windows best practices for data storage to avoid permission issues when installed in `Program Files`.

- [ ] Task: Update `src/Konsolidator.Web.Api/Program.cs` to store `konsolidator.db` in `%LocalAppData%/Konsolidator/`.
- [ ] Task: Update `src/Konsolidator.Cli/Program.cs` to store `konsolidator.db` in the same `%LocalAppData%/Konsolidator/` directory for shared history.
- [ ] Task: Verify that both applications automatically create the directory if it doesn't exist.
- [ ] Task: Conductor - User Manual Verification 'Phase 1: Data Persistence' (Protocol in workflow.md)

## Phase 2: Frontend SSG Integration [ ]
Prepare the Next.js application for static serving by the Web API.

- [ ] Task: Run `npm install` and `npm run build` in `src/web` to verify SSG output.
- [ ] Task: Create a PowerShell helper script `scripts/sync_web.ps1` to clean `src/Konsolidator.Web.Api/wwwroot` and copy the `src/web/out` content.
- [ ] Task: Update `src/Konsolidator.Web.Api/wwwroot` `.gitignore` if necessary to ensure build artifacts are not committed but are available for publish.
- [ ] Task: Conductor - User Manual Verification 'Phase 2: Frontend SSG' (Protocol in workflow.md)

## Phase 3: Build Automation [ ]
Create a single command build pipeline.

- [ ] Task: Create `build_installer.ps1` in the project root.
- [ ] Task: Implement "Clean" step (delete `publish/` folder).
- [ ] Task: Implement "Web Build & Sync" step (calling the Phase 2 script).
- [ ] Task: Implement "Dotnet Publish" step for both CLI and Web.Api (targeting `win-x64`, framework-dependent).
- [ ] Task: Conductor - User Manual Verification 'Phase 3: Build Pipeline' (Protocol in workflow.md)

## Phase 4: Installer Scripting (Inno Setup) [ ]
Overhaul the installer logic for portability and prerequisite checks.

- [ ] Task: Rewrite `installer.iss` using relative paths pointing to the `publish/` directory.
- [ ] Task: Add both `Konsolidator.Web.Api.exe` and `Konsolidator.Cli.exe` to the `[Files]` section.
- [ ] Task: Implement `[Code]` section in `installer.iss` to detect .NET 9.0 Desktop Runtime.
- [ ] Task: Add a custom wizard page or message box to guide users to the .NET download page if the runtime is missing.
- [ ] Task: Add task to `build_installer.ps1` to invoke `ISCC.exe` automatically.
- [ ] Task: Conductor - User Manual Verification 'Phase 4: Installer logic' (Protocol in workflow.md)

## Phase 5: Validation and Finalization [ ]
End-to-end testing of the generated setup.

- [ ] Task: Run the full `build_installer.ps1` script.
- [ ] Task: Install the generated `Konsolidator_Enterprise_Setup.exe` on the local machine.
- [ ] Task: Verify the Web Dashboard opens and correctly serves the UI.
- [ ] Task: Verify the CLI tool runs from its installed location.
- [ ] Task: Verify `konsolidator.db` is created in `%LocalAppData%`.
- [ ] Task: Conductor - User Manual Verification 'Phase 5: Final Validation' (Protocol in workflow.md)
