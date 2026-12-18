# Troubleshooting

Run [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) from Explorer to check the installation, Switch Pens settings, Huion process and visible ribbon. Expand Draw or View and run it again for hidden controls.

| Symptom | Check |
|---|---|
| PowerShell blocks `Install.ps1` | Download the [Windows Setup EXE](installation.md#windows-setup) for the suite. Leave the execution policy unchanged. |
| Setup cannot replace a file | Close Tablet Doctor and Pen Menu, let running launchers exit and retry. If Setup reports a recovery folder, keep it until you verify the previous files. |
| Nothing happens | Confirm the OneNote profile is selected in HuionTablet. Check Run Program, path and enabled keys. Bring desktop OneNote to the foreground. Testing by double-clicking in File Explorer normally fails the foreground check. |
| Wrong pen | Count the editable Draw tools again from the left, including highlighters. Fixed tools do not count. Changing the gallery order changes the slots. |
| Ink changes color | Deselect existing strokes before switching pens. |
| Pen Menu shows “Show pen tools” | Expose Draw or the floating toolbar. In Full Page View, try F11 to return to the regular window. |
| Panning stutters in F11 even with OneNote’s own hand button | Choose **Hide Pen Toolbar** in Full Page View and repeat the same drag. If it makes no difference, choose **Show Pen Toolbar**. See [Panning Hand](../tools/onenote/panning-hand/README.md). |
| Wheel disappears | Keep the tip raised over OneNote. A new click, key, program switch, second press or timeout can dismiss it. |
| Switch Pens is inactive | Check that `Pair.txt` beside the EXE contains two different positive positions and both exist. Try `1 3` with at least three pens. |
| Pen/Eraser returns to another pen | Check the same OneNote window and slot order. If the previous slot is gone the launcher tries slot 1. |
| A tool fails in a resized or docked window | Look under **Draw → More Commands** for Panning Hand, Lasso Select, Select and Insert Space. Zoom 100 may be under **View → More Commands**. The launchers open these menus automatically. Check the assigned EXE path and compare with a wider window. |
| A launcher stops working after moving it | Browse to its new location in every affected driver profile and Quick Menu tile. |
| Installer cannot replace a file | Dismiss the wheel, wait for the launcher to exit and check write access to the destination. |

## Exit codes for OneNote action launchers

| Code | Meaning |
|---|---|
| 0 | Completed, already selected or menu canceled |
| 1 | Foreground OneNote window unavailable or changed |
| 2 | Invalid slot filename or missing/invalid pair |
| 3 | Required ribbon or View tab unavailable |
| 4 | Command, slot or enabled target unavailable |
| 5 | Required automation operation unavailable or selection unconfirmed |
| 6 | Unexpected error, including an inaccessible file or a changing window |
| 7 | Another action held the per-window lock too long |

[Tablet setup](tablet-setup.md) · [Acceptance checks](../tests/README.md)
