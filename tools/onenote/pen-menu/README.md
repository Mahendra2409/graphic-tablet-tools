# Pen Menu

**OneNote desktop · Windows · v1.0.0** · [Source](src/PenMenu.cs) · [Changelog](CHANGELOG.md)

Choose one of the first six editable tools by hovering over a wheel.

![Six slots in counterclockwise order from the top. Hover for 72 ms.](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Pen Menu.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need at least one editable tool in Draw. The wheel uses the current English pen labels and reads OneNote 16's saved pen colors when available. It never changes those settings. Ink effects use gradient previews.

## Install and assign

1. Download `onenote-pen-menu-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Pen Menu.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Pen Menu.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Hover over the page with the tip raised. Press and release the key once.
2. Move toward an icon. Slot 1 is at the top. Slots 2 through 6 run counterclockwise. Hold the pointer there for about 72 ms to select. No click is required.
3. Return to the center before selection to clear the highlight. Press again to dismiss the wheel. Switching apps or starting another action also cancels it.
4. If the wheel shifts inward near a screen edge, aim at the visible icon. Starting from the center lets you select by direction.

## If the key does nothing

The wheel closes after six seconds. An empty wheel closes after 1.5 seconds. Missing slots cannot be selected. For slot 7 and above, use [Pen Slots](../pen-slots/README.md). When no matching saved color is available, the menu uses the pen label and falls back to gray for unknown colors. Clicks can pass through to OneNote. The Huion Quick Menu is a separate driver feature.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool pen-menu
.\scripts\install.ps1 -Tool pen-menu
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
