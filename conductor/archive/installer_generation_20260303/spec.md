# Specification: Windows Installer Generation

## Goal
Create a professional Windows installer for the Konsolidator Enterprise tool that handles software distribution, licensing, and system integration.

## Key Features
- **License Agreement:** Inclusion of a standard "No Liability" disclaimer for data loss or corruption.
- **System Integration:** Options to create Start Menu and Desktop shortcuts.
- **Post-Install Action:** Option to automatically launch the application after a successful installation.
- **Uninstaller:** A robust uninstallation process that cleans up all application binaries.
- **Self-Contained:** The installer should include all necessary .NET runtimes and frontend assets.

## Technical Requirements
- Tool: Inno Setup (Script-based installer).
- Application Source: Published output of `Konsolidator.Web.Api`.
- License File: `LICENSE.txt` with liability disclaimer.
- Output: `Konsolidator_Setup.exe`.
