# Assign and back up Huion controls

These instructions use the Huion V15 driver. Other versions may label controls differently. See [Huion’s driver guide](https://support.huion.com/en/support/solutions/articles/44002356041).

HuionTablet imports a binary `.cfg` created by the driver. The `profile.json` and `keymap.json` files in [configs](../configs) describe a diagram. Renaming them cannot create a driver backup.

## Back up the active profile

1. Connect the tablet. In HuionTablet, check the model and select the OneNote application profile.
2. Open **Settings → Backup → Export**. Save the original file in a dated folder such as `C:\GraphicTabletTools\Backups\Huion\H1060P\2026-12-18`. Use a new filename for every export.
3. Keep a separate copy of `Pair.txt` and record the install folder. The driver export includes absolute paths and does not bundle the programs.
4. Keep raw exports outside public repositories. The repository ignores `backups` and `*.cfg`. Git ignores do not remove earlier versions from commit history.

For a GitHub backup, use a separate **private** repository. Check the destination and visibility before pushing. Keep the original export and any migrated copy under distinct names. Saving into a local clone requires a commit and push to update GitHub.

## Assign programs

1. In HuionTablet's application selector, choose `ONENOTE.EXE`. If missing, open OneNote and add its running application to the profile list.
2. Select **Pen Tablet → Press Key**. Enable press keys for physical buttons or enable soft keys for the numbered strip.
3. Choose a key, then **Run Program → Browse**. Select the installed executable. Leave arguments blank and confirm. Use **Keyboard Key** for a keyboard shortcut.
4. Switch back to a blank OneNote page. Press the assigned button and compare the result with the [tool guide](../README.md). Repeat for each position.

For the radial pen selector, bind `Pen Menu.exe` directly. For the driver's six-tile Quick Menu, open **Digital Pen**, select a side button and assign **Quick Menu**. Edit each tile separately. These two menus operate independently.

## Restore or transfer

Export your current settings first. Open **Settings → Backup → Import** and select the `.cfg` matching your installed paths. Use a migrated copy for the permanent installation and the original to roll back. Check the selected application, enabled controls and every Run Program path. Browse again for any moved or renamed executable. Restore `Pair.txt` separately. Verify each button and export a fresh copy after the last change.

See the [H1060P example](../configs/huion-h1060p/example-onenote/README.md) for a suggested arrangement. Configure it manually in HuionTablet. No public driver export is included.
