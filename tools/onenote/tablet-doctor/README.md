# <img src="assets/icon.png" width="32" alt=""> Tablet Doctor

Check installed files, pen settings and visible OneNote controls.

![Tablet Doctor flags a missing slot and offers to copy the report.](assets/illustration.svg)

**Open in File Explorer** · Requires .NET Framework 4.5 or later.

```text
C:\GraphicTabletTools\OneNote\Tablet Doctor.exe
```

## Run a check

1. Open Tablet Doctor. It checks the default installation automatically. For a custom path, click **Choose folder** and select the folder containing `Slots`.
2. File checks work with OneNote closed. For live checks, expand **Draw** and click **Run diagnostics**. Repeat on **View** to check 100% zoom. Doctor uses the first desktop OneNote window it finds.

## Read the results

<a id="example-report"></a>

![Example Tablet Doctor window with 18 matching launchers and seven Pen Slots.](assets/rendered-view.png)

The window above shows a complete installation of suite **1.1.0**. The opening illustration shows a different example with one missing Pen Slot. Check the counts against your installation using the Doctor that came with your build.

**Seven missing files?** Use the Tablet Doctor that came with your suite. The current build checks `Slots\Pen Slot 01.exe` through `Slots\Pen Slot 07.exe`. The older published version expects the previous filenames. Mixing the two builds can flag working shortcuts as missing. [Compare filenames](../../../docs/migration.md#pen-slot-filenames).

**Other tablet brands** · The HuionTablet row checks only for `HuionTablet` or `HuionTabletCore`. **Review** is expected when neither runs. Skip that row if you use another driver. [Test your button](../../../docs/tablet-setup.md#assign-a-button) separately.

| Status | What to check |
|---|---|
| Pass | The check succeeded. A running driver process alone cannot confirm button assignments. |
| Review | Read the row. A partial installation or a different version can explain a missing match. |
| Not checked | Show the relevant tab, widen OneNote and try again. |

Doctor compares IDs and versions for 18 launchers. It checks `Pair.txt` syntax separately from Pen Slot availability. [Recorded example](../../../tests/README.md#recorded-results) · 15 passed, 0 to review, 1 unchecked because the zoom control was hidden.

**Copy report** replaces the clipboard. Reports include relative filenames and Pen Slot numbers. They omit the install path, notebook titles, pen names and raw settings. Review before sharing.

## Text report

From PowerShell in the installed folder, run the first command for the default installation or the second for a custom folder.

```powershell
& '.\Tablet Doctor.exe' --report | Out-String
& '.\Tablet Doctor.exe' --report --root 'D:\Tablet Tools\OneNote' | Out-String
```

Exit codes are `0` for no Review rows, `1` for at least one Review and `2` for invalid arguments. **Not checked** rows count separately.

## Download v1.0.0

| Download | SHA-256 | After [verification](../../../docs/installation.md#verify-the-download) |
|---|---|---|
| [Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip) | [ZIP checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip.sha256) | [Run the installer](../../../docs/installation.md#install-a-zip) |
| [Tablet-Doctor.exe](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe) | [EXE checksum](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe.sha256) | Run directly |

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md) · [Release notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-tablet-doctor%40v1.0.0)

<details>
<summary>Source and build</summary>

**Tablet Doctor** · Check installed launchers, pen settings and visible OneNote controls.

[Entry point](src/TabletDoctor.cs) · [Checks](src/Diagnostics.cs) · [Window](src/DoctorForm.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

From the [repository root](../../../docs/development.md#requirements), build the full suite and check its files without installing. To build only Doctor, replace `-All` with `-Tool tablet-doctor`.

```powershell
.\scripts\build.ps1 -All -Package
& '.\dist\packages\Tablet Doctor.exe' --report --root '.\dist\OneNote' | Out-String
```

</details>
