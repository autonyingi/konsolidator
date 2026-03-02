# Implementation Plan: Backend Integration and SSG Deployment

## Phase 1: Refactor to Core Library [checkpoint: 970b9a0]
- [x] Task: Create Konsolidator.Core Project (970b9a0)
    - [ ] Initialize class library
    - [ ] Move Models and Services from Cli to Core
    - [ ] Update Cli project to reference Core
- [x] Task: Verify Cli and Tests (970b9a0)
    - [ ] Fix namespaces and references
    - [ ] Ensure `dotnet test` passes

## Phase 2: Web API Implementation
- [x] Task: Create Konsolidator.Web.Api Project (7833e27)
    - [ ] Initialize ASP.NET Core project
    - [ ] Reference Core library
    - [ ] Register core services in DI
- [x] Task: Implement API Controllers (7833e27)
    - [ ] `MigrationController` (Execute jobs)
    - [ ] `AuditController` (Fetch history)
    - [ ] Add CORS support for development

## Phase 3: SSG and LAN Support
- [x] Task: Configure Next.js for SSG (fdf84b9)
    - [ ] Set `output: 'export'` in `next.config.mjs`
    - [ ] Implement `ApiConfig.ts` for dynamic URL resolution
- [x] Task: Serve Frontend from API (fdf84b9)
    - [ ] Configure `wwwroot` in Web.Api
    - [ ] Add static file and SPA fallback middleware
- [x] Task: Connect Frontend to Real API (fdf84b9)
    - [ ] Replace mock data in `HistoryView`
    - [ ] Replace mock logic in `MigrationView`

## Phase 4: Finalization
- [x] Task: Conductor - User Manual Verification (fdf84b9) 'End-to-End Integration' (Protocol in workflow.md)
