# <img src="assets/icon.png" width="32" alt=""> Lasso Select

Draw a loop around the ink you want to select.

![A closed loop selects the ink inside it.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Lasso Select.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Select ink

![OneNote Draw tab with Lasso Select outlined in blue.](../../../docs/assets/onenote/lasso-select.svg)

1. Draw two strokes. Press the button to activate **Draw → Lasso Select**.
2. Trace a closed loop around one stroke. Drag the selected stroke to move it.
3. Tap outside the selection before switching pens to avoid recoloring the ink.

In a narrow window, look under **Draw → More Commands**.

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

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
