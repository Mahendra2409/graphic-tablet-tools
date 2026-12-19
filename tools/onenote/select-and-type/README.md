# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Select and Type

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/SelectAndType.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Select Objects or Type Text`)** · Windows · `v1.0.0`

Switch from drawing to selecting objects or typing text.

![Drawing then Select and Type then Click to type](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (uses OneNote's `Draw → Select` pointer icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Select and Type.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Select-and-Type.exe` as `Select and Type.exe`) |
| **Target UI** | **Draw → Select Objects or Type Text** (`SelectAndTypeMode` / **Select**) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-select-and-type-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip.sha256)
- **[Standalone EXE (`Select-and-Type.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Select and Type.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- **Select Objects or Type Text** on Draw (labeled **Select** in **Draw → More Commands** in narrow/docked layouts)

## How it works

1. Locates `SelectAndTypeMode` (`Select Objects or Type Text`, or `Select` inside **Draw → More Commands**) across normal, collapsed, narrow, and docked layouts.
2. Switches OneNote out of ink mode into cursor/text mode and restores focus to the page canvas. It does not insert text or open an on-screen keyboard.

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Select-and-Type.exe` as `C:\GraphicTabletTools\OneNote\Select and Type.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Select and Type.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting

- If the command is disabled or missing on the current surface, returns exit code `4`.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool select-and-type
.\scripts\install.ps1 -Tool select-and-type
```
