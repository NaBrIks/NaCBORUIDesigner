# NaCBORUIDesigner

[Русский](README.ru.md) · [Documentation](docs/README.md) · [Core Architecture](docs/readme_core.md) · [Interaction & Drag/Drop](docs/readme_interaction.md) · [UI Principles](docs/readme_ui_principles.md) · [MIT](LICENSE)

**Visual and AI-assisted UI editor for [NaCBORUIforLVGL](https://github.com/NaBrIks/NaCBORUIforLVGL) targets on Windows and Android, paired with a .NET 11 Plugin SDK for product-specific controls, palettes, and domain tools.** Built with .NET 11 MAUI Blazor Hybrid over `SPLA` conversation/MCP libraries and shared `NaCBORUI.Codecs`.

## Capabilities and Workspaces

| Feature | What it provides |
| --- | --- |
| **Three workspace modes** | `Easy`, `Editor`, and `Studio` modes over one shared session (`DesignerSession`). `Studio` centers the live LVGL canvas with dockable `Left`, `Right`, `Top`, `Bottom`, and `Floating` tool panels. |
| **Visual editing & bindings** | Structured screen, style, binding, and property editing backed by the target's published component and data catalog, plus explicit Preview vs Save separation. |
| **Unified drag/drop & tap UX** | `DesignerDragRegistry` powers both pointer drag-and-drop and accessible select-then-apply actions from the binding catalog to prompts and widget presentations. |
| **Live LVGL display & input** | Renders real target framebuffers (HTTP packets or WebSocket `LVF2`), supports opt-in pointer input in native display coordinates, and exposes `LayoutDiagnostics` (per-level frame/fill switches & colors, `G/F` layout type, stroke width `px`, and background opacity `α`). |
| **Isolated Model vs Device settings** | `Settings -> Model` stores global OpenAI-compatible / OpenRouter settings with the API key in platform `SecureStorage`; `Settings -> Devices` manages a named target profile catalog (`DirectApi`, `NativeMcp`, `ProxyMcp`, `UsbPreview`) without overwriting credentials or active previews. |
| **Bilingual interface** | Instant `EN` / `RU` localization via `UiText` without resetting drafts, chat history, active connection, or diagnostic state. |

## Target Connection Modes

| Mode (`DesignerConnectionMode`) | Transport & Compiler Path | Notes |
| --- | --- | --- |
| **`DirectApi`** *(default)* | Runs `NaCBORUI.Codecs` JavaScript compilers inside `BlazorWebView` (no Node.js runtime needed) and sends compact CBOR over HTTP/WS (`http://127.0.0.1:5300` or MCU `http://192.0.2.10`). | Keeps JSON authoring parsing off microcontrollers. Recommended for ESP32 targets and Windows player/simulator. |
| **`NativeMcp`** *(optional)* | Connects via `SPLA.Mcp.Client` directly to an opt-in MCP endpoint compiled into the target firmware/player on `NaWServer`. | Requires MCP support to be enabled in the target build; no bridge process is spawned. |
| **`ProxyMcp`** *(optional)* | Connects via `SPLA.Mcp.Client` to an explicitly configured external Streamable HTTP MCP endpoint. | Must be selected explicitly; the Designer never spawns background proxy processes or falls back silently. |
| **`UsbPreview`** *(Windows)* | Direct USB serial link (`System.IO.Ports`) for live frame preview and diagnostics on compact devices such as LilyGO T-Display-S3. | Available on Windows targets (`net11.0-windows10.0.19041.0`). |

## Plugin Architecture & Display Presets

`NaCBORUI.Designer.Abstractions` separates generic display geometry from product-specific extensions:

- **Hardware-agnostic display presets (`DisplayTargetPreset`):** Defines resolution, pixel format (`Rgb565` / `Rgb888`), and minimum touch target size for offline layout authoring (for example `800×480`, `480×320`, `320×170`, `1024×600`) without hardcoding any product board.
- **Product plugins (`IDesignerPlugin`):** External assemblies can extend the Designer without recompiling the core shell:
  - `GetSystemPromptAddendum()` — appends English domain guidance to the AI authoring prompt.
  - `GetControlPresets()` — contributes composite node presets to the Studio palette (`PluginPresetsPanel`).
  - `GetWorkspaceTabs()` — mounts custom Razor workspace tabs (`<DynamicComponent />`) in `Easy`/`Editor` and `Studio` dock edges.
  - `CreatePluginToolHost()` — registers domain-specific `IToolHost` tools alongside target device tools (`CompositeDesignerToolHost`).

On Windows desktop builds, `DesignerPluginLoader` scans `*.DesignerPlugin.dll` in isolated `AssemblyLoadContext` instances from:
1. `NACBORUI_DESIGNER_PLUGINS_DIR` environment variable (delimited by the platform path separator),
2. `<AppBase>\plugins`,
3. `%LOCALAPPDATA%\NaCBORUIDesigner\plugins`.

Mobile (`Android`) and custom hosts register `IDesignerPlugin` implementations statically through dependency injection (`MauiProgram`).

## Quick Start

### Requirements

- **.NET 11 SDK** (`11.0.100`, pinned in [global.json](global.json)) with MAUI workloads (`maui-windows` and/or `maui-android`).
- Configured NuGet source(s) resolving `SPLA.*` (`0.2.9`) and `NaCBORUI.Codecs` (`0.1.0`) alongside standard `NuGet.org` packages (see [Directory.Packages.props](Directory.Packages.props)). Node.js/Vite are **not** required at build or runtime in this repository.
- For Android builds: Android SDK (API 37 build tools) and JDK 21.

### Build & Run on Windows

```powershell
# Build Windows target and launch the app (auto-builds if the executable is missing)
.\RunDesigner.cmd

# Force rebuild before launching
.\RunDesigner.cmd --build

# Launch with the optional loopback MCP server enabled on port 5303
.\RunDesigner.cmd --mcp 5303
```

Or invoke the build script directly:

```powershell
.\build.ps1 -Target Windows
```

### Build & Install on Android

```powershell
.\build.ps1 -Target AndroidEmulator -AndroidSdkDirectory '<Android SDK>' -JavaSdkDirectory '<JDK 21>'
.\build.ps1 -Target AndroidPhone -AndroidSdkDirectory '<Android SDK>' -JavaSdkDirectory '<JDK 21>'

# Install the latest built arm64 APK on an explicitly identified ADB device
.\install-phone.ps1 -Serial '<adb-serial>'
```

Development APKs embed managed assemblies directly (`EmbedAssembliesIntoApk=true`) and use development signing, not a store release certificate.

### Run Automated Tests

```powershell
dotnet run --project tests\NaCBORUI.Designer.Core.Tests\NaCBORUI.Designer.Core.Tests.csproj
dotnet run --project tests\NaCBORUI.Designer.Interaction.Tests\NaCBORUI.Designer.Interaction.Tests.csproj
node --test tests\NaCBORUI.Designer.Interaction.Tests\drag-transport.test.mjs
```

Pass `--live <mcp-url>` to `NaCBORUI.Designer.Core.Tests` for a read-only check (`tools/list`, `get_project_status`, `get_display_frame`) against a running MCP host.

### Pack NuGet SDK Packages

Plugin authors consume `NaCBORUI.Designer.Abstractions` and `NaCBORUI.Designer.Core` via NuGet:

```powershell
.\PackNuGet.ps1 -OutputDir '<local-nuget-feed>'
```

## Optional Loopback MCP for External Agents (Windows)

Setting `NACBORUI_DESIGNER_MCP_PORT` (for example `5303`; port `443` is disallowed) or passing `--mcp 5303` to `RunDesigner.cmd` starts `DesignerExternalMcpServer` once a `DirectApi` target is connected.

- Runs in-process in pure C# via `SPLA.Mcp.McpHttpServer` (Streamable HTTP on `http://127.0.0.1:5303/mcp`, 16 MiB default body limit).
- Shares the active `DesignerSession`, `BlazorWebView` JS codecs, loaded `IDesignerPlugin` tool hosts, and connected target permissions.
- Exposes `get_authoring_instructions` alongside the target's authoring and diagnostic tools; tool calls are serialized with chat and rejected after a target change until reconnected.

Example client entry (`mcp_config.json`):

```json
{
  "mcpServers": {
    "nacborui_designer": {
      "serverUrl": "http://127.0.0.1:5303/mcp"
    }
  }
}
```

## Repository Structure

- `src/NaCBORUI.Designer.Abstractions` — hardware-agnostic `DisplayTargetPreset` and `IDesignerPlugin` SDK contracts.
- `src/NaCBORUI.Designer.Core` — portable `net11.0` core (`DesignerSession`, `DesignerExternalMcpServer`, `DesignerPluginLoader`, `CompositeDesignerToolHost`, editing and drag-registry logic).
- `src/NaCBORUI.Designer.App` — MAUI Blazor Hybrid application (`net11.0-windows10.0.19041.0` and `net11.0-android`).
- `tests/` — Core, Interaction, and WebView drag-transport tests.
- `agents/` and `docs/` — English-only agent specifications (`agents/`) and bilingual documentation, ADRs, and living guides ([`docs/README.md`](docs/README.md)).
- `RunDesigner.cmd`, `build.ps1`, `install-phone.ps1`, `PackNuGet.ps1` — build, launch, deploy, and NuGet packaging helpers.

Licensed under the [MIT License](LICENSE).
