# NaCBORUIDesigner Packaging, Build, & Verification Rules

> **Authoritative (`STOP`):** Governs `.NET 11` targets, NuGet dependencies, build scripts, artifact routing, and public repository hygiene.

## Toolchain & Dependency Isolation

1. **`.NET 11` baseline (Owner directive 2026-11-15):**
   - SDK is pinned to `11.0.100` in [`global.json`](../global.json).
   - All library, application, and test projects target `net11.0` (`net11.0-android` API 24+ and unpackaged `net11.0-windows10.0.19041.0` for `NaCBORUI.Designer.App`). Never introduce `net10.0` projects.
   - Node.js/Vite are **not** required to build or run the Designer (`node --test` is used only to run `drag-transport.test.mjs`).
2. **Zero cross-repository path coupling (`NaBrIks/.github` standard):**
   - Never commit cross-repository `<ProjectReference>`, relative `../` source links, or cross-project `<Compile Include>`.
   - Every clean standalone `git clone` must build using standard `<PackageReference>` entries centrally pinned in [`Directory.Packages.props`](../Directory.Packages.props) (`SPLA.*`, `NaCBORUI.Codecs`, MAUI, `Markdig`, `System.IO.Ports`).
   - Local multi-repo development resolves `SPLA.*` and `NaCBORUI.Codecs` from a local NuGet feed configured in user-level `NuGet.Config` (outside Git). Public releases publish to **`NuGet.org`** — never GitHub Packages.

## Build, Packaging, & Artifact Routing

- **Version & artifact paths ([`Directory.Build.props`](../Directory.Build.props)):**
  - Single source of product version (`<VersionMajor>`, `<VersionMinor>`, `<VersionPatch>`).
  - Outputs route automatically to `..\local\builds\NaCBORUIDesigner` when a sibling `..\local` directory exists, or `.artifacts` inside this repository on standalone clones.
- **NuGet SDK packing ([`PackNuGet.ps1`](../PackNuGet.ps1)):**
  - Packs `NaCBORUI.Designer.Abstractions` and `NaCBORUI.Designer.Core` (outputs to `-OutputDir`, `NACBORUI_NUGET_FEED`, `..\..\local\nuget` if present, or `.artifacts\nuget`).
- **Windows build & launch ([`RunDesigner.cmd`](../RunDesigner.cmd), [`build.ps1`](../build.ps1)):**
  - `.\RunDesigner.cmd [--build] [--mcp <port>] [--check]` or `.\build.ps1 -Target Windows`.
- **Android build & install ([`build.ps1`](../build.ps1), [`install-phone.ps1`](../install-phone.ps1)):**
  - `.\build.ps1 -Target AndroidEmulator|AndroidPhone -AndroidSdkDirectory '<Android SDK>' -JavaSdkDirectory '<JDK 21>'`
  - `.\install-phone.ps1 -Serial '<adb-serial>'` (development APKs set `EmbedAssembliesIntoApk=true` and use development signing).

## Verification Commands

```powershell
dotnet run --project tests\NaCBORUI.Designer.Core.Tests\NaCBORUI.Designer.Core.Tests.csproj
dotnet run --project tests\NaCBORUI.Designer.Interaction.Tests\NaCBORUI.Designer.Interaction.Tests.csproj
node --test tests\NaCBORUI.Designer.Interaction.Tests\drag-transport.test.mjs
```

- Pass `--live <mcp-url>` to `NaCBORUI.Designer.Core.Tests` only for an explicitly requested read-only check (`tools/list`, `get_project_status`, `get_ui_reference`, `get_display_frame`).

## Public Hygiene & Git Guard

- Never commit personal workstation paths, usernames, hostnames, private LAN IPs, real hardware/serial IDs, or credentials in docs, scripts, fixtures, or examples; use neutral placeholders and loopback or RFC 5737 documentation addresses (`127.0.0.1:5300`, `192.0.2.10`).
- **Never commit, push, tag, or publish without explicit owner approval.**
