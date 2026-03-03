# Track Specification: Cross-Platform Project Templating and Generator CLI

## Overview
This track involves building a professional project template and an interactive Node.js generator CLI within the `E:\code\app-stack` directory. The template will mirror our established "C# Backend + Next.js SSG" architecture, offering automated installer generation for Windows, Linux, and MacOS, along with flexible, choice-driven Dockerization.

## Functional Requirements
- **Development Location:** All files and scripts for this track will be implemented in `E:\code\app-stack`.
- **Template Boilerplate:** Create a clean `template/` structure that strips out business logic while maintaining the core stack:
    - C# Solution (Core, CLI, Web API).
    - Next.js SSG Frontend.
    - Multi-platform build scripts.
- **Placeholder System:** Tokenize all project-specific strings (e.g., `{{PROJECT_NAME}}`, `{{NAMESPACE}}`) to allow for seamless rebranding of new projects.
- **Node.js Generator CLI:**
    - Implement a CLI tool that prompts for project name and version.
    - **Interactive Dockerization:** Provide a selection between:
        - **Monolithic Container:** A single image where the C# backend serves the SSG frontend. (Optimized for simple, single-server deployments).
        - **Multi-Container Setup:** Separate images for the Web API and the Frontend. (Optimized for microservices and independent scaling).
    - Include educational prompts explaining the ramifications of each choice during the generation process.
- **Multi-Platform Installer Scripts:**
    - **Windows:** Inno Setup script.
    - **Linux:** AppImage or shell-based self-extracting installer scripts.
    - **MacOS:** Standard `.pkg` installer packaging logic.
- **Universal Build Pipeline:** Generalized scripts (`.ps1` and `.sh`) to handle cross-platform `dotnet publish` and SSG synchronization.

## Non-Functional Requirements
- **Portability:** The `E:\code\app-stack` contents must be standalone and ready to be pushed to a cloud repository.
- **Guided UX:** The generator should act as a helpful guide for developers, reducing the cognitive load of project setup.
- **Reliability:** Projects generated via the CLI must pass all build and packaging checks on target platforms immediately after initialization.

## Acceptance Criteria
- [ ] All track artifacts are present in `E:\code\app-stack`.
- [ ] The `template/` folder contains valid Dockerfiles for both monolithic and multi-container architectures.
- [ ] The Node.js generator correctly interprets user choices and replaces all placeholder tokens.
- [ ] A project generated from the CLI can successfully produce installers for Windows, Linux, and MacOS.

## Out of Scope
- Integration with third-party CI/CD providers (e.g., GitHub Actions, GitLab CI).
- Automatic cloud deployment scripts.
