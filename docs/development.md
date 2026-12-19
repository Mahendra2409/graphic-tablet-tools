# Build, test and release

[Contributing](../CONTRIBUTING.md) · [Source conventions](#source-conventions) · [Live checks](../tests/README.md) · [Release process](#versioning-and-releases)

## Requirements

Run commands from the repository root on Windows in Windows PowerShell 5.1 or PowerShell 7. Use the 64-bit .NET Framework compiler and WPF UI Automation assemblies. Windows Setup and Tablet Doctor use .NET Framework 4.5 or later. The build runs `csc.exe` directly and needs no NuGet restore or .NET SDK.

```powershell
Test-Path "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
```

Expect `True`. See [common.ps1](../scripts/common.ps1) for paths and [a tool manifest](../tools/onenote/pen-menu/tool.json) for references.

## Validate a change

```powershell
.\scripts\validate.ps1
```

This is the [Windows CI](../.github/workflows/ci.yml) command. It checks manifests, local links, image paths, generated OneNote diagrams, section anchors and the example layout, rebuilds and packages the tools, then runs [tests](../tests/run.ps1) in `dist`. It leaves the active installation alone. With OneNote open, the runner skips the foreground checks. [Test live behavior](../tests/README.md#live-checklist) separately.

## Build one tool or the suite

| Task | PowerShell command |
|---|---|
| Refresh annotated screenshots | `.\scripts\render-shortcuts.ps1` |
| Check manifests and the example diagram | `.\scripts\validate-manifests.ps1` |
| Regenerate the diagram after editing its JSON | `.\scripts\render-tablet.ps1` |
| Build Radial Pen Menu | `.\scripts\build.ps1 -Tool pen-menu` |
| Build and package Radial Pen Menu | `.\scripts\build.ps1 -Tool pen-menu -Package` |
| Build all tools | `.\scripts\build.ps1 -All` |
| Package an existing full build | `.\scripts\package.ps1 -All` |
| Install a built tool | `.\scripts\install.ps1 -Tool switch-pens` |
| Install the full build | `.\scripts\install.ps1 -All` |

The default app is `onenote`. Use the folder name with `-Tool` or use `-All`. Build before packaging or installing. If you change `-OutDir`, pass the same value to all three scripts.

| Location | Contents |
|---|---|
| `dist\OneNote` | Compiled launchers and default settings |
| `dist\generated` | Assembly metadata, Radial Pen Menu icons, Doctor and Setup catalogs |
| `dist\packages` | Individual ZIPs, eligible standalone EXEs, suite ZIP and Windows Setup with `-All`, plus matching checksums |
| `C:\GraphicTabletTools\OneNote` | Default [installation](installation.md). Override with `-Destination`. Existing `Pair.txt` survives updates. |

### How packaging works

```mermaid
flowchart LR
    A["C# sources + manifests"] --> B["build.ps1"]
    B --> C["EXEs and defaults"]
    C --> D["Individual ZIPs"]
    C --> E["Suite ZIP"]
    E --> F["Offline Windows Setup"]
    C --> G["Eligible standalone EXEs"]
```

[Windows Setup](../setup/Setup.cs) embeds the suite ZIP, its SHA-256 hash, the default folder and a list of allowed files. It stages files before replacement, skips an existing `Pair.txt` and attempts rollback on failure. [Setup tests](../tests/setup.ps1) pass `--install-to` with an absolute test path. This switch installs without prompting.

## Source conventions

Each [tool folder](../tools/onenote) contains an entry point, `tool.json`, illustrated README and changelog. The [build script](../scripts/build.ps1) compiles the selected shared sources into each EXE. No separate project DLL is required. The Framework references still apply at runtime. Keep code compatible with C# 5.

| Manifest field | Example or purpose |
|---|---|
| `slug` / `id` | `pen-menu` selects the folder. `onenote-pen-menu` identifies the release and compiled product. |
| `build.mainClass` / `build.sources` | Entry class and source files |
| `build.coreModules` / `build.references` | Shared C# files and Framework assemblies |
| `build.outputs` / `build.defaults` | EXE names, optional subfolders and settings files |
| `release.standaloneExe` | Allows a direct EXE download for a single output without defaults |

### Shared code

| Module | Responsibility |
|---|---|
| [ToolRunner](../tools/onenote/_core/ToolRunner.cs) | Check the foreground window and serialize non-menu actions. |
| [OneNoteSession](../tools/onenote/_core/OneNoteSession.cs) | Identify the process, lock each window, remember its pen and dismiss the menu. |
| [OneNoteWindow](../tools/onenote/_core/OneNoteWindow.cs) | Resolve windows and popups and restore page focus. |
| [OneNoteRibbon](../tools/onenote/_core/OneNoteRibbon.cs) | Locate commands in tabs, collapsed groups and overflow menus. |
| [OneNoteGallery](../tools/onenote/_core/OneNoteGallery.cs) | Separate fixed tools from editable slots. |
| [OneNoteSelection](../tools/onenote/_core/OneNoteSelection.cs) | Activate commands and check selections and toggles. |
| [PenPair](../tools/onenote/_core/PenPair.cs) | Parse `Pair.txt` for Switch Between Two Pens and Tablet Doctor. |

### Build details

- **Pen Slots** uses copies of one binary. Each copy reads its position from `Pen Slot NN.exe`. A missing prefix, invalid number or retired name returns exit code `2` before OneNote is accessed.
- **Radial Pen Menu** runs on an STA thread. The build converts [CSS polygons](../tools/onenote/pen-menu/src/PenIcons.css) to GDI+ points.
- **Tablet Doctor** embeds the default installation path, suite version and expected action outputs in `DoctorCatalog.cs`. Rebuild it when these change.

## Versioning and releases

**Pending filename change.** Version fields still match the published baseline. Keep local builds separate from published files. Before releasing, assign new versions to Pen Slots, Tablet Doctor and the suite, then refresh the release links and migration notes.

1. **Update metadata.** Record visible changes in the tool changelog, guide and [catalog](../README.md#available-shortcuts). Use patch versions for compatible fixes, minor for compatible features and major for breaking changes. Review every consumer of shared changes and bump affected packages. Keep all slots on one version.
2. **Prepare the suite.** Update [suite.json](../tools/onenote/suite.json) and the root README for a new bundle. The [packager](../scripts/package.ps1) writes `versions.json` only in the suite ZIP. Every ZIP includes [Install.ps1](../scripts/install-files.ps1) and file hashes in `install.json`.
3. **Check the build.** Run validation and the [live checks](../tests/README.md). Verify the archive and checksum. Record any unavailable scenarios.
4. **Preview locally.** After packaging, run the command below with a matching manifest version and an unused staging directory. It creates no tag or release.

```powershell
.\scripts\stage-release.ps1 -Tag onenote-suite@v1.2.0 -Destination dist\preview-suite
```

> **Publishing is a separate action.** Pushing a [tool tag](../.github/workflows/release-tool.yml) such as `onenote-pen-menu@v1.0.0` or a [suite tag](../.github/workflows/release-suite.yml) such as `onenote-suite@v1.2.0` triggers the [publishing workflow](../.github/workflows/publish.yml).

The workflow validates and stages the tagged files. It uses `docs/releases/<tag>.md` when present. Confirm actual asset names and checksums on GitHub before linking them in the catalog and tool guides. Keep source links relative.
