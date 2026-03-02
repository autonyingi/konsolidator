# Specification: Build core CLI data migration pipeline

## Goal
Implement a C# CLI tool that reads specific source text/CSV files, transforms them according to rules defined by the user (splitting strings into specific fields), validates the structured data, and prepares it for API upload.

## Transformation Rules
Based on `tabula-KRA_Report_1772459214940.csv` and `transformed.csv`:
- **Source Format:** Strings like `2025MSAHI0982615-GBLGP-AKMSAF0475` (sometimes split across two lines in the source CSV).
- **Target Fields:**
  - `HouseManifestNumber`: The first segment (e.g., `2025MSAHI0982615`).
  - `UnusedValue`: The middle segment (e.g., `GBLGP`).
  - `HouseBillOfLadingNumber`: The last segment (e.g., `AKMSAF0475`).
- **Logic:**
  1. Concatenate split lines if necessary.
  2. Parse segments using the `-` delimiter.
  3. Output to an intermediary CSV for validation.

## Technical Requirements
- Language: C# (.NET 8.0)
- CLI Toolkit: Spectre.Console
- Storage: SQLite for job history
- Features: Progress bar, Dry Run mode, Audit Logging.
