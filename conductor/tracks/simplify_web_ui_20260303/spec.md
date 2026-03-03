# Track Specification: Simplify Web UI

## Overview
This track involves simplifying the Konsolidator Web Dashboard to focus on a single, primary use case: querying or uploading data using `HouseManifestNumber` and `HouseBillOfLadingNumber`. The dashboard will be streamlined to a single screen, replacing the multi-view system overview.

## Functional Requirements
- **Single Page Interface:** The default landing page will now feature a simplified, high-fidelity UI for data input.
- **Dual Data Input:** Provide two `ZestTextbox` components for:
  - `HouseManifestNumber`
  - `HouseBillOfLadingNumber`
- **Direct API Call:** A "Process" button that triggers a direct call to the backend API with these two values.
- **Simplified Navigation:** The `ZestSidekickMenu` will be reduced to a single menu item ("Data Submission") and a theme toggle.
- **Visual Feedback:** 
  - Implementation of "Animated Toasts" to provide success and error feedback.
  - Integration of "dopamine" visual elements (e.g., sleek gradients, smooth transitions) consistent with a corporate but modern aesthetic.
- **Input Validation:**
  - `HouseManifestNumber`: Minimum 5 alphanumeric characters.
  - `HouseBillOfLadingNumber`: Required alphanumeric value.
  - Real-time visual validation cues using Zest component states.

## Non-Functional Requirements
- **Performance:** Instantaneous UI response to user input.
- **Aesthetics:** "Beautiful, dopamine, corporate" look and feel.
- **Backward Compatibility:** Existing views (`MigrationView`, `HistoryView`) will remain in the codebase but will be unreachable via the simplified UI.

## Acceptance Criteria
- [ ] Landing page is the new single-screen interface.
- [ ] `ZestSidekickMenu` only shows "Data Submission".
- [ ] Inputs correctly validate alphanumeric constraints and minimum length.
- [ ] Clicking "Process" sends a request to the backend with both numbers.
- [ ] Animated toasts appear on success/error.
- [ ] Existing views are still present in code but not accessible via the UI.

## Out of Scope
- Deleting existing view components or logic.
- Modification of the background migration engine (beyond adding a direct-call endpoint if needed).
- Complex multi-step wizard flows.
