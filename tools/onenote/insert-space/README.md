# <img src="assets/icon.png" width="32" alt=""> Insert Space

Drag to add or remove space between notes.

![Dragging down between two blocks of notes increases the gap.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Insert Space.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Adjust a gap

![OneNote Draw tab with Insert Space outlined in blue.](../../../docs/assets/onenote/insert-space.svg)

1. Open an editable page with two blocks of notes. Press the button to activate **Draw → Insert Space**.
2. Place the pointer between the blocks. Drag down to add space or up to reduce it.
3. Release the pen and check both blocks. Use **Undo** to reverse the change.

In a narrow window, look under **Draw → More Commands**. Check that the page allows editing if the command is disabled.

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

<details>
<summary>Source and build</summary>

**Insert Space** · Activate Insert Space to adjust the gap between notes.

[Entry point](src/InsertSpace.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool insert-space
.\scripts\install.ps1 -Tool insert-space
```

</details>
