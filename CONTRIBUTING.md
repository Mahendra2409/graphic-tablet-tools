# Contributing

Start a focused branch from the latest `main`. Check the [build requirements](docs/development.md#requirements) and the affected [shortcut or utility guide](README.md#available-shortcuts).

## Make the change

- Keep tool behavior in its own folder and reusable automation in [_core](tools/onenote/_core). Preserve executable paths because tablet profiles store them.
- For behavior changes, add a regression check and update the affected manifests, changelogs, guides, [illustrations](docs/DESIGN.md) and catalog.
- For documentation changes, check filenames, versions and behavior against the manifests and implementation. Keep suggested mappings separate from observed results.

## Before opening a pull request

- [ ] Run `.\scripts\validate.ps1` from the repository root on Windows.
- [ ] Report which [live checks](tests/README.md) passed, failed or were skipped. For mode-specific issues, include OneNote and driver versions, window mode and starting tab.
- [ ] Exclude personal exports, machine-specific paths, compiled files and release archives. Use sanitized examples.
