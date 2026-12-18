# Laser Pointer

**OneNote desktop · Windows · v1.0.0** · [Source](src/LaserPointer.cs) · [Changelog](CHANGELOG.md)

Select the laser pointer for temporary marks.

![Point at the page then Mark a detail then Mark fades](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Laser Pointer.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need Laser Pointer available in the Draw gallery.

## Install and assign

1. Download `onenote-laser-pointer-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Laser Pointer.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Laser Pointer.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Press the assigned key. Confirm Laser Pointer is active.
2. Point to or circle a detail on the page. Wait for the mark to fade.
3. Select an editable pen for permanent ink.

## If the key does nothing

OneNote controls the appearance and duration of the effect. A missing Laser Pointer cannot be selected. It is excluded from pen slot numbering.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool laser-pointer
.\scripts\install.ps1 -Tool laser-pointer
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
