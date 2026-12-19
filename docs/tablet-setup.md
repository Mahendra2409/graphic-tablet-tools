# Assign a tablet or pen button

[Install the suite](installation.md) · [Choose a shortcut](../README.md#available-shortcuts) · [Troubleshooting](troubleshooting.md)

Your Windows tablet driver must be able to launch a program while desktop OneNote stays in front. Button names and menu labels vary by driver. A keyboard shortcut field alone cannot launch these files.

## Back up your settings

Export the current profile if your driver supports it. Otherwise, record the button assignments. Keep the backup private. Save your install path and a copy of `Pair.txt` separately.

## Assign a button

1. Open desktop OneNote. In your tablet driver, select the tablet or pen. If it supports application profiles, choose `ONENOTE.EXE`.
2. Select an enabled button. Choose the option to launch a program and browse to the installed shortcut. For **Pen Slot 01** in suite v1.0.0, choose `C:\GraphicTabletTools\OneNote\Slots\Pen Slot 01.exe`. If you still use an earlier suite, its equivalent is `Slots\Slot 01.exe` under the installation folder.
3. Leave arguments blank. Save the assignment and return to a blank OneNote page.
4. Open **Draw**, check that you have an editable pen and select **Eraser**. Press the button. The first [Pen Slot](pen-slots.md) should become active.

After upgrading to v1.0.0, [update each assignment](migration.md#pen-slot-filenames) that points to an older launcher. Check menu tiles as well as tablet and pen buttons.

## Check your assignment

Test shortcuts from OneNote. Double-clicking a launcher in File Explorer usually leaves Explorer in front, so the shortcut exits without acting.

If the button works everywhere except OneNote, check which application profile is active. If it opens a file browser, make sure you chose the EXE itself and saved the assignment.

For a suggested mix of keyboard shortcuts, pen selections and drawing tools, see the [example button layout](../README.md#example-button-layout).

## Restore or transfer

Install at the same path and restore `Pair.txt`. Import your saved profile if supported or recreate the assignments. [Update any changed paths](migration.md) and test each button.

## Driver examples

[HuionTablet V15 screenshots](huion.md) · [Inspiroy H1060P example layout](../configs/huion-h1060p/example-onenote/README.md)

The H1060P assignments are suggestions for manual setup.
