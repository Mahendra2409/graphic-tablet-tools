# Troubleshooting

[Install or update](installation.md) · [Button setup](tablet-setup.md) · [Available shortcuts](../README.md#available-shortcuts) · [Exit codes](#action-exit-codes)

## A button does nothing

1. **Check OneNote.** Bring desktop OneNote to the foreground and open an editable page. Expand **Draw**, or **View** for Reset Zoom to 100%. Try the command directly.
2. **Check the button.** Confirm the driver can run a program. Check the [installed file](../README.md#available-shortcuts), clear any arguments and verify the OneNote profile if present. Test from OneNote. File Explorer usually takes focus when you double-click a launcher.
3. **Check the installation.** Open [Tablet Doctor](../tools/onenote/tablet-doctor/README.md#read-the-results) from Explorer. Choose the folder containing `Slots`. For **Not checked**, open the relevant tab and run diagnostics again. If you use another brand, skip the HuionTablet process row.

![Recorded check with all 18 launchers and seven Pen Slots matching. The 100% control is hidden.](assets/diagnostics-visual.svg)

The [recorded example](../tests/README.md#recorded-results) shows **Not checked** for the 100% control. Open **View** and run diagnostics again to expose that control.

## Pens and erasers

| Symptom | What to try |
|---|---|
| A renamed pen launcher does nothing | Install the [current build](installation.md#from-source) and choose its `Pen Slot 01.exe` file. The old filename format returns exit code `2` with this build. |
| Tablet Doctor reports seven missing Pen Slots | Use the Doctor from the same installation. Check the [filename format](migration.md#pen-slot-filenames) that it expects. |
| Wrong pen | [Check Pen Slot order](pen-slots.md) after reordering. Include highlighters and skip Eraser, Text Pen and Laser Pointer. |
| Existing ink changes color | Deselect strokes before switching pens. |
| Switch Between Two Pens does nothing | Check [Pair.txt](../tools/onenote/switch-pens/README.md#choose-two-pens) beside `Switch Pens.exe`. Both positions must exist and be enabled. |
| Pen ↔ Eraser returns to another pen | Check the same OneNote window and current pen order. A missing position falls back to Pen Slot 01. |
| Radial Pen Menu says **Show pen tools** | Expand Draw. In Full Page View, press **F11** to return to the regular window and retry. |
| Radial Pen Menu disappears | Hover with the tip raised over OneNote. New input, a second press, switching apps or a [timeout](../tools/onenote/pen-menu/README.md#choose-a-pen) can dismiss the wheel. |

## Window size and page movement

| Symptom | What to try |
|---|---|
| Command missing in a narrow or docked window | Widen OneNote. Check **Draw → More Commands** for Panning Hand, Lasso Select, Select and Insert Space, or **View → More Commands** for **100%**. |
| Page movement stutters in Full Page View | Repeat the drag with OneNote's own hand button. If both stutter, [test with the Pen Toolbar hidden](../tools/onenote/panning-hand/README.md#if-dragging-stutters). |

## Installation and updates

| Symptom | What to try |
|---|---|
| SHA-256 mismatch | Stop. Download the file and its matching checksum from the same release and [verify again](installation.md#verify-the-download). |
| PowerShell blocks `Install.ps1` | Use [Windows Setup](installation.md#windows-setup) for the full suite or [copy the ZIP contents manually](installation.md#install-a-zip). |
| Setup cannot replace a file | Close Tablet Doctor and Radial Pen Menu, wait for launchers to exit and check write access. If Setup reports a recovery folder, keep it until you verify the previous files. |
| Button stopped working after a move | [Update every affected path](migration.md), including menu items. Check spaces and hyphens in EXE names. |

## Action exit codes

The table applies to OneNote shortcuts. For [Tablet Doctor `--report`](../tools/onenote/tablet-doctor/README.md#text-report), `0` means no Review rows, `1` means at least one Review and `2` means invalid arguments. Unchecked rows alone do not cause a nonzero exit.

| Code | Meaning |
|---|---|
| 0 | Action completed, tool already selected or menu canceled |
| 1 | OneNote unavailable in the foreground or active window changed |
| 2 | Invalid slot filename, missing pair file or invalid pair |
| 3 | Reset Zoom to 100% could not locate the required ribbon or command |
| 4 | Command or slot missing, unavailable or disabled |
| 5 | Automation failed or the launcher could not confirm selection or focus |
| 6 | Unexpected error, such as an inaccessible file or changing window |
| 7 | Timed out waiting for another action in the same window |

[Foreground check](../tools/onenote/_core/ToolRunner.cs) · [Selection logic](../tools/onenote/_core/OneNoteSelection.cs) · [Window lock](../tools/onenote/_core/OneNoteSession.cs)
