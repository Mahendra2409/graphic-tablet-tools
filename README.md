# Graphic Tablet Tools

Assign OneNote actions to tablet buttons on Windows. Each launcher runs once and exits. The suite contains 12 OneNote actions with 18 standalone launchers, plus [Tablet Doctor](tools/onenote/tablet-doctor/README.md) for diagnostics. Eleven launchers sit directly in `C:\GraphicTabletTools\OneNote`. The seven numbered slots sit in `C:\GraphicTabletTools\OneNote\Slots`.

[Installation](docs/installation.md) · [Huion setup](docs/tablet-setup.md) · [Migrate existing shortcuts](docs/migration.md) · [Troubleshooting](docs/troubleshooting.md)

## Get the suite

**[Download the OneNote suite v1.1.0 from GitHub Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases)**. Choose `onenote-suite-v1.1.0.zip` and its `.sha256` file. [Verify the checksum](docs/installation.md), extract the ZIP and run `.\Install.ps1` from the extracted folder. The Windows executables are unsigned.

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

Each guide shows how to install, assign and use one tool. The first release bundles all tools in one ZIP. The download links below open the suite release page.

| Tool | Action | Version | Source | Download |
|---|---|---|---|---|
| [Pen Slots](tools/onenote/pen-slots/README.md) | Select an editable Draw tool by its current position. | 1.0.0 | [C#](tools/onenote/pen-slots/src/PenSlot.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Pen Menu](tools/onenote/pen-menu/README.md) | Choose one of the first six editable tools by hovering over a wheel. | 1.0.0 | [C#](tools/onenote/pen-menu/src/PenMenu.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Eraser](tools/onenote/eraser/README.md) | Select the current eraser and keep it selected on repeated presses. | 1.0.0 | [C#](tools/onenote/eraser/src/Eraser.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Pen/Eraser](tools/onenote/pen-eraser/README.md) | Alternate between the eraser and the last editable pen slot. | 1.0.0 | [C#](tools/onenote/pen-eraser/src/PenEraser.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Switch Pens](tools/onenote/switch-pens/README.md) | Alternate between two slots configured in Pair.txt. | 1.0.0 | [C#](tools/onenote/switch-pens/src/SwitchPens.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Lasso Select](tools/onenote/lasso-select/README.md) | Activate Lasso Select to draw a boundary around ink. | 1.0.0 | [C#](tools/onenote/lasso-select/src/LassoSelect.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Select and Type](tools/onenote/select-and-type/README.md) | Switch from drawing to selecting objects or typing text. | 1.0.0 | [C#](tools/onenote/select-and-type/src/SelectAndType.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Panning Hand](tools/onenote/panning-hand/README.md) | Activate the hand tool to drag the page without drawing. | 1.0.0 | [C#](tools/onenote/panning-hand/src/PanningHand.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Text Pen](tools/onenote/text-pen/README.md) | Select the built-in Text Pen for handwriting that converts to text. | 1.0.0 | [C#](tools/onenote/text-pen/src/TextPen.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Laser Pointer](tools/onenote/laser-pointer/README.md) | Select the laser pointer for temporary marks. | 1.0.0 | [C#](tools/onenote/laser-pointer/src/LaserPointer.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Insert Space](tools/onenote/insert-space/README.md) | Activate Insert Space to adjust the gap between notes. | 1.0.0 | [C#](tools/onenote/insert-space/src/InsertSpace.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Zoom 100](tools/onenote/zoom-100/README.md) | Set the current page zoom to 100%. | 1.0.0 | [C#](tools/onenote/zoom-100/src/Zoom100.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |
| [Tablet Doctor](tools/onenote/tablet-doctor/README.md) | Check installed launchers, pen settings and visible OneNote controls. | 1.0.0 | [C#](tools/onenote/tablet-doctor/src/TabletDoctor.cs) | [Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) |

## Huion Inspiroy H1060P

[![Suggested OneNote layout with press keys, soft keys, stylus and Quick Menu](configs/huion-h1060p/example-onenote/tablet.svg)](configs/huion-h1060p/example-onenote/README.md)

[Set up the example layout](configs/huion-h1060p/example-onenote/README.md) before assigning keys. Keep raw driver exports private. See [backup and restore](docs/tablet-setup.md).

## Development

[Build, test and package](docs/development.md) · [Manual acceptance checks](tests/README.md) · [Contribute](CONTRIBUTING.md) · [Visual style](docs/DESIGN.md)
