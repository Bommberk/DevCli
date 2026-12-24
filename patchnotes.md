Based on the architecture refactoring, visual improvements, asset updates, technical fixes, and code hygiene changes you provided, here are the structured patchnotes for the **System & Game Manager** update.

***

# 📅 System & Game Manager – Latest Update Notes

## 🏗 Architecture Refactoring
We have overhauled the internal structure to improve maintainability and scalability:
- **Namespace Cleanup:** Removed the `Krassheiten.` prefix from all namespaces, standardizing them under clean scopes like `SystemGameManager.*`.
- **Module Restructuring:** Core functionalities—including `Database`, `PC Info`, and `Games`—have been moved into dedicated modules within the new `/modules/` directory.
- **UI Decoupling:** The primary application window logic is now fully encapsulated in the new `/view/MainForm.cs`, effectively separating UI concerns from service layers.

## 🎨 Visual & UX Improvements
The interface has been refreshed with automatic theming and modern controls:
- **Automatic Theming Engine:** Implemented `ColorThemes` via `ViewService` to automatically detect and apply system-wide Dark/Light mode settings based on Windows registry preferences.
- **Smart Controls:**
  - **`ThemedTabControl`:** Tab pages now dynamically respect current theme colors without manual overrides.
  - **Dynamic Button States:** Hover and click effects are now handled via helper methods rather than hardcoded hex values.
- **Layout Redesign:** Introduced a side-bar layout with consistent rounded corners that adapt globally to the active color theme.
- **Utility Helpers:** Added dynamic logic to lighten or darken colors automatically based on the selected theme.

## 📦 Asset & Data Handling
Updates to how assets are managed and where data is stored:
- **New Icon Set:** Integrated Font Awesome SVG icons into `assets/icons/`, including `grip`, `bars`, and `circle-info`.
- **Database Migration:** The SQLite database configuration has been relocated from the root `/database/` folder to the new module structure at `/modules/database/systemgamemanager.db`.
- **EA & Launcher Fixes:** Adjusted file paths for EA Desktop integration and resolved null-handling issues within Launcher data parsing.

## 🔧 Technical Fixes & Utilities
Stability and performance improvements under the hood:
- **Enhanced Error Handling:** Upgraded exception handling routines specifically within `MainForm` loading states (`LoadInfoAsync`) to provide clearer feedback during initialization.
- **Console Encoding Fix:** Resolved a startup message encoding issue; the status "Audio-Monitoring läuft..." now displays correctly in the console.
- **Debug Optimization:** Disabled instantiation of `PcInfoController` and `GameAudioController` in debug builds to reduce overhead during info loading.

## 🧹 Code Hygiene & Cleanup
A thorough pass to clean up legacy code:
- Removed unused controllers and outdated dependencies.
- Consolidated static usings into a single `GlobalUsings.cs` file for a cleaner, more organized project structure.

---
*Thank you for using the updated System & Game Manager! We are continuously refining the experience.*