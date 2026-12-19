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

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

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
