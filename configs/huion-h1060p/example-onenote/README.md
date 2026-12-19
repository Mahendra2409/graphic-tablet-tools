# <img src="../../../docs/assets/icon-onenote.png" width="32" align="absmiddle" alt=""> Huion H1060P Starter Layout for OneNote (Example)

[Docs Index](../../../docs/README.md) · [Huion Setup](../../../docs/tablet-setup.md) · [OneNote Tool Catalog](../../../README.md#onenote-tool-catalog)

![Suggested controls for OneNote on the Huion Inspiroy H1060P](tablet.svg)

This reference layout maps all **36 H1060P controls** (`K1–K12`, `S1–S16`, `P1–P2`, `Q1–Q6`) inside HuionTablet's **`ONENOTE.EXE` profile** for **Microsoft OneNote Desktop**.

> **Suggestion only — no `.cfg` bundled:** Every position in this layout is marked `suggested` (`keymap.json`) and reflects an example arrangement, not verified hardware captures. Assign bindings manually in HuionTablet, and keep personal `.cfg` exports private.

## Visual legend

- **Blue outline (`#0099ff`):** OneNote suite launcher `.exe` configured via **Run Program** (empty arguments).
- **Gray outline (`#444444`):** Standard OneNote/Windows keyboard shortcut (**Keyboard Key**), driver overlay (**Quick Menu** / **Right click**), or unassigned (`-`).

## Quick setup

1. [Install the OneNote suite](../../../docs/installation.md) into `C:\GraphicTabletTools\OneNote` and [export your current Huion `.cfg`](../../../docs/tablet-setup.md#1-back-up-your-profile).
2. In HuionTablet, choose the H1060P and select the **`ONENOTE.EXE`** profile.
3. Under **Pen Tablet → Press Key**, enable Press Keys (`K1–K12`) and Soft Keys (`S1–S16`), then bind each control from the table below:
   - **Run Program:** Browse to the target `.exe` under `C:\GraphicTabletTools\OneNote\` and leave arguments empty.
   - **Keyboard Key:** Enter standard shortcuts (`Ctrl+Z`, `Ctrl+Y`, `Ctrl+C`, `Ctrl+V`).
4. Under **Digital Pen**, assign **Quick Menu** (`P1`) and **Right click** (`P2`), then configure the six Quick Menu tiles (`Q1–Q6`).
5. Test every binding on a blank editable page in desktop OneNote.

## Suggested 36-control mapping

### Physical press keys (`K1–K12`)

| Key | Icon | Action | Source Type | Target / Shortcut |
|---|---|---|---|---|
| `K1` | <img src="../../../docs/assets/icon-undo.png" width="28" alt=""> | Undo | OneNote Shortcut (`Keyboard Key`) | `Ctrl+Z` |
| `K2` | <img src="../../../docs/assets/icon-redo.png" width="28" alt=""> | Redo | OneNote Shortcut (`Keyboard Key`) | `Ctrl+Y` |
| `K3` | <img src="../../../tools/onenote/pen-menu/assets/icon.png" width="28" alt=""> | [Pen Menu](../../../tools/onenote/pen-menu/README.md) | OneNote Suite (`Run Program`) | `Pen Menu.exe` |
| `K4` | <img src="../../../tools/onenote/pen-eraser/assets/icon.png" width="28" alt=""> | [Pen/Eraser](../../../tools/onenote/pen-eraser/README.md) | OneNote Suite (`Run Program`) | `Pen-Eraser.exe` |
| `K5` | <img src="../../../tools/onenote/lasso-select/assets/icon.png" width="28" alt=""> | [Lasso Select](../../../tools/onenote/lasso-select/README.md) | OneNote Suite (`Run Program`) | `Lasso Select.exe` |
| `K6` | <img src="../../../tools/onenote/panning-hand/assets/icon.png" width="28" alt=""> | [Panning Hand](../../../tools/onenote/panning-hand/README.md) | OneNote Suite (`Run Program`) | `Panning Hand.exe` |
| `K7` | <img src="../../../tools/onenote/switch-pens/assets/icon.png" width="28" alt=""> | [Switch Pens](../../../tools/onenote/switch-pens/README.md) | OneNote Suite (`Run Program`) | `Switch Pens.exe` |
| `K8` | <img src="../../../tools/onenote/eraser/assets/icon.png" width="28" alt=""> | [Eraser](../../../tools/onenote/eraser/README.md) | OneNote Suite (`Run Program`) | `Eraser.exe` |
| `K9` | <img src="../../../tools/onenote/select-and-type/assets/icon.png" width="28" alt=""> | [Select and Type](../../../tools/onenote/select-and-type/README.md) | OneNote Suite (`Run Program`) | `Select and Type.exe` |
| `K10` | <img src="../../../tools/onenote/zoom-100/assets/icon.png" width="28" alt=""> | [Zoom 100](../../../tools/onenote/zoom-100/README.md) | OneNote Suite (`Run Program`) | `Zoom 100.exe` |
| `K11` | <img src="../../../docs/assets/icon-copy.png" width="28" alt=""> | Copy | OneNote Shortcut (`Keyboard Key`) | `Ctrl+C` |
| `K12` | <img src="../../../docs/assets/icon-paste.png" width="28" alt=""> | Paste | OneNote Shortcut (`Keyboard Key`) | `Ctrl+V` |

### Soft keys (`S1–S16`)

| Keys | Icon | Action | Source Type | Target |
|---|---|---|---|---|
| `S1`–`S7` | <img src="../../../tools/onenote/pen-slots/assets/icon.png" width="28" alt=""> | [Pen Slots](../../../tools/onenote/pen-slots/README.md) 1–7 | OneNote Suite (`Run Program`) | `Slots\Slot 01.exe` through `Slots\Slot 07.exe` |
| `S8`–`S16` | — | Unassigned (`-`) | — | — |

### Stylus barrel buttons (`P1–P2`) & Huion Quick Menu (`Q1–Q6`)

| Control | Icon | Action | Source Type | Target |
|---|---|---|---|---|
| `P1` *(upper)* | <img src="../../../docs/assets/icon-quick-menu.png" width="28" alt=""> | Quick Menu | Huion Driver Feature | Opens Huion's 6-tile Quick Menu (`Q1–Q6`) |
| `P2` *(near nib)* | <img src="../../../docs/assets/icon-right-click.png" width="28" alt=""> | Right click | Huion Driver Feature | Standard right-click |
| `Q1` | <img src="../../../tools/onenote/laser-pointer/assets/icon.png" width="28" alt=""> | [Laser Pointer](../../../tools/onenote/laser-pointer/README.md) | OneNote Suite (`Run Program`) | `Laser Pointer.exe` |
| `Q2` | <img src="../../../tools/onenote/text-pen/assets/icon.png" width="28" alt=""> | [Text Pen](../../../tools/onenote/text-pen/README.md) | OneNote Suite (`Run Program`) | `Text Pen.exe` |
| `Q3` | <img src="../../../tools/onenote/insert-space/assets/icon.png" width="28" alt=""> | [Insert Space](../../../tools/onenote/insert-space/README.md) | OneNote Suite (`Run Program`) | `Insert Space.exe` |
| `Q4` | <img src="../../../tools/onenote/lasso-select/assets/icon.png" width="28" alt=""> | [Lasso Select](../../../tools/onenote/lasso-select/README.md) | OneNote Suite (`Run Program`) | `Lasso Select.exe` |
| `Q5` | <img src="../../../tools/onenote/panning-hand/assets/icon.png" width="28" alt=""> | [Panning Hand](../../../tools/onenote/panning-hand/README.md) | OneNote Suite (`Run Program`) | `Panning Hand.exe` |
| `Q6` | <img src="../../../tools/onenote/zoom-100/assets/icon.png" width="28" alt=""> | [Zoom 100](../../../tools/onenote/zoom-100/README.md) | OneNote Suite (`Run Program`) | `Zoom 100.exe` |

> **Note:** Huion's **Quick Menu** (`P1` → `Q1–Q6`) is a driver overlay; **Pen Menu** (`K3` → `Pen Menu.exe`) is this suite's custom 6-slot radial hover wheel for OneNote pens ([see rendered wheel](../../../tools/onenote/pen-menu/README.md#rendered-wheel-view)).

## Regenerating the diagram

`tablet.svg` is generated from [profile metadata](profile.json), [key bindings](keymap.json), and the [H1060P geometry layout](../../_layouts/huion-h1060p.json). After editing any JSON file, run from the repository root:

```powershell
.\scripts\render-tablet.ps1
.\scripts\validate-manifests.ps1
```
