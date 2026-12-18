# Tablet Doctor

Check installed launchers, pen settings and visible OneNote controls.

![Open Tablet Doctor, review a missing slot and copy a report without personal paths.](assets/illustration.svg)

## Download v1.0.0

**[Installer ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip.sha256)

**[Standalone EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe.sha256)

[Verify the checksum](../../../docs/installation.md) before running the unsigned download. Run the standalone EXE directly or extract the ZIP and run `.\Install.ps1` to install `Tablet Doctor.exe`.

## Run a check

1. On Windows with .NET Framework 4.5 or later, open desktop OneNote on an editable page and expand **Draw**. File checks work even with OneNote closed.
2. Double-click `Tablet Doctor.exe` from Explorer. It scans `C:\GraphicTabletTools\OneNote` automatically. Use **Choose folder** for a custom installation. Select the parent of `Slots`.
3. Read the results. Expand **View** in OneNote and click **Run diagnostics** again to check Zoom 100. Only controls exposed by the current ribbon can be inspected. With multiple windows, Doctor checks the first desktop main window it finds.
4. **Copy report** replaces the clipboard with the current results. Review them before sharing. Reports include relative launcher names, slot numbers and check results. They omit the install path, notebook titles, custom pen names and raw settings.

| Result | What to do |
|---|---|
| Pass | The displayed check succeeded. Compare the hardware action separately in OneNote. |
| Review | Follow the row's suggestion. A different tool version or an intentional partial install can also cause this result. |
| Not checked | Open the relevant tab, expand the ribbon or widen the window. Some features depend on the OneNote build. |

The reference list comes from the manifests for 12 actions with 18 launchers. Doctor compares embedded product IDs and versions. Use published SHA-256 checksums to verify downloads. A HuionTablet or HuionTabletCore process indicates that software is running. Verify the connected tablet, profile and key assignments in [HuionTablet](../../../docs/tablet-setup.md).

Doctor runs on demand and stays offline. It does not open driver exports, read page content, activate commands, change settings or install anything. It checks the syntax of `Pair.txt` separately from whether both pens are available in the visible gallery. See [troubleshooting](../../../docs/troubleshooting.md) for fixes.

## Build or run from PowerShell

From the repository root, build the standalone EXE and `onenote-tablet-doctor-v1.0.0.zip` with its installer. No installation is required to run the EXE.

```powershell
.\scripts\build.ps1 -Tool tablet-doctor -Package
& '.\dist\packages\Tablet Doctor.exe' --report | Out-String
& '.\dist\packages\Tablet Doctor.exe' --report --root '.\dist\OneNote' | Out-String
```

Pipe the Windows executable's output as shown for a text-only report. Exit code 0 means no Review rows, 1 means at least one Review and 2 indicates invalid arguments. Unchecked items are counted separately. Omit `--report` for the graphical window.

[Entry point](src/TabletDoctor.cs) · [Checks](src/Diagnostics.cs) · [Window](src/DoctorForm.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)
