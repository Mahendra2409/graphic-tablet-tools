# <img src="../../docs/assets/icon-onenote.png" width="36" align="absmiddle" alt=""> OneNote Tools Suite (`v1.1.0`)

[Repository Home](../../README.md) · [Docs Index](../../docs/README.md) · [Install Suite](../../docs/installation.md) · [Build & Release](../../docs/development.md)

![OneNote Desktop Draw and View ribbon toolbar map comparing 8 native OneNote icons with 5 custom suite tools](../../docs/assets/onenote-tools-banner.png)

Each tool folder under `tools/onenote/` contains a `tool.json` manifest, an independent C# entry point (`src/`), an illustrated guide (`README.md`), a `CHANGELOG.md`, a `128 × 128` icon (`assets/icon.png`), and a `920 × 286` walkthrough (`assets/illustration.svg`). During compilation, [`scripts/build.ps1`](../../scripts/build.ps1) bundles the required [`_core/`](_core) modules directly into each `.exe` so every launcher runs standalone without external DLLs.

> **Target app:** Every launcher in this folder operates exclusively on **Microsoft OneNote Desktop (`ONENOTE.EXE`)** with English Draw and View controls.

## Suite contents

| Icon | Tool | Origin & OneNote Target | Installed EXE | Interactive / Rendered Visuals |
|---|---|---|---|---|
| <img src="pen-slots/assets/icon.png" width="28" alt=""> | [Pen Slots](pen-slots/README.md) | **Custom** · Draw → Pens (`1..N`, skips fixed tools) | `Slots\Slot 01.exe` – `Slot 07.exe` | [Gallery order GIF](pen-slots/assets/pen-slots-order.gif) |
| <img src="pen-menu/assets/icon.png" width="28" alt=""> | [Pen Menu](pen-menu/README.md) | **Custom UI** · Draw → Pens (`1–6` radial hover wheel) | `Pen Menu.exe` | [Rendered wheel](pen-menu/assets/rendered-view.png) · [Hover GIF](pen-menu/assets/pen-menu-hover.gif) |
| <img src="switch-pens/assets/icon.png" width="28" alt=""> | [Switch Pens](switch-pens/README.md) | **Custom** · Draw → Pens (`Pair.txt` two-slot toggle) | `Switch Pens.exe` (`+ Pair.txt`) | [Toggle GIF](switch-pens/assets/switch-pens-toggle.gif) |
| <img src="eraser/assets/icon.png" width="28" alt=""> | [Eraser](eraser/README.md) | **OneNote Ribbon** · Draw → Eraser | `Eraser.exe` | [Walkthrough](eraser/assets/illustration.svg) |
| <img src="pen-eraser/assets/icon.png" width="28" alt=""> | [Pen/Eraser](pen-eraser/README.md) | **Custom** · Draw → Pens ↔ Eraser toggle | `Pen-Eraser.exe` | [Toggle GIF](pen-eraser/assets/pen-eraser-toggle.gif) |
| <img src="lasso-select/assets/icon.png" width="28" alt=""> | [Lasso Select](lasso-select/README.md) | **OneNote Ribbon** · Draw → Lasso Select | `Lasso Select.exe` | [Walkthrough](lasso-select/assets/illustration.svg) |
| <img src="select-and-type/assets/icon.png" width="28" alt=""> | [Select and Type](select-and-type/README.md) | **OneNote Ribbon** · Draw → Select Objects or Type Text | `Select and Type.exe` | [Walkthrough](select-and-type/assets/illustration.svg) |
| <img src="panning-hand/assets/icon.png" width="28" alt=""> | [Panning Hand](panning-hand/README.md) | **OneNote Ribbon** · Draw → Panning Hand | `Panning Hand.exe` | [Walkthrough](panning-hand/assets/illustration.svg) |
| <img src="insert-space/assets/icon.png" width="28" alt=""> | [Insert Space](insert-space/README.md) | **OneNote Ribbon** · Draw → Insert Space | `Insert Space.exe` | [Walkthrough](insert-space/assets/illustration.svg) |
| <img src="zoom-100/assets/icon.png" width="28" alt=""> | [Zoom 100](zoom-100/README.md) | **OneNote Ribbon** · View → Zoom → 100% | `Zoom 100.exe` | [Walkthrough](zoom-100/assets/illustration.svg) |
| <img src="text-pen/assets/icon.png" width="28" alt=""> | [Text Pen](text-pen/README.md) | **OneNote Ribbon** · Draw → Text Pen | `Text Pen.exe` | [Walkthrough](text-pen/assets/illustration.svg) |
| <img src="laser-pointer/assets/icon.png" width="28" alt=""> | [Laser Pointer](laser-pointer/README.md) | **OneNote Ribbon** · Draw → Laser Pointer | `Laser Pointer.exe` | [Walkthrough](laser-pointer/assets/illustration.svg) |
| <img src="tablet-doctor/assets/icon.png" width="28" alt=""> | [Tablet Doctor](tablet-doctor/README.md) | **Custom UI** · Install & OneNote ribbon diagnostic app | `Tablet Doctor.exe` | [Rendered window](tablet-doctor/assets/rendered-view.png) |

## Shared architecture

- **`_core/` modules:** [`ToolRunner.cs`](_core/ToolRunner.cs), [`OneNoteSession.cs`](_core/OneNoteSession.cs), [`OneNoteWindow.cs`](_core/OneNoteWindow.cs), [`OneNoteRibbon.cs`](_core/OneNoteRibbon.cs), [`OneNoteGallery.cs`](_core/OneNoteGallery.cs), [`OneNoteSelection.cs`](_core/OneNoteSelection.cs), and [`PenPair.cs`](_core/PenPair.cs).
- **Suite manifest:** [`suite.json`](suite.json) (`1.1.0`).
- **Per-window state:** `Eraser` and `Pen/Eraser` track the last active editable slot per `ONENOTE.EXE` window via `%TEMP%\HuionOneNote-<pid>-<startTicks>-<frameHwnd>-LastPen.txt`.
- **Foreground safety:** All 18 action launchers verify `ONENOTE.EXE` is the active foreground window before touching UI Automation and restore focus to `OneNote::DocumentCanvas` afterward.
