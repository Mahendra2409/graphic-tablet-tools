# Huion Driver Setup & Backups

[Docs Index](README.md) · [Install Suite](installation.md) · [Example H1060P Layout](../configs/huion-h1060p/example-onenote/README.md) · [Troubleshooting](troubleshooting.md)

![Three-step Huion setup workflow: export binary .cfg backup, bind Run Program to an installed OneNote launcher with blank arguments, and test in desktop OneNote](assets/tablet-setup-visual.png)

These steps use **HuionTablet V15** (process `HuionTablet` or `HuionTabletCore`). Other drivers and Huion versions work similarly if they can run a Windows `.exe` with blank arguments. See [Huion’s driver guide](https://support.huion.com/en/support/solutions/articles/44002356041).

> **Important distinctions before you start:**
> - **`.cfg` vs `.json`:** HuionTablet exports and imports **binary `.cfg`** files only. The `profile.json` and `keymap.json` files in [`configs/`](../configs) generate documentation diagrams—renaming a `.json` file to `.cfg` will not work.
> - <img src="assets/icon-quick-menu.png" width="18" align="absmiddle" alt=""> **Huion Quick Menu** vs <img src="../tools/onenote/pen-menu/assets/icon.png" width="18" align="absmiddle" alt=""> **`Pen Menu.exe`:** Huion **Quick Menu** is the driver's built-in 6-tile popup configured inside HuionTablet. **`Pen Menu.exe`** is this suite's custom 6-slot radial hover wheel for your first six editable OneNote pens ([see rendered wheel](../tools/onenote/pen-menu/README.md#rendered-wheel-view)). They work independently.

## 1. Back up your profile

Export your working driver profile before editing bindings:

1. Connect the tablet, open HuionTablet, check your device model, and select your OneNote profile (`ONENOTE.EXE`).
2. Go to **Settings → Backup → Export**.
3. Save the `.cfg` into a **private dated folder** outside any public repository (for example, `C:\GraphicTabletTools\Backups\Huion\H1060P\2026-12-18\`). Use a new filename for each export.
4. Keep a separate copy of `C:\GraphicTabletTools\OneNote\Pair.txt` and note your install root—`.cfg` exports store absolute executable paths, not the `.exe` files themselves.

> **Privacy reminder:** Raw `.cfg` files contain local paths and hardware details. Keep them out of public Git repositories (`backups/` and `*.cfg` are gitignored, though git ignores do not erase commits already in history). If backing up to GitHub, push only to a **private** repository.

## 2. Assign launchers and shortcuts

```mermaid
flowchart LR
    A["Select ONENOTE.EXE profile"] --> B["Choose Key / Soft Key / Tile"]
    B --> C["Run Program → Browse"]
    C --> D["Pick Installed .exe"]
    D --> E["Leave Arguments Blank & Test"]
```

1. **Select the application profile.** In HuionTablet's app selector, choose `ONENOTE.EXE`. If missing, launch desktop OneNote first and add the running `ONENOTE.EXE` process.
2. **Assign Press Keys or Soft Keys.** Open **Pen Tablet → Press Key**, enable Press Keys (left physical buttons) and/or Soft Keys (top strip), and click a key:
   - For a suite launcher: choose **Run Program → Browse**, select the installed `.exe` (for example, `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe`), leave **Arguments** empty, and confirm.
   - For standard shortcuts (Undo, Redo, Copy, Paste): choose **Keyboard Key**.
3. **Assign Stylus Buttons & Quick Menu (optional).** Open **Digital Pen**, select a barrel button, and assign **Quick Menu** (or another action). Edit each of the 6 Quick Menu tiles separately with **Run Program** or **Keyboard Key**. To open the suite's radial pen selector instead, bind **Run Program** directly to `C:\GraphicTabletTools\OneNote\Pen Menu.exe`.
4. **Verify live in OneNote.** Focus a blank editable desktop OneNote page, press each button, and compare with its [OneNote tool guide](../README.md#onenote-tool-catalog).

## 3. Restore or move to another PC

1. **Export current settings first** so you can undo any change.
2. Ensure the target `.exe` files and `Slots\` folder exist at the exact paths saved inside the `.cfg` (for example, `C:\GraphicTabletTools\OneNote\`).
3. Open **Settings → Backup → Import** and select the matching `.cfg` (migrated `.cfg` for the permanent install path, or original `.cfg` to roll back).
4. Confirm the `ONENOTE.EXE` profile is active, copy your `Pair.txt` into the install folder, test every button on a blank page, and export a fresh `.cfg` after any edits.

Looking for a starter arrangement? See the [Huion H1060P Example Layout](../configs/huion-h1060p/example-onenote/README.md) (36 suggested positions for manual setup; no `.cfg` file is bundled).
