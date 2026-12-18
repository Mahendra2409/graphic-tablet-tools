# OneNote Tools Suite (`v1.1.0`)

[Repository Home](../../README.md) · [Docs Index](../../docs/README.md) · [Install Suite](../../docs/installation.md) · [Build & Release](../../docs/development.md)

Each tool folder contains a `tool.json` manifest, an independent C# entry point (`src/`), an illustrated guide (`README.md`), a `CHANGELOG.md`, and a `920 × 286` `assets/illustration.svg`. During compilation, [`scripts/build.ps1`](../../scripts/build.ps1) bundles the required [`_core/`](_core) modules directly into each `.exe` so every launcher runs standalone without external DLLs.

## Suite contents

| Category | Tools | Installed EXEs |
|---|---|---|
| **Pens & Erasers** | [Pen Slots](pen-slots/README.md), [Pen Menu](pen-menu/README.md), [Switch Pens](switch-pens/README.md), [Eraser](eraser/README.md), [Pen/Eraser](pen-eraser/README.md) | `Slots\Slot 01.exe`–`07.exe`, `Pen Menu.exe`, `Switch Pens.exe` (`+ Pair.txt`), `Eraser.exe`, `Pen-Eraser.exe` |
| **Canvas, Selection & View** | [Lasso Select](lasso-select/README.md), [Select and Type](select-and-type/README.md), [Panning Hand](panning-hand/README.md), [Insert Space](insert-space/README.md), [Zoom 100](zoom-100/README.md) | `Lasso Select.exe`, `Select and Type.exe`, `Panning Hand.exe`, `Insert Space.exe`, `Zoom 100.exe` |
| **Built-in Ink Modes** | [Text Pen](text-pen/README.md), [Laser Pointer](laser-pointer/README.md) | `Text Pen.exe`, `Laser Pointer.exe` |
| **Diagnostics** | [Tablet Doctor](tablet-doctor/README.md) | `Tablet Doctor.exe` |

## Shared architecture

- **`_core/` modules:** [`ToolRunner.cs`](_core/ToolRunner.cs), [`OneNoteSession.cs`](_core/OneNoteSession.cs), [`OneNoteWindow.cs`](_core/OneNoteWindow.cs), [`OneNoteRibbon.cs`](_core/OneNoteRibbon.cs), [`OneNoteGallery.cs`](_core/OneNoteGallery.cs), [`OneNoteSelection.cs`](_core/OneNoteSelection.cs), and [`PenPair.cs`](_core/PenPair.cs).
- **Suite manifest:** [`suite.json`](suite.json) (`1.1.0`).
- **Per-window state:** `Eraser` and `Pen/Eraser` track the last active editable slot per `ONENOTE.EXE` window via `%TEMP%\HuionOneNote-<pid>-<startTicks>-<frameHwnd>-LastPen.txt`.
- **Foreground safety:** All 18 action launchers verify `ONENOTE.EXE` is the active foreground window before touching UI Automation and restore focus to `OneNote::DocumentCanvas` afterward.
