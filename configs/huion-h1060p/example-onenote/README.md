# Huion H1060P Starter Layout (Example)

[Docs Index](../../../docs/README.md) · [Huion Setup](../../../docs/tablet-setup.md) · [Tool Catalog](../../../README.md#tool-catalog)

![Suggested controls for OneNote on the Huion Inspiroy H1060P](tablet.svg)

This reference layout maps all **36 H1060P controls** (`K1–K12`, `S1–S16`, `P1–P2`, `Q1–Q6`) for OneNote.

> **Suggestion only — no `.cfg` bundled:** Every position in this layout is marked `suggested` (`keymap.json`) and reflects an example arrangement, not verified hardware captures. Assign bindings manually in HuionTablet, and keep personal `.cfg` exports private.

## Visual legend

- **Blue outline (`#0099ff`):** Suite launcher `.exe` configured via **Run Program** (empty arguments).
- **Gray outline (`#444444`):** Driver shortcut (**Keyboard Key**), driver menu (**Quick Menu** / **Right click**), or unassigned (`-`).

## Quick setup

1. [Install the suite](../../../docs/installation.md) into `C:\GraphicTabletTools\OneNote` and [export your current Huion `.cfg`](../../../docs/tablet-setup.md#1-back-up-your-profile).
2. In HuionTablet, choose the H1060P and select the `ONENOTE.EXE` profile.
3. Under **Pen Tablet → Press Key**, enable Press Keys (`K1–K12`) and Soft Keys (`S1–S16`), then bind each control from the table below:
   - **Run Program:** Browse to the target `.exe` under `C:\GraphicTabletTools\OneNote\` and leave arguments empty.
   - **Keyboard Key:** Enter standard shortcuts (`Ctrl+Z`, `Ctrl+Y`, `Ctrl+C`, `Ctrl+V`).
4. Under **Digital Pen**, assign **Quick Menu** (`P1`) and **Right click** (`P2`), then configure the six Quick Menu tiles (`Q1–Q6`).
5. Test every binding on a blank editable page in desktop OneNote.

## Suggested 36-control mapping

### Physical press keys (`K1–K12`)

| Key | Action | Type | Target / Shortcut |
|---|---|---|---|
| `K1` | Undo | Keyboard Key | `Ctrl+Z` |
| `K2` | Redo | Keyboard Key | `Ctrl+Y` |
| `K3` | [Pen Menu](../../../tools/onenote/pen-menu/README.md) | Run Program | `Pen Menu.exe` |
| `K4` | [Pen/Eraser](../../../tools/onenote/pen-eraser/README.md) | Run Program | `Pen-Eraser.exe` |
| `K5` | [Lasso Select](../../../tools/onenote/lasso-select/README.md) | Run Program | `Lasso Select.exe` |
| `K6` | [Panning Hand](../../../tools/onenote/panning-hand/README.md) | Run Program | `Panning Hand.exe` |
| `K7` | [Switch Pens](../../../tools/onenote/switch-pens/README.md) | Run Program | `Switch Pens.exe` |
| `K8` | [Eraser](../../../tools/onenote/eraser/README.md) | Run Program | `Eraser.exe` |
| `K9` | [Select and Type](../../../tools/onenote/select-and-type/README.md) | Run Program | `Select and Type.exe` |
| `K10` | [Zoom 100](../../../tools/onenote/zoom-100/README.md) | Run Program | `Zoom 100.exe` |
| `K11` | Copy | Keyboard Key | `Ctrl+C` |
| `K12` | Paste | Keyboard Key | `Ctrl+V` |

### Soft keys (`S1–S16`)

| Keys | Action | Type | Target |
|---|---|---|---|
| `S1`–`S7` | [Pen Slots](../../../tools/onenote/pen-slots/README.md) 1–7 | Run Program | `Slots\Slot 01.exe` through `Slots\Slot 07.exe` |
| `S8`–`S16` | Unassigned (`-`) | — | — |

### Stylus barrel buttons (`P1–P2`) & Huion Quick Menu (`Q1–Q6`)

| Control | Action | Type | Target |
|---|---|---|---|
| `P1` *(upper)* | Quick Menu | Driver feature | Opens Huion's 6-tile Quick Menu (`Q1–Q6`) |
| `P2` *(near nib)* | Right click | Driver feature | Standard right-click |
| `Q1` | [Laser Pointer](../../../tools/onenote/laser-pointer/README.md) | Run Program | `Laser Pointer.exe` |
| `Q2` | [Text Pen](../../../tools/onenote/text-pen/README.md) | Run Program | `Text Pen.exe` |
| `Q3` | [Insert Space](../../../tools/onenote/insert-space/README.md) | Run Program | `Insert Space.exe` |
| `Q4` | [Lasso Select](../../../tools/onenote/lasso-select/README.md) | Run Program | `Lasso Select.exe` |
| `Q5` | [Panning Hand](../../../tools/onenote/panning-hand/README.md) | Run Program | `Panning Hand.exe` |
| `Q6` | [Zoom 100](../../../tools/onenote/zoom-100/README.md) | Run Program | `Zoom 100.exe` |

> **Note:** Huion's **Quick Menu** (`P1` → `Q1–Q6`) is a driver overlay; **Pen Menu** (`K3` → `Pen Menu.exe`) is this suite's 6-slot radial hover wheel.

## Regenerating the diagram

`tablet.svg` is generated from [profile metadata](profile.json), [key bindings](keymap.json), and the [H1060P geometry layout](../../_layouts/huion-h1060p.json). After editing any JSON file, run from the repository root:

```powershell
.\scripts\render-tablet.ps1
.\scripts\validate-manifests.ps1
```
