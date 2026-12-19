# <img src="assets/icon.png" width="32" alt=""> Lasso Select

Draw a loop around the ink you want to select.

![OneNote Draw tab with Lasso Select outlined in blue.](../../../docs/assets/onenote/lasso-select.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Lasso Select.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Select ink

1. Draw two strokes. Press the button to activate **Draw → Lasso Select**.
2. Trace a closed loop around one stroke. Drag the selected stroke to move it.
3. Tap outside the selection before switching pens to avoid recoloring the ink.

In a narrow window, look under **Draw → More Commands**.

<details>
<summary>Illustrated example</summary>

![A closed loop selects the ink inside it.](assets/illustration.svg)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Lasso-Select.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Lasso Select.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-lasso-select%40v1.0.0)

<details>
<summary>Source and build</summary>

**Lasso Select** · Activate Lasso Select to draw a boundary around ink.

[Entry point](src/LassoSelect.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool lasso-select
.\scripts\install.ps1 -Tool lasso-select
```

</details>
