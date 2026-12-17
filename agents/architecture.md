# NaCBORUIDesigner Current Architecture

> **Authoritative (`STOP`):** Must accurately reflect the implemented `.NET 11` codebase in `src/`. See [`readme_core.md`](../docs/readme_core.md) and [`readme_interaction.md`](../docs/readme_interaction.md) for living developer guides.

## Project & Subsystem Boundaries

- **`src/NaCBORUI.Designer.Abstractions` (`net11.0`, packable NuGet SDK):**
  - Hardware-agnostic `DisplayTargetPreset` (`Rgb565` / `Rgb888`, `MinTouchTargetPx`) and `IDesignerPlugin` contracts (`GetSystemPromptAddendum`, `GetControlPresets`, `GetWorkspaceTabs`, `CreatePluginToolHost`).
  - Keep product-specific palettes, channels, and domain tools in external plugins (for example `NaFlexDeck.DesignerPlugin`), never here.
- **`src/NaCBORUI.Designer.Core` (`net11.0`, packable NuGet package):**
  - Thin application composition over `SPLA.*` (`Conversation`, `ConversationOrchestrator`, `LlmPipelineBlueprint`, `ProviderClientResolver`, `OpenAiCompatibleClient`, `OpenRouterProvider`, `McpServerSession`, `HttpTransport`, `McpProxyTool`, `McpHttpServer`), `NaCBORUI.Codecs` (`NaCBORUIAuthoringPrompts`), and `Markdig`.
  - Never implement a parallel HTTP/SSE/OpenAI transport, JSON-RPC client, tool-call decoder, or agent loop in Core or App, and never instantiate SPLA Runtime filesystem/shell tools, project locks, or Windows DPAPI dependencies here.
- **`src/NaCBORUI.Designer.App` (`.NET 11` MAUI Blazor Hybrid):**
  - Targets `net11.0-android` (API 24+) and unpackaged Windows (`net11.0-windows10.0.19041.0`). No iOS or macOS target is part of the app.
  - Keep all presentation behind `Services/DesignerSessionAdapter`. All model, agent, MCP, device API, and LVGL preview work belongs to `NaCBORUI.Designer.Core`; do not add independent HTTP, OpenAI, or JSON-RPC clients in App.

## Session, Prompts, Queue, & Security

- **`DesignerSession` (and partial classes `.DataCatalog`, `.Editing`, `.ExternalMcp`, `.LayoutDebug`, `.Queue`, `.Usage`):**
  - Keeps chat history in SPLA's canonical in-memory `Conversation`; cross-launch chat archives are not persisted.
  - Seeds base authoring instructions from `NaCBORUIAuthoringPrompts.ReadCombinedEnglishPrompts()` (provided by `NaCBORUI.Codecs`) plus `DesignerPluginRegistry.BuildCombinedPromptAddendum()`.
  - Uses `ChatInbox` for FIFO human prompt queuing (`MaxPendingPrompts = 8`, `MaxPendingImageUrlCharacters = 16 MiB` chars). Cancellation interrupts the active SPLA request, disarms waking (`QueuePaused`) while retaining queued human prompts, and calls SPLA `TruncateTo` for incomplete turns; completed device operations are not rolled back automatically.
  - `NewChat()` clears only local conversation history and pending queue; it never replaces or saves the target project.
  - `ToolImagesMode.Last` retains the latest decoded tool feedback image while preserving user reference `ImageAttachment` data URLs.
- **Credential storage & redaction:**
  - `DesignerSettingsStore` stores the provider API key solely via MAUI `SecureStorage` (`nacborui.openrouter.api-key`); credentials must never enter project JSON, `Preferences`, logs, or assets.
  - `DesignerSession` and `DesignerSessionAdapter` redact `Options.ApiKey` and bearer/key tokens in `LastError` and `Log`. Logs record tool names and concise outcomes, never base64 frame blobs or full secrets.
