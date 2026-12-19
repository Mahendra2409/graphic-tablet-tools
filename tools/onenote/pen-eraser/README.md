# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Pen/Eraser

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/PenEraser.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **Custom Smart Toggle** *(remembers last active OneNote pen slot)* · Windows · `v1.0.0`

Alternate between the eraser and the last editable pen slot.

![Active slot then Press once then Press again](assets/illustration.svg)

## Toggle behavior demo

![Animated demo showing Pen-Eraser.exe saving Slot 3, switching to OneNote Eraser, and returning to Slot 3](assets/pen-eraser-toggle.gif)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Custom Suite Toggle** (combines OneNote Eraser & saved editable slot) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Pen-Eraser.exe` |
| **Package type** | Installer ZIP + Standalone EXE |
| **Target UI** | **Draw → Pens gallery** (`Eraser` and last editable slot) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-pen-eraser-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip.sha256)
- **[Standalone EXE (`Pen-Eraser.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- Eraser and at least one editable pen in the **Draw** gallery

## How it works

1. **First press (while drawing):** Saves the current editable slot number in a per-window temp file (`%TEMP%\HuionOneNote-<pid>-<startTicks>-<frameHwnd>-LastPen.txt`) and switches to the eraser.
2. **Second press (while erasing):** Returns to that window's saved slot (also works if you entered eraser mode via [Eraser](../eraser/README.md)).
3. **Fallback & isolation:** If no slot was saved or the saved slot was deleted from Draw, falls back to **Slot 1**. Multiple OneNote windows track their last pen independently.

### Eraser vs Pen/Eraser

| Current state | <img src="assets/icon.png" width="20" align="absmiddle" alt=""> `Pen-Eraser.exe` | <img src="../eraser/assets/icon.png" width="20" align="absmiddle" alt=""> `Eraser.exe` |
|---|---|---|
| **Drawing with a pen** | Select eraser & save slot | Select eraser & save slot |
| **Already erasing** | **Return to saved pen slot** | Stay in eraser mode |
| **Erasing with no saved slot** | **Fall back to Slot `1`** | Stay in eraser mode |

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Pen-Eraser.exe` into `C:\GraphicTabletTools\OneNote\Pen-Eraser.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Pen-Eraser.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting

- Reordering pens in Draw changes which tool the saved slot number points to.
- If the target pen or eraser is disabled, returns exit code `4`.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool pen-eraser
.\scripts\install.ps1 -Tool pen-eraser
```
