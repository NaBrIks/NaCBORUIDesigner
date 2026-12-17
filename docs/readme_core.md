# SPLA-backed designer core

[Русский](readme_core.ru.md) · [Documentation](README.md)

This module composes existing SPLA components. It does not contain an HTTP/SSE/OpenAI
transport, a JSON-RPC client, tool-call decoder or agent loop. SPLA remains unchanged.
SPLA libraries (`SPLA.*`) and `NaCBORUI.Codecs` are consumed via NuGet `<PackageReference>`
pinned in [`Directory.Packages.props`](../Directory.Packages.props);
no engine sources are copied into this tool.

The reusable stack is `Conversation` + `ConversationOrchestrator` +
`LlmPipelineBlueprint`/`ProviderClientResolver`, `OpenAiCompatibleClient` and
`OpenRouterProvider`, plus `McpServerSession`/`HttpTransport` and
`McpProxyTool`. The small `McpToolHostAdapter` only presents SPLA proxy tools through
SPLA's IToolHost contract. It includes the complete discovered catalog. No second
namespace filter or tool allowlist is maintained here. Source names are prefixed by
SPLA's normal server-id naming convention. SPLA's ToolModeFilter applies Edit mode.
The target application still enforces its own source/action/project permissions.
No SPLA Runtime filesystem/shell tools, plugins, project lock, ASP.NET service or
Windows DPAPI dependency are instantiated by this client.

`DesignerSession` keeps the current chat in SPLA's canonical in-memory Conversation.
Cross-launch chat archives are not implemented in this first host. Images are native
SPLA ImageAttachment data URLs. ToolImage feedback is decoded by SPLA and uses the
existing last-tool-image policy; user reference pictures remain in the conversation.
Binary documents and audio attachments are not silently represented as pictures.
Base English shared authoring instructions are read from `NaCBORUIAuthoringPrompts.ReadCombinedEnglishPrompts()`
in the `NaCBORUI.Codecs` NuGet package and optionally extended via `IDesignerPlugin.GetSystemPromptAddendum()`.

The UI consumes Messages, LiveText, LiveReasoning, Status, IsBusy, LastError, Log,
Tools and Preview. Changed may arrive on a worker thread: dispatch rendering through
the UI dispatcher. Do not persist Options.ApiKey in ordinary settings; the application
shell can use its platform SecureStorage. Logs contain tool names/outcomes, never
base64 frame data or full tool arguments. Cancel interrupts the active SPLA request.
SPLA's TruncateTo removes an incomplete conversation batch after cancellation/error;
operations already completed on the target are not undone. NewChat clears only local
conversation history and does not replace or save the device project.

## MCP endpoint

Direct API uses the application's bridge (`BrowserToolsBridge`) to the shared WebView codecs (`DirectDesignerToolHost`),
including Windows `UsbPreview` serial transport (`COM*`). Device
MCP and MCP proxy profiles use the same SPLA HTTP client (`McpToolHostAdapter`). The optional external Windows MCP endpoint runs via `DesignerExternalMcpServer`
(`SPLA.Mcp.McpHttpServer`, pure C# on `http://127.0.0.1:<port>/mcp`) when `NACBORUI_DESIGNER_MCP_PORT` is set.
Loaded `IDesignerPlugin` tool hosts (`DesignerPluginLoader`, `DesignerPluginRegistry`) merge with target tools via `CompositeDesignerToolHost`.

SPLA owns the session, negotiated protocol, cancellation and tool invocation.
No substitute process or HTTP listener is started by this core. Discovery must
come from the actual configured target, not a hardcoded local tool catalog.

## Build and verify

From the repository root:

```powershell
dotnet run --project tests/NaCBORUI.Designer.Core.Tests/NaCBORUI.Designer.Core.Tests.csproj
```

Build outputs are routed automatically by [`Directory.Build.props`](../Directory.Build.props) to `..\local\builds\NaCBORUIDesigner`
(when a sibling `..\local` directory exists) or `.artifacts\` inside this repository. The executable verification uses an in-memory
HttpMessageHandler and an in-process `DesignerExternalMcpServer` test, exercises SPLA's real HTTP/MCP/OpenAI code, and opens no external listener.
It checks discovery/session headers, model retrieval, multimodal serialization,
model-tool-model history, image preview, multi-turn state, queue/Stop/Resume, editing snapshots, plugin hooks, cancellation and redaction.
The Core project targets portable net11.0. Successful Windows compilation does not prove
Android AOT/trimming or device/network operation; the MAUI shell must verify those.

For an explicitly requested read-only check against a provisioned MCP host, run the
built test executable with `--live <actual-mcp-url>`. It performs only catalog discovery,
get_project_status and get_display_frame. It makes no model call and never previews,
saves, changes a data source or invokes an action on the target.
