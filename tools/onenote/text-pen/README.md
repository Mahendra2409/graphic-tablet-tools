# Text Pen

**OneNote desktop · Windows · v1.0.0** · [Source](src/TextPen.cs) · [Changelog](CHANGELOG.md)

Select the built-in Text Pen for handwriting that converts to text.

![Select Text Pen then Write a word then Converted text](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Text Pen.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need a OneNote installation with Text Pen visible in Draw and handwriting recognition available.

## Install and assign

1. Download `onenote-text-pen-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Text Pen.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Text Pen.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Press the assigned key. Confirm that Text Pen is selected.
2. Handwrite a word on a blank part of the page. Pause for OneNote to convert the writing.
3. Select an editable pen to resume ordinary ink.

## If the key does nothing

OneNote performs recognition. If Text Pen is missing or disabled, this launcher cannot enable the feature. Text Pen never counts toward editable slot positions.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool text-pen
.\scripts\install.ps1 -Tool text-pen
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
