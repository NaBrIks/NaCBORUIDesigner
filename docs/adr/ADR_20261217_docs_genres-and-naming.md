# ADR_20261217_docs: Documentation Genres, Naming, and Bilingual Rules

[Русский](ADR_20261217_docs_genres-and-naming.ru.md)

Status: **accepted**

In the context of `NaCBORUIDesigner` having been extracted from `NaCBORUIforLVGL` with pre-extraction documentation scattered inside `src/` (`Core/README.md`, `App/Interaction/README*.md`, `App/docs/ui-principles.md`, `App/AGENTS.md`, `App/REQUIREMENTS.md`) and incomplete English/Russian pairs, we decided to adopt the **NaBrIks lifespan/genre documentation standard** (`agents/documentation.md`) with a five-zone subsystem vocabulary, so every document's role, currency, and language pairing are explicit from its folder and filename.

## Context

After the standalone extraction of `NaCBORUIDesigner` (`f60757d`, 2026-12-11), documentation remained split across `src/` subprojects rather than unified under root `agents/` and `docs/`:
- `src/NaCBORUI.Designer.Core/README.md` existed only in English and still carried pre-extraction notes (`embedded by link` prompts and `ProjectReference` artifact routing).
- `src/NaCBORUI.Designer.App/Interaction/README.md` and `README.ru.md` carried broken pre-extraction paths (`../../Interaction.Tests/...` and `tools/designer/Interaction.Tests`).
- `src/NaCBORUI.Designer.App/docs/ui-principles.md` existed only in Russian inside `src/`.
- `src/NaCBORUI.Designer.App/AGENTS.md` and `REQUIREMENTS.md` duplicated root guidance and referenced missing root authoring acceptance rules, while `AGENTS.md` still mentioned the former product name `NaSDeck` instead of `NaFlexDeck`.
- No `agents/` directory, `docs/README(.ru).md` index, or `docs/adr/` decision log existed.

The NaBrIks organization adopted a unified documentation standard across all public repositories (`.github/docs/documentation-standard.md`), separating machine-oriented living rules (`agents/*.md`, English-only) from bilingual human-facing documentation (`docs/`).

## Decision

1. **Organize documentation by lifespan (genre) in both folder and filename prefix ([`agents/documentation.md`](../../agents/documentation.md)):**
   - `agents/*.md` — authoritative agent rules matching the current `.NET 11` codebase (**English only**).
   - `docs/adr/ADR_YYYYMMDD_<zone>_<short-name>(.ru).md` — **immutable** Architecture Decision Records; changed decisions receive a new `ADR_` with a single `Superseded by` line in the replaced record.
   - `docs/plans/PLAN_YYYYMMDD_<zone>_<short-name>(.ru).md` — mutable work plans carrying `in progress` / `closed` status.
   - `docs/ideas/IDEA_YYYYMMDD_<zone>_<short-name>(.ru).md` — early proposals and exploration notes.
   - `docs/reviews/REVIEW_YYYYMMDD_<zone>_<short-name>(.ru).md` — **immutable** point-in-time audits and verification snapshots.
   - `docs/readme_<topic>(.ru).md` — living user and developer guides indexed in `docs/README(.ru).md`.
   - Same-day collisions append `-2`, `-3`, etc. (`YYYYMMDD-2`), checked across `git log --all`. The word `DESIGN` is never used in filenames or genres.
2. **Closed `<zone>` vocabulary:** `abstractions`, `core`, `app`, `build`, `docs`.
3. **Consolidate scattered `src/` documentation via `git mv`:**
   - Move `src/NaCBORUI.Designer.Core/README.md` → [`docs/readme_core.md`](../readme_core.md) (paired with [`readme_core.ru.md`](../readme_core.ru.md)).
   - Move `src/NaCBORUI.Designer.App/Interaction/README*.md` → [`docs/readme_interaction.md`](../readme_interaction.md) + [`.ru.md`](../readme_interaction.ru.md).
   - Move `src/NaCBORUI.Designer.App/docs/ui-principles.md` → [`docs/readme_ui_principles.ru.md`](../readme_ui_principles.ru.md) (paired with [`readme_ui_principles.md`](../readme_ui_principles.md)).
   - Merge active rules from `src/NaCBORUI.Designer.App/AGENTS.md` and `REQUIREMENTS.md` into root `agents/` (including stock authoring acceptance rules in `agents/authoring.md`), replacing `NaSDeck` references in docs with `NaFlexDeck`, and remove the redundant files inside `src/`.
4. **Bilingual parity & public hygiene:** Every document under `docs/` has matching `<stem>.md` (EN) and `<stem>.ru.md` (RU) files with mutual top links. Committed documentation never contains personal workstation paths, real hardware IDs, LAN topology, or credentials.

## Consequences

- Agents and contributors have one authoritative English rulebook in `agents/` and one bilingual guide/ADR tree in `docs/` with preserved Git move history.
- Every internal link resolves inside the standalone repository without pre-extraction `NaCBORUIforLVGL` paths.
- Trade-off: adding or updating living guides or dated records under `docs/` requires maintaining both `.md` and `.ru.md` files and checking `git log --all` before selecting a same-day slot.

## Rejected Alternatives

- **Keep nested `README.md`, `AGENTS.md`, `REQUIREMENTS.md`, and Russian-only `docs/` inside `src/`:** Rejected because living guides stay fragmented across project folders, lack EN/RU parity, and diverge from the NaBrIks organization layout.
- **Create a finer-grained 7-zone list (`plugins`, `interaction`, `mcp`, ...):** Rejected in favor of the five solution-aligned zones (`abstractions`, `core`, `app`, `build`, `docs`) so zone selection remains unambiguous across ADRs, plans, and reviews.
- **Keep `src/NaCBORUI.Designer.Core/README.md` as duplicate stub pointers:** Rejected because duplicate stubs drift from root `docs/` and `README(.ru).md` links directly to `docs/readme_*`.
