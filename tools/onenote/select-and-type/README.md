# <img src="assets/icon.png" width="32" alt=""> Select and Type

Stop drawing so you can select objects or type.

![After switching from drawing to selection, clicking the page places a text cursor.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Select and Type.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Type or select an object

![OneNote Draw tab with Select outlined in blue.](../../../docs/assets/onenote/select-and-type.svg)

1. Press the button to activate **Draw → Select** (Select Objects or Type Text).
2. Click a blank space to type with your keyboard, or click an object to select it.
3. Choose a pen to resume drawing.

**Missing Select?** Widen the window or check **Draw → More Commands**.

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

<details>
<summary>Source and build</summary>

**Select and Type** · Switch from drawing to selecting objects or typing text.

[Entry point](src/SelectAndType.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool select-and-type
.\scripts\install.ps1 -Tool select-and-type
```

</details>
