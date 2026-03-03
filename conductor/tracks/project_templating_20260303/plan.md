# Implementation Plan: Project Templating and Generator CLI

## Phase 1: Standalone Environment and Template Setup
Initialize the work directory and create the core template structure from the current project.

- [ ] Task: Initialize standalone directory `E:\code\app-stack` and basic structure.
- [ ] Task: Initialize Conductor in `E:\code\app-stack` and transfer current tracks/context.
- [ ] Task: Extract "clean" C# projects (Core, Cli, Web.Api) to the `template/` folder.
- [ ] Task: Extract Next.js SSG frontend to the `template/` folder.
- [ ] Task: Implement placeholder tokenization (`{{PROJECT_NAME}}`, etc.) across all extracted files.
- [ ] Task: Conductor - User Manual Verification 'Phase 1: Template Setup' (Protocol in workflow.md)

## Phase 2: Node.js Generator CLI Development
Build the interactive CLI tool to automate the project bootstrapping process.

- [ ] Task: Initialize Node.js project in `E:\code\app-stack\generator`.
- [ ] Task: Implement CLI prompts for project metadata (Name, Version, etc.).
- [ ] Task: Implement file copying and directory renaming logic.
- [ ] Task: Implement comprehensive find-and-replace for placeholder tokens.
- [ ] Task: Conductor - User Manual Verification 'Phase 2: Generator CLI' (Protocol in workflow.md)

## Phase 3: Cross-Platform Build and Installer Logic
Generalized build and packaging scripts for Windows, Linux, and MacOS.

- [ ] Task: Implement generalized Windows build script (`build_installer.ps1`) and Inno Setup template.
- [ ] Task: Implement Linux packaging script (`package_linux.sh`) for AppImage/Shell distribution.
- [ ] Task: Implement MacOS packaging script (`package_macos.sh`) for `.pkg` installer.
- [ ] Task: Update .NET publishing logic to support multi-RID (`win-x64`, `linux-x64`, `osx-x64`).
- [ ] Task: Conductor - User Manual Verification 'Phase 3: Cross-Platform Packaging' (Protocol in workflow.md)

## Phase 4: Dockerization and Final Integration
Add interactive Docker choices and finalize the standalone setup.

- [ ] Task: Add Dockerfiles for "Monolithic" and "Multi-Container" setups to the template.
- [ ] Task: Integrate Docker choice selection and explanations into the Generator CLI.
- [ ] Task: Perform end-to-end verification of project generation and build.
- [ ] Task: Document the standalone repository setup and cloud-readiness.
- [ ] Task: Conductor - User Manual Verification 'Phase 4: Docker and Final Polish' (Protocol in workflow.md)
