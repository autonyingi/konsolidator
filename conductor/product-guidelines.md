# Product Guidelines: Data Migration & Transformation Tool

## Prose Style & Communication
- **Clarity First:** Technical terms should be used accurately but explained where necessary for non-technical users in the dashboard.
- **Action-Oriented CLI:** Error messages and success logs in the CLI must be clear, actionable, and timestamped.
- **Consistent Terminology:** Terms like "source," "destination," "transformation," and "validation" must be used consistently across all interfaces.

## User Experience (UX) Principles
- **Feedback Loop:** The tool must provide real-time progress updates (e.g., progress bars in CLI, status indicators in the dashboard).
- **Safety First:** Transformations should be reversible where possible, or offer a "dry run" mode to preview changes before execution.
- **Error Handling:** Gracefully handle network failures, malformed input files, and API timeouts with clear logs and retry options.
- **Minimal Configuration:** Provide sensible defaults while allowing deep customization for power users.

## Visual & Branding (Phase 2 - Web Dashboard)
- **Modern & Clean:** A minimalist UI that prioritizes data flow visualization and configuration status.
- **High Contrast:** Ensure accessibility and readability of data logs and transformation rules.
- **Consistent Iconography:** Use standard icons for file types, network actions, and data transformations.

## Technical Excellence
- **Efficiency:** Optimize memory usage for "Small / Local" data processing to ensure high performance on standard hardware.
- **Modularity:** Design the transformation engine to be easily extensible with new rules and plugins.
- **Security:** Ensure sensitive API credentials are never logged or stored insecurely.
