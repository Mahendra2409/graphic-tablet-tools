# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Lasso Select

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/LassoSelect.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Lasso Select`)** · Windows · `v1.0.0`

Activate Lasso Select to draw a boundary around ink.

![Ink on the page then Trace around ink then Selection](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (mirrors OneNote's dashed Lasso Select icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Lasso Select.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Lasso-Select.exe` as `Lasso Select.exe`) |
| **Target UI** | **Draw → Lasso Select** (`LassoSelect`, including **More Commands**) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-lasso-select-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip.sha256)
- **[Standalone EXE (`Lasso-Select.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Lasso Select.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- **Lasso Select** command available on Draw

## How it works

1. Locates `Lasso Select` on the Draw ribbon, floating ink toolbar, collapsed `Tools` group, or **Draw → More Commands** overflow menu (in narrow/docked windows).
2. Activates the tool, closes temporary menus, and restores focus directly to the OneNote page canvas (`OneNote::DocumentCanvas`) without sending a stray `Esc` key (which would cancel lasso mode).

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Lasso-Select.exe` as `C:\GraphicTabletTools\OneNote\Lasso Select.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Lasso Select.exe`.
3. Leave **Arguments** blank and confirm.

## Use

1. Press the bound key and trace a closed loop around one or more ink strokes.
2. Drag to move the selection, or tap outside to clear it.
3. Clear the selection before switching pens so you do not recolor selected ink.

## Troubleshooting

- If ribbon focus stays trapped after an overflow menu closes, returns exit code `5`.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool lasso-select
.\scripts\install.ps1 -Tool lasso-select
```