- **Isolated Model vs Device settings:**
  - `Settings -> Model` owns global provider, model endpoint, model ID, and `SecureStorage` API key.
  - `Settings -> Devices` manages a named `DesignerConnectionProfile` catalog (`MaxConnections = 64`) independently without overwriting credentials or clearing an active preview unless the active target changes.

## Target Connection Modes & Loopback MCP

- **`DirectApi` (default):** `BrowserToolsBridge` executes `NaCBORUI.Codecs` JavaScript compilers inside `BlazorWebView` (`wwwroot/js/browser-tools.js`, copied from `NaCBORUI.Codecs` NuGet and gitignored) while native C# (`HttpClient`, `FrameSocket` WebSocket `LVF2`) performs bounded target IO. Keeps JSON parsing off microcontrollers.
- **`NativeMcp` & `ProxyMcp` (optional):** Connect via `SPLA.Mcp.Client` (`McpServerSession` / `McpToolHostAdapter`) directly to a `NaWServer` target `/mcp` endpoint or an explicitly configured external Streamable HTTP MCP endpoint. Never spawn background bridge/proxy processes or fall back silently across modes.
- **`UsbPreview` (Windows only):** `TDisplaySerial` (`System.IO.Ports`) communicates over an explicit `COM` port for live frame preview and diagnostics on compact devices such as LilyGO T-Display-S3.
- **Opt-in Windows loopback MCP (`DesignerExternalMcpServer`):**
  - Enabled when `NACBORUI_DESIGNER_MCP_PORT` is set (port `443` disallowed; `--mcp <port>` in `RunDesigner.cmd`) and a `DirectApi` target is connected.
  - Runs in-process in pure C# on `SPLA.Mcp.McpHttpServer` (`http://127.0.0.1:<port>/mcp`, no native C++ DLLs or P/Invoke), exposing `get_authoring_instructions`, active Direct API tools, and loaded `IDesignerPlugin` tool hosts (`CompositeDesignerToolHost`). Tool calls serialize with chat via `PinDirectMcpTarget()` and reject stale connections after target changes.
- **Android threading rule:** Execute SPLA network/stream operations off the WebView/UI synchronization context (`Task.Run`) so Android native HTTP/SSE does not throw `NetworkOnMainThreadException`. Marshal UI notifications (`Changed`) onto the Blazor renderer/UI dispatcher.

## Editing, Editing Contracts, & Plugins

- **Simple last-writer-wins editing (`DesignerProjectDocument`, `DesignerPropertyCatalog`, `DesignerSession.Editing`):**
  - Uses explicit read (`read_project`), validate (`validate_document`), preview (`preview_project`), and save (`save_project` with the current `get_project_status` revision).
  - Do not add merge/conflict resolution workflows or a locking framework. Preserve ordinary validation and connection identity checks (`PreviewPointerConnectionId`).
- **Centralized drag/drop & tap selection (`DesignerDragRegistry`):**
  - Lives in `src/NaCBORUI.Designer.Core/Interaction/DesignerDragRegistry.cs` (namespace `NaCBORUI.Designer.App.Interaction`), registered scoped per workspace in `MauiProgram.cs`.
  - All supported routes (`Binding -> Prompt`, `Binding -> PresentationArgument`) live in `DesignerDragRegistry.Rules`. Individual Razor components only publish references or execute the dispatched command. See [`readme_interaction.md`](../docs/readme_interaction.md).
- **Plugins (`DesignerPluginLoader`, `DesignerPluginRegistry`, `CompositeDesignerToolHost`):**
  - Desktop (`Windows`) scans `*.DesignerPlugin.dll` inside isolated `AssemblyLoadContext` instances from `NACBORUI_DESIGNER_PLUGINS_DIR`, `<AppBase>\plugins`, and `%LOCALAPPDATA%\NaCBORUIDesigner\plugins`, unifying host contract assemblies (`NaCBORUI.Designer.*`, `NaCBORUI.Codecs`, `SPLA.*`, Blazor, `Markdig`).
  - Mobile (`Android`) and custom hosts register `IDesignerPlugin` statically through DI in `MauiProgram.cs`.
