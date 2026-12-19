# <img src="assets/icon.png" width="32" alt=""> Laser Pointer

Point or draw temporary marks that fade.

![A temporary mark highlights a detail and then fades.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Laser Pointer.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Highlight a detail

![OneNote Draw tab with Laser Pointer outlined in blue.](../../../docs/assets/onenote/laser-pointer.svg)

1. Check that **Laser Pointer** is available in **Draw**. Press the button to select it.
2. Circle a detail on the page and wait for the mark to fade.
3. Select an editable pen for permanent ink.

OneNote controls the appearance and duration of the effect. Laser Pointer is excluded from [Pen Slots](../../../docs/pen-slots.md).

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

<details>
<summary>Source and build</summary>

**Laser Pointer** · Select the laser pointer for temporary marks.

[Entry point](src/LaserPointer.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool laser-pointer
.\scripts\install.ps1 -Tool laser-pointer
```

</details>
