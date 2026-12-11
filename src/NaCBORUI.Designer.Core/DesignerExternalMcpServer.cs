// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Oleg Kozhevnikov
using System.Net;
using System.Text.Json;
using SPLA.Domain.Interfaces;
using SPLA.Domain.Models;
using SPLA.Domain.Tools;
using SPLA.Mcp;

namespace NaCBORUI.Designer.Core;

/// <summary>
/// Pure-C# loopback Streamable HTTP (<c>POST /mcp</c>) server built on <see cref="McpHttpServer"/>.
/// Exposes the active Direct API tool catalog and authoring instructions without native C++ DLLs or 64 KiB caps.
/// </summary>
public sealed class DesignerExternalMcpServer : IAsyncDisposable
{
    private const string GuideToolName = "get_authoring_instructions";
    private readonly McpHttpServer _server;

    private DesignerExternalMcpServer(McpHttpServer server) => _server = server;

    public int Port => _server.Port;
    public bool IsListening => _server.IsListening;

    public static DesignerExternalMcpServer? StartFromEnvironment(DesignerSession session, Func<bool> isCurrent)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(isCurrent);

        var value = Environment.GetEnvironmentVariable("NACBORUI_DESIGNER_MCP_PORT");
        if (string.IsNullOrEmpty(value) || session.DirectMcpTools.Count == 0)
            return null;
        if (!ushort.TryParse(value, out var port) || port is 0 or 443)
            throw new InvalidOperationException("NACBORUI_DESIGNER_MCP_PORT must be a valid loopback port other than 443.");

        return Start(session, port, isCurrent);
    }

    public static DesignerExternalMcpServer Start(DesignerSession session, int port, Func<bool> isCurrent)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(isCurrent);
        if (port is < 0 or > 65535 or 443)
            throw new ArgumentOutOfRangeException(nameof(port), "Port must be between 0 and 65535 (excluding 443).");

        var host = new SessionToolHost(session, isCurrent);
        var options = new McpHttpServerOptions
        {
            BindAddress = IPAddress.Loopback,
            Port = port,
            Path = "/mcp",
            Mode = AgentMode.Agent,
            ServerName = "nacborui-designer",
            ServerVersion = typeof(DesignerExternalMcpServer).Assembly.GetName().Version?.ToString() ?? "0.1.0"
        };
        var server = McpHttpServer.Start(host, options);
        return new DesignerExternalMcpServer(server);
    }

    public ValueTask DisposeAsync() => _server.DisposeAsync();

    private sealed class SessionToolHost : IToolHost
    {
        private readonly Func<string, string, CancellationToken, Task<ToolResult>> _invoke;
        private readonly string _instructions;
        private readonly Func<bool> _isCurrent;
        private readonly Dictionary<string, IToolHost> _pluginRoutes = new(StringComparer.Ordinal);
        private readonly ToolDefinition[] _definitions;

        public SessionToolHost(DesignerSession session, Func<bool> isCurrent)
        {
            _invoke = session.PinDirectMcpTarget();
            _instructions = session.McpAuthoringInstructions;
            _isCurrent = isCurrent;

            var guideTool = new ToolDefinition
            {
                Type = "function",
                Function = new ToolFunctionDefinition
                {
                    Name = GuideToolName,
                    Description = "Call first. Returns the same complete English LVGL authoring instructions used by Designer chat, including JSON layout, style, bindings and events.",
                    Parameters = JsonSerializer.SerializeToElement(new { type = "object", additionalProperties = false }),
                    Scope = ToolScope.Project,
                    Effect = ToolEffect.Read,
                    Risk = ToolRisk.Low
                }
            };

            var list = new List<ToolDefinition>();
            var seen = new HashSet<string>(StringComparer.Ordinal);

            foreach (var tool in session.DirectMcpTools)
            {
                if (!seen.Add(tool.Name)) continue;
                list.Add(new ToolDefinition
                {
                    Type = tool.Definition.Type,
                    Function = new ToolFunctionDefinition
                    {
                        Name = tool.Name,
                        Description = tool.Definition.Function.Description,
                        Parameters = tool.Definition.Function.Parameters,
                        Details = tool.Definition.Function.Details,
                        Scope = tool.Definition.Function.Scope,
                        Effect = tool.Definition.Function.Effect,
                        Risk = tool.Definition.Function.Risk,
                        ConversationBound = tool.Definition.Function.ConversationBound,
                        SupportsBackground = tool.Definition.Function.SupportsBackground,
                        StrictSchema = tool.Definition.Function.StrictSchema
                    }
                });
            }

            foreach (var pluginHost in session.Plugins.CreateToolHosts())
            {
                foreach (var def in pluginHost.GetToolDefinitions())
                {
                    if (!seen.Add(def.Function.Name)) continue;
                    _pluginRoutes[def.Function.Name] = pluginHost;
                    list.Add(def);
                }
            }

            if (seen.Add(GuideToolName))
                list.Add(guideTool);

            _definitions = [.. list];
        }

        public IEnumerable<ToolDefinition> GetToolDefinitions() => _definitions;

        public async Task<ToolResult> ExecuteToolAsync(
            AgentMode mode,
            string name,
            string argumentsJson,
            CancellationToken cancellationToken = default,
            ToolCallContext? context = null)
        {
            if (string.Equals(name, GuideToolName, StringComparison.Ordinal))
                return _isCurrent() ? ToolResult.Text(_instructions) : ToolResult.Refuse("Select and connect the Designer target before calling tools.");

            if (_pluginRoutes.TryGetValue(name, out var pluginHost))
            {
                try { return await pluginHost.ExecuteToolAsync(mode, name, argumentsJson, cancellationToken, context); }
                catch (Exception ex) { return ToolResult.Fail(ex.Message); }
            }

            if (!_isCurrent())
                return ToolResult.Refuse("Select and connect the Designer target before calling tools.");

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(75));
            try
            {
                return await _invoke(name, argumentsJson, timeout.Token);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return ToolResult.Fail("Tool cancelled or timed out. Verify device state before retrying a write.");
            }
            catch (Exception ex)
            {
                return ToolResult.Fail(ex.Message);
            }
        }
    }
}
