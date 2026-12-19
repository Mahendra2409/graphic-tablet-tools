# HuionTablet V15 example

[General button setup](tablet-setup.md) · [H1060P example](../configs/huion-h1060p/example-onenote/README.md) · [Move old shortcuts](migration.md) · [Troubleshooting](troubleshooting.md)

These steps use [HuionTablet V15](https://support.huion.com/en/support/solutions/articles/44002356041). Other driver versions may use different labels.

![Export the driver profile, assign a program and test the button in OneNote](assets/tablet-setup-visual.png)

## Back up your settings

1. Connect the tablet. Check the model and active application profile in HuionTablet.
2. Open **Settings → Backup → Export**. Save the `.cfg` under a new, dated name in a private folder.
3. Record your installation path and copy `Pair.txt` separately. The driver stores absolute paths. Its export excludes the programs and their settings files.

Keep raw exports out of public repositories. If you back up with Git, verify the repository is private before committing and pushing. Ignoring `*.cfg` cannot remove earlier copies from Git history.

## Assign a button

1. Open desktop OneNote. In HuionTablet, choose the `ONENOTE.EXE` profile. If missing, add the running application.
2. Select **Pen Tablet → Press Key**. Enable press keys for physical buttons or soft keys for the numbered strip. Select one key.
3. Choose **Run Program → Browse**. Select a file from the [shortcut list](../README.md#available-shortcuts) under `C:\GraphicTabletTools\OneNote`. Leave arguments empty and confirm.
4. Return to a blank OneNote page and open **Draw**. Press the key and check the result. Repeat for each assignment.

| To do this | Choose | Test |
|---|---|---|
| Select Pen Slot 01 | **Run Program** → `Slots\Pen Slot 01.exe` | Start on Eraser and press once. The first editable pen or highlighter becomes active. |
| Open the six-pen wheel | **Run Program** → `Pen Menu.exe` | Hover over the page and press once. [Choose a pen](../tools/onenote/pen-menu/README.md). |
| Send a shortcut | **Keyboard Key** → e.g. `Ctrl+Z` | Draw a test stroke and undo it. |
| Open Huion's six-tile menu | **Digital Pen** → side button → **Quick Menu** | Edit each tile separately and test it. |

<img src="../tools/onenote/pen-menu/assets/icon.png" width="20" alt=""> **[Radial Pen Menu](../tools/onenote/pen-menu/README.md#rendered-wheel-view)** reads OneNote's editable pens. <img src="assets/icon-quick-menu.png" width="20" alt=""> **Quick Menu** runs the six actions configured in the driver.

<details>
<summary>Driver screenshots · Press Key, Digital Pen and Quick Menu</summary>

![Tablet buttons on the Press Key screen](assets/huion/press-keys.png)

![Stylus buttons on the Digital Pen screen](assets/huion/digital-pen.png)

![Run Program in the Quick Menu button editor](assets/huion/quick-menu.png)

</details>

Use the [current build](installation.md#from-source) for these filenames. [Compare the remaining paths](pen-slots.md).

## Restore or transfer

1. Export the current settings first. Install the tools and restore your `Pair.txt`.
2. Choose **Settings → Backup → Import** and select the driver's `.cfg` for those paths. The [example JSON and SVG files](../configs/huion-h1060p/example-onenote/README.md) are for manual setup only.
3. Check the application profile, enabled keys and each **Run Program** path, including Quick Menu tiles. Browse again for moved files.
4. Test each button in OneNote. Export a fresh backup after the last change.
