# Build, Architecture & Release

[Docs Index](README.md) · [Contributing](../CONTRIBUTING.md) · [Acceptance Tests](../tests/README.md) · [Design Guide](DESIGN.md)

## Requirements

Run all commands from the **repository root** on Windows using Windows PowerShell 5.1 or PowerShell 7. Tools compile directly with the 64-bit **.NET Framework 4.x** C# compiler (`csc.exe`) and WPF UI Automation assemblies—no .NET SDK or NuGet restore is required.

```powershell
Test-Path "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
```

Expect `True`. Keep all source code **C# 5-compatible** (matching `csc.exe` 4.x). See [`scripts/common.ps1`](../scripts/common.ps1) for path resolution and reference rules.

## Scripts & commands

| Task | PowerShell command |
|---|---|
| **Full local CI validation** | `.\scripts\validate.ps1` |
| **Validate manifests, links & diagram only** | `.\scripts\validate-manifests.ps1` |
| **Regenerate H1060P SVG from JSON** | `.\scripts\render-tablet.ps1` |
| **Build all tools into `dist\OneNote`** | `.\scripts\build.ps1 -All` |
| **Build one tool** (e.g. Pen Menu) | `.\scripts\build.ps1 -Tool pen-menu` |
| **Build & package one tool** | `.\scripts\build.ps1 -Tool pen-menu -Package` |
| **Package an existing full build** | `.\scripts\package.ps1 -All` |
| **Install built suite to default path** | `.\scripts\install.ps1 -All` |
| **Install one built tool** | `.\scripts\install.ps1 -Tool switch-pens` |
| **Stage release assets locally** | `.\scripts\stage-release.ps1 -Tag onenote-suite@v1.1.0 -Destination dist\preview-suite` |

- **Common options:** `-App` defaults to `onenote`. `-Tool` takes the folder slug (`pen-menu`, `pen-slots`, etc.). Build before installing or packaging. Pass the same `-OutDir` to `build.ps1`, `package.ps1`, and `install.ps1` when isolating outputs. Pass `-Destination` to `install.ps1` to test another install folder.
- **Safety:** `.\scripts\validate.ps1` (the exact [Windows CI workflow](../.github/workflows/ci.yml) command) operates solely inside `dist\` and never modifies `C:\GraphicTabletTools\OneNote`. Close OneNote before running it to include foreground guard checks (with OneNote open, `tests\run.ps1` skips launching EXEs).

## Build & test directories

| Location | Purpose |
|---|---|
| `dist\OneNote\` | Compiled executables and default `Pair.txt` |
| `dist\generated\` | Generated assembly metadata, `PenIcons.cs`, and `DoctorCatalog.cs` |
| `dist\packages\` | Individual tool ZIPs, eligible standalone EXEs, suite ZIP (`-All`), and `.sha256` files |
| `dist\tests\` | Compiled `Behavior.exe` and isolated install/Doctor test sandboxes |
| `C:\GraphicTabletTools\OneNote\` | Default user installation target (never assign `dist\` paths to tablet keys) |

## Architecture & build pipeline

Each tool compiles its entry point plus selected [`tools/onenote/_core/`](../tools/onenote/_core) modules into a **single standalone Windows `.exe`** with zero runtime DLL dependencies.

```mermaid
flowchart LR
    M["tool.json + suite.json"] --> B["build.ps1"]
    S["src/*.cs + _core/*.cs"] --> B
    G["Generated PenIcons.cs / DoctorCatalog.cs"] --> B
    B -->|"csc.exe /target:winexe"| D["dist/OneNote/*.exe"]
    D --> P["package.ps1"]
    P --> PK["dist/packages (ZIP + EXE + .sha256)"]
    D --> I["install.ps1"]
    I -->|"Preserves Pair.txt"| U["Installed Folder"]
