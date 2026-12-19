# Install OneNote shortcuts

[All guides](README.md) · [Assign a button](tablet-setup.md#assign-a-button) · [Move old shortcuts](migration.md) · [Update or uninstall](#update-or-uninstall)

Use Windows desktop OneNote (`ONENOTE.EXE`) with English controls and a driver that can run programs. Shortcuts use .NET Framework 4.x and Windows UI Automation. Windows Setup and Tablet Doctor require .NET Framework 4.5 or later. OneNote for the web and OneNote for Windows 10 are unsupported.

| What you need | Download | Instructions |
|---|---|---|
| Complete suite, offline installer | [Setup v1.2.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0-setup.exe) · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0-setup.exe.sha256) | [Windows Setup](#windows-setup) |
| Complete suite, manual install | [ZIP v1.2.0](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0.zip) · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.2.0/onenote-suite-v1.2.0.zip.sha256) | [Install a ZIP](#install-a-zip) |
| One shortcut or utility | [Downloads and checksums](../README.md#available-shortcuts) | [ZIP](#install-a-zip) or [standalone EXE](#standalone-exe) |
| Local build | Repository checkout | [From source](#from-source) |

## Which Pen Slot filenames will I see?

The current build uses only `Slots\Pen Slot 01.exe` through `Slots\Pen Slot 07.exe`. For those names, follow [From source](#from-source) or use Setup built from this checkout.

The public downloads above predate the change. [Update your driver assignments](migration.md#pen-slot-filenames) after installing the new build. Keep Tablet Doctor and Pen Slots from the same build.

## Verify the download

Downloads are unsigned. Save the file and its matching `.sha256` together. In Command Prompt in that folder, run the following for Setup. For another file, substitute its exact filename.

```cmd
certutil -hashfile onenote-suite-v1.2.0-setup.exe SHA256
```

Compare the full hash with the first field in the checksum file. **Stop if the hashes differ or Windows reports a threat.**

<details>
<summary>Compare automatically in PowerShell</summary>

Set `$file` to the downloaded filename. Continue only when the command prints `Checksum matches`.

```powershell
$file = 'onenote-suite-v1.2.0-setup.exe'
& {
    $expected = ((Get-Content -LiteralPath "$file.sha256" -Raw -ErrorAction Stop) -split '\s+')[0]
    $actual = (Get-FileHash -LiteralPath $file -Algorithm SHA256 -ErrorAction Stop).Hash
    if ($actual -ne $expected) { throw 'SHA-256 mismatch' }
    'Checksum matches'
}
```

</details>

## Windows Setup

1. Close Tablet Doctor and the radial pen menu. Double-click `onenote-suite-v1.2.0-setup.exe`.
2. Keep `C:\GraphicTabletTools\OneNote` or select a writable local folder. For updates, choose the existing folder so driver paths stay valid.
3. Select **Install**. When Setup reports completion, select **Finish** and [check the installation](#check-the-installation).

Setup works offline, preserves `Pair.txt` and attempts to restore replaced files if an upgrade fails. It leaves the driver and PowerShell execution policy unchanged.

## Install a ZIP

1. Extract the verified ZIP into a new, empty folder separate from the installation.
2. Open PowerShell beside `Install.ps1` and run `.\Install.ps1`. For a custom folder use `.\Install.ps1 -Destination 'D:\Tablet Tools\OneNote'`.
3. Confirm the printed destination and [assign a button](tablet-setup.md#assign-a-button).

The [installer](../scripts/install-files.ps1) checks the files in `install.json` and keeps an existing `Pair.txt`. Only the suite ZIP includes `versions.json`.

**If scripts are blocked**, use Windows Setup or copy the extracted EXEs into the installation folder. Keep `Slots` intact and copy `Pair.txt` beside `Switch Pens.exe` only if missing. Leave the installer and JSON files in the extraction folder.

## Standalone EXE

Save the verified download under the installed name below. Assign the installed file to a button. Tablet Doctor can also run from Downloads.

| Tool | Downloaded filename | Installed filename |
|---|---|---|
| <img src="../tools/onenote/pen-menu/assets/icon.png" width="24" alt=""> [Radial Pen Menu](../tools/onenote/pen-menu/README.md) | `Pen-Menu.exe` | `Pen Menu.exe` |
| <img src="../tools/onenote/eraser/assets/icon.png" width="24" alt=""> [Eraser](../tools/onenote/eraser/README.md) | `Eraser.exe` | `Eraser.exe` |
| <img src="../tools/onenote/pen-eraser/assets/icon.png" width="24" alt=""> [Pen ↔ Eraser](../tools/onenote/pen-eraser/README.md) | `Pen-Eraser.exe` | `Pen-Eraser.exe` |
| <img src="../tools/onenote/lasso-select/assets/icon.png" width="24" alt=""> [Lasso Select](../tools/onenote/lasso-select/README.md) | `Lasso-Select.exe` | `Lasso Select.exe` |
| <img src="../tools/onenote/select-and-type/assets/icon.png" width="24" alt=""> [Select and Type](../tools/onenote/select-and-type/README.md) | `Select-and-Type.exe` | `Select and Type.exe` |
| <img src="../tools/onenote/panning-hand/assets/icon.png" width="24" alt=""> [Panning Hand](../tools/onenote/panning-hand/README.md) | `Panning-Hand.exe` | `Panning Hand.exe` |
| <img src="../tools/onenote/insert-space/assets/icon.png" width="24" alt=""> [Insert Space](../tools/onenote/insert-space/README.md) | `Insert-Space.exe` | `Insert Space.exe` |
| <img src="../tools/onenote/zoom-100/assets/icon.png" width="24" alt=""> [Reset Zoom to 100%](../tools/onenote/zoom-100/README.md) | `Zoom-100.exe` | `Zoom 100.exe` |
| <img src="../tools/onenote/text-pen/assets/icon.png" width="24" alt=""> [Text Pen](../tools/onenote/text-pen/README.md) | `Text-Pen.exe` | `Text Pen.exe` |
| <img src="../tools/onenote/laser-pointer/assets/icon.png" width="24" alt=""> [Laser Pointer](../tools/onenote/laser-pointer/README.md) | `Laser-Pointer.exe` | `Laser Pointer.exe` |
| <img src="../tools/onenote/tablet-doctor/assets/icon.png" width="24" alt=""> [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) | `Tablet-Doctor.exe` | `Tablet Doctor.exe` |

**ZIP only** · [Pen Slots](../tools/onenote/pen-slots/README.md) includes seven files. [Switch Between Two Pens](../tools/onenote/switch-pens/README.md) includes `Pair.txt`.

## Check the installation

From the install folder, open the `Tablet Doctor.exe` supplied with that build. A full installation should show **18/18 launchers**, including **7/7 Pen Slots**. Partial installs can show **Review** for omitted files. The driver check only detects Huion processes. [Read the report](../tools/onenote/tablet-doctor/README.md#read-the-results), then [test a button in OneNote](tablet-setup.md#assign-a-button).

<details>
<summary>Fresh source build · 20 files</summary>

```text
C:\GraphicTabletTools\OneNote\
├── Eraser.exe
├── Insert Space.exe
├── Laser Pointer.exe
├── Lasso Select.exe
├── Pair.txt
├── Panning Hand.exe
├── Pen Menu.exe
├── Pen-Eraser.exe
├── Select and Type.exe
├── Switch Pens.exe
├── Tablet Doctor.exe
├── Text Pen.exe
├── Zoom 100.exe
└── Slots\
    ├── Pen Slot 01.exe
    ├── Pen Slot 02.exe
    ├── Pen Slot 03.exe
    ├── Pen Slot 04.exe
    ├── Pen Slot 05.exe
    ├── Pen Slot 06.exe
    └── Pen Slot 07.exe
```

</details>

## From source

Check the [build requirements](development.md#requirements). Run these commands in PowerShell from the repository root.

```powershell
.\scripts\build.ps1 -All
.\scripts\install.ps1 -All
```

The first command compiles the suite. The second installs it. Use both if you need the new filenames and the matching Tablet Doctor. Check that `Slots\Pen Slot 01.exe` exists in your installation before updating the driver.

To install only Radial Pen Menu, use `-Tool pen-menu` in place of `-All` on both lines. Assign buttons to the installed files. Rebuilding can replace files in `dist\OneNote`.

## Update or uninstall

- **Update** · [Back up your settings](tablet-setup.md#back-up-your-settings), close Tablet Doctor and the pen wheel, then let active launchers exit. Run Setup or the ZIP installer at the same path. [Update Pen Slot assignments](migration.md#pen-slot-filenames) when upgrading from an older release.
- **Move to another PC** · Install at the same path, copy your `Pair.txt` and [restore your button assignments](tablet-setup.md#restore-or-transfer). If paths changed, [remap the buttons](migration.md).
- **Uninstall** · Clear or reassign the affected buttons first. Remove only the installed files you no longer use. There is no background service to remove.
