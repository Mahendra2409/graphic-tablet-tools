# Insert Space

**OneNote desktop · Windows · v1.0.0** · [Source](src/InsertSpace.cs) · [Changelog](CHANGELOG.md)

Activate Insert Space to adjust the gap between notes.

![Two note blocks then Drag down then Larger gap](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Insert Space.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need an editable page and the Insert Space command on Draw.

## Install and assign

1. Download `onenote-insert-space-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Insert Space.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Insert Space.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Start with two blocks of notes on a test page. Press the assigned key.
2. Put the pointer between the blocks. Drag down to add space or up to reduce the gap.
3. Release the pen and check the new positions. Use Undo if necessary.

## If the key does nothing

In narrow windows, the launcher looks under **Draw → More Commands**. OneNote may disable Insert Space on a non-editable page.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool insert-space
.\scripts\install.ps1 -Tool insert-space
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
