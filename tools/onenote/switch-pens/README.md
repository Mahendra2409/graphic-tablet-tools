# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Switch Pens

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/SwitchPens.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **Custom Two-Slot Toggle** *(reads `Pair.txt`)* · Windows · `v1.0.0`

Alternate between two slots configured in Pair.txt.

![Slot 1 active then Pair.txt = 1 3 then Next press selects slot 3](assets/illustration.svg)

## Pair toggle demo

![Animated demo showing Switch Pens alternating between Pair.txt slots 1 and 3](assets/switch-pens-toggle.gif)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Custom Suite Toggle** (driven by `Pair.txt`) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Switch Pens.exe` + `Pair.txt` |
| **Package type** | Installer ZIP only (bundles default `Pair.txt`) |
| **Target UI** | **Draw → Pens gallery** (two configured slots) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-switch-pens-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. Running `.\Install.ps1` creates `Pair.txt` only if missing and preserves your customized `Pair.txt` during upgrades.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- Both configured editable slots present and enabled in **Draw**

## How it works

1. Reads `Pair.txt` from the same folder as `Switch Pens.exe` (`A` and `B`, default `1 3`) on **every press**.
2. If slot `A` is currently selected, selects slot `B`. Otherwise (including when slot `B`, an eraser, or any other tool is active), selects slot `A`.
3. Updates the per-window saved slot (`-LastPen.txt`) so [Pen/Eraser](../pen-eraser/README.md) knows which pen you were last using.

## Install & assign

1. Extract `onenote-switch-pens-v1.0.0.zip` into a new empty folder and run `.\Install.ps1` in PowerShell.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key**, choose a key, and set **Run Program → Browse** to `C:\GraphicTabletTools\OneNote\Switch Pens.exe`.
3. Leave **Arguments** blank and confirm.

## Configuration (`Pair.txt`)

Edit `C:\GraphicTabletTools\OneNote\Pair.txt` in Notepad:

- Enter **two distinct positive slot numbers** (for example, `1 3` or `2,5`). Spaces, commas, tabs, and line breaks are accepted.
- Save the file—changes take effect on the next key press without restarting anything.
- Back up `Pair.txt` separately when moving to another PC (`Huion .cfg` exports do not include it).

## Troubleshooting

- **Missing or invalid `Pair.txt`:** Exits with code `2` without changing tools.
- **Configured slot missing or disabled in Draw:** Exits with code `4` without changing tools. Re-check left-to-right editable tool order in Draw.
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool switch-pens
.\scripts\install.ps1 -Tool switch-pens
```
