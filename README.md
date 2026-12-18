# Graphic Tablet Tools

Assign OneNote actions to tablet buttons on Windows. Each launcher runs once and exits. The suite contains 12 OneNote actions with 18 standalone launchers, plus [Tablet Doctor](tools/onenote/tablet-doctor/README.md) for diagnostics. Eleven launchers sit directly in `C:\GraphicTabletTools\OneNote`. The seven numbered slots sit in `C:\GraphicTabletTools\OneNote\Slots`.

[Installation](docs/installation.md) · [Huion setup](docs/tablet-setup.md) · [Migrate existing shortcuts](docs/migration.md) · [Troubleshooting](docs/troubleshooting.md)

## Get the suite

**[Download Windows Setup v1.2.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0-setup.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0-setup.exe.sha256) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-suite%40v1.2.0)

Choose `onenote-suite-v1.2.0-setup.exe` for all 13 tools. Verify the checksum, double-click Setup and select **Install**. Keep the default folder to preserve existing tablet button assignments. No PowerShell script is required. The files are unsigned.

For a manual installation, download [onenote-suite-v1.2.0.zip](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0.zip) and its [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0.zip.sha256). Keep the `Slots` folder intact.

To build from source instead, run these commands from the repository root in PowerShell on Windows with .NET Framework 4.x and the 64-bit Framework compiler installed.

```powershell
.\scripts\build.ps1 -App onenote -All
.\scripts\install.ps1 -App onenote -All
```

1. Open the Windows desktop version of OneNote with English controls. On **Draw**, make sure you have at least one editable pen.
2. In HuionTablet choose the **ONENOTE.EXE** profile, then **Pen Tablet → Press Key → Run Program**.
3. Browse to `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe`. Leave arguments empty.
4. Return to OneNote and press the key. The first editable Draw tool should become active. Launching from File Explorer normally exits without changing anything.

## Where files go

| Location | Purpose |
|---|---|
| `C:\GraphicTabletTools\OneNote` | Installed launchers and `Pair.txt`. Assign the EXEs here in HuionTablet. |
| `C:\GraphicTabletTools\OneNote\Slots` | Numbered launchers for positions 01 through 07. |
| [configs](configs) | Example layout for manual setup. HuionTablet imports a binary `.cfg` driver export. |
| [tools](tools), [scripts](scripts), [tests](tests) | C# sources, build and install commands, and checks. |
| `dist\OneNote`, `dist\packages` | Temporary builds and downloadable packages. Rebuilding can replace these files. |

Release ZIPs include `Install.ps1`. [Install or update](docs/installation.md) to keep the same bindings. The installer leaves existing `Pair.txt` settings intact.

## Tool catalog

Choose **ZIP** for the installer or **EXE** for a standalone program. Pen Slots needs seven launchers and Switch Pens includes `Pair.txt`, so both ship as ZIPs only. Open a tool name for setup instructions or **Details** for release notes and SHA-256 checksums.

| Tool | Action | Version | Source | Download |
|---|---|---|---|---|
| [Pen Slots](tools/onenote/pen-slots/README.md) | Select an editable Draw tool by its current position. | 1.0.0 | [C#](tools/onenote/pen-slots/src/PenSlot.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-slots%40v1.0.0) |
| [Pen Menu](tools/onenote/pen-menu/README.md) | Choose one of the first six editable tools by hovering over a wheel. | 1.0.0 | [C#](tools/onenote/pen-menu/src/PenMenu.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-menu%40v1.0.0) |
| [Eraser](tools/onenote/eraser/README.md) | Select the current eraser and keep it selected on repeated presses. | 1.0.0 | [C#](tools/onenote/eraser/src/Eraser.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-eraser%40v1.0.0) |
| [Pen/Eraser](tools/onenote/pen-eraser/README.md) | Alternate between the eraser and the last editable pen slot. | 1.0.0 | [C#](tools/onenote/pen-eraser/src/PenEraser.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-eraser%40v1.0.0) |
| [Switch Pens](tools/onenote/switch-pens/README.md) | Alternate between two slots configured in Pair.txt. | 1.0.0 | [C#](tools/onenote/switch-pens/src/SwitchPens.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-switch-pens%40v1.0.0) |
| [Lasso Select](tools/onenote/lasso-select/README.md) | Activate Lasso Select to draw a boundary around ink. | 1.0.0 | [C#](tools/onenote/lasso-select/src/LassoSelect.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-lasso-select%40v1.0.0) |
| [Select and Type](tools/onenote/select-and-type/README.md) | Switch from drawing to selecting objects or typing text. | 1.0.0 | [C#](tools/onenote/select-and-type/src/SelectAndType.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-select-and-type%40v1.0.0) |
| [Panning Hand](tools/onenote/panning-hand/README.md) | Activate the hand tool to drag the page without drawing. | 1.0.0 | [C#](tools/onenote/panning-hand/src/PanningHand.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-panning-hand%40v1.0.0) |
| [Text Pen](tools/onenote/text-pen/README.md) | Select the built-in Text Pen for handwriting that converts to text. | 1.0.0 | [C#](tools/onenote/text-pen/src/TextPen.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-text-pen%40v1.0.0) |
| [Laser Pointer](tools/onenote/laser-pointer/README.md) | Select the laser pointer for temporary marks. | 1.0.0 | [C#](tools/onenote/laser-pointer/src/LaserPointer.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-laser-pointer%40v1.0.0) |
| [Insert Space](tools/onenote/insert-space/README.md) | Activate Insert Space to adjust the gap between notes. | 1.0.0 | [C#](tools/onenote/insert-space/src/InsertSpace.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-insert-space%40v1.0.0) |
| [Zoom 100](tools/onenote/zoom-100/README.md) | Set the current page zoom to 100%. | 1.0.0 | [C#](tools/onenote/zoom-100/src/Zoom100.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-zoom-100%40v1.0.0) |
| [Tablet Doctor](tools/onenote/tablet-doctor/README.md) | Check installed launchers, pen settings and visible OneNote controls. | 1.0.0 | [C#](tools/onenote/tablet-doctor/src/TabletDoctor.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe) · [Details](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-tablet-doctor%40v1.0.0) |

## Huion Inspiroy H1060P

[![Suggested OneNote layout with press keys, soft keys, stylus and Quick Menu](configs/huion-h1060p/example-onenote/tablet.svg)](configs/huion-h1060p/example-onenote/README.md)

[Set up the example layout](configs/huion-h1060p/example-onenote/README.md) before assigning keys. Keep raw driver exports private. See [backup and restore](docs/tablet-setup.md).

## Development

[Build, test and package](docs/development.md) · [Manual acceptance checks](tests/README.md) · [Contribute](CONTRIBUTING.md) · [Visual style](docs/DESIGN.md)
