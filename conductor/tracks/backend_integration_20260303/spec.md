# Specification: Backend Integration and SSG Deployment

## Goal
Connect the Web Dashboard to a real backend by refactoring business logic into a shared Core library, implementing an ASP.NET Core Web API, and deploying the frontend as a statically generated site (SSG) served by the API project with LAN support.

## Key Features
- **Shared Core Library:** Move parser, transformer, validator, and data services into `Konsolidator.Core`.
- **Web API Layer:** Expose REST endpoints for migration initialization and audit history.
- **SSG Deployment:** Configure Next.js for static export (`src/web/out`) and have the API serve these files from `wwwroot`.
- **Dynamic API Resolution:** The frontend must dynamically determine the API base URL (e.g., `window.location.origin`) to support LAN access without hardcoded IPs.

## Technical Requirements
- Create `src/Konsolidator.Core` (Class Library).
- Create `src/Konsolidator.Web.Api` (ASP.NET Core Web API).
- Update `next.config.mjs` with `output: 'export'`.
- Implement CORS and Static File middleware in the Web API.
- Refactor frontend `fetch` calls to use dynamic origin resolution.
