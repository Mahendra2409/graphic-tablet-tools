# Documentation Index

[Repository Home](../README.md) · [OneNote Tools](../tools/onenote/README.md) · [H1060P Example Layout](../configs/huion-h1060p/example-onenote/README.md) · [Acceptance Tests](../tests/README.md)

Use this index to follow the setup flow in order or jump directly to a reference page.

```text
README.md (Overview & Catalog)
 ├── docs/installation.md      Install ZIPs, verify SHA-256, update, or build from source
 ├── docs/tablet-setup.md      Back up Huion settings, bind EXEs to buttons, restore profiles
 ├── docs/migration.md         Move legacy OneNote\ or Programs\OneNote\ bindings safely
 ├── docs/troubleshooting.md   Triage failures, Tablet Doctor checks, and exit codes (0–7)
 ├── docs/development.md       C# build system, _core architecture, manifests, and releases
 ├── docs/DESIGN.md            SVG illustration palette, typography, and layout rules
 ├── tools/onenote/README.md   Suite index and links to all 13 tool guides
 ├── configs/.../README.md     Suggested 36-control Huion H1060P mapping (manual setup)
 └── tests/README.md           Automated suite, ribbon probe, and live test checklist
```

## Reading order by goal

| Goal | Start here | Next |
|---|---|---|
| **First-time setup** | [Install OneNote tools](installation.md) | [Assign Huion controls](tablet-setup.md) → [H1060P example](../configs/huion-h1060p/example-onenote/README.md) |
| **Use a specific tool** | [OneNote suite index](../tools/onenote/README.md) | Individual guide under `tools/onenote/<tool>/README.md` |
| **Upgrade from older EXEs** | [Migrate existing bindings](migration.md) | [Install or update](installation.md#update-move-or-uninstall) |
| **Fix a failing key** | [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) | [Troubleshooting & exit codes](troubleshooting.md) |
| **Contribute or release** | [Build, test & release](development.md) | [Acceptance checks](../tests/README.md) → [Contributing](../CONTRIBUTING.md) |

## Visual assets

| Asset | Used in | Purpose |
|---|---|---|
| [Hero Banner](assets/hero-banner.png) | [Root README](../README.md) | Repository visual banner (dark studio aesthetic) |
| [Tablet Setup Visual](assets/tablet-setup-visual.png) | [Tablet setup](tablet-setup.md) | Stylus, tablet keys, driver binding, and backup visual |
| [Diagnostics Visual](assets/diagnostics-visual.png) | [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) & [Troubleshooting](troubleshooting.md) | Diagnostic health check and copy-report visual |
| [Pens Icon](assets/icon-pens.png), [Canvas Icon](assets/icon-canvas.png), [Modes Icon](assets/icon-modes.png), [Doctor Icon](assets/icon-doctor.png) | [Root README](../README.md) & [Suite index](../tools/onenote/README.md) | Category icons for Pens, Canvas, Modes, and Diagnostics |
| `tools/onenote/*/assets/illustration.svg` | Individual tool guides | `920 × 286` step-by-step vector diagrams |
| [H1060P Tablet Map](../configs/huion-h1060p/example-onenote/tablet.svg) | [Root README](../README.md) & [Example profile](../configs/huion-h1060p/example-onenote/README.md) | Generated 36-control H1060P reference map |
