# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Zoom 100

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/Zoom100.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`View → Zoom → 100%`)** · Windows · `v1.0.0`

Set the current page zoom to 100%.

![Example zoom then Press once then Actual size](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (mirrors OneNote's View `100%` zoom icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Zoom 100.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Zoom-100.exe` as `Zoom 100.exe`) |
| **Target UI** | **View → 100%** (`ZoomCurrent100`, including **More Commands**) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-zoom-100-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip.sha256)
- **[Standalone EXE (`Zoom-100.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Zoom 100.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** View controls
- Reachable **View** tab exposing the **100%** zoom control

## How it works

1. Accesses **View** (`TabView` / `TabViewNarrow`) and locates `ZoomCurrent100` (or `100%` inside **View → More Commands** in narrow or docked windows).
2. Invokes `100%`, attempts to restore your previously active ribbon tab (such as **Draw**), and returns focus to the page canvas.
3. Repeated presses keep zoom at `100%`.

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Zoom-100.exe` as `C:\GraphicTabletTools\OneNote\Zoom 100.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Zoom 100.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting

- If OneNote does not expose the **View** tab or `100%` button (e.g. certain full-screen states), exits with code `3`. Switch back to a normal or docked window and retry.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool zoom-100
.\scripts\install.ps1 -Tool zoom-100
```
