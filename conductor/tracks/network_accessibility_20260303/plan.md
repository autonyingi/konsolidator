# Implementation Plan: Network Accessibility Configuration

## Phase 1: Configuration and Binding [checkpoint: b21551b]
Update the application to respect a `Urls` configuration and bind to all interfaces with a default port of 5144.

- [x] Task: Update `src/Konsolidator.Web.Api/appsettings.json` to include `Urls: "http://0.0.0.0:5144"`. e9d88f6
- [x] Task: Update `src/Konsolidator.Web.Api/Program.cs` to explicitly set the Web Host URLs from configuration. f30974e, 576160c
- [x] Task: Verify that the application logs the correct listening addresses at startup. 576160c
- [x] Task: Conductor - User Manual Verification 'Network Binding' (Protocol in workflow.md) b21551b


## Phase 2: Build and Re-distribute [checkpoint: d9375f1]
Regenerate the installer with the updated configuration.

- [x] Task: Run `powershell.exe -File build_installer.ps1 -Web -Api -Setup -Clean` to generate a new installer. b21551b
- [x] Task: Conductor - User Manual Verification 'Network Access' (Protocol in workflow.md) d9375f1
