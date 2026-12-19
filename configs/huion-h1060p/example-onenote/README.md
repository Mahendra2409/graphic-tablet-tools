# Huion H1060P · OneNote starter layout

**Manual example.** All 36 positions in the [keymap](keymap.json) are suggestions. None are marked as verified on hardware. The [profile](profile.json) has no importable `.cfg` backup.

![Example H1060P layout with press keys, soft keys, pen buttons and Quick Menu tiles](tablet.svg)

The [keymap](keymap.json) uses the current source build. For S1–S7, [install the current build](../../../docs/installation.md#from-source) before assigning the new paths. [Check the path for each position](../../../docs/pen-slots.md).

## Try one key first

1. [Install the suite](../../../docs/installation.md) and [export your current settings](../../../docs/huion.md#back-up-your-settings).
2. In HuionTablet, choose the H1060P and `ONENOTE.EXE` profile. Enable soft keys. [Assign S1](../../../docs/huion.md#assign-a-button) to `C:\GraphicTabletTools\OneNote\Slots\Pen Slot 01.exe`.
3. Open **Draw** in desktop OneNote, select the eraser and press S1. The first editable pen or highlighter should become active.

## Suggested assignments

For blue outlines, choose **Run Program**, browse under `C:\GraphicTabletTools\OneNote` and leave arguments blank. Use **Keyboard Key** for shortcuts. Configure the pen buttons under **Digital Pen**.

### Physical press keys (`K1–K12`)

| Key | Icon | Action | Driver setting | Target / Shortcut |
|---|---|---|---|---|
| `K1` | <img src="../../../docs/assets/icon-undo.png" width="28" alt=""> | Undo | Keyboard Key | `Ctrl+Z` |
| `K2` | <img src="../../../docs/assets/icon-redo.png" width="28" alt=""> | Redo | Keyboard Key | `Ctrl+Y` |
| `K3` | <img src="../../../tools/onenote/pen-menu/assets/icon.png" width="28" alt=""> | [Radial Pen Menu](../../../tools/onenote/pen-menu/README.md) | Run Program | `Pen Menu.exe` |
| `K4` | <img src="../../../tools/onenote/pen-eraser/assets/icon.png" width="28" alt=""> | [Pen ↔ Eraser](../../../tools/onenote/pen-eraser/README.md) | Run Program | `Pen-Eraser.exe` |
| `K5` | <img src="../../../tools/onenote/lasso-select/assets/icon.png" width="28" alt=""> | [Lasso Select](../../../tools/onenote/lasso-select/README.md) | Run Program | `Lasso Select.exe` |
| `K6` | <img src="../../../tools/onenote/panning-hand/assets/icon.png" width="28" alt=""> | [Panning Hand](../../../tools/onenote/panning-hand/README.md) | Run Program | `Panning Hand.exe` |
| `K7` | <img src="../../../tools/onenote/switch-pens/assets/icon.png" width="28" alt=""> | [Switch Between Two Pens](../../../tools/onenote/switch-pens/README.md) | Run Program | `Switch Pens.exe` |
| `K8` | <img src="../../../tools/onenote/eraser/assets/icon.png" width="28" alt=""> | [Eraser](../../../tools/onenote/eraser/README.md) | Run Program | `Eraser.exe` |
| `K9` | <img src="../../../tools/onenote/select-and-type/assets/icon.png" width="28" alt=""> | [Select and Type](../../../tools/onenote/select-and-type/README.md) | Run Program | `Select and Type.exe` |
| `K10` | <img src="../../../tools/onenote/zoom-100/assets/icon.png" width="28" alt=""> | [Reset Zoom to 100%](../../../tools/onenote/zoom-100/README.md) | Run Program | `Zoom 100.exe` |
| `K11` | <img src="../../../docs/assets/icon-copy.png" width="28" alt=""> | Copy | Keyboard Key | `Ctrl+C` |
| `K12` | <img src="../../../docs/assets/icon-paste.png" width="28" alt=""> | Paste | Keyboard Key | `Ctrl+V` |

### Soft keys (`S1–S16`)

| Keys | Icon | Action | Driver setting | Target |
|---|---|---|---|---|
| `S1`–`S7` | <img src="../../../tools/onenote/pen-slots/assets/icon.png" width="28" alt=""> | [Pen Slots](../../../tools/onenote/pen-slots/README.md) 1–7 | Run Program | `Slots\Pen Slot 01.exe` through `Slots\Pen Slot 07.exe` |
| `S8`–`S16` | — | Unassigned (`-`) | — | — |

### Pen buttons and Quick Menu

| Control | Icon | Action | Driver setting | Target |
|---|---|---|---|---|
| `P1` *(upper)* | <img src="../../../docs/assets/icon-quick-menu.png" width="28" alt=""> | Quick Menu | Driver | Opens Huion's 6-tile Quick Menu (`Q1–Q6`) |
| `P2` *(near nib)* | <img src="../../../docs/assets/icon-right-click.png" width="28" alt=""> | Right click | Driver | Standard right-click |
| `Q1` | <img src="../../../tools/onenote/laser-pointer/assets/icon.png" width="28" alt=""> | [Laser Pointer](../../../tools/onenote/laser-pointer/README.md) | Run Program | `Laser Pointer.exe` |
| `Q2` | <img src="../../../tools/onenote/text-pen/assets/icon.png" width="28" alt=""> | [Text Pen](../../../tools/onenote/text-pen/README.md) | Run Program | `Text Pen.exe` |
| `Q3` | <img src="../../../tools/onenote/insert-space/assets/icon.png" width="28" alt=""> | [Insert Space](../../../tools/onenote/insert-space/README.md) | Run Program | `Insert Space.exe` |
| `Q4` | <img src="../../../tools/onenote/lasso-select/assets/icon.png" width="28" alt=""> | [Lasso Select](../../../tools/onenote/lasso-select/README.md) | Run Program | `Lasso Select.exe` |
| `Q5` | <img src="../../../tools/onenote/panning-hand/assets/icon.png" width="28" alt=""> | [Panning Hand](../../../tools/onenote/panning-hand/README.md) | Run Program | `Panning Hand.exe` |
| `Q6` | <img src="../../../tools/onenote/zoom-100/assets/icon.png" width="28" alt=""> | [Reset Zoom to 100%](../../../tools/onenote/zoom-100/README.md) | Run Program | `Zoom 100.exe` |

**Quick Menu** opens the six driver tiles Q1–Q6. **[Radial Pen Menu](../../../tools/onenote/pen-menu/README.md)** opens the OneNote pen wheel. Test each assignment before exporting a new backup.

## Maintain the diagram

The [layout](../../_layouts/huion-h1060p.json) defines geometry. The profile and keymap define labels and assignments. Run `.\scripts\render-tablet.ps1` from the repository root after editing the JSON.
