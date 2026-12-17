# NaCBORUIDesigner — agent instructions

Standalone `.NET 11` repository for the visual and AI-assisted LVGL UI Designer (Windows & Android) and its Plugin SDK (`NaCBORUI.Designer.Abstractions`).

## Mandatory Agent Rules (`agents/`, English-only)

Read the relevant specification in `agents/` before modifying code or documentation:

- [`agents/documentation.md`](agents/documentation.md) — lifespan/genre documentation layout, closed `<zone>` list (`abstractions`, `core`, `app`, `build`, `docs`), bilingual `.md`/`.ru.md` pairing under `docs/`, and [`ADR_20261217_docs_genres-and-naming`](docs/adr/ADR_20261217_docs_genres-and-naming.md).
- [`agents/architecture.md`](agents/architecture.md) — `Abstractions` / `Core` / `App` boundaries (e.g., external product plugins such as `NaFlexDeck.DesignerPlugin`), SPLA composition, connection modes, `SecureStorage`, editing, `DesignerDragRegistry`, and `DesignerExternalMcpServer`.
- [`agents/ui-principles.md`](agents/ui-principles.md) — mandatory owner UI standard, `Easy`/`Editor`/`Studio` workspace layout, permanent `LayoutDiagnostics` matrix, and visual acceptance rules (full human guides: [`docs/readme_ui_principles.md`](docs/readme_ui_principles.md) / [`docs/readme_ui_principles.ru.md`](docs/readme_ui_principles.ru.md)).
- [`agents/localization.md`](agents/localization.md) — `UiText` and `Strings.resx` / `Strings.ru.resx` EN/RU parity, passive language switching, and English LLM prompts.
- [`agents/authoring.md`](agents/authoring.md) — stock authoring acceptance rules for Windows and Android validation.
- [`agents/packaging.md`](agents/packaging.md) — `.NET 11` baseline, zero cross-repository path coupling, `Directory.Packages.props`, `PackNuGet.ps1`, artifact routing, test commands, and public repository hygiene.

## Repository Layout

- `src/NaCBORUI.Designer.Abstractions` — hardware-agnostic `DisplayTargetPreset` and `IDesignerPlugin` SDK contracts.
- `src/NaCBORUI.Designer.Core` — portable `net11.0` core (`DesignerSession`, `DesignerExternalMcpServer`, `DesignerPluginLoader`, `CompositeDesignerToolHost`, `Editing/`, `Interaction/DesignerDragRegistry`, `Services/`).
- `src/NaCBORUI.Designer.App` — MAUI Blazor Hybrid shell (`net11.0-windows10.0.19041.0` and `net11.0-android` API 24+).
- `tests/` — `NaCBORUI.Designer.Core.Tests`, `NaCBORUI.Designer.Interaction.Tests` (including `drag-transport.test.mjs`).
- `docs/` — bilingual human-facing documentation indexed in [`docs/README.md`](docs/README.md) ([Русский](docs/README.ru.md)).

Do not commit, push, tag, or publish without explicit owner approval.
