# <img src="assets/icon.png" width="32" alt=""> Reset Zoom to 100%

Return the current page to 100% zoom.

![One press returns the current page to 100% zoom.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Zoom 100.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Reset the zoom

[Locate the 100% command on the View tab](../../../docs/assets/onenote/zoom-100.svg)

1. Zoom in or out, then press the button.
2. Check the zoom value on **View**. It should read **100%**. Pressing again keeps that zoom.

![Two OneNote View tab examples. The highlighted 100% command resets a 210% view to 100%.](../../../docs/assets/onenote/zoom-example.svg)

The [210% example](../../../docs/assets/onenote/view-210.png) and the [100% example](../../../docs/assets/onenote/view.png) come from separate captures. Read the percentage **above** the button to check the result. The button itself always says **100%**.

**Missing 100%?** Widen OneNote or check **View → More Commands**. The shortcut tries to restore the previous tab.

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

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
