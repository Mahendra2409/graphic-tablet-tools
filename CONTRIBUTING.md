# Contributing

Thank you for contributing to Graphic Tablet Tools. Start from a focused branch (`feature/<topic>` or `fix/<topic>`) off the latest `main`.

See [Build, Test & Release](docs/development.md) for compiler requirements, architecture, and scripts.

## Guidelines

- **Scope each tool cleanly.** Keep tool-specific C# code in `tools/onenote/<slug>/src/` and shared UI Automation logic in [`tools/onenote/_core/`](tools/onenote/_core). Keep all C# code compatible with C# 5 and `.NET Framework 4.x`.
- **Preserve launcher paths.** Huion driver profiles store absolute `.exe` paths. Never rename or move installed outputs (`C:\GraphicTabletTools\OneNote\...`) without a documented migration path.
- **Sync behavior, metadata, and docs.** For functional changes, add a regression check in [`tests/Behavior.cs`](tests/Behavior.cs) and update the affected `tool.json`, `CHANGELOG.md`, tool `README.md`, [`README.md`](README.md) catalog, and [`assets/illustration.svg`](docs/DESIGN.md).
- **Keep data factual.** Verify filenames, versions, exit codes, and behavior directly against `tool.json` and the C# sources. Keep suggested hardware mappings strictly separate from verified driver tests.
- **Protect privacy.** Never commit `.cfg` driver exports, personal paths, notebook/pen names, compiled binaries, or release ZIPs.

## Pull request checklist

- [ ] Run `.\scripts\validate.ps1` from the repository root on Windows (ideally with OneNote closed so foreground checks run).
- [ ] List which [live checks](tests/README.md) passed, failed, or were skipped (include OneNote build, driver version, window mode, and starting tab for UI issues).
- [ ] Confirm `git status` contains no personal `.cfg` files, `dist/` outputs, or local backups.
