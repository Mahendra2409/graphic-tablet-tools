# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Eraser

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/Eraser.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Eraser`)** · Windows · `v1.0.0`

Select the current eraser and keep it selected on repeated presses.

![Drawing then Press once then Press again](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (uses OneNote's `Draw → Eraser` icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Eraser.exe` |
| **Package type** | Installer ZIP + Standalone EXE |
| **Target UI** | **Draw → Pens gallery** (`Eraser` fixed tool) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-eraser-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip.sha256)
- **[Standalone EXE (`Eraser.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- An eraser present in the **Draw** gallery

## How it works

1. If an editable pen was active, records its slot number for that OneNote window (`-LastPen.txt` in `%TEMP%`) and activates OneNote's currently configured eraser.
2. Pressing `Eraser.exe` again while already erasing **stays in eraser mode** (`EraserAction.Stay`).
3. Does not change eraser style or size (uses OneNote's current eraser).

### Eraser vs Pen/Eraser

| Current state | <img src="assets/icon.png" width="20" align="absmiddle" alt=""> `Eraser.exe` | <img src="../pen-eraser/assets/icon.png" width="20" align="absmiddle" alt=""> `Pen-Eraser.exe` |
|---|---|---|
| **Drawing with a pen** | Select eraser & save slot | Select eraser & save slot |
| **Already erasing** | **Stay in eraser mode** | Return to saved pen slot |
| **Erasing with no saved slot** | **Stay in eraser mode** | Fall back to Slot `1` |

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Eraser.exe` into `C:\GraphicTabletTools\OneNote\Eraser.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Eraser.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting

- To switch back to your previous pen on a second press, bind [Pen/Eraser](../pen-eraser/README.md) instead.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool eraser
.\scripts\install.ps1 -Tool eraser
```
