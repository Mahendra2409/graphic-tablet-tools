# Install & Manage OneNote Tools

[Docs Index](README.md) · [Huion Setup](tablet-setup.md) · [Migrate Old Bindings](migration.md) · [Troubleshooting](troubleshooting.md)

## Requirements

| Requirement | Details |
|---|---|
| **Operating system** | Windows |
| **Target application** | **Windows desktop OneNote (`ONENOTE.EXE`)** with **English** Draw and View controls |
| **.NET runtime** | **.NET Framework 4.x** for action launchers; **.NET Framework 4.5 or later** for Tablet Doctor |
| **Tablet driver** | Any driver that can run a Windows `.exe` with blank arguments (examples use HuionTablet V15) |

> **Unsupported OneNote editions:** OneNote for the web and the former OneNote for Windows 10 app do not expose the desktop UI Automation ribbon and are unsupported.

## Choose an installation method

| Method | Best for | What you get | Follow |
|---|---|---|---|
| **Suite ZIP** *(Recommended)* | Full setup | All 12 actions (18 launchers), `Pair.txt`, and `Tablet Doctor.exe` | [Install from ZIP](#install-from-a-zip) |
| **Single-tool ZIP** | One tool with installer | Single tool's EXEs + `Install.ps1` *(required for Pen Slots & Switch Pens)* | [Install from ZIP](#install-from-a-zip) |
| **Standalone EXE** | Updating one single-EXE tool | One executable (`Tablet Doctor.exe` can also run from Downloads) | [Standalone EXE](#standalone-exe) |
| **Build from source** | Contributors & local builds | Compiles C# sources directly via `.NET Framework 4.x` `csc.exe` | [Build from source](#build-from-source) |

**Suite v1.1.0 downloads:** [onenote-suite-v1.1.0.zip](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.1.0/onenote-suite-v1.1.0.zip) · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.1.0/onenote-suite-v1.1.0.zip.sha256) — or browse individual OneNote tool downloads in the [OneNote Tool Catalog](../README.md#onenote-tool-catalog).

```mermaid
flowchart LR
    A["Download ZIP + .sha256"] --> B{"SHA-256 matches?"}
    B -- "No" --> A
    B -- "Yes" --> C["Extract to empty temp folder"]
    C --> D["Run Install.ps1"]
    D --> E["Installed Folder"]
    E --> F["Verify with Tablet Doctor.exe"]
```

## Verify the download

All executables are **unsigned**. Save the downloaded `.zip` (or `.exe`) and its matching `.sha256` file in the same folder, open PowerShell there, and verify the hash before running anything:

```powershell
$file = 'onenote-suite-v1.1.0.zip' # Replace with the exact filename you downloaded
& {
    $expected = ((Get-Content -LiteralPath "$file.sha256" -Raw -ErrorAction Stop) -split '\s+')[0]
    $actual = (Get-FileHash -LiteralPath $file -Algorithm SHA256 -ErrorAction Stop).Hash
    if ($actual -ne $expected) { throw 'SHA-256 mismatch' }
    'Checksum matches'
}
```

**Continue only if PowerShell prints `Checksum matches`.** If a file is missing or the hashes differ, re-download both files from the same release.

## Install from a ZIP

1. Extract the verified ZIP into a **new, empty temporary folder** (never extract directly into `C:\GraphicTabletTools\OneNote`).
2. Open PowerShell inside the extracted folder containing `Install.ps1` and run:

   ```powershell
   .\Install.ps1
   ```

3. Confirm the output prints `Installed launchers in C:\GraphicTabletTools\OneNote`.
4. [Assign buttons in HuionTablet](tablet-setup.md#2-assign-launchers-and-shortcuts) and test on a blank OneNote page.

The installer ([`install-files.ps1`](../scripts/install-files.ps1)) verifies every file listed in `install.json` before copying, updates all included executables, and **preserves any existing `Pair.txt`**. The suite ZIP also includes `versions.json` listing every bundled tool version.

- **Custom destination:** Run `.\Install.ps1 -Destination 'D:\Tablet Tools\OneNote'` with any writable folder. Use that exact path for driver bindings and future updates.
- **If PowerShell scripts are blocked:** Copy the `.exe` files from the extracted folder into `C:\GraphicTabletTools\OneNote`, keeping the `Slots\` subfolder intact. Copy `Pair.txt` beside `Switch Pens.exe` only if missing. Leave `Install.ps1`, `install.json`, and `versions.json` in the extraction folder.

## Standalone EXE

11 tools also provide standalone `.exe` downloads on GitHub Releases (all tools except **Pen Slots** and **Switch Pens**, which ship as ZIPs only).

1. Verify the `.exe` against its `.exe.sha256` file using the PowerShell check above.
2. GitHub asset filenames use hyphens (for example, `Pen-Menu.exe` or `Tablet-Doctor.exe`). Save the file under its **exact installed filename** inside `C:\GraphicTabletTools\OneNote` so existing driver bindings stay valid:

   | Icon | GitHub asset | Save as (installed path) | Notes |
   |---|---|---|---|
   | <img src="../tools/onenote/pen-menu/assets/icon.png" width="24" alt=""> | `Pen-Menu.exe` | `Pen Menu.exe` | Custom radial wheel |
   | <img src="../tools/onenote/eraser/assets/icon.png" width="24" alt=""> | `Eraser.exe` | `Eraser.exe` | OneNote Draw → Eraser |
   | <img src="../tools/onenote/pen-eraser/assets/icon.png" width="24" alt=""> | `Pen-Eraser.exe` | `Pen-Eraser.exe` | *Keeps its hyphen* |
   | <img src="../tools/onenote/lasso-select/assets/icon.png" width="24" alt=""> | `Lasso-Select.exe` | `Lasso Select.exe` | OneNote Draw → Lasso Select |
   | <img src="../tools/onenote/select-and-type/assets/icon.png" width="24" alt=""> | `Select-and-Type.exe` | `Select and Type.exe` | OneNote Draw → Select &amp; Type |
   | <img src="../tools/onenote/panning-hand/assets/icon.png" width="24" alt=""> | `Panning-Hand.exe` | `Panning Hand.exe` | OneNote Draw → Panning Hand |
   | <img src="../tools/onenote/insert-space/assets/icon.png" width="24" alt=""> | `Insert-Space.exe` | `Insert Space.exe` | OneNote Draw → Insert Space |
   | <img src="../tools/onenote/zoom-100/assets/icon.png" width="24" alt=""> | `Zoom-100.exe` | `Zoom 100.exe` | OneNote View → 100% |
   | <img src="../tools/onenote/text-pen/assets/icon.png" width="24" alt=""> | `Text-Pen.exe` | `Text Pen.exe` | OneNote Draw → Text Pen |
   | <img src="../tools/onenote/laser-pointer/assets/icon.png" width="24" alt=""> | `Laser-Pointer.exe` | `Laser Pointer.exe` | OneNote Draw → Laser Pointer |
   | <img src="../tools/onenote/tablet-doctor/assets/icon.png" width="24" alt=""> | `Tablet-Doctor.exe` | `Tablet Doctor.exe` | Can also run from Downloads |

## Build from source

Check the [build requirements](development.md#requirements) first, then run from the repository root in PowerShell:

```powershell
.\scripts\build.ps1 -All
.\scripts\install.ps1 -All
```

To build and install a single tool (such as Pen Menu), replace `-All` with `-Tool pen-menu` on both lines. Compiling outputs to `dist\OneNote\` inside the checkout; always point tablet buttons to `C:\GraphicTabletTools\OneNote\` so branch switches and rebuilds never break your bindings.

## Installed folder layout

A full Suite v1.1.0 installation creates **20 files** (18 action launchers, `Tablet Doctor.exe`, and `Pair.txt`):

```text
C:\GraphicTabletTools\OneNote\
├── Eraser.exe
├── Insert Space.exe
├── Laser Pointer.exe
├── Lasso Select.exe
├── Pair.txt                 # Two slot numbers for Switch Pens (default: "1 3")
├── Panning Hand.exe
├── Pen Menu.exe
├── Pen-Eraser.exe
├── Select and Type.exe
├── Switch Pens.exe
├── Tablet Doctor.exe        # Offline installation & ribbon diagnostic UI
├── Text Pen.exe
├── Zoom 100.exe
└── Slots\
    ├── Slot 01.exe
    ├── Slot 02.exe
    ├── Slot 03.exe
    ├── Slot 04.exe
    ├── Slot 05.exe
    ├── Slot 06.exe
    └── Slot 07.exe
```

## Verify the installation

Open `C:\GraphicTabletTools\OneNote\Tablet Doctor.exe` from File Explorer:

- A complete matching installation reports **18/18 launchers** and **7/7 slots** (the 7 slots count toward the 18).
- Partial installations report **Review** for omitted tools.
- Open desktop OneNote and expand **Draw** (and **View** for Zoom 100), then click **Run diagnostics** to check live controls. See [Tablet Doctor](../tools/onenote/tablet-doctor/README.md).

## Update, move, or uninstall

- **Update:** [Back up your Huion profile](tablet-setup.md#1-back-up-your-profile), close Tablet Doctor and any open Pen Menu wheel, wait for active launchers to exit, and install the new version to the **same destination path**. Existing `Pair.txt` and driver bindings remain intact.
- **Move to another PC:** Install to the **same folder path** on the new PC, copy your `Pair.txt`, and [import your Huion `.cfg`](tablet-setup.md#3-restore-or-move-to-another-pc). If the install path changed, [remap the paths](migration.md).
- **Uninstall:** Clear or reassign the buttons in HuionTablet first, then delete the files in `C:\GraphicTabletTools\OneNote`. There are no background services, drivers, or registry installers to remove.
