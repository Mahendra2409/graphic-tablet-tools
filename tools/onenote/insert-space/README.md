# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Insert Space

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/InsertSpace.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Insert Space`)** · Windows · `v1.0.0`

Activate Insert Space to adjust the gap between notes.

![Two note blocks then Drag down then Larger gap](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (mirrors OneNote's split-gap arrows icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Insert Space.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Insert-Space.exe` as `Insert Space.exe`) |
| **Target UI** | **Draw → Insert Space** (`PenInsertSpace`, including **More Commands**) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-insert-space-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip.sha256)
- **[Standalone EXE (`Insert-Space.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe.sha256)

[Verify the checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Insert Space.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- An **editable page** with **Insert Space** enabled on Draw

## How it works

1. Locates `PenInsertSpace` (`Insert Space`) on Draw, collapsed `Tools` groups, or **Draw → More Commands** in narrow/docked windows.
2. Toggles Insert Space on, cleans up temporary menus, and returns focus to the page canvas.

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Insert-Space.exe` as `C:\GraphicTabletTools\OneNote\Insert Space.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Insert Space.exe`.
3. Leave **Arguments** blank and confirm.

## Use

1. Press the bound key on an editable page with at least two blocks of notes.
2. Place the pen between blocks and drag **down** to add space or **up** to reduce space (`Ctrl+Z` to undo).

## Troubleshooting

- OneNote disables **Insert Space** on read-only or non-editable views (returns exit code `4`).
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool insert-space
.\scripts\install.ps1 -Tool insert-space
```
