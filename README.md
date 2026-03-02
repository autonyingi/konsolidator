# Konsolidator: Data Migration & Transformation Tool

Konsolidator is a powerful, reliable tool designed to take your raw data files (like CSVs) and automatically transform, validate, and upload them to your web services (APIs). 

Built for accuracy and ease of use, it handles the complex "cleaning" and "splitting" of data so you don't have to do it manually.

---

## 🌟 Key Features & Capabilities

### 1. Intelligent Data Transformation
Konsolidator can take complex, structured text and split it into meaningful fields.
*   **Example:** It can take a code like `2025MSAHI0982615-GBLGP-AKMSAF0475` and automatically split it into:
    *   **Manifest Number:** `2025MSAHI0982615`
    *   **Internal Code:** `GBLGP`
    *   **Bill of Lading:** `AKMSAF0475`

### 2. Automatic Data Validation
The tool checks your data before it ever hits the web service. If a piece of data is too short or missing a required part, Konsolidator will flag it and let you know exactly where the problem is.
*   **Example:** If a Manifest Number is missing or doesn't meet the required length, you'll see a clear warning in the summary.

### 3. Batch Processing (Multi-File)
Have 50 files to process? No problem. Konsolidator can scan an entire folder and process every single file one after another.
*   **Example:** Simply tell the tool to look in your "Downloads" folder, and it will find and migrate every CSV file it finds.

### 4. Automatic File Archiving
To keep things organized, successfully processed files are automatically moved to a "processed" folder with a timestamp. This ensures you never process the same file twice.
*   **Example:** After a successful run, your file `report.csv` will be safely tucked away in `processed/20260303_1200/report.csv`.

### 5. Respectful Rate Limiting
To prevent overwhelming your web services, Konsolidator injects a small, configurable pause between every single record it uploads.
*   **Example:** It can wait half a second (500ms) between each item to ensure a smooth, error-free transfer.

### 6. Environment Awareness
The tool automatically knows whether it's running on a developer's machine or on a user's desktop, switching to the correct "Home" or "Work" web address automatically.

---

## 🚀 How to Use (Examples)

### Migrating a Single File
If you have one specific file to move:
```bash
konsolidator migrate "my_data.csv"
```

### Migrating a Whole Folder (Batch)
To process all CSV files in your current folder:
```bash
konsolidator migrate-batch . --pattern "*.csv"
```

### Safety First: Dry Run
Want to see what *would* happen without actually moving any files or uploading data? Use the "Dry Run" flag:
```bash
konsolidator migrate "my_data.csv" --dry-run
```

---

## 🗓️ Roadmap: Phase 2 Web Dashboard
We are currently building a professional Web Dashboard to make managing these jobs even easier. The dashboard will feature:
*   **A Modern, Responsive Interface:** Built with the Zest UI library for a seamless experience on any device.
*   **Visual Progress Tracking:** See exactly which files are done and which need attention.
*   **Interactive Data Tables:** Browse your migration history with ease.

---

## 📝 Audit & Logs
Every action Konsolidator takes is logged in the `logs/` directory. If something goes wrong, the logs provide a timestamped history of exactly what happened, making troubleshooting simple.
