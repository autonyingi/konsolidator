# Implementation Plan: Build core CLI data migration pipeline

## Phase 1: Project Scaffolding [checkpoint: ed8686d]
- [x] Task: Initialize .NET 8.0 Console Application (25a8132)
    - [~] Create project structure
    - [~] Install dependencies (Spectre.Console, Microsoft.Data.Sqlite, etc.)
- [x] Task: Set up Logging and Configuration (1c3a458)
    - [ ] Implement Serilog/Audit Logging
    - [ ] Define `appsettings.json` for API endpoints and transformation rules

## Phase 2: Core Logic Implementation
- [x] Task: Implement Data Ingestion Engine (36f03e7)
    - [ ] Create parser for source CSV files
    - [ ] Implement line concatenation logic for split records
- [x] Task: Implement Transformation Engine (52e44a4)
    - [ ] Create rule-based string splitter (Segment 1, Segment 2, Segment 3)
    - [ ] Write unit tests for transformation logic
- [x] Task: Implement Local Storage (SQLite) (20e3734)
    - [ ] Define database schema for job metadata
    - [ ] Implement data persistence for processed records

## Phase 3: CLI Interface & Validation
- [x] Task: Build Spectre.Console Interface (1bad749)
    - [ ] Implement interactive command loop
    - [ ] Add progress bars and colorful logging
- [x] Task: Implement Dry Run & Validation (b016f27)
    - [ ] Create validation logic for the intermediary CSV
    - [ ] Add `---dry-run` flag to the CLI

## Phase 4: Finalization
- [x] Task: API Upload Placeholder (2d988ec)
    - [ ] Implement service to "upload" (placeholder for actual API call)
- [x] Task: Conductor - User Manual Verification (e606567) 'Phase 1-3' (Protocol in workflow.md)
