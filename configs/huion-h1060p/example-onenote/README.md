# OneNote starter layout for the Huion H1060P

![Suggested controls for OneNote, including the pen buttons and Quick Menu](tablet.svg)

This example shows one way to arrange the 36 controls. Assign them manually in HuionTablet. The diagram is a suggestion and has no verified hardware assignments.

## Try it

1. [Install the suite](../../../docs/installation.md) and [export your current driver settings](../../../docs/tablet-setup.md) before changing any buttons.
2. Select the H1060P and the `ONENOTE.EXE` profile. Enable the keys you want to use. Choose **Run Program** for blue controls. Browse to the corresponding EXE under `C:\GraphicTabletTools\OneNote` and leave the arguments empty.
3. Start with S1 and choose `Slots\Slot 01.exe`. With desktop OneNote in front, press S1 to select the first editable tool on Draw. Repeat for the other slots you use.
4. Choose **Keyboard Key** for shortcuts. Configure the two pen buttons under **Digital Pen**, then set up Quick Menu separately. Test each action on a blank page.

| Controls | Suggested actions in order |
|---|---|
| K1–K4 | Undo (Ctrl+Z), Redo (Ctrl+Y), Pen Menu, Pen/Eraser |
| K5–K8 | Lasso Select, Panning Hand, Switch Pens, Eraser |
| K9–K12 | Select and Type, Zoom 100, Copy (Ctrl+C), Paste (Ctrl+V) |
| S1–S7 | Slots 01–07 in Draw order |
| S8–S16 | Leave unassigned |
| P1, P2 | Quick Menu on the upper button, right click near the nib |
| Q1–Q3 | Laser Pointer, Text Pen, Insert Space |
| Q4–Q6 | Lasso Select, Panning Hand, Zoom 100 |

**Quick Menu** is Huion's six-tile menu. **Pen Menu** opens the suite's wheel for six editable OneNote pens.

## Files

[Profile metadata](profile.json) and [key bindings](keymap.json) describe the diagram. The [shared layout](../../_layouts/huion-h1060p.json) supplies its geometry. Run `.\scripts\render-tablet.ps1` from the project root to regenerate the SVG.

HuionTablet imports a binary `.cfg` export. This example has no importable file. Keep personal exports private and use the driver's Export command to save your own layout.
