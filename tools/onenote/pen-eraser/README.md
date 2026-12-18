# Pen/Eraser

**OneNote desktop · Windows · v1.0.0** · [Source](src/PenEraser.cs) · [Changelog](CHANGELOG.md)

Alternate between the eraser and the last editable pen slot.

![Active slot then Press once then Press again](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Pen-Eraser.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need the Draw eraser and at least one editable pen for the return action.

## Install and assign

1. Download `onenote-pen-eraser-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Pen-Eraser.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Pen-Eraser.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Select a pen or highlighter. Press the assigned key to erase.
2. Press again to return to the saved slot. This also works after entering eraser mode with [Eraser](../eraser/README.md).
3. Repeat in another OneNote window to use that window’s separate saved slot.

| Press | Eraser | Pen/Eraser |
|---|---|---|
| While drawing | Select eraser | Select eraser |
| While erasing | Stay in eraser mode | Return to saved slot |
| While erasing with no saved slot | Stay in eraser mode | Try slot 1 |

## If the key does nothing

The launcher stores a slot number in a temporary file per OneNote window. Reordering pens changes which tool the number selects. If the saved slot is absent, it tries slot 1. If the target is disabled, selection fails.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool pen-eraser
.\scripts\install.ps1 -Tool pen-eraser
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
