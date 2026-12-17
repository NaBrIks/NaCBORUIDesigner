# NaCBORUIDesigner Authoring Acceptance Rules

> **Authoritative (`STOP`):** Governs AI-assisted UI authoring validation and acceptance testing in `NaCBORUIDesigner` (owner directive 2026-11-16).

1. **Stock session parity:**
   - When validating AI-assisted authoring on Windows or Android, restrict the test strictly to the system prompt, attachments, catalogs (`get_device`, `get_data_catalog`, `get_ui_reference`), and tools that the selected model actually receives in its live `DesignerSession` (or `DesignerExternalMcpServer` via `get_authoring_instructions`).
2. **No out-of-band workarounds:**
   - Author JSON directly using the target's published contract and apply/verify it through the available Designer, Editor, Direct API, or MCP operations for that scenario.
   - Never use custom generators (including custom `.mjs` scripts), shell scripts, source or firmware edits, or out-of-band writes to complete a model authoring task. Replaying externally generated layouts tests runtime/codecs, not model authoring.
3. **Incremental authoring & verification:**
   - Keep authoring requests and payloads small: inspect a screen outline or single node when available, and prefer separate screen, style, and node operations offered by the advertised tool catalog.
   - For multi-page compositions, create referenced documents before wiring navigation.
   - Read back saved changes (`get_project_status` / `read_project`) and verify rendered output through stock preview (`get_display_frame`). Use whole-project operations only when the target contract requires them.
4. **Record exact blockers:**
   - If a required operation is absent from the tool catalog or a model fails a step, record the exact missing operation or model failure at the step where it occurs instead of hiding it behind a manual workaround.
