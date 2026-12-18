# Testing & Acceptance Checks

[Docs Index](../docs/README.md) · [Build & Release](../docs/development.md) · [Troubleshooting](../docs/troubleshooting.md)

Validation spans three layers: automated repository/build checks, a read-only ribbon probe, and live hardware checks inside desktop OneNote.

## 1. Automated validation (`validate.ps1`)

Run from the repository root on Windows with any open Pen Menu wheel closed:

```powershell
.\scripts\validate.ps1
```

- **With OneNote closed (recommended):** Runs manifest/link/diagram validation, compiles all 13 tools, executes `Behavior.cs` unit checks, verifies isolated single-tool & suite installations, tests `Tablet Doctor --report` (valid & partial installs), verifies all **18 action launchers exit `1`** when OneNote is not foreground, and checks ZIPs, SHA-256 hashes, and release staging.
- **With OneNote open:** Runs all checks except launching action EXEs (to avoid touching an active notebook).

## 2. Read-only OneNote ribbon probe (`inspect-onenote.ps1`)

After building (`.\scripts\build.ps1 -All`), open desktop OneNote (`ONENOTE.EXE`) and run from **Windows PowerShell 5.1**:

| Command | What it inspects | Mutates state? |
|---|---|---|
| `.\tests\inspect-onenote.ps1` | Reads exposed Pens gallery (editable slot count, Eraser, Text Pen, Laser Pointer) and ribbon command IDs (`TabInk`, `TabView`, `LassoSelect`, `SelectAndTypeMode`, `PanningHand`, `PenInsertSpace`, `ZoomCurrent100`). | No |
| `.\tests\inspect-onenote.ps1 -CheckView` | Start on **Draw** with normal ribbon expanded. Briefly selects **View**, verifies `ZoomCurrent100`, and restores **Draw**. | Temporarily switches tab only |

Neither command invokes zoom or reads page contents.

## 3. Live manual acceptance checklist

Test on a **blank editable page**. Record Windows version, OneNote build, HuionTablet version, tablet model, and tested package versions. Test across:

- **Normal window:** Draw expanded, then another tab selected (e.g. Home)
- **Full Page View (`F11`):** Both floating Pen Toolbar visible and hidden
- **Dock to Desktop:** Including narrow widths where groups or commands collapse into **More Commands**

| Tool | Live checks to pass |
|---|---|
| **Pen Slots** | Press all 7 assigned keys; reorder, duplicate, and remove pens; verify missing slot does nothing; copy `Slot 08.exe` and test 8th slot. |
| **Pen Menu** | Hover all 6 sectors (counterclockwise from top); change a fountain pen (`Plum`, `Light Blue`, `Ocean`, custom `#RRGGBB`) and verify swatch matches Draw; test center reset, edge clamping, second-press cancel, app switch, `6 s` timeout (`1.5 s` when empty), and dismissal by another launcher. |
| **Eraser** | Repeated presses stay in eraser mode. |
| **Pen/Eraser** | Returns to previous slot after either `Eraser` or `Pen/Eraser`; delete saved slot and verify fallback to Slot 1; confirm two OneNote windows keep independent state. |
| **Switch Pens** | Toggle both ways, start from another tool, edit `Pair.txt` (`1 3` → `2,5`), test invalid/missing slot (must not switch), then restore original pair. |
| **Lasso Select** | Trace closed loop around one stroke; verify selection persists after ribbon closes. |
| **Select and Type** | Switch from drawing, click blank canvas to type, click object to select. |
| **Panning Hand** | Drag page without drawing ink; verify mode survives canvas focus restoration. |
| **Text Pen** | Activate built-in Text Pen and handwrite a test word (when available). |
| **Laser Pointer** | Activate Laser Pointer and verify temporary mark fades. |
| **Insert Space** | Drag between two note blocks to increase/reduce gap, then undo. |
| **Zoom 100** | Start away from `100%`, press key, verify `100%` zoom and previous tab restoration. |

Also test rapid presses, switching windows mid-action, pressing keys when another app is focused (must not send input elsewhere), and verifying all 36 [H1060P example controls](../configs/huion-h1060p/example-onenote/README.md) if using custom bindings.

## 4. Narrow, docked & F11 regression checks (v7)

- Resize normal window to `550 px`, `760 px`, and `1100 px` wide; start on **Home** (even with Pens on Quick Access Toolbar) and run **Panning Hand** twice. Verify **Draw → More Commands → Panning Hand** stays checked and the menu closes. Repeat in Dock to Desktop (ribbon hidden and overflow already open).
- In the same narrow layouts, verify **Lasso Select**, **Select and Type** (labeled **Select** in overflow), **Insert Space**, and **Zoom 100** (from Home and Draw, confirming prior tab restoration).
- Confirm **Lasso Select** and **Panning Hand** return focus to the page without a stray Escape canceling the active tool.
- In `F11`, compare long pen drags with the floating Pen Toolbar visible vs hidden (both launcher and OneNote's built-in hand button), recording activation latency separately from drag stutter.
- With Draw already open and `Tools` or `Pens` collapsed, invoke **Insert Space**, a **Pen Slot**, and **Pen Menu**—each should expand the right group without prematurely closing Draw, then clean up temporary popups.

## 5. Tablet Doctor live checks

- Run `Tablet Doctor.exe` from Explorer with OneNote **closed**: verify file checks run, Huion process matches Task Manager, and OneNote live checks show **Not checked**.
- Open OneNote with **Draw** expanded, re-run, compare visible slots & `Pair.txt`, then repeat on **View** for Zoom 100. Verify narrow/collapsed/hidden ribbons do not mutate the active tab, tool, or page.
- Point **Choose folder** at an incomplete folder: verify missing/mismatched files flag **Review**, scroll results, click **Copy report**, and verify the folder root path, notebook titles, and custom pen names are omitted. Close Doctor mid-scan to verify clean exit.

## 6. Recorded baseline observations (18 Dec 2026)

The maintainer confirmed real-world live testing of the initial `1.0.0` actions and Tablet Doctor on **18 December 2026** (OneNote desktop `16.0.20625.20232`). These recorded results are kept separate from future regression checklists above and do not establish individual hardware button mappings:

| Component | Observed result |
|---|---|
| **Panning Hand** | UI Automation confirmed activation at `550 px`, `760 px`, and `1100 px` widths and in a `675 px` dock. A second press with the menu open kept hand mode active and restored page focus. |
| **Lasso Select, Select and Type, Insert Space** | All three activated in the `760 px` window. |
| **Zoom 100** | Restored the prior tab when starting at `100%` (zoom change from a non-100% level was not recorded). |
| **Full Page View (`F11`)** | Smooth pen dragging reported after hiding OneNote's floating Pen Toolbar. |
| **Tablet Doctor (`1.0.0` packaged)** | Found `18/18` launchers, `7` slots, valid `Pair.txt`, HuionTablet, desktop ribbon, and enabled Zoom 100; Pens gallery and 4 Draw commands were hidden (`Not checked`). |
| **Tablet Doctor (`1.1.0` candidate, same install)** | Reported **15 passed, 0 to review, 1 not checked** (`7` editable slots, both paired pens, Eraser, Text Pen, Laser Pointer, Lasso Select, Select and Type, Panning Hand, and Insert Space enabled; Zoom 100 hidden). Neither run invoked any command. |
