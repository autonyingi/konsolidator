# Specification: Implement batch processing with file iteration and rate limiting

## Goal
Enhance the CLI tool to process multiple source files in a single run. Successfully processed files should be moved to a dynamically named directory, and API calls should be rate-limited via a configurable delay.

## Key Features
- **File Iteration:** Support processing all files in a source directory or matching a specific pattern.
- **Post-Migration Archive:** Automatically move successfully processed files to a timestamped folder (e.g., `processed/20260303_1200/`).
- **Rate Limiting:** Inject a configurable delay (milliseconds) between individual record uploads to the API.
- **Batch Reporting:** Provide a summary of the entire batch (total files, success count, failure count).

## Technical Requirements
- Update `appsettings.json` with `BatchSettings` (ProcessedFolderPath, ApiCallDelayMs).
- Implement `IBatchFileService` for file discovery and moving.
- Refactor `ApiService` to respect the `ApiCallDelayMs`.
- Create or extend CLI commands to support directory-based input.
