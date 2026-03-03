# Implementation Plan: Network Accessibility Configuration

## Phase 1: Configuration and Binding
Update the application to respect a `Urls` configuration and bind to all interfaces with a default port of 5144.

- [ ] Task: Update `src/Konsolidator.Web.Api/appsettings.json` to include `Urls: "http://0.0.0.0:5144"`.
- [ ] Task: Update `src/Konsolidator.Web.Api/Program.cs` to explicitly set the Web Host URLs from configuration.
- [ ] Task: Verify that the application logs the correct listening addresses at startup.
- [ ] Task: Conductor - User Manual Verification 'Network Binding' (Protocol in workflow.md)

## Phase 2: Build and Re-distribute
Regenerate the installer with the updated configuration.

- [ ] Task: Run `powershell.exe -File build_installer.ps1 -Web -Api -Setup -Clean` to generate a new installer.
- [ ] Task: Conductor - User Manual Verification 'Network Access' (Protocol in workflow.md)
