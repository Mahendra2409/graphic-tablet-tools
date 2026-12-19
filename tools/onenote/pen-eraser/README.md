# <img src="assets/icon.png" width="32" alt=""> Pen ↔ Eraser

Press once to erase and again to return to your pen.

![Two presses switch from the active pen to the eraser and back.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Pen-Eraser.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Switch back to your pen

![OneNote Draw tab with the Eraser outlined in blue.](../../../docs/assets/onenote/eraser.svg)

1. Select a pen or highlighter on **Draw**. Press the button to erase.
2. Press again in the same OneNote window to return to the saved [Pen Slot](../../../docs/pen-slots.md). This also works after using the [Eraser shortcut](../eraser/README.md).

**Wrong pen?** Each window remembers a position. Reordering changes which pen occupies it. If the saved position is missing, the shortcut tries Pen Slot 01. A disabled position cannot be selected.

<details>
<summary>Watch the pen and eraser alternate</summary>

![The first press activates Eraser and the second returns to the previous slot.](assets/pen-eraser-toggle.gif)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Pen-Eraser.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Pen-Eraser.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-eraser%40v1.0.0)

<details>
<summary>Source and build</summary>

**Pen/Eraser** · Alternate between the eraser and the last editable pen slot.

[Entry point](src/PenEraser.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool pen-eraser
.\scripts\install.ps1 -Tool pen-eraser
```

</details>
