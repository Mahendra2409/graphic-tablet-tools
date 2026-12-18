# Move existing OneNote bindings

1. [Export your current settings](tablet-setup.md) and keep a copy of `OneNote\Extras\Pair.txt`.
2. [Build and install the suite](installation.md). Leave the original `OneNote` folder in place. The new location for every file below is `C:\GraphicTabletTools\OneNote`.
3. Compare the original pen pair with the new `Pair.txt`. Copy your preferred values into the installed file.
4. If you have a migrated `.cfg` for this driver and install location, [import it](tablet-setup.md) and verify the assignments. Otherwise inspect every **Run Program** path in the OneNote profile, including soft keys and Quick Menu. Choose the matching new file and leave arguments blank.

| Earlier file relative to OneNote | New file |
|---|---|
| 01 Dark Blue.exe | Slots\Slot 01.exe |
| 02 Gray.exe | Slots\Slot 02.exe |
| 03 Red.exe | Slots\Slot 03.exe |
| 04 Orange.exe | Slots\Slot 04.exe |
| 05 Yellow Highlighter.exe | Slots\Slot 05.exe |
| 06 Light Blue Fountain.exe | Slots\Slot 06.exe |
| 07 Green Brush.exe | Slots\Slot 07.exe |
| Slots\Slot 01.exe through Slots\Slot 07.exe | Same filenames under Slots in the new folder |
| 08 Eraser.exe | Eraser.exe |
| 08 Pen-Eraser.exe | Pen-Eraser.exe |
| 09 Lasso Select.exe | Lasso Select.exe |
| 10 Select and Type.exe | Select and Type.exe |
| 11 Panning Hand.exe | Panning Hand.exe |
| 12 Text Pen.exe | Text Pen.exe |
| 13 Laser Pointer.exe | Laser Pointer.exe |
| Extras\Insert Space.exe | Insert Space.exe |
| Extras\Pen Menu.exe | Pen Menu.exe |
| Extras\Switch Pens.exe | Switch Pens.exe |
| Extras\Zoom 100.exe | Zoom 100.exe |

The old color labels were positional aliases. Check the current Draw order before assigning slots. Keep existing keyboard shortcuts unless you intentionally want to replace them.

## Moving from a repository installation

The installer leaves `Programs\OneNote` and earlier `OneNote` launchers untouched. If you used either location, migrate **all** absolute Run Program paths, including Quick Menu tiles. A flat `Programs\OneNote\Slot 01.exe` becomes `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe`. An ordinary `Programs\OneNote\Eraser.exe` becomes `C:\GraphicTabletTools\OneNote\Eraser.exe`.

Subsequent updates at the same destination preserve the paths and existing `Pair.txt`. A customized pair in an older folder must be copied once.

## Confirm or roll back

Test one assignment at a time. If it fails, point that button back to its old file or import the saved profile with its original paths. Export a fresh profile after [live testing](../tests/README.md).

The original folder is ignored in the refactored checkout. Keep a private backup outside the working tree before cleaning ignored files or switching to branches that track those paths. Old releases and earlier Git commits may still contain raw exports. Remove obsolete programs only after verifying that no driver profile refers to them.
