# Panning Hand

**OneNote desktop · Windows · v1.0.0** · [Source](src/PanningHand.cs) · [Changelog](CHANGELOG.md)

Activate the hand tool to drag the page without drawing.

![Page position then Drag right then Page moves right](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. If you choose the standalone EXE, save it as `Panning Hand.exe` in `C:\GraphicTabletTools\OneNote` and skip to step 3 under **Install and assign**.

## Requirements

Use the Windows desktop app (`ONENOTE.EXE`) in the foreground with English controls.

You also need the Panning Hand command on Draw.

## Copy to another PC

Copy just `Panning Hand.exe` to a permanent folder you can write to, such as `Documents\Tablet Tools`. Use the standalone EXE in `dist\packages` after a local build with `-Package`, or extract it from the ZIP. No installer, project folder or extra DLL is needed on a Windows PC with .NET Framework 4.x and English OneNote desktop.

Point your tablet button or shortcut at that copy. Keep the OneNote page in the foreground when you press it. The launcher finds Draw and its menu by their controls, so window position and screen resolution can differ between PCs.

## Install and assign

1. Download `onenote-panning-hand-v1.0.0.zip` using the installer link above.
2. Extract to a temporary folder. Run `.\Install.ps1` in PowerShell there to install into `C:\GraphicTabletTools\OneNote`. For this assignment choose `Panning Hand.exe`.
3. In HuionTablet select the **ONENOTE.EXE** profile. Open **Pen Tablet → Press Key**, enable the relevant press keys or soft keys and choose a button.
4. Select **Run Program → Browse**, choose `Panning Hand.exe` and leave arguments empty. Confirm the assignment and return to OneNote.

## Use

1. Open a page with content extending beyond the window.
2. Press the assigned key. Drag the page with the pen to move the view.
3. Choose a pen or [Select and Type](../select-and-type/README.md) to leave hand mode.

## If dragging stutters in Full Page View

Press **F11**, choose **Hide Pen Toolbar** and try the same long drag on the same page. The tablet shortcut still works with the floating toolbar hidden. If this helps, leave it hidden. Choose **Show Pen Toolbar** to bring it back. See [Microsoft’s Full Page View guide](https://support.microsoft.com/en-us/onenote/onenote-help-and-learning/explore-full-page-view).

To distinguish drag lag from a slow shortcut, select **Draw → Panning Hand** directly and repeat the drag. The launcher exits after selecting the tool and returning focus to the page. OneNote handles movement during the drag.

## If the key does nothing

In a resized window or Dock to Desktop, OneNote can move Panning Hand into **Draw → More Commands**. The launcher opens that menu automatically. Check that the hand stays selected after a second press and that dragging moves the page without creating ink.

Test on an editable page with Draw expanded. Check the assigned path and foreground window. See [troubleshooting](../../../docs/troubleshooting.md).

## Build from the repository root

```powershell
.\scripts\build.ps1 -Tool panning-hand -Package
.\scripts\install.ps1 -Tool panning-hand
```

[All tools](../../../README.md) · [Tablet setup](../../../docs/tablet-setup.md)
