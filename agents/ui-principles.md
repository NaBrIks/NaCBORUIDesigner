# NaCBORUIDesigner UI & Workspace Principles

> **Authoritative (`STOP`):** Mandatory summary for edits to `src/NaCBORUI.Designer.App/`. Full bilingual owner UI guides: [`readme_ui_principles.md`](../docs/readme_ui_principles.md) and [`readme_ui_principles.ru.md`](../docs/readme_ui_principles.ru.md).

1. **Standalone general-purpose application:** `NaCBORUIDesigner` is a general-purpose assistant, visual editor, and preview client — never a demo template or device-specific prototype. Keep the warm cream (`--page: #f4efe6`, `--surface: #fffcf6`, `--accent: #b76137`) and dark (`.theme-dark`) palettes in `wwwroot/app.css`, `editor.css`, and `workspace.css`.
2. **Coherent, dense, stable geometry:**
   - Keep the main chat work surface compact with the composer at the bottom, ordinary vs detailed (`ShowReasoning`) response modes, safe Markdown rendering (`MarkdownRenderer`), and image/JSON attachments.
   - Use aligned tabular rows with fixed numeric widths and minimal row height for catalogs (`BindingCatalog`, `DeviceSettingsForm`, `PropertyTable`, `EditorWorkspace`); never let status updates or missing values shift columns or row heights.
   - **Zero auto-appearing banners or layout jumps (Owner directive 2026-10-29):** Never add automatic toast/snackbar notifications, banners, or alert bars that shift layout or overlap working content. Indicate concise status inline and reveal full details only on explicit user action (`ⓘ` / `<details>`).
   - **Self-sufficient action icons (Owner directive 2026-10-29):** Standalone obvious icons (`ⓘ`, `×`, `↗`, `↻`, copy) must avoid heavy rectangular borders/boxes while keeping comfortable hit targets, tooltips, accessible names, and keyboard focus rings.
   - **UI state integrity:** Never claim an operation succeeded until `NaCBORUI.Designer.Core` reports its confirmed result.
3. **Workspace modes (`Easy`, `Editor`, `Studio`):**
   - All three modes share one `DesignerSession`.
   - The desktop chat/preview splitter (`Home.razor`) must remain pointer- and keyboard-accessible (including `Home`/double-click reset) and persist its ratio in `Preferences`.
   - `Studio` keeps the live LVGL preview centered (`StudioDock`) with reusable edge docks (`Left`, `Right`, `Top`, `Bottom`, `Floating`, and auto-hide/unpin in `StudioDockLayout`).
   - `StudioProperties` follows the web editor's shared metadata (`DesignerPropertyCatalog`) and uses the target's published resource catalog (fonts, styles, formats).
4. **Layout Diagnostics matrix (`LayoutDiagnostics.razor`, Owner UI correction 2026-11-09):**
   - Diagnostic controls stay **permanently visible** as a matrix — never move them into dropdowns, popovers, or `<details>`.
   - Depth numbers (`0..N`) appear **once** in the table header, followed by **four aligned rows**: frame switch, frame RGB color picker, fill RGB color picker, and fill switch.
   - A single global `G/F` checkbox beside `px` (outline width) and `α` (fill opacity) selects layout type (`Grid` / `Flex`) instead of depth; there is no per-level mode row.
   - Native color pickers are ordinary inline field editors. Keep labels terse; put detailed explanations in tooltips.
5. **Interaction & drag/drop (`readme_interaction.md`):**
   - Pointer drag (`wwwroot/js/designer-drag.js`, `wwwroot/css/designer-drag.css`) and tap/keyboard select-then-apply share `DesignerDragRegistry` and execute identical commands.
   - Touch/pen drags start only from `data-designer-drag-select` so table scrolling remains intact; never add component-local compatibility rules.
6. **Visual verification:** Inspect rendered Windows/Android/WebView layouts across short/long names, errors, theme toggles, and narrow/wide viewports; build success alone does not verify UI geometry.
