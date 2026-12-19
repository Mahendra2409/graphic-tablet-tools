# Understanding Pen Slots

A **Pen Slot** is the position of a pen or highlighter on OneNote’s **Draw** tab. The number follows the position, even when you change the color or move a pen.

## Pen order in OneNote

![In this Draw tab, Pen Slots 01 through 07 run from the gray pen to the blue brush. Skip Eraser, Text Pen and Laser Pointer.](assets/onenote/order.svg)

Count from the left. Include editable pens, highlighters, pencils, brushes, fountain pens and duplicates. Skip **Eraser**, **Text Pen** and **Laser Pointer**. The numbers above are guide labels.

OneNote desktop **16.0.20625.20232** exposed seven editable positions in this capture. The gray selection box is on the **blue pen in position 02**. Your gallery can have a different number of pens in a different order.

| Pen Slot | Pen shown in the capture | Launcher in `Slots` |
|---|---|---|
| 01 | <img src="assets/onenote/pens/gray-pen.png" width="30" alt=""> Gray pen | `Pen Slot 01.exe` |
| 02 | <img src="assets/onenote/pens/blue-pen.png" width="30" alt=""> Blue pen | `Pen Slot 02.exe` |
| 03 | <img src="assets/onenote/pens/orange-pen.png" width="30" alt=""> Orange pen | `Pen Slot 03.exe` |
| 04 | <img src="assets/onenote/pens/red-pen.png" width="30" alt=""> Red pen | `Pen Slot 04.exe` |
| 05 | <img src="assets/onenote/pens/yellow-highlighter.png" width="30" alt=""> Yellow highlighter | `Pen Slot 05.exe` |
| 06 | <img src="assets/onenote/pens/fountain-pen.png" width="30" alt=""> Blue fountain pen | `Pen Slot 06.exe` |
| 07 | <img src="assets/onenote/pens/brush-pen.png" width="30" alt=""> Blue brush pen | `Pen Slot 07.exe` |

## What happens if I reorder my pens?

In the example above, **Pen Slot 03** selects orange. If you swap the orange and red pens, the same button selects red. The filename and driver assignment stay the same.

![The first four editable pens before and after swapping positions 03 and 04. Pen Slot 03.exe draws in orange first and red after the swap.](assets/onenote/reorder.svg)

This also affects the radial menu, the pair in `Pair.txt` and the pen you return to after erasing. If you want a button to keep selecting a particular color, keep that pen in the same position or update the assignment after moving it.

## How many buttons do I need?

Each direct selection needs its own button. With one button, use **Radial Pen Menu** to choose among the first six positions, or **Switch Between Two Pens** for a specific pair. You can assign fewer than seven launchers.

## Choose a shortcut

These paths are relative to the installation folder for the current source build. If your installation has different filenames, [upgrade the launchers and update your profile](migration.md#pen-slot-filenames).

| I want to | Assign |
|---|---|
| Select the third pen directly | [Pen Slots](../tools/onenote/pen-slots/README.md) → `Slots\Pen Slot 03.exe` |
| Pick from the first six with one button | [Radial Pen Menu](../tools/onenote/pen-menu/README.md) → `Pen Menu.exe` |
| Switch between two positions | [Switch Between Two Pens](../tools/onenote/switch-pens/README.md) → `Switch Pens.exe` |
| Erase and return to my pen | [Pen ↔ Eraser](../tools/onenote/pen-eraser/README.md) → `Pen-Eraser.exe` |

[Assign a button](tablet-setup.md#assign-a-button) · [All shortcuts](../README.md#available-shortcuts)
