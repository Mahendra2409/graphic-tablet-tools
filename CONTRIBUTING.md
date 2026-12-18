# Contributing

1. Create a branch for one focused change. Read [development](docs/development.md) and the affected guide.
2. Keep action-specific behavior in the tool folder. Share reusable automation in `_core`. Preserve executable filenames because driver bindings depend on them.
3. Update the affected manifests, changelogs, catalog and [illustrations](docs/DESIGN.md). Include a regression check for behavior changes.
4. Run `.\scripts\validate.ps1` and report which [live scenarios](tests/README.md) you tested. Include OneNote and driver versions for mode-specific issues.
5. Exclude personal exports, local paths, compiled files and release archives. Use sanitized examples in issues and pull requests.
