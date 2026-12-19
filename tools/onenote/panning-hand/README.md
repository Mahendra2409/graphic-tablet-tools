# <img src="assets/icon.png" width="32" alt=""> Panning Hand

Drag the page without drawing on it.

![OneNote Draw tab with Panning Hand outlined in blue.](../../../docs/assets/onenote/panning-hand.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Panning Hand.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Move the page

1. Open a page larger than the window. Press the button and drag with the pen. The page should move without adding ink.
2. Press again to stay in hand mode. Choose a pen or [Select and Type](../select-and-type/README.md) to exit.

In a narrow or docked window, the launcher checks **Draw → More Commands** for Panning Hand.

## If dragging stutters

Select **Draw → Panning Hand** directly and repeat the same drag. The launcher exits after activation. OneNote handles the drag.

If both methods stutter in [Full Page View](https://support.microsoft.com/en-us/onenote/onenote-help-and-learning/explore-full-page-view) (**F11**), try **Hide Pen Toolbar**. Repeat at the same zoom. Choose **Show Pen Toolbar** to restore it. [One user reported smoother dragging](../../../tests/README.md#recorded-results) with the toolbar hidden.


<details>
<summary>Illustrated example</summary>

![Dragging the hand to the right moves the page without adding ink.](assets/illustration.svg)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Panning-Hand.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Panning Hand.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-panning-hand%40v1.0.0)

<details>
<summary>Source and build</summary>

**Panning Hand** · Activate the hand tool to drag the page without drawing.

[Entry point](src/PanningHand.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool panning-hand -Package
.\scripts\install.ps1 -Tool panning-hand
```

</details>
