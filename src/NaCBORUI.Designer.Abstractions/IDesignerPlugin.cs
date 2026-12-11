// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Oleg Kozhevnikov
using SPLA.Domain.Interfaces;

namespace NaCBORUI.Designer.Abstractions;

/// <summary>Adaptive composite UI preset contributed by a product plugin to the Studio palette.</summary>
public sealed record DesignerControlPreset(
    string Id,
    string Title,
    string Category,
    string Description,
    string TemplateNodeJson);

/// <summary>Additional Razor workspace tab/panel contributed by a product plugin.</summary>
public sealed record DesignerWorkspaceTabDescriptor(
    string Id,
    string DefaultTitle,
    Type ComponentType,
    int Order = 100);

/// <summary>
/// Extension contract for product-specific knowledge, UI presets, domain tabs, and LLM/MCP tools
/// (for example, NaSDeck.DesignerPlugin) without coupling the base Designer to any specific device.
/// </summary>
public interface IDesignerPlugin
{
    string Id { get; }
    string DisplayName { get; }
    string Version { get; }

    /// <summary>Optional English domain addendum appended to the LLM authoring prompt.</summary>
    string? GetSystemPromptAddendum() => null;

    /// <summary>Optional composite control presets shown in the Studio palette.</summary>
    IReadOnlyList<DesignerControlPreset> GetControlPresets() => [];

    /// <summary>Optional Razor UI tabs/panels mounted inside the Designer workspace.</summary>
    IReadOnlyList<DesignerWorkspaceTabDescriptor> GetWorkspaceTabs() => [];

    /// <summary>Optional domain-specific LLM/MCP tools contributed alongside the target tools.</summary>
    IToolHost? CreatePluginToolHost() => null;
}
