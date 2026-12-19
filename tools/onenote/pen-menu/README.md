# <img src="assets/icon.png" width="32" alt=""> Radial Pen Menu

Hover over a wheel to choose from the first six Pen Slots.

<a id="rendered-wheel-view"></a>

![Radial Pen Menu showing the second pen highlighted and the empty menu message.](assets/rendered-view.png)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Pen Menu.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Choose a pen

1. Add a pen on **Draw**. Hold the tip above the page and press the button.
2. Move toward an icon. [Pen Slot 01](../../../docs/pen-slots.md) starts at the top. Positions 02–06 run counterclockwise.
3. Hover for about **72 ms** to select. Keep the tip raised. Tapping can leave ink on the page.

Move back to the center to clear the highlight. Press again to cancel. The wheel closes after six seconds.

## Missing pens or unexpected colors

- **Show pen tools** · Expand **Draw** and try again. An empty wheel closes after 1.5 seconds. Use [Pen Slots](../pen-slots/README.md) for position 07 or higher.
- **Unexpected color** · The wheel uses English labels and available OneNote 16 settings. Unknown colors appear slate gray.

<details>
<summary>Illustrated example and animation</summary>

![The wheel starts at Pen Slot 01 at the top and continues counterclockwise to Pen Slot 06.](assets/illustration.svg)

![Hovering in the upper-left sector selects the second pen.](assets/pen-menu-hover.gif)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Pen-Menu.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Pen Menu.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-menu%40v1.0.0)

<details>
<summary>Source and build</summary>

**Pen Menu** · Choose one of the first six editable tools by hovering over a wheel.

[Entry point](src/PenMenu.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool pen-menu
.\scripts\install.ps1 -Tool pen-menu
```

</details>
