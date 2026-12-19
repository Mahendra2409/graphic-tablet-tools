# <img src="assets/icon.png" width="32" alt=""> Switch Between Two Pens

Alternate between two Pen Slots with one button.

![With Pair.txt set to 1 3, pressing the key on Pen Slot 01 selects Pen Slot 03.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Switch Pens.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Choose two pens

![Pen Slot 01 is gray and Pen Slot 03 is orange in this Draw tab.](../../../docs/assets/onenote/order.svg)

1. Open `Pair.txt` beside `Switch Pens.exe`. The [default pair](defaults/Pair.txt) is `1 3`.
2. Enter two different positive [Pen Slot numbers](../../../docs/pen-slots.md) separated by a space and save. Commas, tabs and line breaks also work.
3. Press the button. With `1 3`, Pen Slot 01 switches to 03. Any other starting tool switches to 01.

**Try it with the screenshot above.** Start with the blue pen in position 02. The first press selects gray (01), the second selects orange (03), and the third returns to gray. Only the positions matter. Your colors may differ.

**Nothing happens?** Both positions must exist and be enabled. The default pair needs at least three editable pens or highlighters. The launcher reads `Pair.txt` on every press. Updates preserve it.

<details>
<summary>Watch the blue and red pens alternate</summary>

As in the opening illustration, positions 01 and 03 hold blue and red. The same `1 3` setting still skips position 02.

![The default pair alternates between slots 1 and 3.](assets/switch-pens-toggle.gif)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-switch-pens%40v1.0.0)

<details>
<summary>Source and build</summary>

**Switch Pens** · Alternate between two slots configured in Pair.txt.

[Entry point](src/SwitchPens.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool switch-pens
.\scripts\install.ps1 -Tool switch-pens
```

</details>
