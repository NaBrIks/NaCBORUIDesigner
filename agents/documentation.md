# NaCBORUIDesigner Documentation Layout

> **Authoritative (`STOP`):** If a change modifies behavior, contracts, or naming governed by this file, update the matching `agents/` specification in the same work before finishing.

`NaCBORUIDesigner` follows the **NaBrIks Documentation & ADR Standard** (organizing documents by **lifespan / genre** rather than topic) with mandatory bilingual `.md` + `.ru.md` pairing under `docs/` and English-only agent specifications under `agents/`.

The reasoning behind this layout lives in [`ADR_20261217_docs_genres-and-naming`](../docs/adr/ADR_20261217_docs_genres-and-naming.md).

## Folders and genres

| Path | Prefix | Language | Contents | Lifecycle |
|---|---|---|---|---|
| `agents/` | — | **English only** | Agent-facing rules: architecture, UI standards, localization, authoring acceptance, packaging/build, documentation rules | Must match the current code; a mismatch is a bug |
| `docs/adr/` | `ADR_` | `.md` (EN) + `.ru.md` (RU) | Architectural Decision Records: context, decision, consequences, rejected alternatives | **Never edited** once accepted |
| `docs/plans/` | `PLAN_` | `.md` (EN) + `.ru.md` (RU) | Active or historical work plans carrying an explicit status (`in progress` / `closed`) | Edited while active, marked `closed` when done |
| `docs/ideas/` | `IDEA_` | `.md` (EN) + `.ru.md` (RU) | Early proposals and exploration notes | Become a `PLAN_` / `ADR_` or are retired |
| `docs/reviews/` | `REVIEW_` | `.md` (EN) + `.ru.md` (RU) | Point-in-time code audits and verification snapshots | **Never edited** once recorded |
| `docs/` | `readme_` | `.md` (EN) + `.ru.md` (RU) | Living user- and developer-facing guides (`docs/README.md` / `docs/README.ru.md` as index) | Edited to stay accurate |

## File naming format

Dated records (`docs/adr/`, `docs/plans/`, `docs/ideas/`, `docs/reviews/`) use:

```text
GENRE_YYYYMMDD_<zone>_<short-name>.md
GENRE_YYYYMMDD_<zone>_<short-name>.ru.md
```

- **Same-day collisions:** Append `-2`, `-3`, ... to the date (`YYYYMMDD-2`, `YYYYMMDD-3`). Always check the next free slot across **`git log --all`**, not only the current branch, so parallel branches do not collide.
- **`<short-name>`:** Two to four lowercase hyphenated words.
- **History preservation:** Always rename or move tracked documentation using `git mv`.

## Closed `zone` list

Derived from `NaCBORUIDesigner` projects, namespaces, and subsystems:

| Zone | Scope |
|---|---|
| `abstractions` | `NaCBORUI.Designer.Abstractions`: hardware-agnostic `DisplayTargetPreset` and `IDesignerPlugin` SDK contracts (`DesignerControlPreset`, `DesignerWorkspaceTabDescriptor`) |
| `core` | `NaCBORUI.Designer.Core`: `DesignerSession`, SPLA orchestration/gateway/MCP client/server (`DirectDesignerToolHost`, `McpToolHostAdapter`, `DesignerExternalMcpServer`), `DesignerPluginLoader`, `DesignerPluginRegistry`, `CompositeDesignerToolHost`, `Editing/`, `Interaction/DesignerDragRegistry`, `Services/` |
| `app` | `NaCBORUI.Designer.App`: MAUI Blazor Hybrid shell (Windows & Android), `DesignerSessionAdapter`, `DesignerSettingsStore`, `BrowserToolsBridge`, `FrameSocket`, `TDisplaySerial`, `UiText`/`.resx`, Razor workspace components (`Easy`/`Editor`/`Studio`), `wwwroot/` |
| `build` | `Directory.Build.props`, `Directory.Packages.props`, `global.json`, `NaCBORUIDesigner.slnx`, `build.ps1`, `install-phone.ps1`, `PackNuGet.ps1`, `RunDesigner.cmd`, `tests/`, `.github/workflows/` |
| `docs` | Documentation layout, bilingual conventions, living guides (`docs/readme_*`), and index (`docs/README(.ru).md`) |

A new zone is added only by updating this rule and the documentation ADR, never ad hoc.

## Rules that matter

1. **Never edit an accepted `ADR_` or a `REVIEW_`.** If a decision changes, create a new `ADR_` that supersedes the old one and add a single line in the old file pointing to the replacement (`Superseded by ADR_YYYYMMDD_<zone>_<short-name>.md`).
2. **Status lines** belong only in `ADR_` (`accepted` / `superseded by ...`) and `PLAN_` (`in progress` / `closed`). Do not invent statuses for other genres.
3. **Never use the word `DESIGN`** in filenames or document genres — separate *why* (`ADR_`), *how it works now* (`agents/`, `readme_`), and *what we will do* (`PLAN_`).
4. **Bilingual `.md` / `.ru.md` pairing (`docs/`):**
   - English uses `<stem>.md`; Russian uses `<stem>.ru.md` with the **exact same base filename stem**.
   - Place mutual `English` / `Русский` cross-links at the top of both files.
   - Keep both language versions synchronized and verify every relative Markdown link when adding, renaming, or moving files.
5. **`agents/` stays English-only:** `agents/*.md` enters LLM prompts directly. Human-facing Russian explanations belong in `docs/readme_<topic>.ru.md` paired with `docs/readme_<topic>.md`.
6. **Public repository hygiene:** Never include personal local workstation paths, usernames, hostnames, private LAN IPs, real device hardware IDs/serials, or credentials in committed documentation, scripts, fixtures, or examples. Use neutral placeholders and loopback or RFC 5737 documentation addresses (`127.0.0.1:5300`, `192.0.2.10`).
