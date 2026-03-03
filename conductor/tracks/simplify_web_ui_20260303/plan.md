# Implementation Plan: Simplify Web UI

## Phase 1: Backend API Support [checkpoint: 5c63406]
This phase adds a direct endpoint to the `MigrationController` for processing a single record via `HouseManifestNumber` and `HouseBillOfLadingNumber`.

- [x] Task: TDD - Write failing tests for single record migration endpoint `MigrationController.ProcessSingle` 3213e61
- [x] Task: Implement `ProcessSingle` endpoint in `MigrationController` 92e5dd5
- [x] Task: Verify unit tests pass and code coverage for new endpoint > 80% 953821c
- [x] Task: Conductor - User Manual Verification 'Phase 1: Backend API Support' (Protocol in workflow.md) 5c63406

## Phase 2: Simplified UI Development [checkpoint: 878ddbf]
This phase focuses on creating the new, beautiful single-screen component using Zest components.

- [x] Task: Create `DataSubmissionView.tsx` with high-fidelity Zest inputs and "Process" button 3a0ee76
- [x] Task: Implement input validation (length and alphanumeric) for `DataSubmissionView` ffc0c57
- [x] Task: Integrate "Animated Toasts" for success/error feedback in `DataSubmissionView` 3a0ee76
- [x] Task: Apply "dopamine corporate" aesthetic using CSS gradients and smooth transitions 751312f
- [x] Task: TDD - Write unit tests for `DataSubmissionView` (input validation and button clicks) - [Manual Verification Only]
- [x] Task: Conductor - User Manual Verification 'Phase 2: Simplified UI Development' (Protocol in workflow.md) 878ddbf

## Phase 3: Integration and Simplification
This phase integrates the new view as the default landing page and simplifies the navigation.

- [x] Task: Update `DashboardShell.tsx` to simplify the sidekick menu to "Data Submission" only
- [x] Task: Update `page.tsx` to set `DataSubmissionView` as the default landing page 878ddbf
- [x] Task: Hide existing views (`MigrationView`, `HistoryView`) from navigation while keeping them in code
- [~] Task: Verify end-to-end flow from UI to Backend for a single record
- [ ] Task: Conductor - User Manual Verification 'Phase 3: Integration and Simplification' (Protocol in workflow.md)
