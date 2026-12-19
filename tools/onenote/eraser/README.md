# <img src="assets/icon.png" width="32" alt=""> Eraser

Select the eraser and keep it active on repeated presses.

![OneNote Draw tab with Eraser outlined in blue.](../../../docs/assets/onenote/eraser.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Eraser.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Erase a stroke

1. On **Draw**, choose the eraser type and size. Select a pen and draw a test stroke.
2. Press the button and erase the stroke. A second press keeps the eraser active.

**Want to switch back?** Select a pen or assign [Pen ↔ Eraser](../pen-eraser/README.md) to alternate with one button.

<details>
<summary>Illustrated example</summary>

![The first press activates Eraser and the second keeps it active.](assets/illustration.svg)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Eraser.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Eraser.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-eraser%40v1.0.0)

<details>
<summary>Source and build</summary>

**Eraser** · Select the current eraser and keep it selected on repeated presses.

[Entry point](src/Eraser.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool eraser
.\scripts\install.ps1 -Tool eraser
```

</details>
