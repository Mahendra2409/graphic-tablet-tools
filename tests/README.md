# Acceptance checks

Run `.\scripts\validate.ps1` on Windows with the wheel closed. Close OneNote first to include executable foreground checks. With OneNote running, validation skips that part to avoid operating on an open notebook.

## Inspect the current ribbon

From Windows PowerShell 5.1 after building, run `.\tests\inspect-onenote.ps1` with OneNote open. It reports the available Draw gallery and command controls without changing the selection. A hidden command can appear as missing on another tab.

To check the 100% zoom control, start with Draw selected and run `.\tests\inspect-onenote.ps1 -CheckView`. This briefly selects View and restores Draw. It never invokes zoom or reads page contents.

## Tablet Doctor live checks

**Live text reports, 18 December 2026.** Packaged Tablet Doctor 1.0.0 found all 18 matching launchers, seven slot executables, a valid pair, HuionTablet and the OneNote desktop ribbon. The first report found Zoom 100 enabled. The Pens gallery and four Draw commands were hidden and reported as Not checked.

A second run against the same installation using the suite 1.1.0 candidate returned **15 passed, 0 to review and 1 not checked**. Doctor detected seven editable slots and reported both configured pens, Eraser, Text Pen, Laser Pointer, Lasso Select, Select and Type, Panning Hand and Insert Space enabled. Only Zoom 100 was hidden. Neither report activated a command.

**Interactive testing.** The maintainer confirmed testing Tablet Doctor. Individual results were not recorded for the following regression checks.

- Start `Tablet Doctor.exe` from Explorer with OneNote closed. Confirm that file checks run and the live check is unavailable. Check the Huion process result against Task Manager.
- Open OneNote and expand Draw. Rerun, compare the visible slots and pair with the gallery, then repeat on View for Zoom 100. Check narrow windows, collapsed groups and a hidden ribbon. Verify the selection, tab, menus and page remain unchanged.
- Choose a separate partial installation. Confirm missing files, scroll through the results, run again and copy the report. Check that the folder path, notebook titles and pen names are absent. Close Doctor during a check and confirm it exits.

## v7 regression checks

- Resize a normal window to 550, 760 and 1100 pixels wide. Start on Home with Pens on the Quick Access Toolbar. Run Panning Hand twice. Verify **Draw → More Commands → Panning Hand** stays checked after each press and the menu closes. Repeat in Dock to Desktop with the ribbon hidden, then with the overflow already open.
- In the same narrow layouts, check Lasso Select, Select and Type (shown as **Select**) and Insert Space. Widen the window to verify the active ribbon toggle. Check Zoom 100 from both Home and Draw and reopen the ribbon to verify the starting tab was restored.
- With Lasso Select and Panning Hand, activate each command from a narrow docked window and after F11. Check that focus returns to the page and the selected tool stays active. A stray Escape can cancel these modes.
- In F11, compare long pen drags with the floating Pen Toolbar visible and hidden. Use the same page and zoom, testing both the launcher and OneNote’s built-in hand button. Record activation time separately from stutter during the drag. Restore the preferred toolbar setting afterward.
- With Draw already open and Tools or Pens collapsed, press Insert Space, a slot and Pen Menu in separate trials. The launcher should open the right group without closing the Draw flyout. Check that temporary popups close after the action.
- Compare response time with the saved v7 launchers under the same conditions. Record repeatable delays, lost focus or unexpected tab changes. The unit tests cannot establish live UI latency.

## Live checklist

**Real-world testing completed for the original 1.0.0 actions.** The maintainer confirmed completion on 18 December 2026. The observations below cover the cases documented individually.

**Recorded observations.** With OneNote desktop 16.0.20625.20232 and the 1.0.0 candidate, UI Automation confirmed Panning Hand at widths of 550, 760 and 1100 pixels and in a 675-pixel dock. The installed launcher kept the hand selected on a second press with the menu already open and returned focus to the page. Lasso Select, Select and Type and Insert Space activated in the 760-pixel window. Zoom 100 restored the previous tab from a starting zoom of 100%. In F11, a Huion pen user reported smooth dragging after hiding the floating Pen Toolbar. These notes do not record individual hardware assignments or a zoom change from another level.

### Regression checklist for future builds

Use a blank editable test page. Record Windows, OneNote and HuionTablet versions, the tablet model and the tested package versions. Repeat the following in a normal window with Draw expanded, from a different ribbon tab, in Full Page View (F11) and in Dock to Desktop. Include a narrow docked window with collapsed groups. Record pass, fail or unavailable for each tool and mode.

| Tool | Expected result |
|---|---|
| Pen Slots | Press each of seven assigned keys. Reorder, duplicate and remove pens. Verify positions, ignored missing slots and a copied Slot 08 launcher. |
| Pen Menu | Hover at each of six positions. Change a fountain pen between Plum, Light Blue, Ocean and a custom color. Reopen the wheel after each change and compare its swatch with Draw. Check again after reordering. Test center reset, edge placement, second-press cancellation, app switching, six-second timeout and immediate dismissal by another launcher. |
| Eraser | Repeated presses keep the eraser selected. |
| Pen/Eraser | Return to the previous slot after either eraser action. Remove the saved slot and check fallback to slot 1. Verify two windows keep separate state. |
| Switch Pens | Verify both directions, starting from another tool, changed pair, invalid file and missing slot. Restore the original pair. |
| Lasso Select | Loop around one stroke. Verify selection persists after the ribbon closes. |
| Select and Type | Place a caret, type and select an object. |
| Panning Hand | Drag the page. Verify no line appears and hand mode survives focus restoration. |
| Text Pen | Verify the built-in tool is selected and test handwriting when available. |
| Laser Pointer | Verify a temporary mark fades. |
| Insert Space | Drag to separate two note blocks. Undo the change. |
| Zoom 100 | Start from a different zoom, check 100% and tab restoration where the main ribbon is accessible. |

Compare with the previous launchers on the same window. Check rapid presses, page focus, switching away during activation and a foreground application other than OneNote. Confirm that no unrelated window receives input.

For custom mappings, check all 36 [example positions](../configs/huion-h1060p/example-onenote/README.md) against the driver. Export a fresh profile after reassignment. Keep any failed or unavailable scenarios explicit in the release notes.
