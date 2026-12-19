# Troubleshooting & Exit Codes

[Docs Index](README.md) · [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) · [Huion Setup](tablet-setup.md) · [Acceptance Tests](../tests/README.md)

![Tablet Doctor diagnostic overview: offline summary counts, Pass/Review/Not checked rows, and redacted clipboard report](assets/diagnostics-visual.png)

## Quick triage

Run **`C:\GraphicTabletTools\OneNote\Tablet Doctor.exe`** from File Explorer first. It checks all 18 launcher files, `Slots\`, `Pair.txt`, the Huion process, and visible OneNote controls offline and read-only. Expand **Draw** (or **View** for Zoom 100) before clicking **Run diagnostics**.

```mermaid
flowchart TD
    A["Button press fails"] --> B["Run Tablet Doctor.exe"]
    B --> C{"Any Review rows?"}
    C -- "Yes" --> D["Fix missing or mismatched EXE, Pair.txt, or start HuionTablet"]
    C -- "No" --> E{"Is desktop ONENOTE.EXE in foreground?"}
    E -- "No" --> F["Click inside OneNote desktop (do not test EXEs from Explorer)"]
    E -- "Yes" --> G["Expand Draw or View and check English labels or Exit code"]
```

## Common symptoms & fixes

### Activation & focus

| Symptom | Cause | Fix |
|---|---|---|
| **Nothing happens** | Foreground window is not `ONENOTE.EXE` (e.g. double-clicked EXE in Explorer), wrong driver profile, or empty/wrong path. | Bring desktop OneNote to the foreground, confirm `ONENOTE.EXE` is selected in HuionTablet, verify **Run Program** path with empty arguments, and check keys are enabled. |
| **Action runs slowly or fails while switching windows** | Focus moved away during activation or another action held the per-window lock (`1200 ms` timeout). | Keep OneNote active until the tool finishes; avoid holding or mashing multiple action keys simultaneously. |
| **Wrong OneNote edition** | Using OneNote for the web or OneNote for Windows 10. | Switch to Windows desktop OneNote (`ONENOTE.EXE`) with English controls. |

### Pens, slots & colors

| Symptom | Cause | Fix |
|---|---|---|
| **Wrong pen selected** | Editable slot numbers follow the current left-to-right **Draw** gallery order (including highlighters, skipping fixed tools). | Re-count editable tools left-to-right in Draw. Reordering pens immediately shifts slot numbers. |
| **Ink strokes change color** | Existing strokes were still selected on the page when switching pens. | Tap blank space or deselect ink before pressing a pen button. |
| **Switch Pens does nothing** | `Pair.txt` is missing, unreadable, invalid, or either slot number does not exist/is disabled in Draw. | Open `Pair.txt` beside `Switch Pens.exe`, enter two distinct positive slot numbers (e.g. `1 3`), verify both slots exist in Draw, and save. |
| **Pen/Eraser returns to Slot 1 instead of previous pen** | No saved slot existed for that window (`-LastPen.txt` in `%TEMP%`), or the previously saved slot was deleted from Draw. | Select any editable pen once to record its slot for that window; if removed, Pen/Eraser intentionally falls back to Slot 1. |

### <img src="../tools/onenote/pen-menu/assets/icon.png" width="20" align="absmiddle" alt=""> Pen Menu wheel

| Symptom | Cause | Fix |
|---|---|---|
| **Wheel shows `"Show pen tools"`** | No editable pens are exposed in Draw or the floating toolbar (times out in `1.5 s`). | Expand **Draw** or expose the floating pen toolbar; in Full Page View, exit with `F11` if hidden. |
| **Wheel closes immediately** | Cursor left OneNote, stylus touched the tablet (`WM_INPUT`), a mouse/key press occurred, another launcher ran, second press canceled it, or `6 s` elapsed. | Keep the stylus tip **raised** (hovering) over the OneNote window and move outward toward a sector for ~`72 ms`. |
| **Wheel shows gray color for a pen** | Custom or unrecognized ink color/effect record was not matched in `InkToolboxPens` or English label. | Standard Office names, hex colors (`#RRGGBB`), and built-in effects (`Ocean`, `Lava`, `Galaxy`, `Rainbow`, `Rose Gold`, `Gold`, `Silver`, `Bronze`) preview directly; selection still activates the exact slot. |

### Narrow, docked & Full Page View

| Symptom | Cause | Fix |
|---|---|---|
| **Tool fails in narrow or docked window** | OneNote moved commands into collapsed groups (`Tools`, `Pens`) or **More Commands** (`Draw` / `View` overflow). | Check that the command exists under **Draw → More Commands** (or **View → More Commands** for Zoom 100) and retest; verify in a wider window. |
| **Panning stutters in Full Page View (`F11`)** | Floating Pen Toolbar overhead in OneNote during long drags (the launcher exits immediately after selecting the hand). | Press `F11`, choose **Hide Pen Toolbar**, and retest the drag. Compare with OneNote's own **Draw → Panning Hand** button. See [Panning Hand](../tools/onenote/panning-hand/README.md). |

### Installation & updates

| Symptom | Cause | Fix |
|---|---|---|
| **Launchers stop working after moving folders** | Huion `.cfg` stores absolute paths to `.exe` files. | Re-browse every moved launcher in HuionTablet (including Soft Keys and Quick Menu tiles), or keep files at `C:\GraphicTabletTools\OneNote`. |
| **Installer cannot overwrite an `.exe`** | Pen Menu wheel is still open, a launcher hasn't exited, or destination lacks write permission. | Dismiss Pen Menu, close Tablet Doctor, wait for active tools to exit, and verify folder write permissions. |

## Exit codes reference

### OneNote action launchers

Every action launcher (`Slot 01–07`, `Pen Menu`, `Switch Pens`, `Eraser`, `Pen-Eraser`, `Lasso Select`, `Select and Type`, `Panning Hand`, `Insert Space`, `Text Pen`, `Laser Pointer`, `Zoom 100`) returns one of the following exit codes:

| Code | Meaning | Typical cause |
|---|---|---|
| `0` | **Success** | Tool selected/invoked, already active, or `Pen Menu` dismissed/canceled. |
| `1` | **Foreground window mismatch** | Foreground window is not `ONENOTE.EXE`, or focus left the OneNote frame mid-action. |
| `2` | **Invalid configuration or filename** | `PenSlot` could not parse a positive integer after `Slot `, or `Pair.txt` is missing/invalid for `Switch Pens`. |
| `3` | **View surface unavailable** | `Zoom 100` could not locate the View tab or `ZoomCurrent100` control. |
| `4` | **Target control missing or disabled** | Command, editable slot, fixed tool, or Draw gallery is missing, disabled, or became detached. |
| `5` | **UIA transition unconfirmed** | Required UI Automation pattern (`SelectionItem`, `Toggle`, or `Invoke`) missing, state did not commit, or focus remained in ribbon after overflow menu. |
| `6` | **Unexpected error** | Unhandled runtime error (e.g. OneNote closed mid-action or inaccessible file). |
| `7` | **Per-window lock timeout** | Another launcher held the window mutex (`Local\HuionOneNote-...-Lock`) longer than `1200 ms`. |

### Tablet Doctor CLI (`--report`)

| Code | Meaning |
|---|---|
| `0` | Scan completed with **0 `Review` rows** (`Not checked` rows are allowed and counted separately). |
| `1` | Scan completed with **1 or more `Review` rows**. |
| `2` | Invalid command-line arguments (`Usage: Tablet Doctor.exe [--report] [--root <install folder>]`). |
