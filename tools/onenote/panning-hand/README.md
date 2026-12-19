# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Panning Hand

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/PanningHand.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Panning Hand`)** · Windows · `v1.0.0`

Activate the hand tool to drag the page without drawing.

![Page position then Drag right then Page moves right](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (mirrors OneNote's open-hand icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Panning Hand.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Panning-Hand.exe` as `Panning Hand.exe`) |
| **Target UI** | **Draw → Panning Hand** (`PanningHand`, including **More Commands**) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-panning-hand-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip.sha256)
- **[Standalone EXE (`Panning-Hand.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Panning Hand.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- **Panning Hand** command on Draw

## How it works

1. Locates `Panning Hand` on the Draw ribbon, floating ink toolbar, collapsed `Tools` group, or **Draw → More Commands** (in narrow or Dock to Desktop windows).
2. Activates hand mode, keeps it active on repeated presses (even when overflow menus are involved), closes temporary menus, and restores focus directly to `OneNote::DocumentCanvas` without sending a stray `Esc` key.
3. Exits immediately once selected—OneNote handles page dragging itself.
4. **Portable standalone binary:** You can copy `Panning Hand.exe` alone to another Windows PC with `.NET Framework 4.x` and English desktop OneNote (no extra DLLs required).

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Panning-Hand.exe` as `C:\GraphicTabletTools\OneNote\Panning Hand.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Panning Hand.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting (`F11` Full Page View drag stutter)

- If long drags stutter in Full Page View (`F11`), click **Hide Pen Toolbar** in `F11` and repeat the drag. The tablet button still works while the floating toolbar is hidden. Use **Show Pen Toolbar** to restore it. See [Microsoft’s Full Page View guide](https://support.microsoft.com/en-us/onenote/onenote-help-and-learning/explore-full-page-view).
- To separate shortcut delay from drag lag, test **Draw → Panning Hand** directly with the mouse/pen.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool panning-hand -Package
.\scripts\install.ps1 -Tool panning-hand
```
