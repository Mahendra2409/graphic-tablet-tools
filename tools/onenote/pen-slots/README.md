# <img src="assets/icon.png" width="32" alt=""> Pen Slots

Select a pen or highlighter by its position on the Draw tab.

![The seven numbered Pen Slots on Draw exclude Eraser, Text Pen and Laser Pointer.](../../../docs/assets/onenote/order.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to the matching file under `Slots`. The first editable pen uses this default path.

```text
C:\GraphicTabletTools\OneNote\Slots\Pen Slot 01.exe
```

Leave arguments blank. The number in the filename tells the launcher which position to select. Keep desktop OneNote in front when pressing the button.

<a id="count-the-slots"></a>

## Pen order in OneNote

1. On **Draw**, count editable pens and highlighters from the left. Skip Eraser, Text Pen and Laser Pointer.
2. Assign the matching file from `Slots`. The new build provides `Pen Slot 01.exe` through `Pen Slot 07.exe`. For example, the orange pen in this screenshot is third, so choose `Pen Slot 03.exe`.
3. Press the button. Pressing again keeps that pen selected.

**Wrong pen?** [Check the order](../../../docs/pen-slots.md). Moving a pen changes its Pen Slot. A missing or disabled position leaves the selection unchanged.

## Add an eighth button

1. Make sure the **Draw** tab contains at least eight editable pens or highlighters.
2. Copy an existing launcher inside `Slots`. Name the copy `Pen Slot 08.exe` and keep it beside the other launchers.
3. Assign the copy to a button and press it in OneNote. Keep the space before the number. The number must be positive and match a position that exists in OneNote.

**Upgrading?** Only `Pen Slot` followed by a space and a positive number is accepted. A retired name returns exit code `2`. [Read the migration steps](../../../docs/migration.md#pen-slot-filenames) before changing an existing profile.

<details>
<summary>What happens when I move a pen?</summary>

Swap the orange and red pens on **Draw**. The same button now selects red because it still runs `Pen Slot 03.exe`.

![Pen Slot 03 selects orange before the swap and red afterwards.](../../../docs/assets/onenote/reorder.svg)

A highlighter can also occupy position 03. The eraser never counts toward the number.

![In a different gallery, the third editable tool is a highlighter.](assets/illustration.svg)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

The published ZIP predates the filename change. [Build from source](../../../docs/installation.md#from-source) for the new filenames.

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-slots%40v1.0.0)

<details>
<summary>Source and build</summary>

**Pen Slots** · Select an editable Draw tool by its current position.

[Entry point](src/PenSlot.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool pen-slots
.\scripts\install.ps1 -Tool pen-slots
```

</details>
