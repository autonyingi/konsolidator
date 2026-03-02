# Implementation Plan: Windows Installer Generation

## Phase 1: Preparation
- [ ] Task: Generate Release Build
    - [ ] Perform `dotnet publish` for `Konsolidator.Web.Api`
    - [ ] Verify `wwwroot` inclusion in published output
- [ ] Task: Create License and Disclaimer
    - [ ] Draft `LICENSE.txt` with liability clauses

## Phase 2: Installer Scripting
- [ ] Task: Create Inno Setup Script
    - [ ] Define application metadata and versioning
    - [ ] Implement file copying logic
    - [ ] Add shortcut and icons configuration
    - [ ] Add "Run after install" checkbox logic

## Phase 3: Verification
- [ ] Task: Conductor - User Manual Verification 'Installer Flow' (Protocol in workflow.md)
