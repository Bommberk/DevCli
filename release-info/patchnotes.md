# devCli – Patchnotes v1.0.0

### ✨ New Features
- **Git Integration Commands:** Extended `devCli` with direct commands to manage Git repositories (`gitcommit`, `gitpush`). Developers can now commit and push changes directly via the CLI, simplifying workflows and automating routine tasks.
- **Automated Changelog Creation:** The application can now automatically generate changelogs for new releases by analyzing Git diffs and metadata, significantly reducing manual effort during updates.
- **HTML Output Generation:** Added support for converting generated Markdown files into HTML format via the `--html` flag, facilitating immediate web deployment or preview of release notes.

### 🏗 Architecture Refactoring
- **Namespace Cleanup:** Removed the `Krassheiten.` prefix from all namespaces, standardizing them under clean scopes like `SystemGameManager.*`.
- **Module Restructuring:** Moved core functionalities (Database, PC Info, Games) into dedicated modules within the new `/modules/` directory.
- **UI Decoupling:** The primary application window logic is now encapsulated in the new `/view/MainForm.cs`, separating UI concerns from service layers.

### 🎨 Visual & UX Improvements
- **Automatic Theming Engine:** Implemented `ColorThemes` via `ViewService` to automatically detect and apply system-wide Dark/Light mode settings based on Windows registry preferences.
- **Smart Controls:**
  - **`ThemedTabControl`:** Tab pages now dynamically respect current theme colors without manual overrides.
  - **Dynamic Button States:** Hover and click effects are now handled via helper methods rather than hardcoded hex values.
- **Layout Redesign:** Introduced a side-bar layout with consistent rounded corners that adapt globally to the active color theme.
- **Utility Helpers:** Added dynamic logic to lighten or darken colors automatically based on the selected theme.

### 📦 Asset & Data Handling
- **New Icon Set:** Integrated Font Awesome SVG icons into `assets/icons/`, including `grip`, `bars`, and `circle-info`.
- **Database Migration:** The SQLite database configuration has been relocated from the root `/database/` folder to the new module structure at `/modules/database/systemgamemanager.db`.
- **EA & Launcher Fixes:** Adjusted file paths for EA Desktop integration and resolved null-handling issues within Launcher data parsing.

### 🔧 Technical Fixes & Utilities
- **Enhanced Error Handling:** Upgraded exception handling routines specifically within `MainForm` loading states (`LoadInfoAsync`) to provide clearer feedback during initialization.
- **Console Encoding Fix:** Resolved a startup message encoding issue; the status "Audio-Monitoring läuft..." now displays correctly in the console.
- **Debug Optimization:** Disabled instantiation of `PcInfoController` and `GameAudioController` in debug builds to reduce overhead during info loading.

### 🧹 Code Hygiene & Cleanup
- **Project Refactoring:** Reorganized the project structure into a modular `functions/` directory, separating concerns for services like Changelog creation from main logic.
- **Token Limit Increase:** Expanded capacity for processing AI prompts; input token limit increased to 65,536 tokens, allowing for more complex contexts and longer analyses.
- **Dependency Updates:** Added packages `HtmlSanitizer` and `Markdig` to enable robust Markdown-to-HTML conversion with XSS protection.

### 🐞 Bug Fixes
- **Inconsistent Asset Loading:** Fixed an issue where template Markdown files were missing from the build output by updating the project file to ensure they are reliably copied to the output folder.
- **Repository Path Validation:** Improved logic for resolving repository paths, ensuring directory existence is validated before attempting Git operations to prevent crashes on invalid paths.
- **Typographical Corrections:** Fixed a typo in the project definition where an asset was named `patchnotes-promt.md` instead of `patchnotes-prompt.md`, ensuring consistent functionality across case-sensitive systems like Linux/macOS.

### 📌 Usage Examples
```bash
# Create a changelog with HTML output
devCli create changelog --repo path/to/repo -v 1.0.0 --html

# Commit changes (auto-generates message from diff)
devCli gitcommit --repo path/to/repo

# Push changes to remote repository
devCli gitpush --repo path/to/repo
```