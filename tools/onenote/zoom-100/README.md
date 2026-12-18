# Zoom 100

**OneNote desktop · Windows · v1.0.0** · [Source](src/Zoom100.cs) · [Changelog](CHANGELOG.md)

Set the current page zoom to 100%.

![Example zoom then Press once then Actual size](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Zoom 100.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need a reachable View tab with the 100% zoom button.

## Install and assign

1. Download `onenote-zoom-100-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Zoom 100.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Zoom 100.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Zoom in or out until the page is away from 100%.
2. Press the assigned key once. Check the zoom indicator on the View tab.
3. Press again to keep 100% zoom.

## If the key does nothing

The launcher checks **View → More Commands** when 100% is hidden in a narrow or docked window. It tries to restore your previous tab. If OneNote exposes no View tab, return to the normal window and retry.

Test on an editable page with View expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool zoom-100
.\scripts\install.ps1 -Tool zoom-100
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
