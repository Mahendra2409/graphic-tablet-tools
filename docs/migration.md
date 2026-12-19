# Migrate Existing OneNote Bindings

[Docs Index](README.md) · [Install Suite](installation.md) · [Huion Setup](tablet-setup.md) · [Troubleshooting](troubleshooting.md)

The current suite installs permanently at `C:\GraphicTabletTools\OneNote` with numbered pen launchers inside `Slots\`. Legacy installations inside a repository checkout (`OneNote\` or flat `Programs\OneNote\`) are left untouched so you can roll back at any time.

```
Legacy checkout path                                    Permanent target path
───────────────────────────────────────────────────     ─────────────────────────────────────────────
OneNote\01 Dark Blue.exe .. 07 Green Brush.exe     ──►  C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe .. 07.exe
OneNote\Extras\Pen Menu.exe                        ──►  C:\GraphicTabletTools\OneNote\Pen Menu.exe
OneNote\08 Eraser.exe .. 13 Laser Pointer.exe      ──►  C:\GraphicTabletTools\OneNote\Eraser.exe .. Laser Pointer.exe
Programs\OneNote\Slot 01.exe (flat v1/v2)          ──►  C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe
```

## Migration steps

1. **Back up first.** [Export your current Huion profile](tablet-setup.md#1-back-up-your-profile) (`.cfg`) and keep a copy of your existing `Pair.txt` (`OneNote\Extras\Pair.txt` or `Programs\OneNote\Pair.txt`).
2. **Install the new suite.** [Install into `C:\GraphicTabletTools\OneNote`](installation.md) without deleting your legacy `OneNote\` or `Programs\OneNote\` folders.
3. **Restore your pen pair.** Copy your two preferred slot numbers into `C:\GraphicTabletTools\OneNote\Pair.txt`.
4. **Update driver bindings.**
   - If you already have a migrated `.cfg` matching this driver and `C:\GraphicTabletTools\OneNote`, [import it](tablet-setup.md#3-restore-or-move-to-another-pc).
   - Otherwise, open HuionTablet → `ONENOTE.EXE` profile and update every **Run Program** path across Press Keys, Soft Keys, and Quick Menu tiles using the table below. Leave arguments empty.

> **Note on old color names:** Legacy files like `01 Dark Blue.exe` and `05 Yellow Highlighter.exe` were positional aliases. Slots now follow your current left-to-right **Draw** gallery order. Check your OneNote Draw order before assigning `Slot 01.exe`–`Slot 07.exe`.

## Path mapping table

All new paths below are relative to `C:\GraphicTabletTools\OneNote\`.

| Icon | Legacy `OneNote\` path | Legacy flat `Programs\OneNote\` path | New target path |
|---|---|---|---|
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `01 Dark Blue.exe` | `Slot 01.exe` | `Slots\Slot 01.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `02 Gray.exe` | `Slot 02.exe` | `Slots\Slot 02.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `03 Red.exe` | `Slot 03.exe` | `Slots\Slot 03.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `04 Orange.exe` | `Slot 04.exe` | `Slots\Slot 04.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `05 Yellow Highlighter.exe` | `Slot 05.exe` | `Slots\Slot 05.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `06 Light Blue Fountain.exe` | `Slot 06.exe` | `Slots\Slot 06.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `07 Green Brush.exe` | `Slot 07.exe` | `Slots\Slot 07.exe` |
| <img src="../tools/onenote/pen-slots/assets/icon.png" width="24" alt=""> | `Slots\Slot 01.exe` – `Slot 07.exe` | `Slot 01.exe` – `Slot 07.exe` | `Slots\Slot 01.exe` – `Slots\Slot 07.exe` |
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

Keep existing keyboard shortcuts (such as `Ctrl+Z`, `Ctrl+Y`, `Ctrl+C`, `Ctrl+V`) unless you intend to change them. Future suite upgrades at `C:\GraphicTabletTools\OneNote` keep the same file paths and preserve your `Pair.txt`.

## Verify and roll back

1. Test each reassigned key on a blank editable OneNote page and run [Tablet Doctor](../tools/onenote/tablet-doctor/README.md) (`18/18` launchers, `7/7` slots).
2. If any key fails, check [Troubleshooting](troubleshooting.md) or point that button back to its legacy executable (or re-import your pre-migration `.cfg`).
3. Once verified, [export a fresh Huion `.cfg` backup](tablet-setup.md#1-back-up-your-profile) and keep legacy folders/exports private outside git commits until you no longer need rollback.
