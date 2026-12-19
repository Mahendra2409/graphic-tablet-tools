# <img src="assets/icon.png" width="32" alt=""> Eraser

Select the eraser and keep it active on repeated presses.

![The first press activates Eraser and the second keeps it active.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Eraser.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Erase a stroke

![OneNote Draw tab with Eraser outlined in blue.](../../../docs/assets/onenote/eraser.svg)

1. On **Draw**, choose the eraser type and size. Select a pen and draw a test stroke.
2. Press the button and erase the stroke. A second press keeps the eraser active.

**Want to switch back?** Select a pen or assign [Pen ↔ Eraser](../pen-eraser/README.md) to alternate with one button.

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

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
