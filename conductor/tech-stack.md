# Tech Stack: Data Migration & Transformation Tool

## Language & Backend (Phase 1 & 2)
- **Primary Language:** C# (.NET 8.0+)
- **Purpose:** Robust, performant backend and CLI tool development.
- **Framework:** .NET Core for cross-platform execution.

## CLI Framework (Phase 1)
- **CLI Toolkit:** `Spectre.Console` (Popular, feature-rich C# library for building beautiful, interactive command-line applications).

## Frontend (Phase 2)
- **Web Framework:** Next.js (TypeScript)
- **Communication:** ASP.NET Core Web API (to bridge the C# backend and Next.js frontend).

## Data Storage & Configuration
- **Metadata Storage:** SQLite (for local job history, logs, and persistent settings).
- **Configuration Management:** `Microsoft.Extensions.Configuration` (JSON/User Secrets for migration rules and credentials).

## Development & Deployment
- **Testing:** xUnit / Moq (for comprehensive unit and integration tests).
- **Packaging:** .NET Single File Executable (for easy CLI distribution).
- **Distribution:** Inno Setup (for professional Windows installation).
- **Linting/Formatting:** EditorConfig / dotnet-format.
