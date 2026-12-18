# Eraser

**OneNote desktop · Windows · v1.0.0** · [Source](src/Eraser.cs) · [Changelog](CHANGELOG.md)

Select the current eraser and keep it selected on repeated presses.

![Drawing then Press once then Press again](assets/illustration.svg)

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need an eraser in the Draw gallery.

## Install and assign

1. Get the full suite from [GitHub Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) or build below. The individual package is `onenote-eraser-v1.0.0.zip`. [Installation guide](../../../docs/installation.md).
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Eraser.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Eraser.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Choose your preferred eraser in OneNote.
2. Draw a stroke with a pen, press the assigned key and erase the stroke.
3. Press again. The eraser stays active. Select a pen directly or press [Pen/Eraser](../pen-eraser/README.md) to return.

| Press | Eraser | Pen/Eraser |
|---|---|---|
| While drawing | Select eraser | Select eraser |
| While erasing | Stay in eraser mode | Return to saved slot |
| While erasing with no saved slot | Stay in eraser mode | Try slot 1 |

## If the key does nothing

The launcher selects the eraser type already chosen in OneNote. It does not change eraser size.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool eraser
.\scripts\install.ps1 -Tool eraser
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
