# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Laser Pointer

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/LaserPointer.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Laser Pointer`)** · Windows · `v1.0.0`

Select the laser pointer for temporary marks.

![Point at the page then Mark a detail then Mark fades](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (mirrors OneNote's red Laser Pointer icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Laser Pointer.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Laser-Pointer.exe` as `Laser Pointer.exe`) |
| **Target UI** | **Draw → Pens gallery** (`Laser Pointer` fixed tool) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-laser-pointer-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip.sha256)
- **[Standalone EXE (`Laser-Pointer.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Laser Pointer.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- **Laser Pointer** available in the **Draw** gallery

## How it works

1. Selects OneNote's built-in **Laser Pointer** entry in the **Pens** gallery and restores focus to the page.
2. **Excluded from slot numbering:** Laser Pointer is a fixed tool and never shifts your [Pen Slots](../pen-slots/README.md) numbers.
3. OneNote controls the visual laser mark and fade duration; switch back to any pen slot for permanent ink.

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Laser-Pointer.exe` as `C:\GraphicTabletTools\OneNote\Laser Pointer.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Laser Pointer.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting

- If **Laser Pointer** is missing or disabled in your OneNote build, returns exit code `4`.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool laser-pointer
.\scripts\install.ps1 -Tool laser-pointer
```
