# Graphic Tablet Tools

Assign OneNote shortcuts to your graphics tablet buttons. Switch pens, erase ink or move the page without reaching for the ribbon.

**[Download Windows Setup v1.2.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0-setup.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0-setup.exe.sha256)　|　[Suite ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0.zip) · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0.zip.sha256)　|　[Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-suite%40v1.2.0)

[Quick start](#quick-start) · [Example button layout](#example-button-layout) · [Available shortcuts](#available-shortcuts) · [Tablet setup](#tablet-setup) · [Troubleshooting](docs/troubleshooting.md)

[![A tablet button runs Pen Slot 02.exe to select the second editable pen on OneNote’s Draw tab.](docs/assets/onenote/button.svg)](#quick-start)

> **Pen Slot update** · The new filenames below require the [current build](docs/installation.md#from-source). The published v1.2.0 downloads predate this change. [Upgrade a driver profile](docs/migration.md#pen-slot-filenames).

## Compatibility

- **Any tablet brand** with a Windows driver that can run an `.exe` while OneNote stays in front.
- **OneNote desktop for Windows** (`ONENOTE.EXE`) with English controls. The web app and OneNote for Windows 10 are unsupported.
- **.NET Framework 4.5 or later** for the full suite.

## Quick start

Set up one button to select the second pen on OneNote’s **Draw** tab. You can use any programmable tablet or stylus button.

1. **Install the current build.** Follow [the installation steps](docs/installation.md#from-source). The default folder is `C:\GraphicTabletTools\OneNote`.
2. **Check your pens.** Open a blank OneNote page and select **Draw**. Count editable pens and highlighters from the left. Skip Eraser, Text Pen and Laser Pointer. Add a second pen if you only have one.
3. **Assign a button.** Open your tablet driver. Choose the `ONENOTE.EXE` profile if available, select a button and choose the action that launches a program. Browse to `C:\GraphicTabletTools\OneNote\Slots\Pen Slot 02.exe`, leave arguments blank and save.
4. **Test in OneNote.** Select **Eraser** on the blank page. Press the assigned button. OneNote should highlight the second editable pen or highlighter. Draw a short stroke to check it.

A **Pen Slot** is a position in OneNote. If you move a different pen into that position, the button selects the new pen. [See all seven positions](docs/pen-slots.md) · [Fix an unresponsive button](docs/troubleshooting.md#a-button-does-nothing)

## Example button layout

This [H1060P layout](configs/huion-h1060p/example-onenote/README.md) shows one way to assign shortcuts. On another tablet, choose whichever buttons are easiest to reach. The assignments are suggestions for manual setup.

[![Suggested tablet layout with 12 physical keys, 16 soft keys, two stylus buttons and six menu tiles.](configs/huion-h1060p/example-onenote/tablet.svg)](configs/huion-h1060p/example-onenote/README.md)

| Button in the diagram | Driver action | What happens in OneNote |
|---|---|---|
| K1 | Send `Ctrl+Z` | Undo the last edit. |
| K3 | Run `Pen Menu.exe` | Hover over the wheel to choose one of the first six pens. |
| K4 | Run `Pen-Eraser.exe` | Press once to erase and again to return to your pen. |
| K5 | Run `Lasso Select.exe` | Draw a loop around ink to select it. |
| K6 | Run `Panning Hand.exe` | Drag to move the page without adding ink. |
| S2 | Run the Pen Slot 02 file shown above | Select the second editable pen or highlighter. |

**K** marks physical keys, **S** marks soft keys, **P** marks pen buttons and **Q** marks menu tiles. [View all 36 positions](configs/huion-h1060p/example-onenote/README.md#suggested-assignments) · [Set up another tablet](docs/tablet-setup.md)

<a id="tool-catalog"></a>

## Available shortcuts

[![Seven Draw commands, Reset Zoom on View, four pen shortcuts and the Tablet Doctor utility. Open the illustrated guides.](docs/assets/onenote/catalog.svg)](tools/onenote/README.md#illustrated-guides)

Choose a shortcut for instructions and checksums, or [find it on the OneNote toolbar map](tools/onenote/README.md#onenote-toolbar-map). Each shortcut runs once and exits. A launcher is the `.exe` you assign to a button. **Pen Slots** includes seven, bringing the total to 18 launchers for 12 shortcuts.

The **Installed file** column lists the current build. Published Pen Slots and Tablet Doctor downloads use the previous file layout. Use [the current build](docs/installation.md#from-source) for both.

Files are under `C:\GraphicTabletTools\OneNote` by default. [Check standalone EXE filenames](docs/installation.md#standalone-exe) before assigning them.

### <img src="docs/assets/icon-pens.png" width="26" alt=""> Pens and erasers

| Shortcut | What it does | Installed file | Published download |
|---|---|---|---|
| <img src="tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> [Pen Slots](tools/onenote/pen-slots/README.md) | Select a pen or highlighter by its position on the Draw tab. | `Slots\Pen Slot 01.exe` through `Slots\Pen Slot 07.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip) |
| <img src="tools/onenote/pen-menu/assets/icon.png" width="24" alt=""> [Radial Pen Menu](tools/onenote/pen-menu/README.md) | Hover over a wheel to choose from the first six Pen Slots. | `Pen Menu.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe) |
| <img src="tools/onenote/switch-pens/assets/icon.png" width="24" alt=""> [Switch Between Two Pens](tools/onenote/switch-pens/README.md) | Alternate between two Pen Slots with one button. | `Switch Pens.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip) |
| <img src="tools/onenote/eraser/assets/icon.png" width="24" alt=""> [Eraser](tools/onenote/eraser/README.md) | Select the eraser and keep it active on repeated presses. | `Eraser.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe) |
| <img src="tools/onenote/pen-eraser/assets/icon.png" width="24" alt=""> [Pen ↔ Eraser](tools/onenote/pen-eraser/README.md) | Press once to erase and again to return to your pen. | `Pen-Eraser.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe) |

### <img src="docs/assets/icon-canvas.png" width="26" alt=""> Selection and editing

| Shortcut | What it does | Installed file | Published download |
|---|---|---|---|
| <img src="tools/onenote/lasso-select/assets/icon.png" width="24" alt=""> [Lasso Select](tools/onenote/lasso-select/README.md) | Draw a loop around the ink you want to select. | `Lasso Select.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe) |
| <img src="tools/onenote/select-and-type/assets/icon.png" width="24" alt=""> [Select and Type](tools/onenote/select-and-type/README.md) | Stop drawing so you can select objects or type. | `Select and Type.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe) |
| <img src="tools/onenote/insert-space/assets/icon.png" width="24" alt=""> [Insert Space](tools/onenote/insert-space/README.md) | Drag to add or remove space between notes. | `Insert Space.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe) |

### <img src="tools/onenote/zoom-100/assets/icon.png" width="26" alt=""> Navigation and zoom

| Shortcut | What it does | Installed file | Published download |
|---|---|---|---|
| <img src="tools/onenote/panning-hand/assets/icon.png" width="24" alt=""> [Panning Hand](tools/onenote/panning-hand/README.md) | Drag the page without drawing on it. | `Panning Hand.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe) |
| <img src="tools/onenote/zoom-100/assets/icon.png" width="24" alt=""> [Reset Zoom to 100%](tools/onenote/zoom-100/README.md) | Return the current page to 100% zoom. | `Zoom 100.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe) |

### <img src="docs/assets/icon-modes.png" width="26" alt=""> Special ink tools

| Shortcut | What it does | Installed file | Published download |
|---|---|---|---|
| <img src="tools/onenote/text-pen/assets/icon.png" width="24" alt=""> [Text Pen](tools/onenote/text-pen/README.md) | Write by hand and let OneNote convert your writing to text. | `Text Pen.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe) |
| <img src="tools/onenote/laser-pointer/assets/icon.png" width="24" alt=""> [Laser Pointer](tools/onenote/laser-pointer/README.md) | Point or draw temporary marks that fade. | `Laser Pointer.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe) |

## <img src="docs/assets/icon-doctor.png" width="26" alt=""> Utilities

Open Tablet Doctor from File Explorer. Its driver check detects Huion processes only. [Read the results](tools/onenote/tablet-doctor/README.md#read-the-results) if you use another brand.

| Utility | What it does | Installed file | Published download |
|---|---|---|---|
| <img src="tools/onenote/tablet-doctor/assets/icon.png" width="24" alt=""> [Tablet Doctor](tools/onenote/tablet-doctor/README.md) | Check installed files, pen settings and visible OneNote controls. | `Tablet Doctor.exe` | [ZIP v1.0.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe) |

<a id="huion-inspiroy-h1060p"></a>

## Tablet setup

[Assign any compatible button](docs/tablet-setup.md) · [Move existing shortcuts](docs/migration.md) · [Driver examples](docs/tablet-setup.md#driver-examples)

<a id="tool-previews"></a>

## Documentation

[OneNote screenshots and demos](tools/onenote/README.md) · [Install or update](docs/installation.md) · [Troubleshooting](docs/troubleshooting.md) · [All guides](docs/README.md) · [Contributing](CONTRIBUTING.md)
