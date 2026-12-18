# Documentation & Visual Design

[Docs Index](README.md) · [Build & Release](development.md)

The project documentation and visual illustrations adapt the [Framer design system](https://raw.githubusercontent.com/VoltAgent/awesome-design-md/main/design-md/framer/DESIGN.md) for clean readability on GitHub in both light and dark modes.

## Writing & hierarchy standards

- **Lead with the action and result.** Every tool guide opens with its exact summary (matching `tool.json`), visual walkthrough, quick-reference table, and exact paths.
- **Zero ambiguity, zero guesswork.** All behavior notes, options, timeouts, and exit codes must come directly from `tool.json` and the C# / PowerShell implementation.
- **Separate suggestions from evidence.** Label example hardware layouts (such as the 36-control H1060P diagram) as suggestions unless confirmed on real hardware.
- **Keep paths relative in source.** Use forward slashes in Markdown links so `.\scripts\validate.ps1` passes on Windows and links work across branches.

## Color palette & typography

| Token | Value | Usage |
|---|---|---|
| Canvas | `#090909` | Outer SVG/illustration frame (self-contained for light and dark GitHub themes) |
| Panel surface | `#141414` | Stage cards, UI containers, diagram blocks |
| Elevated surface | `#1c1c1c` / `#262626` | Button tiles, nested slots, report rows |
| Primary text | `#ffffff` | Titles, key labels, step captions |
| Secondary text | `#a8a8ad` / `#bbbbbb` | Context tags, captions, unassigned outlines |
| Primary accent | `#0099ff` | Active selection, direction arrows, highlight rings, primary action |
| Laser accent | `#ff5544` | Reserved exclusively for the Laser Pointer beam/mark |
| Pass / Review | `#79deb3` / `#ffcc75` | Tablet Doctor Pass and Review status indicators |
| Font stack | `Inter, Segoe UI, sans-serif` | Clean sans-serif fallback with no external web-font dependencies |

## Asset conventions

- **Per-tool vector walkthroughs (`tools/onenote/<slug>/assets/illustration.svg`)**
  - Fixed `920 × 286` viewBox, 3-stage progression with short captions (or exact 6-sector counterclockwise wheel for Pen Menu).
  - Self-contained XML with a valid `<title>` element (validated by `.\scripts\validate-manifests.ps1`) and descriptive Markdown alt text.
  - Omit external fonts, scripts, and machine-specific paths.
- **Shared editorial visuals (`docs/assets/*.png`)**
  - Generated on `#090909` / `#141414` dark surfaces with `#0099ff` highlights, containing no distorted embedded text; pair with exact Markdown legends or Mermaid diagrams.
- **Device layout diagram (`configs/huion-h1060p/example-onenote/tablet.svg`)**
  - Generated deterministically by `.\scripts\render-tablet.ps1` from `_layouts/huion-h1060p.json`, `profile.json`, and `keymap.json`.
  - Distinguishes suite launcher bindings (`#0099ff` blue border) from shortcuts, driver actions, and unassigned keys (`#444444` gray border).