```

### Shared `_core` modules

| Module | Responsibility |
|---|---|
| [`ToolRunner.cs`](../tools/onenote/_core/ToolRunner.cs) | Checks foreground `ONENOTE.EXE`, dismisses an open Pen Menu, resolves the frame, and acquires the per-window mutex (`1200 ms`). |
| [`OneNoteSession.cs`](../tools/onenote/_core/OneNoteSession.cs) | Identifies `ONENOTE.EXE` via Win32, builds per-window session keys, manages `Local\...-Lock`, signals `PenMenuDismissEvent`, and persists `%TEMP%\...-LastPen.txt`. |
| [`OneNoteWindow.cs`](../tools/onenote/_core/OneNoteWindow.cs) | Resolves `Framework::CFrame`, enumerates owned dropdown popups, and restores focus to `OneNote::DocumentCanvas` without sending a stray Escape. |
| [`OneNoteRibbon.cs`](../tools/onenote/_core/OneNoteRibbon.cs) | Locates main ribbon / floating toolbar, checks collapsed `Tools`/`Pens` groups and `More Commands` overflow menus, caches UIA patterns, and optionally restores the prior tab. |
| [`OneNoteGallery.cs`](../tools/onenote/_core/OneNoteGallery.cs) | Reads the `Pens` gallery in one cached UIA pass, separates fixed tools (`Eraser`, `Text Pen`, `Laser Pointer`) from editable slots `1..N`. |
| [`OneNoteSelection.cs`](../tools/onenote/_core/OneNoteSelection.cs) | Executes `SelectAndCheck` / `ToggleAndCheck` / `Invoke`, handles `Eraser` vs `Pen/Eraser` transitions, and returns exact exit codes (`0`–`7`). |
| [`PenPair.cs`](../tools/onenote/_core/PenPair.cs) | Shared parser for `Pair.txt` used by both `Switch Pens` and `Tablet Doctor`. |

### Manifest schema & special build rules

Every tool folder under [`tools/onenote/`](../tools/onenote) contains `tool.json`, `src/*.cs`, `README.md`, `CHANGELOG.md`, and `assets/illustration.svg`.

| Manifest field | Purpose & validation rule |
|---|---|
| `slug` / `id` | Folder slug (e.g. `pen-menu`) and product ID (`onenote-pen-menu`), embedded into assembly metadata. |
| `version` | SemVer (`X.Y.Z`); must match `CHANGELOG.md` (`## X.Y.Z`) and download links in `README.md`. |
| `summary` | Exact 1-line summary matched across `tool.json`, root `README.md`, and tool `README.md`. |
| `build.mainClass`, `sources`, `coreModules`, `references` | Entry class, tool C# files, `_core` modules, and Framework `.dll` references. |
| `build.outputs`, `defaults` | Installed `.exe` filenames (optional `subdir`, e.g. `Slots`) and default files (`defaults/Pair.txt`). |
| `release.standaloneExe` | Enables direct EXE release assets (only allowed when there is 1 output and no `defaults`). |

- **Pen Slots:** Copies one compiled binary into `Slots\Slot 01.exe`–`Slot 07.exe`. Each binary reads its slot number from its filename (`Slot <N>`).
- **Pen Menu:** Runs on an STA thread. At build time, `build.ps1` parses [`PenIcons.css`](../tools/onenote/pen-menu/src/PenIcons.css) polygons into `dist\generated\PenIcons.cs`.
- **Tablet Doctor:** At build time, `build.ps1` generates `dist\generated\DoctorCatalog.cs` from `suite.json`, `install-files.ps1` default path, and all tool manifests. Rebuild Doctor whenever suite/tool versions or outputs change.

## Versioning & release workflow

1. **Update tool metadata.** Bump `version` in `tool.json` (patch = compatible fix, minor = compatible feature, major = breaking change). Update `CHANGELOG.md`, the tool `README.md`, and the root catalog. Keep all 7 slots on one version.
2. **Audit shared consumers.** If `_core` changed, review and retest every tool listing that module in `build.coreModules`, and bump affected versions.
3. **Update suite metadata (if releasing a suite).** Bump [`tools/onenote/suite.json`](../tools/onenote/suite.json) and the root `README.md` link. `package.ps1` automatically generates `versions.json` and `install.json` inside every ZIP.
4. **Run automated & live checks.** Run `.\scripts\validate.ps1` and complete the relevant [live acceptance checklist](../tests/README.md).
5. **Stage & verify locally.** Package and preview exact release artifacts into a fresh folder (creates no tag or GitHub release):

   ```powershell
   .\scripts\package.ps1 -All
   .\scripts\stage-release.ps1 -Tag onenote-suite@v1.1.0 -Destination dist\preview-suite
   ```

6. **Publish via tags.** Pushing a tag matching `onenote-<slug>@v<X.Y.Z>` ([`release-tool.yml`](../.github/workflows/release-tool.yml)) or `onenote-suite@v<X.Y.Z>` ([`release-suite.yml`](../.github/workflows/release-suite.yml)) triggers [`publish.yml`](../.github/workflows/publish.yml), which validates, stages assets, uses `docs/releases/<tag>.md` if present, and creates a GitHub Release. Only link published asset URLs in guides after verifying the live assets and checksums.
