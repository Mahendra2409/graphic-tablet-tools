# Lasso Select

**OneNote desktop · Windows · v1.0.0** · [Source](src/LassoSelect.cs) · [Changelog](CHANGELOG.md)

Activate Lasso Select to draw a boundary around ink.

![Ink on the page then Trace around ink then Selection](assets/illustration.svg)

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need the Lasso Select command on Draw.

## Install and assign

1. Get the full suite from [GitHub Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases) or build below. The individual package is `onenote-lasso-select-v1.0.0.zip`. [Installation guide](../../../docs/installation.md).
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Lasso Select.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Lasso Select.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Draw two strokes. Press the assigned key.
2. Trace a closed loop around one stroke with the pen.
3. Drag the selected ink to move it. Tap outside the selection to clear it.

## If the key does nothing

In narrow windows, the launcher looks under **Draw → More Commands**. Clear the selection before changing pens to avoid reformatting ink.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool lasso-select
.\scripts\install.ps1 -Tool lasso-select
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
