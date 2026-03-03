# Konsolidator: Novice User Guide

This document provides standardized procedures for utilizing the Konsolidator Data Migration & Transformation platform.

## 1. Initial Access

Upon successful installation via the Enterprise Installer, the system provides two primary modes of interaction:

### 1.1 Web Dashboard
The Web Dashboard is the recommended interface for standard operational tasks. It provides a visual interface for data submission and real-time feedback.
- **Access:** Launch "Konsolidator Enterprise" from the Start Menu or Desktop.
- **URL:** The dashboard will automatically open in your default browser, typically at `http://localhost:5144`.

### 1.2 Command Line Interface (CLI)
The CLI is intended for power users and automated scripting tasks.
- **Access:** Execute `Konsolidator.Cli.exe` from a terminal or command prompt.

## 2. Standard Data Submission Protocol

To process individual records via the Web Dashboard, follow these steps:

1.  **Field Entry:** Enter the required "House Manifest Number" and "House Bill of Lading Number" into the designated input fields.
    - **Validation Note:** The system will automatically verify that the Manifest Number is at least 5 alphanumeric characters. The "Submit" button will remain inactive until all fields meet these criteria.
2.  **Execution:** Click the "Submit" button.
3.  **Verification:** 
    - A successful operation will be confirmed by a notification at the bottom-right of the screen.
    - If an error occurs, a detailed description of the failure (e.g., API rejection or network timeout) will be displayed.

## 3. Batch Processing Procedures (CLI Only)

For processing multiple data files simultaneously, utilize the CLI batch command:

```cmd
konsolidator migrate-batch "C:\Path\To\Source\Directory" --pattern "*.csv"
```

### 3.1 Dry Run Verification
It is best practice to perform a "Dry Run" before actual data transmission to verify transformation logic without affecting live systems:

```cmd
konsolidator migrate "C:\Path\To\File.csv" --dry-run
```

## 4. Operational Oversight and Auditing

### 4.1 Automated Archiving
The system automatically moves successfully processed files to a localized `processed/` directory. This ensures data provenance and prevents the re-processing of identical records.

### 4.2 Log Review
In the event of a system exception or unexpected API response, consult the audit logs for technical details:
- **Location:** `%LocalAppData%\Konsolidator\logs`
- **Contents:** Daily-rotating text files containing timestamped execution summaries, HTTP status codes, and API response bodies.

## 5. Support and Maintenance

Ensure that the host machine remains connected to the network to facilitate API communication. For technical support or troubleshooting beyond the scope of this guide, please refer to your departmental system administrator.
