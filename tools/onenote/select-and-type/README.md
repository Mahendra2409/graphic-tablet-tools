# Select and Type

**OneNote desktop · Windows · v1.0.0** · [Source](src/SelectAndType.cs) · [Changelog](CHANGELOG.md)

Switch from drawing to selecting objects or typing text.

![Drawing then Select and Type then Click to type](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Select and Type.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need **Select Objects or Type Text** on Draw. Some layouts call it **Select** and place it under **More Commands**.

## Install and assign

1. Download `onenote-select-and-type-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Select and Type.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Select and Type.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. While a drawing tool is active, press the assigned key.
2. Tap a blank part of the page and type with your keyboard, or click an object to select it.
3. Select a pen to resume drawing.

## If the key does nothing

The launcher changes the active tool. It does not insert text or open a keyboard.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool select-and-type
.\scripts\install.ps1 -Tool select-and-type
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
