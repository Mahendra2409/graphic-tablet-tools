# Move existing OneNote shortcuts

Use this guide when a driver profile points to an older folder. If all paths already match, follow [Update or uninstall](installation.md#update-or-uninstall).

## Pen Slot filenames

Only `Pen Slot NN.exe` filenames work in the current build. The published suite v1.2.0 and Pen Slots v1.0.0 used `Slot NN.exe`. The folder stays `Slots`.

1. Export a private backup of your driver settings. Keep the old installation for rollback.
2. [Install the current build](installation.md#from-source), including its matching Tablet Doctor. Renaming an old executable cannot update its parser.
3. In your driver, replace each old path with the same numbered Pen Slot. For example, change `Slots\Slot 03.exe` to `Slots\Pen Slot 03.exe`. Alternatively, import an updated profile for the same device and installation folder.
4. Check every button and menu tile, including repeated assignments. On a blank OneNote page, select Eraser before testing each button. Confirm that the expected pen becomes active.

A current launcher copied under a retired filename exits with code `2`. An old EXE left in place by an upgrade is a separate, older program. Point the driver to the new file.

## Before changing buttons

1. [Back up your assignments](tablet-setup.md#back-up-your-settings). Keep the old programs and a private backup outside the checkout so you can roll back.
2. [Install the suite](installation.md). The default destination is `C:\GraphicTabletTools\OneNote`.
3. Compare the old `OneNote\Extras\Pair.txt` or `Programs\OneNote\Pair.txt` with the installed `Pair.txt`. Transfer your preferred [pair](../tools/onenote/switch-pens/README.md#choose-two-pens) once. Future updates preserve it.

## Match old paths to installed files

Check each button or menu item that launches a program. [Browse to the new file](tablet-setup.md#assign-a-button) and leave arguments blank. Keep existing keyboard shortcuts. If you already have a migrated driver export for this destination, you can [import it](tablet-setup.md#restore-or-transfer) and verify the paths.

### Path lookup

The two legacy columns show paths under the old folders. The last column starts at the new installation folder. Old color labels indicated positions. [Check the current Draw order](pen-slots.md).

| Icon | Legacy `OneNote\` path | Legacy flat `Programs\OneNote\` path | New target path |
|---|---|---|---|
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `01 Dark Blue.exe` | `Slot 01.exe` | `Slots\Pen Slot 01.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `02 Gray.exe` | `Slot 02.exe` | `Slots\Pen Slot 02.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `03 Red.exe` | `Slot 03.exe` | `Slots\Pen Slot 03.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `04 Orange.exe` | `Slot 04.exe` | `Slots\Pen Slot 04.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `05 Yellow Highlighter.exe` | `Slot 05.exe` | `Slots\Pen Slot 05.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `06 Light Blue Fountain.exe` | `Slot 06.exe` | `Slots\Pen Slot 06.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `07 Green Brush.exe` | `Slot 07.exe` | `Slots\Pen Slot 07.exe` |
| <img src="../tools/onenote/eraser/assets/icon.png" width="24" alt=""> | `08 Eraser.exe` | `Eraser.exe` | `Eraser.exe` |
| <img src="../tools/onenote/pen-eraser/assets/icon.png" width="24" alt=""> | `08 Pen-Eraser.exe` | `Pen-Eraser.exe` | `Pen-Eraser.exe` |
| <img src="../tools/onenote/lasso-select/assets/icon.png" width="24" alt=""> | `09 Lasso Select.exe` | `Lasso Select.exe` | `Lasso Select.exe` |
| <img src="../tools/onenote/select-and-type/assets/icon.png" width="24" alt=""> | `10 Select and Type.exe` | `Select and Type.exe` | `Select and Type.exe` |
| <img src="../tools/onenote/panning-hand/assets/icon.png" width="24" alt=""> | `11 Panning Hand.exe` | `Panning Hand.exe` | `Panning Hand.exe` |
| <img src="../tools/onenote/text-pen/assets/icon.png" width="24" alt=""> | `12 Text Pen.exe` | `Text Pen.exe` | `Text Pen.exe` |
| <img src="../tools/onenote/laser-pointer/assets/icon.png" width="24" alt=""> | `13 Laser Pointer.exe` | `Laser Pointer.exe` | `Laser Pointer.exe` |
| <img src="../tools/onenote/insert-space/assets/icon.png" width="24" alt=""> | `Extras\Insert Space.exe` | `Insert Space.exe` | `Insert Space.exe` |
| <img src="../tools/onenote/pen-menu/assets/icon.png" width="24" alt=""> | `Extras\Pen Menu.exe` | `Pen Menu.exe` | `Pen Menu.exe` |
| <img src="../tools/onenote/switch-pens/assets/icon.png" width="24" alt=""> | `Extras\Switch Pens.exe` | `Switch Pens.exe` | `Switch Pens.exe` |
| <img src="../tools/onenote/zoom-100/assets/icon.png" width="24" alt=""> | `Extras\Zoom 100.exe` | `Zoom 100.exe` | `Zoom 100.exe` |

## Confirm or roll back

Test one button at a time in OneNote. If it fails, point it back to the old file or restore the original profile. Save a fresh backup once the new assignments work. Keep the old files until no profile uses them and you no longer need rollback.
