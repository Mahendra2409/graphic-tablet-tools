# Install OneNote tools

Use Windows and OneNote desktop (`ONENOTE.EXE`) with English Draw controls. The tools use .NET Framework 4.x and Windows UI Automation. The web app and the former OneNote for Windows 10 app are unsupported. You need a tablet driver that can run a Windows executable. The examples use HuionTablet.

## Windows Setup

Use Windows with .NET Framework 4.5 or later. Setup contains the full suite and runs offline. It does not run PowerShell scripts or change your execution policy.

1. Open [GitHub Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases/latest) and download **onenote-suite-v1.2.0-setup.exe** and its matching `.exe.sha256` file. Setup is unsigned, so Windows may show an unknown publisher warning.
2. Compare the full SHA-256 hash with the first field in the checksum file. You can use `certutil -hashfile onenote-suite-v1.2.0-setup.exe SHA256` in Command Prompt in the download folder. Stop if the hashes differ or Windows reports a threat.
3. Close Tablet Doctor and Pen Menu. Double-click Setup, keep `C:\GraphicTabletTools\OneNote` and choose **Install**. For a custom installation, browse to the existing folder or select a writable local folder. Existing button assignments require the same path.
4. Select **Finish**. Open `Tablet Doctor.exe` in the install folder. Check for 18/18 launchers and 7/7 slots. [Assign a tablet button](tablet-setup.md) and test on a blank page.

## From a ZIP

1. Open [GitHub Releases](https://github.com/Mahendra2409/graphic-tablet-tools/releases). Choose the suite for all tools or the package named in a [tool guide](../README.md). If the release is unavailable, use the source instructions below.
2. Download the ZIP and its matching `.zip.sha256`. In PowerShell, run `Get-FileHash -Algorithm SHA256 .\onenote-suite-v1.2.0.zip` with your actual archive filename. Compare the complete hash to the first field in the checksum file. Stop if they differ. Builds are unsigned.
3. Extract the ZIP to a new, empty temporary folder. Open PowerShell in that folder and run `.\Install.ps1`. The installer checks the files listed in `install.json`, copies the launchers to `C:\GraphicTabletTools\OneNote` and preserves an existing `Pair.txt`. The suite also includes `versions.json` for reference.
4. If local policy blocks the script, copy the EXEs manually to `C:\GraphicTabletTools\OneNote`. Keep `Slots` intact. Copy `Pair.txt` beside `Switch Pens.exe` only if it is missing. Keep the installer and JSON files in the extraction folder.
5. [Assign a tablet button](tablet-setup.md) and test on a blank page.

## Single-tool updates

For a standalone EXE, compare its hash with the matching `.exe.sha256`. Use the installed filename shown in the [tool guide](../README.md#tool-catalog). For example, save `Pen-Menu.exe` as `Pen Menu.exe` so existing driver assignments keep working. Replace only that executable in `C:\GraphicTabletTools\OneNote`. Pen Slots ships as a ZIP containing `Slots\Slot 01.exe` through `Slots\Slot 07.exe`. Switch Pens ships with a default `Pair.txt`. Keep your own copy of that file when upgrading.

## From source

Open PowerShell in the repository root. Confirm `Test-Path "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"` returns `True`. The compiler also needs the Framework WPF UI Automation assemblies.

```powershell
.\scripts\build.ps1 -All
.\scripts\install.ps1 -All
```

The build writes to `dist\OneNote`. Installation copies the 18 action launchers and `Tablet Doctor.exe` into `C:\GraphicTabletTools\OneNote` and creates `Pair.txt` only if missing. Bind ordinary actions to EXEs in `C:\GraphicTabletTools\OneNote`. For the first pen, bind `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe`. If your previous installation used a flat folder, follow the [migration guide](migration.md) before reassigning any slots. To build and install a single tool, replace `-All` with `-Tool pen-menu` on both lines.

To check your installation, double-click [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) in Explorer. It also runs from the standalone download. Open Draw in OneNote first for the pen checks.

## Moving to another PC

The EXEs are portable between compatible Windows installations. Install at the same path on both computers before importing a Huion backup. The driver stores absolute paths. Keep the `Slots` subfolder and copy your personal `Pair.txt` separately.

## Update or uninstall

Close an open pen wheel and let any active launcher exit. Back up your profile and `Pair.txt`. Run the new Setup EXE and choose the same folder. For ZIP upgrades, use a fresh extraction folder and the same `-Destination`. Both methods preserve an existing `Pair.txt`. Replacing a file at its existing path leaves that assignment intact.

To uninstall, clear or reassign the driver buttons first. Then remove only the installed files you no longer use. There is no resident service to uninstall.
