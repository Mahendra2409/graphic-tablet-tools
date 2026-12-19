# <img src="assets/icon.png" width="32" alt=""> Select and Type

Stop drawing so you can select objects or type.

![OneNote Draw tab with Select outlined in blue.](../../../docs/assets/onenote/select-and-type.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Select and Type.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Type or select an object

1. Press the button to activate **Draw → Select** (Select Objects or Type Text).
2. Click a blank space to type with your keyboard, or click an object to select it.
3. Choose a pen to resume drawing.

**Missing Select?** Widen the window or check **Draw → More Commands**.

<details>
<summary>Illustrated example</summary>

![After switching from drawing to selection, clicking the page places a text cursor.](assets/illustration.svg)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Select-and-Type.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Select and Type.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-select-and-type%40v1.0.0)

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
