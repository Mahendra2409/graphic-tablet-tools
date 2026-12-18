# Switch Pens

**OneNote desktop · Windows · v1.0.0** · [Source](src/SwitchPens.cs) · [Changelog](CHANGELOG.md)

Alternate between two slots configured in Pair.txt.

![Slot 1 active then Pair.txt = 1 3 then Next press selects slot 3](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. The ZIP includes a default `Pair.txt`. The installer preserves your existing settings.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

Both configured Draw slots must exist and be enabled.

## Install and assign

1. Download `onenote-switch-pens-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Switch Pens.exe`. Keep `Pair.txt` beside the executable.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Switch Pens.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. With the default pair, select slot 1 and press the assigned key. Slot 3 becomes active.
2. Press again to return to slot 1. From any other tool, the first press selects slot 1.

## Configuration

Keep `Pair.txt` beside `Switch Pens.exe`. Enter two different positive slot numbers, such as `1 3` or `2,5`. Spaces, commas, tabs and line breaks are accepted separators. Save the file. The launcher reads it on every press.

## If the key does nothing

If the file is missing, invalid or points to a missing slot, the selection stays unchanged. Check the slot order after editing the gallery.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool switch-pens
.\scripts\install.ps1 -Tool switch-pens
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
