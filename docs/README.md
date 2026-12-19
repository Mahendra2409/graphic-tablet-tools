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
| [Hero Banner](assets/hero-banner.png) | [Root README](../README.md) | Minimalist SaaS workflow banner: tablet press key K3 → OneNote Draw ribbon & Pen Menu wheel |
| [OneNote Tools Banner](assets/onenote-tools-banner.png) | [Root README](../README.md) & [Suite index](../tools/onenote/README.md) | Authentic OneNote Draw & View toolbar map contrasting 8 native icons with 5 custom tools |
| [OneNote App Icon](assets/icon-onenote.png) | [Root README](../README.md), [Suite index](../tools/onenote/README.md) & [H1060P example](../configs/huion-h1060p/example-onenote/README.md) | Microsoft OneNote app icon (`ON-1`) scope badge |
| [Tablet Setup Visual](assets/tablet-setup-visual.png) | [Tablet setup](tablet-setup.md) | 3-step Huion `.cfg` backup, Run Program binding, and OneNote verification visual |
| [Diagnostics Visual](assets/diagnostics-visual.png) | [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) & [Troubleshooting](troubleshooting.md) | Diagnostic overview with summary counts, status rows, and redacted report |
| Category Icons (`icon-pens.png`, `icon-canvas.png`, `icon-modes.png`, `icon-doctor.png`) | [Root README](../README.md) & [Suite index](../tools/onenote/README.md) | Authentic paired OneNote ribbon icons & Tablet Doctor emblem (zero glow) |
| Shortcut & Driver Icons (`icon-undo.png`, `icon-redo.png`, `icon-copy.png`, `icon-paste.png`, `icon-quick-menu.png`, `icon-right-click.png`) | [H1060P example](../configs/huion-h1060p/example-onenote/README.md) & [Tablet setup](tablet-setup.md) | Authentic Office icons (`U+E005`, `U+E02F`, `U+E009`, `U+E007`) and flat Huion driver badges |
| `tools/onenote/*/assets/icon.png` | All catalogs, [Installation](installation.md), [H1060P example](../configs/huion-h1060p/example-onenote/README.md) & tool guides | `128 × 128` icons from Office `16.0.20625.20232` glyphs & custom suite emblems (incl. radial `Pen Menu`) |
| `tools/onenote/*/assets/illustration.svg` | Individual tool guides | `920 × 286` pure-vector minimalist SaaS walkthroughs with inline OneNote icons |
| [Pen Menu Rendered View](../tools/onenote/pen-menu/assets/rendered-view.png) & [Tablet Doctor Rendered View](../tools/onenote/tablet-doctor/assets/rendered-view.png) | [Root README](../README.md), [Pen Menu](../tools/onenote/pen-menu/README.md) & [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) | Authentic renders of custom suite UIs |
| Animated GIFs (`pen-menu-hover.gif`, `pen-eraser-toggle.gif`, `switch-pens-toggle.gif`, `pen-slots-order.gif`) | Custom interactive tool guides | Lightweight animated demos using real OneNote ribbon icons & wheel geometry |
| [H1060P Tablet Map](../configs/huion-h1060p/example-onenote/tablet.svg) | [Root README](../README.md) & [Example profile](../configs/huion-h1060p/example-onenote/README.md) | Generated 36-control H1060P schematic with inline OneNote & custom tool icons |
