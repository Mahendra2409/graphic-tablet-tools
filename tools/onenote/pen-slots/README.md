# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Pen Slots

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/PenSlot.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **Custom Positional Selectors** *(7 EXEs matching editable Pens gallery slots)* · Windows · `v1.0.0`

Select an editable Draw tool by its current position.

![Draw gallery then Run Slot 03.exe then Third editable tool](assets/illustration.svg)

## Left-to-right gallery numbering

`Pen Slots` counts only **editable** tools in OneNote's Draw gallery (pens, highlighters, fountain pens, brush pens, pencils) and automatically skips fixed tools (**Eraser**, **Text Pen**, **Laser Pointer**):

![Animated demo showing Slot 01, Slot 03, and Slot 04 skipping fixed tools in OneNote Draw](assets/pen-slots-order.gif)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Custom Suite Launchers** (7 filename-driven executables) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe` – `Slot 07.exe` |
| **Package type** | Installer ZIP only (`7` numbered executables) |
| **Target UI** | **Draw → Pens gallery** (editable slots `1..N`, left to right) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-pen-slots-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) before extracting. All 7 slot binaries are copies of the same executable and ship in one ZIP.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- At least one editable tool in the **Draw** gallery

## How it works

1. Counts editable tools in the **Pens** gallery from **left to right** (pens, highlighters, fountain pens, brush pens, and pencils).
2. Automatically skips fixed tools (**Eraser**, **Text Pen**, and **Laser Pointer**).
3. Parses the target slot number directly from its filename (`Slot 01` → slot `1`, `Slot 03` → slot `3`) and saves the active slot per OneNote window for **Pen/Eraser**.
4. Reordering pens in Draw immediately updates which pen each slot button selects.

## Install & assign

1. Extract `onenote-pen-slots-v1.0.0.zip` into a new empty folder and run `.\Install.ps1` in PowerShell (installs into `C:\GraphicTabletTools\OneNote\Slots\`).
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key**, enable Press Keys or Soft Keys, and choose a key.
3. Choose **Run Program → Browse**, select `C:\GraphicTabletTools\OneNote\Slots\Slot 03.exe` (or any slot `01`–`07`), leave **Arguments** blank, and confirm.

## Configuration (Slot 08+)

To target an 8th (or higher) editable pen, copy any slot EXE in `C:\GraphicTabletTools\OneNote\Slots\` and name it `Slot 08.exe` (any positive integer after `Slot `). Bind that copied file in HuionTablet.

## Troubleshooting

- An absent or disabled slot leaves the active tool unchanged (exit code `4`). Duplicate pens count as separate positions.
- Invalid slot filenames (missing a positive integer after `Slot `) return exit code `2`.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool pen-slots
.\scripts\install.ps1 -Tool pen-slots
```
