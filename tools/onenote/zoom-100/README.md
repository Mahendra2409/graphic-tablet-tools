# <img src="assets/icon.png" width="32" alt=""> Reset Zoom to 100%

Return the current page to 100% zoom.

![OneNote View tab with 100% outlined in blue.](../../../docs/assets/onenote/zoom-100.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Zoom 100.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Reset the zoom

1. Zoom in or out, then press the button.
2. Check the zoom value on **View**. It should read **100%**. Pressing again keeps that zoom.

![Two OneNote View tab examples. The highlighted 100% command resets a 210% view to 100%.](../../../docs/assets/onenote/zoom-example.svg)

The [210% example](../../../docs/assets/onenote/view-210.png) and the [100% example](../../../docs/assets/onenote/view.png) come from separate captures. Read the percentage **above** the button to check the result. The button itself always says **100%**.

**Missing 100%?** Widen OneNote or check **View → More Commands**. The shortcut tries to restore the previous tab.

<details>
<summary>Illustrated example</summary>

![One press returns the current page to 100% zoom.](assets/illustration.svg)

</details>

<a id="install-and-assign-v100"></a>

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Zoom-100.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe.sha256) | [Save as](../../../docs/installation.md#standalone-exe) `Zoom 100.exe` |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-zoom-100%40v1.0.0)

<details>
<summary>Source and build</summary>

**Zoom 100** · Set the current page zoom to 100%.

[Entry point](src/Zoom100.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool zoom-100
.\scripts\install.ps1 -Tool zoom-100
```

</details>
