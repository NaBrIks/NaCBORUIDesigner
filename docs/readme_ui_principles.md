# Mandatory UI Principles

[Русский](readme_ui_principles.ru.md) · [Documentation](README.md)

This document is the owner's mandatory UI standard shared across projects. Global and local `AGENTS.md` / `agents/ui-principles.md` point here. Project-specific implementation rules complement this standard while preserving its mandatory status.

## Mandatory Owner UI Standard (2026-10-19)

Apply when creating or changing UIs in all projects without repeated reminders. These are outcome requirements; deviations require explicit new owner instructions. Generic advice about "modern pretty design" is not a valid reason to deviate.

Main goal: a dense, logical technical interface with minimal row height and rapid vertical visual comparison.

### Coherent Workspace Overview

The unit of UI layout is a coherent user workflow. Related data needed to understand one object, state, or process must be visible together.

- Combine small amounts of related data on one compact page. Do not create a separate page or tab for every metric, chart, table, or technical component.
- Place data that the user correlates or compares side by side and display them simultaneously.
- Use available area well: several small charts and tables can form a single overview without losing readability.
- Place shared headings, object info, filters, period selectors, and actions once for the entire overview. Do not repeat identical blocks across multiple sections without a concrete workflow need.
- Dedicate a separate page only when there is an independent user task or substantial detail volume. Having a separate chart or data source alone does not justify a separate page.
- Open detailed breakdowns and zoomed blocks on explicit request while preserving the useful overview.

Check criterion: if understanding one situation forces switching across multiple pages even though the needed data fits in one readable overview, consolidate the layout.

### Tabular Structure and Fixed Positions

- Display homogeneous items as rows of a shared table: one item per single text row by default, one parameter in the same column across all rows, with matching headers.
- Do not break vertical comparison with cards, prose blocks, decorative panels, inline expanded details, or blank gaps between rows. Open details separately.
- Place independently compared parameters in separate columns or strictly aligned positions inside a cell. Adjacent text length, missing values, status, and live updates must not shift fields.
- Preserve comparison on narrow viewports via horizontal scrolling or controlled column visibility rather than automatically collapsing tables into multi-line cards.

### Numbers, Time, Codecs, and Resolutions

- Right-align numbers by digit place and align fractions by the decimal separator. Use tabular fixed-width figures and monospace fonts for technical fields where appropriate.
- Use consistent units, precision, and format within a column; hoist shared units into the column header whenever possible. Do not switch units independently across rows when it hinders comparison.
- Align hours under hours, minutes under minutes, seconds under seconds, and fractional seconds under fractional seconds using a shared format such as `HH:mm:ss`.
- Format dates consistently: a separate column when compared, or a tooltip when secondary; never auto-stack a date onto a second line.
- Keep codec identifiers (`H.264`, `H.265`, etc.) strictly aligned in their column or fixed slot.
- In `X × Y` resolutions, align width `X` and height `Y` separately as numbers with `×` on a single vertical line. Plain concatenation without alignment is insufficient.
- Mark missing values consistently while preserving column width. Numeric updates must never change column widths or row heights.

### Minimum Row Height

- Keep row height minimal for legible text and necessary actions. Minimize vertical padding, margin, `line-height`, and gaps.
- Buttons, inputs, icons, and statuses must not inflate row height unnecessarily. Do not enlarge counters into display headings.
- Never automatically stack captions under names, addresses under titles, dates under counters, or explanations under statuses.
- Long text must not wrap arbitrarily or stretch rows. Achieve density via layout and spacing while keeping fonts readable.

### Color, Status, Labels, and Details

- When coloring an existing name or value suffices, use color alone. Do not add a separate status column, large badge, pill, capsule, or bordered box for the same state.
- Do not simultaneously duplicate state with colored text, icon, badge, and prose caption. When extra visual disambiguation is needed, use a short word or small icon without increasing row height.
- Provide full state decoding and diagnostics in tooltips. Colored labels with tooltips are acceptable; mandatory visible badges duplicating color are not.
- Parameters needed for comparison remain visible in the table. Move only secondary details, long addresses, and explanations into tooltips, compact disclosures, or a separate details view.
- Do not repeat `"Source:"` or obvious prefixes on every row when the column header defines meaning. Keep full values and addresses inspectable and copyable.
- Keep actions compact in consistent positions; obvious actions may use icons with clear tooltips.

### Messages Without Banners or Layout Shifts (Owner Directive, 2026-10-29)

- Auto-appearing banners, toast/snackbar popups, and wide alert boxes for errors, warnings, hints, or operation results are prohibited — including success messages and API failures.
- Appearing, updating, or clearing a message must never change row heights, panel/table/button dimensions or positions, shift the page, or alter scroll position. Floating overlays covering active data are equally unacceptable.
- Show brief status via color on an existing element or a compact indicator in a pre-allocated slot of an existing row. Do not reserve a large blank strip for future notifications.
- Open full message text and diagnostics only on explicit user action via an existing `ⓘ` button or details disclosure. Never open dialogs or panels automatically on errors or background updates.
- A requirement to "show an error / save result / conflict" never permits a banner or geometry jump. Mark field errors inside the field itself and provide details on demand without adding rows.
- During acceptance, deliberately trigger both an error and a successful operation and compare geometry and scroll before, during, and after clearing: zero jumps or overlaps.

### Shared Styles and Template Usage

- Define sizes, spacing, typography, and colors centrally via shared styles, tokens, and components.
- Never add large counter cards, hero blocks, oversized titles, empty whitespace, decorative gradients, shadows, or animations for decoration.
- For new or reworked UIs, start from `<checkout UI.TechnicalShell>`: read `AGENTS.md`, `README.md`, `docs/ui-principles.md`, and `REQUIREMENTS.md`. Adapt requirements and palettes for non-web platforms rather than copying Razor/CSS mechanically.
- When deriving from the template, keep the full UI standard in the project's documentation and require reading and applying it from `agents/ui-principles.md` / `AGENTS.md`. Project rules must never weaken the standard with generic styling advice.

### Visual Acceptance

After UI changes, inspect the real rendered view with short/long names, varying magnitudes and decimals, missing values, statuses, codecs, and resolutions. Check vertical alignment, minimal row height, absence of extra rows/badges, legibility, and stability across updates. Fix violations before delivery. Build success alone does not confirm UI correctness; if visual verification is unavailable, state so explicitly.

### Self-Sufficient Action Icons (Owner Directive, 2026-10-29)

- Obvious standalone action icons (for example `ⓘ`, `×`/`✕`, plus, delete, download) must not be styled as boxed buttons with visible borders, rectangular backgrounds, or shadows. The icon itself communicates the action; extra chrome adds visual noise.
- Preserve comfortable hit targets, accessible names, tooltips, and keyboard/assistive-technology button semantics. This governs visual styling, not interactivity.
- Indicate hover and keyboard focus compactly without a permanent border around the icon (for example via color and a short underline) while preserving semantic error/success colors.
- Text action buttons, inputs, theme/density selectors, and full controls retain borders/backgrounds appropriate to their role; do not strip borders from them automatically.
