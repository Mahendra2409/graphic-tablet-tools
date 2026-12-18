# Pen Slots

**OneNote desktop · Windows · v1.0.0** · [Source](src/PenSlot.cs) · [Changelog](CHANGELOG.md)

Select an editable Draw tool by its current position.

![Draw gallery then Run Slot 03.exe then Third editable tool](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. The ZIP includes all seven slot launchers.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need at least one editable tool in Draw.

## Install and assign

1. Download `onenote-pen-slots-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. Keep its `Slots` subfolder. Inside it, choose the position you need from `Slot 01.exe` through `Slot 07.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose the matching executable (for example, `Slots\Slot 03.exe`) and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Count editable tools from left to right. Include highlighters, brushes, pencils and fountain pens. Skip Eraser, Text Pen and Laser Pointer.
2. Assign the executable matching the position. For example, `Slot 03.exe` selects the third editable tool.
3. Press the key again to keep that tool selected. Reorder two pens and repeat the test to see the position follow the new order.

## Configuration

In `C:\GraphicTabletTools\OneNote\Slots`, copy an existing slot executable and name it `Slot 08.exe` to address an eighth tool. Use a positive number after `Slot `. Preserve the filename when binding it.

## If the key does nothing

An absent or disabled slot leaves the selection unchanged. Two identical pens count as two positions.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool pen-slots
.\scripts\install.ps1 -Tool pen-slots
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
