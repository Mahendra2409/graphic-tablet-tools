# Acceptance checks

[Automated checks](#automated-checks) · [Live checklist](#live-checklist) · [Tablet Doctor](#tablet-doctor-live-checks) · [Recorded results](#recorded-results)

## Automated checks

From the repository root on Windows, close the wheel and run `.\scripts\validate.ps1`. Close OneNote first to include foreground checks. With OneNote running, the test runner skips launching actions to avoid changing an open notebook.

The runner checks the manifests, documentation and tablet diagram, then builds and packages the tools. It exercises the action logic, portable Doctor reports, ZIP contents, checksums, installations and release staging in `dist`.

[Setup tests](setup.ps1) check a fresh install, a locked-file rollback, a retry with custom `Pair.txt` settings and rejection of a damaged embedded ZIP. They exercise the command-line installer. Check the interactive **Install → Finish** flow separately on a fresh folder and an upgrade.

### Inspect the current ribbon

After building Radial Pen Menu, open desktop OneNote and run the [inspection script](inspect-onenote.ps1) from Windows PowerShell 5.1.

| Command | What it checks |
|---|---|
| `.\tests\inspect-onenote.ps1` | Reports exposed gallery and command controls without changing the selection. Hidden commands can appear missing. |
| `.\tests\inspect-onenote.ps1 -CheckView` | Start with Draw selected and the normal ribbon expanded. Temporarily selects View, checks the 100% control and attempts to restore Draw. |

Neither command invokes zoom or reads the page contents.

## Live checklist

Use a blank editable page. Record the tablet model, Windows, OneNote, driver and package versions. Mark each result **Pass**, **Fail** or **Unavailable** in each mode.

- Normal window with Draw expanded, then another tab selected
- Full Page View (F11)
- Dock to Desktop, including a narrow window with collapsed groups

| Tool | Expected result |
|---|---|
| Pen Slots | Press each of seven assigned keys. Reorder, duplicate and remove pens. Verify positions, ignored missing slots and a copied `Pen Slot 08.exe` launcher. Verify that a copy with the retired filename exits with code `2`. |
| Radial Pen Menu | Hover at each of six positions. Change a fountain pen between Plum, Light Blue, Ocean and a custom color. Reopen the wheel after each change and compare its swatch with Draw. Check again after reordering. Test center reset, edge placement, second-press cancellation, app switching, six-second timeout and immediate dismissal by another launcher. |
| Eraser | Repeated presses keep the eraser selected. |
| Pen ↔ Eraser | Return to the previous Pen Slot after either eraser action. Remove the saved pen and check fallback to Pen Slot 01. Verify two windows keep separate state. |
| Switch Between Two Pens | Verify both directions, starting from another tool, changed pair, invalid file and missing Pen Slot. Restore the original pair. |
| Lasso Select | Loop around one stroke. Verify selection persists after the ribbon closes. |
| Select and Type | Place a caret, type and select an object. |
| Panning Hand | Drag the page. Verify no line appears and hand mode survives focus restoration. |
| Text Pen | Verify the built-in tool is selected and test handwriting when available. |
| Laser Pointer | Verify a temporary mark fades. |
| Insert Space | Drag to separate two note blocks. Undo the change. |
| Reset Zoom to 100% | Start from a different zoom, check 100% and tab restoration where the main ribbon is accessible. |

Compare with the previous launchers on the same window. Check rapid presses, page focus, switching away during activation and a foreground application other than OneNote. Confirm that no unrelated window receives input.

Test each assigned button. For the H1060P layout, check all 36 [example positions](../configs/huion-h1060p/example-onenote/README.md) against the driver. Export a fresh profile after reassignment. Keep any failed or unavailable scenarios explicit in the release notes.

## Tablet Doctor live checks

- Start `Tablet Doctor.exe` from Explorer with OneNote closed. Confirm that file checks run and the live check is unavailable. The HuionTablet row checks only Huion processes. Expect Review when neither is running.
- Open OneNote and expand Draw. Rerun, compare the visible Pen Slots and pair with the gallery, then repeat on View for Reset Zoom to 100%. Check narrow windows, collapsed groups and a hidden ribbon. Verify the selection, tab, menus and page remain unchanged.
- Choose a separate partial installation. Confirm missing files, scroll through the results, run again and copy the report. Check that the folder path, notebook titles and pen names are absent. Close Doctor during a check and confirm it exits.

## Narrow windows and Full Page View

- Resize a normal window to 550, 760 and 1100 pixels wide. Start on Home with Pens on the Quick Access Toolbar. Run Panning Hand twice. Verify **Draw → More Commands → Panning Hand** stays checked after each press and the menu closes. Repeat in Dock to Desktop with the ribbon hidden, then with the overflow already open.
- In the same narrow layouts, check Lasso Select, Select and Type (shown as **Select**) and Insert Space. Widen the window to verify the active ribbon toggle. Check Reset Zoom to 100% from both Home and Draw and reopen the ribbon to verify the starting tab was restored.
- With Lasso Select and Panning Hand, activate each command from a narrow docked window and after F11. Check that focus returns to the page and the selected tool stays active. A stray Escape can cancel these modes.
- In F11, compare long pen drags with the floating Pen Toolbar visible and hidden. Use the same page and zoom, testing both the launcher and OneNote’s built-in hand button. Record activation time separately from stutter during the drag. Restore the preferred toolbar setting afterward.
- With Draw already open and Tools or Pens collapsed, press Insert Space, a slot and Radial Pen Menu in separate trials. The launcher should open the right group without closing the Draw flyout. Check that temporary popups close after the action.
- If the earlier v7 launchers are available, compare response time under the same conditions. Record repeatable delays, lost focus or unexpected tab changes. The unit tests cannot establish live UI latency.

## Recorded results

The maintainer confirmed live testing of the original 1.0.0 actions on 18 December 2026 and also confirmed testing Tablet Doctor. The table summarizes the observations recorded individually. The checklists above describe repeatable tests for future builds.

### Actions · OneNote desktop 16.0.20625.20232

| Test | Recorded observation for the 1.0.0 candidate |
|---|---|
| Panning Hand | UI Automation confirmed activation at widths of 550, 760 and 1100 pixels and in a 675-pixel dock. With the menu open, a second press kept the hand selected and returned focus to the page. |
| Lasso Select, Select and Type, Insert Space | All three activated in the 760-pixel window. |
| Zoom 100 | Restored the previous tab when starting at 100%. A change from another zoom level was not recorded. |
| Full Page View | One Huion pen user reported smooth dragging after hiding the floating Pen Toolbar. |

These observations do not establish individual hardware assignments.

### Tablet Doctor · 18 December 2026

| Text report | Recorded observation |
|---|---|
| Packaged Doctor 1.0.0 | Found 18 matching launchers, including seven slot EXEs, a valid pair, HuionTablet and the desktop ribbon. Zoom 100 was enabled. The Pens gallery and four Draw commands were hidden and marked **Not checked**. |
| Suite 1.1.0 candidate, same installation | **15 passed, 0 to review, 1 not checked.** Found seven editable slots. Both configured pens, Eraser, Text Pen, Laser Pointer, Lasso Select, Select and Type, Panning Hand and Insert Space were enabled. Zoom 100 was hidden. |

Neither report activated a command. Individual results for the interactive Doctor checks were not recorded.
