# Documentation & Visual Design

[Docs Index](README.md) · [Build & Release](development.md)

The project documentation and visual assets use a restrained **minimalist SaaS visual system** (flat dark studio framing with hairline borders, authentic light OneNote Desktop ribbon strips, and zero neon glow or decorative fluff) so diagrams stay crisp on GitHub in both light and dark modes.

## Writing & hierarchy standards

- **Lead with the action and result.** Every tool guide opens with its exact summary (matching `tool.json`), visual walkthrough, quick-reference table, and exact paths.
- **Zero ambiguity, zero guesswork.** All behavior notes, options, timeouts, and exit codes must come directly from `tool.json` and the C# / PowerShell implementation.
- **Separate suggestions from evidence.** Label example hardware layouts (such as the 36-control H1060P diagram) as suggestions unless confirmed on real hardware.
- **Keep paths relative in source.** Use forward slashes in Markdown links so `.\scripts\validate.ps1` passes on Windows and links work across branches.

## Color palette & typography

| Token | Value | Usage |
|---|---|---|
| Studio canvas | `#0b0d11` | Outer SVG / banner frame with `#222732` hairline border |
| Panel surface | `#12151c` | Stage cards, UI containers, diagram blocks (`#252c38` border) |
| Active surface | `#101e2e` | Selected launcher card / active step frame (`#0099ff` border) |
| Ribbon surface | `#f7f8fa` | Authentic light OneNote ribbon tiles and toolbar strips (`#d3d8e2` border) |
| Primary text | `#f3f5f8` | Titles, key labels, step captions |
| Secondary text | `#8e9bae` / `#94a3b8` | Context tags, captions, unassigned outlines |
| Primary accent | `#0099ff` / `#0084e8` | Custom suite launchers, active selection rings, primary actions |
| OneNote accent | `#7719aa` / `#9b4dca` | Active OneNote Draw/View tab underline and native-tool pills |
| Laser accent | `#e81123` | Reserved exclusively for OneNote Laser Pointer (`U+F1298`) and red pen |
| Pass / Review | `#6edfb1` / `#ffc769` | Tablet Doctor Pass and Review status indicators |
| Font stack | `Segoe UI, Inter, sans-serif` | Clean sans-serif UI typography; `Cascadia Mono, Consolas, monospace` for paths, `.exe`, and exit codes |

## Asset conventions

- **Per-tool icons (`tools/onenote/<slug>/assets/icon.png` and `docs/assets/icon-*.png`)**
  - `128 × 128` transparent-corner rounded squircle badges generated cleanly from **Microsoft Office `16.0.20625.20232` stock glyphs** (`.stock/Office/` 128 px icons and `.stock/Applications/ON-1.png` 256 px app icon).
  - Native OneNote launchers and shortcuts (`Eraser`, `Text Pen`, `Laser Pointer`, `Lasso Select`, `Select and Type`, `Panning Hand`, `Insert Space`, `Zoom 100`, `Undo`, `Redo`, `Copy`, `Paste`, and category badges) use `#f7f8fa` light ribbon squircles with exact OneNote geometry and colors (`#004f8b` blue, `#e81123` red, `#849398` gray, `#fff200` yellow, `#d492d8` eraser tip).
  - Custom suite tools (`Pen Slots`, `Switch Pens`, `Pen/Eraser`, and the radial 6-sector `Pen Menu` icon featuring miniature OneNote glyphs) accurately represent each workflow; `Tablet Doctor`, `Quick Menu`, and `Right click` use flat `#111318` dark squircles with zero glow.
- **Rendered UI previews & animations (`assets/rendered-view.png`, `assets/*.gif`)**
  - Custom UI tools (`Pen Menu`, `Tablet Doctor`) attach authentic renders generated directly from their C# rendering/WinForms code (`PenPalette.Render` and `DoctorForm`).
  - Stateful or spatial tools (`Pen Menu`, `Pen/Eraser`, `Switch Pens`, `Pen Slots`) attach lightweight (`< 200 KB`) animated `.gif` demos using authentic OneNote ribbon icons and matching dark framing.
- **Per-tool vector walkthroughs (`tools/onenote/<slug>/assets/illustration.svg`)**
  - Fixed `920 × 286` pure-vector SVGs with header icon badge, tool origin pill, and 3-stage card progression (or exact 6-sector counterclockwise wheel with OneNote nib glyphs for `Pen Menu`).
  - Self-contained XML with a valid `<title>` element (validated by `.\scripts\validate-manifests.ps1`) and descriptive Markdown alt text.
  - Omit external URLs, scripts, glow filters, and machine-specific paths.
- **Editorial visuals (`docs/assets/*.png`)**
  - Crisp `2×` Retina PNGs rendered from HTML/CSS/SVG templates via headless Edge (`#0b0d11` canvas, `#12151c` hairline cards, authentic light `#fafbfd` OneNote Draw/View ribbon strips, and embedded real Microsoft icons—zero neon beams, zero 3D AI clip-art).
- **Device layout diagram (`configs/huion-h1060p/example-onenote/tablet.svg`)**
  - Generated deterministically by `.\scripts\render-tablet.ps1` from `_layouts/huion-h1060p.json`, `profile.json`, and `keymap.json`.
  - Embeds inline pure-vector OneNote/custom icons inside every `K*`, `Q*`, and `P*` control tile, distinguishing suite launchers (`#0099ff` blue border) from shortcuts, driver features, and unassigned keys (`#2e3645` slate border).

> **Icon provenance note:** Native OneNote ribbon and Office glyph artwork used for documentation recognition originates from Microsoft Office for Windows (`16.0.20625.20232`). Those marks and icons remain the property of Microsoft Corporation.
