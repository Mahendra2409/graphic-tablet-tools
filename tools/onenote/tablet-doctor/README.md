# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Tablet Doctor

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Entry Point](src/TabletDoctor.cs) · [Checks](src/Diagnostics.cs) · [Window](src/DoctorForm.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`) Suite Utility** · **Custom Diagnostic Application** · Windows · `.NET Framework 4.5+` · Offline & Read-Only · `v1.0.0`

Check installed launchers, pen settings and visible OneNote controls.

![Open Tablet Doctor, review a missing slot and copy a report without personal paths.](assets/illustration.svg)

## Rendered application window

Actual Windows Forms interface rendered by `DoctorForm` (`Tablet Doctor.exe`):

![Actual Tablet Doctor window showing 15 passed checks and 1 not checked View control](assets/rendered-view.png)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** + Suite Install Folder |
| **Tool origin** | **Custom Suite Diagnostic GUI & CLI** |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Tablet Doctor.exe` *(runs directly from Explorer or Downloads)* |
| **Package type** | Installer ZIP + Standalone EXE (`Tablet-Doctor.exe`) |
| **Behavior** | Read-only, offline; never modifies files, activates commands, or opens `.cfg` exports |
| **Foreground required** | No (checks OneNote controls if `ONENOTE.EXE` is open; exits cleanly otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-tablet-doctor-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip.sha256)
- **[Standalone EXE (`Tablet-Doctor.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first.

## What it checks

1. **Installation & versions:** Compares all `18` expected launchers and `7` `Slots\Slot 01.exe`–`Slot 07.exe` files against the compiled suite catalog (`DoctorCatalog`) by product ID and version.
2. **`Pair.txt` syntax:** Verifies two distinct positive slot numbers (e.g. `1 3`).
3. **Huion driver process:** Checks whether `HuionTablet` or `HuionTabletCore` is running.
4. **Visible OneNote controls (`8 s` timeout):** When desktop `ONENOTE.EXE` is open, inspects the main ribbon without changing tabs or invoking tools:
   - **Draw visible:** Counts editable slots, verifies both `Switch Pens` slots exist and are enabled, and checks `Eraser`, `Text Pen`, `Laser Pointer`, `Lasso Select`, `Select and Type`, `Panning Hand`, and `Insert Space`.
   - **View visible:** Checks `Zoom 100`.

## Run & read results

1. Open desktop OneNote on an editable page with **Draw** expanded (file checks still run if OneNote is closed).
2. Double-click `Tablet Doctor.exe` (it defaults to `C:\GraphicTabletTools\OneNote`; click **Choose folder** for custom install roots—select the parent of `Slots`).
3. Expand **View** in OneNote and click **Run diagnostics** again to inspect **Zoom 100**.
4. Click **Copy report** to copy a privacy-safe summary to your clipboard.

| Status | Meaning | Next step |
|---|---|---|
| **Pass** | File, process, or exposed UI control matches expectations. | Still test physical tablet buttons in OneNote. |
| **Review** | Missing/wrong-version EXE, invalid `Pair.txt`, disabled tool, or Huion not running. | Follow the row's guidance (expected if you intentionally installed only a subset of tools). |
| **Not checked** | OneNote closed, ribbon hidden, or the target tab/control isn't currently exposed. | Expand **Draw** or **View** (or widen the window) and click **Run diagnostics**. |

> **Privacy guarantee:** Reports include only controlled check labels, relative file paths, slot numbers, and statuses—never your folder root path, notebook titles, custom pen names, or raw `Pair.txt` contents.

## PowerShell CLI mode (`--report`)

```powershell
# Build standalone EXE and ZIP locally
.\scripts\build.ps1 -Tool tablet-doctor -Package

# Print a text report for the default install folder
& '.\dist\packages\Tablet Doctor.exe' --report | Out-String

# Inspect a custom or staged folder
& '.\dist\packages\Tablet Doctor.exe' --report --root '.\dist\OneNote' | Out-String
```

| CLI Exit Code | Meaning |
|---|---|
| `0` | `0` `Review` rows (`Not checked` rows are allowed) |
| `1` | `1` or more `Review` rows |
| `2` | Invalid arguments (`Usage: Tablet Doctor.exe [--report] [--root <install folder>]`) |

See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) for fixes.
