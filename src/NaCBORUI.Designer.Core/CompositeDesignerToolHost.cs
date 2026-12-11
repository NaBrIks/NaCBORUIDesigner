// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Oleg Kozhevnikov
using SPLA.Domain.Interfaces;
using SPLA.Domain.Models;
using SPLA.Domain.Tools;

namespace NaCBORUI.Designer.Core;

/// <summary>Merges the connected target's tool host with tools contributed by active <c>IDesignerPlugin</c> instances.</summary>
internal sealed class CompositeDesignerToolHost : IToolHost
{
    private readonly IDesignerToolHost? _targetHost;
    private readonly IReadOnlyList<IToolHost> _pluginHosts;
    private readonly Dictionary<string, IToolHost> _pluginRoutes = new(StringComparer.Ordinal);

    public CompositeDesignerToolHost(IDesignerToolHost? targetHost, IReadOnlyList<IToolHost> pluginHosts)
    {
        _targetHost = targetHost;
        _pluginHosts = pluginHosts ?? [];
        foreach (var host in _pluginHosts)
        {
            foreach (var def in host.GetToolDefinitions())
                _pluginRoutes.TryAdd(def.Function.Name, host);
        }
    }

    public IEnumerable<ToolDefinition> GetToolDefinitions()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        if (_targetHost is not null)
        {
            foreach (var def in _targetHost.GetToolDefinitions())
            {
                if (seen.Add(def.Function.Name))
                    yield return def;
            }
        }
        foreach (var host in _pluginHosts)
        {
            foreach (var def in host.GetToolDefinitions())
            {
                if (seen.Add(def.Function.Name))
                    yield return def;
            }
        }
    }

    public Task<ToolResult> ExecuteToolAsync(
        AgentMode mode,
        string name,
        string argumentsJson,
        CancellationToken cancellationToken = default,
        ToolCallContext? context = null)
    {
        if (_pluginRoutes.TryGetValue(name, out var pluginHost))
            return pluginHost.ExecuteToolAsync(mode, name, argumentsJson, cancellationToken, context);

        if (_targetHost is null)
            return Task.FromResult(ToolResult.Refuse("Designer target is not connected."));

        return _targetHost.ExecuteToolAsync(mode, name, argumentsJson, cancellationToken, context);
    }
}
