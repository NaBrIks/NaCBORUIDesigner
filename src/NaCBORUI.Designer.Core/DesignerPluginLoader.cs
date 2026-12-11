// SPDX-License-Identifier: MIT
// Copyright (c) 2026 Oleg Kozhevnikov
using System.Reflection;
using System.Runtime.Loader;
using NaCBORUI.Designer.Abstractions;

namespace NaCBORUI.Designer.Core;

/// <summary>
/// Loads static DI plugins plus desktop plugin assemblies (<c>*.DesignerPlugin.dll</c>)
/// inside isolated <see cref="AssemblyLoadContext"/> instances while sharing host contract assemblies.
/// </summary>
public static class DesignerPluginLoader
{
    private static readonly string[] SharedAssemblyPrefixes =
    [
        "NaCBORUI.Designer.Abstractions",
        "NaCBORUI.Designer.Core",
        "NaCBORUI.Codecs",
        "SPLA.",
        "Microsoft.AspNetCore.Components",
        "Microsoft.JSInterop",
        "Microsoft.Extensions.",
        "Markdig"
    ];

    public static DesignerPluginRegistry CreateDefaultRegistry(
        IEnumerable<IDesignerPlugin>? staticPlugins = null,
        Action<string>? log = null,
        IEnumerable<string>? additionalPluginDirectories = null)
    {
        var registry = new DesignerPluginRegistry(staticPlugins);

        if (OperatingSystem.IsAndroid() || OperatingSystem.IsIOS())
            return registry;

        foreach (var dir in EnumeratePluginDirectories(additionalPluginDirectories))
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var assemblyPath in EnumeratePluginEntryAssemblies(dir))
            {
                try
                {
                    var context = new PluginLoadContext(assemblyPath);
                    var assembly = context.LoadFromAssemblyPath(assemblyPath);
                    foreach (var type in assembly.GetExportedTypes())
                    {
                        if (type.IsAbstract || type.IsInterface || !typeof(IDesignerPlugin).IsAssignableFrom(type))
                            continue;
                        if (type.GetConstructor(Type.EmptyTypes) is null)
                            continue;
                        if (Activator.CreateInstance(type) is IDesignerPlugin plugin)
                        {
                            registry.Register(plugin);
                            log?.Invoke($"Loaded designer plugin '{plugin.Id}' v{plugin.Version} from {Path.GetFileName(assemblyPath)}.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    log?.Invoke($"Skipped plugin '{assemblyPath}': {ex.Message}");
                }
            }
        }

        return registry;
    }

    private static IEnumerable<string> EnumeratePluginDirectories(IEnumerable<string>? extra)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var env = Environment.GetEnvironmentVariable("NACBORUI_DESIGNER_PLUGINS_DIR");
        if (!string.IsNullOrWhiteSpace(env))
        {
            foreach (var part in env.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (seen.Add(part)) yield return part;
            }
        }
        if (extra is not null)
        {
            foreach (var part in extra)
            {
                if (!string.IsNullOrWhiteSpace(part) && seen.Add(part)) yield return part;
            }
        }

        var localBase = Path.Combine(AppContext.BaseDirectory, "plugins");
        if (seen.Add(localBase)) yield return localBase;

        var appData = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NaCBORUIDesigner",
            "plugins");
        if (seen.Add(appData)) yield return appData;
    }

    private static IEnumerable<string> EnumeratePluginEntryAssemblies(string rootDir)
    {
        foreach (var file in Directory.EnumerateFiles(rootDir, "*.DesignerPlugin.dll", SearchOption.TopDirectoryOnly))
            yield return Path.GetFullPath(file);

        foreach (var subDir in Directory.EnumerateDirectories(rootDir))
        {
            var matched = Directory.EnumerateFiles(subDir, "*.DesignerPlugin.dll", SearchOption.TopDirectoryOnly).FirstOrDefault();
            if (matched is not null)
            {
                yield return Path.GetFullPath(matched);
                continue;
            }

            var folderDll = Path.Combine(subDir, Path.GetFileName(subDir) + ".dll");
            if (File.Exists(folderDll))
                yield return Path.GetFullPath(folderDll);
        }
    }

    private sealed class PluginLoadContext(string pluginPath) : AssemblyLoadContext(isCollectible: false)
    {
        private readonly AssemblyDependencyResolver _resolver = new(pluginPath);
        private readonly string _pluginDir = Path.GetDirectoryName(pluginPath)!;

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            var name = assemblyName.Name;
            if (!string.IsNullOrEmpty(name) && SharedAssemblyPrefixes.Any(prefix =>
                name.Equals(prefix.TrimEnd('.'), StringComparison.OrdinalIgnoreCase) ||
                name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
            {
                return null; // Fall back to AssemblyLoadContext.Default so contract types unify.
            }

            var resolved = _resolver.ResolveAssemblyToPath(assemblyName);
            if (resolved is not null && File.Exists(resolved))
                return LoadFromAssemblyPath(resolved);

            if (!string.IsNullOrEmpty(name))
            {
                var sibling = Path.Combine(_pluginDir, name + ".dll");
                if (File.Exists(sibling))
                    return LoadFromAssemblyPath(sibling);
            }

            return null;
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
            return path is not null ? LoadUnmanagedDllFromPath(path) : IntPtr.Zero;
        }
    }
}
