# NaCBORUIDesigner — agent instructions

Standalone .NET 11 repository for the visual and AI-assisted LVGL UI Designer (Windows & Android) and its Plugin SDK (`NaCBORUI.Designer.Abstractions`).

## Repository Layout & Architecture Scope

- `src/NaCBORUI.Designer.Abstractions`: Hardware-agnostic `DisplayTargetPreset` and `IDesignerPlugin` contracts (`GetSystemPromptAddendum`, `GetControlPresets`, `GetWorkspaceTabs`, `CreatePluginToolHost`). Keep product-specific palettes, channels, and tools in external plugins (e.g., `NaSDeck.DesignerPlugin`), never here.
- `src/NaCBORUI.Designer.Core`: Portable `.NET 11` core composing `SPLA.*` conversation, agent, and MCP client/server libraries (`DesignerSession`, `DesignerExternalMcpServer` over `SPLA.Mcp.McpHttpServer`, `DesignerPluginLoader`, `CompositeDesignerToolHost`, `DesignerDragRegistry`, `Editing`). Read [src/NaCBORUI.Designer.Core/README.md](src/NaCBORUI.Designer.Core/README.md) before modifying session or MCP logic.
- `src/NaCBORUI.Designer.App`: MAUI Blazor Hybrid shell for Windows (unpackaged) and Android (API 24+). Before changing or assessing UI, read [src/NaCBORUI.Designer.App/AGENTS.md](src/NaCBORUI.Designer.App/AGENTS.md) and [src/NaCBORUI.Designer.App/docs/ui-principles.md](src/NaCBORUI.Designer.App/docs/ui-principles.md).
- `tests/`: `NaCBORUI.Designer.Core.Tests`, `NaCBORUI.Designer.Interaction.Tests` (including `drag-transport.test.mjs`).

## Dependencies & Packaging Rules

- **Zero cross-repository `<ProjectReference>`, relative `../` source links, or `<Compile Include>` across projects.** External libraries (`SPLA.*`, `NaCBORUI.Codecs`) are consumed strictly via `<PackageReference>` pinned in `Directory.Packages.props`.
- Local multi-repo development resolves packages from a local NuGet feed configured in user-level `NuGet.Config`; public releases publish to `NuGet.org` (never GitHub Packages).
- Use `.\PackNuGet.ps1` to pack `NaCBORUI.Designer.Abstractions` and `NaCBORUI.Designer.Core` (outputs to `NACBORUI_NUGET_FEED`, `..\..\local\nuget` if present, or `.artifacts\nuget`).
- Build artifacts route via `Directory.Build.props`: `..\local\builds\NaCBORUIDesigner` when a parent `..\local` directory exists, otherwise `.artifacts` inside this repository.
- External loopback MCP on Windows (`DesignerExternalMcpServer`) runs directly on `SPLA.Mcp.McpHttpServer` (pure C#, no C++ DLLs or P/Invoke).
- Do not commit, push, tag, or publish without explicit owner approval.

## Documentation & README Rules

Follow these repository conventions whenever authoring or updating documentation:

1. **Bilingual synchronization:** Root documentation uses `README.md` (English) and `README.ru.md` (Russian); paired sub-documents use `name.md` and `name.ru.md` with identical stems. Keep capabilities, connection modes, environment variable names, dependencies, and license claims synchronized across both languages.
2. **Header & navigation bar:** Start root READMEs with `# NaCBORUIDesigner`, a single top navigation line linking the alternate language, key internal docs, and `[MIT](LICENSE)`, followed by a crisp bold lead paragraph stating what the application and Plugin SDK actually provide.
3. **Direct engineering tone & verified scope:** Write concise technical prose and scannable Markdown tables (`Feature / What it provides`, connection mode tables) without marketing superlatives or invented metrics. Clearly separate default shipped paths (`DirectApi`) from optional modes (`NativeMcp`, `ProxyMcp`, Windows `UsbPreview`, opt-in Windows loopback MCP). Always spell out complete real identifiers and environment variables (such as `NACBORUI_DESIGNER_MCP_PORT`, `NACBORUI_DESIGNER_PLUGINS_DIR`).
4. **Public-repository privacy & neutrality:** Never include developer workstation paths, usernames, hostnames, private LAN IPs, serial numbers, or credentials in public READMEs, scripts, or examples. Use neutral placeholders (`<feed-path>`, `<Android SDK>`, `<JDK 21>`, `<adb-serial>`) and loopback/RFC 5737 documentation addresses (`127.0.0.1:5300`, `192.0.2.10`).
5. **Valid links & licensing:** Ensure every relative Markdown link resolves inside this repository (no dangling pre-extraction paths). Authored code is MIT (`SPDX-License-Identifier: MIT`, Copyright (c) 2026 Oleg Kozhevnikov).
