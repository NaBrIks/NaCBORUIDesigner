// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Oleg Kozhevnikov
using NaCBORUI.Designer.Abstractions;
using SPLA.Domain.Interfaces;

namespace NaCBORUI.Designer.Core;

/// <summary>Holds Designer product plugins registered statically via DI or discovered on desktop.</summary>
public sealed class DesignerPluginRegistry
{
    private readonly List<IDesignerPlugin> _plugins = [];

    public DesignerPluginRegistry(IEnumerable<IDesignerPlugin>? plugins = null)
    {
        if (plugins is not null)
        {
            foreach (var plugin in plugins)
                Register(plugin);
        }
    }

    public IReadOnlyList<IDesignerPlugin> Plugins => _plugins;

    public void Register(IDesignerPlugin plugin)
    {
        ArgumentNullException.ThrowIfNull(plugin);
        if (_plugins.Any(existing => string.Equals(existing.Id, plugin.Id, StringComparison.OrdinalIgnoreCase)))
            return;
        _plugins.Add(plugin);
    }

    public string BuildCombinedPromptAddendum()
    {
        var blocks = _plugins
            .Select(plugin => plugin.GetSystemPromptAddendum())
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .ToArray();
        return blocks.Length == 0 ? string.Empty : string.Join("\n\n", blocks);
    }

    public IReadOnlyList<DesignerControlPreset> GetAllControlPresets() =>
        _plugins.SelectMany(plugin => plugin.GetControlPresets()).ToArray();

    public IReadOnlyList<DesignerWorkspaceTabDescriptor> GetAllWorkspaceTabs() =>
        _plugins.SelectMany(plugin => plugin.GetWorkspaceTabs())
            .OrderBy(tab => tab.Order)
            .ThenBy(tab => tab.DefaultTitle, StringComparer.OrdinalIgnoreCase)
            .ToArray();

    public IReadOnlyList<IToolHost> CreateToolHosts() =>
        _plugins.Select(plugin => plugin.CreatePluginToolHost())
            .Where(host => host is not null)
            .Select(host => host!)
            .ToArray();
}
