# Build and release

Run commands from the repository root on Windows. Use Windows PowerShell 5.1 or PowerShell 7 with the .NET Framework 4.x compiler and WPF assemblies. No NuGet restore or .NET SDK is needed.

| Command | Result |
|---|---|
| `.\scripts\build.ps1 -App onenote -All` | Compile each manifest into `dist\OneNote` |
| `.\scripts\build.ps1 -App onenote -Tool pen-menu` | Rebuild just Pen Menu |
| `.\scripts\build.ps1 -App onenote -Tool pen-menu -Package` | Build Pen Menu, ZIP, standalone EXE and hashes |
| `.\scripts\validate-manifests.ps1` | Check release metadata, sources, profile references and generated diagrams |
| `.\scripts\install.ps1 -All` | Copy built files into `C:\GraphicTabletTools\OneNote` |
| `.\scripts\install.ps1 -Tool switch-pens` | Replace the launcher and preserve an existing `Pair.txt` |
| `.\scripts\package.ps1 -Tool pen-slots` | Package all seven slots together |
| `.\scripts\package.ps1 -All` | Write individual packages, the suite ZIP, Windows Setup and SHA-256 files into `dist\packages` |
| `.\scripts\render-tablet.ps1` | Refresh the profile diagram from the JSON files |
| `.\scripts\validate.ps1` | Check documentation, profile and manifests, rebuild, package and test in `dist` |

The default `-App` is `onenote`. Build before installing or packaging. Use the same `-OutDir` on each command to isolate local builds from `dist`. The installer accepts `-Destination` for an alternate folder. Validation never updates the daily installation.

Each ZIP includes [the shared installer](../scripts/install-files.ps1) as `Install.ps1` and an `install.json` list of relative paths with SHA-256 hashes. The source install and build guard use the same default path. Validation installs every archive into an isolated directory, checks for unexpected files and tests preservation of `Pair.txt`. GitHub Releases distributes downloads. Updating a PC requires running the installer locally.

[Windows Setup](../setup/Setup.cs) uses Windows Forms and .NET Framework 4.5 or later. Packaging embeds the exact suite ZIP, its SHA-256 digest, the default folder and a list of allowed output filenames. Setup stages the selected files before replacing existing tools. It skips existing `Pair.txt` files and attempts to roll back replacements if an upgrade fails.

[Setup tests](../tests/setup.ps1) use `--install-to` with an absolute test folder. This switch installs without prompting. The regular double-click path opens the folder picker and confirmation window. Check both a fresh install and an upgrade before publishing.

## Source conventions

Each [OneNote tool](../tools/onenote) has an independent entry point and `tool.json`. The folder name is the slug, such as `pen-menu`. The ID includes the app, such as `onenote-pen-menu`. The manifest lists the version, source, shared C# modules, executable names and optional icon or default files. Entry points compile with the selected [_core](../tools/onenote/_core) sources into a standalone Windows executable. Use C# 5 syntax and keep the framework references explicit.

The manifest selects a main class, framework references and shared sources. The compiler embeds the ID and version in each binary. `build.outputs` lists executable names and optional subfolders. Multiple outputs use the same compiled program. `release.standaloneExe` enables direct downloads for single-file tools.

| Core class | Responsibility |
|---|---|
| `ToolRunner` | Run foreground checks and serialize non-menu actions |
| `OneNoteSession` | Identify the OneNote process, lock a window, remember its last pen and dismiss the menu |
| `OneNoteWindow` | Resolve windows and popups, then restore canvas focus before considering Escape |
| `OneNoteRibbon` | Cache automation lookups, check collapsed groups early and search newly opened popups first |
| `OneNoteGallery` | Distinguish fixed tools from editable slots |
| `OneNoteSelection` | Activate commands and confirm pen, eraser and toggle transitions |

Only Pen Slots interprets its filename. Pen Menu uses an STA thread and compiles the CSS polygons into GDI+ points. Its instructions are in Markdown. Switch Pens reads `Pair.txt` from the executable directory each time it runs.

[Tablet Doctor](../tools/onenote/tablet-doctor/README.md) runs independently from the action launchers. Its build generates `DoctorCatalog.cs` from the installer default and suite and tool manifests. Rebuild it when the reference versions or outputs change. `PenPair.cs` supplies the parser for Doctor and Switch Pens.

## Versioning and releases

1. Update the changed tool's version in its manifest and record user-visible changes in its changelog. Update the guide and catalog. Use a patch for a compatible fix, a minor version for a compatible feature, and a major version for an incompatible change.
2. For shared changes, review the manifests using the modified modules. Retest every tool. Bump each affected package when its distributed behavior changes. Keep all slots on one version.
3. For a new suite, update [suite.json](../tools/onenote/suite.json) and the root guide. The suite ZIP includes `versions.json` listing the exact component versions.
4. Run validation and the [live checklist](../tests/README.md). Verify the archive and checksum before release.
5. Use `onenote-pen-menu@v1.0.0` as the format for a [single tool](../.github/workflows/release-tool.yml) or `onenote-suite@v1.2.0` for the [whole suite](../.github/workflows/release-suite.yml). The [shared publishing workflow](../.github/workflows/publish.yml) validates the build and stages only files matching that tag. Pushing a release tag publishes externally.
6. To check release contents locally, run `.\scripts\stage-release.ps1 -Tag onenote-suite@v1.2.0 -Destination dist\preview-suite` after packaging. Use a new staging folder each time. No tag or network connection is needed for this check.
7. After confirming an asset is available, link the published download in the catalog and tool guide. Keep source links relative so they follow the current revision.

The suite version is `1.2.0`. The initial launchers passed live acceptance at `1.0.0`. The maintainer also confirmed testing Tablet Doctor.
