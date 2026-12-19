# Graphic Tablet Tools

![Minimalist workflow diagram: Huion tablet press key K3 triggers Pen Menu.exe on desktop OneNote Draw ribbon with radial hover wheel](docs/assets/hero-banner.png)

**Bind desktop app actions directly to graphic tablet buttons on Windows.** Each button launches a tiny, standalone executable that selects a tool on the active target window and exits immediately—no background service required.

> **Current Suite:** **Microsoft OneNote Desktop (`ONENOTE.EXE`) · Suite v1.1.0** · **12 OneNote Actions** (`18` Launchers) + **Tablet Doctor** · **Windows · .NET Framework 4.x / 4.5+** · **English OneNote Desktop**

**[Download OneNote Suite v1.1.0 (ZIP)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.1.0/onenote-suite-v1.1.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-suite%40v1.1.0/onenote-suite-v1.1.0.zip.sha256) · [Release Notes](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-suite%40v1.1.0)

---

## Documentation map

| Section | Purpose | Link |
|---|---|---|
| **Install & Verify** | Download, SHA-256 check, ZIP/EXE install, or build from source | [Installation Guide](docs/installation.md) |
| **Huion Setup** | Back up `.cfg` profiles, bind press/soft/pen buttons, and restore | [Huion Driver Setup](docs/tablet-setup.md) |
| **Migrate Old Paths** | Move legacy `OneNote\` or `Programs\OneNote\` bindings cleanly | [Migration Guide](docs/migration.md) |
| **Fix Issues** | Diagnose missing files/controls and look up exit codes (`0–7`) | [Troubleshooting & Exit Codes](docs/troubleshooting.md) |
| **Develop & Test** | Build with `csc.exe`, `_core` architecture, acceptance tests, release | [Development](docs/development.md) · [Tests](tests/README.md) · [Docs Index](docs/README.md) |

---

## How it works

```mermaid
flowchart LR
    A["Tablet Key Press"] --> B["HuionTablet (Run Program)"]
    B --> C["Launcher .exe (C:\\GraphicTabletTools\\OneNote)"]
    C --> D{"Is ONENOTE.EXE foreground?"}
    D -- "No" --> E["Exit Code 1 (No input sent elsewhere)"]
    D -- "Yes" --> F["Windows UI Automation (Select OneNote tool & restore canvas focus)"]
    F --> G["Exit Immediately"]
```

- **Supported:** Windows desktop OneNote (`ONENOTE.EXE`) with **English** Draw and View controls, `.NET Framework 4.x` (`4.5+` for Tablet Doctor), and any tablet driver that can run an `.exe` with blank arguments (examples use **HuionTablet V15**).
- **Unsupported:** OneNote for the web and the former OneNote for Windows 10 app.
- **No Explorer double-clicking:** Action launchers intentionally exit (`1`) if OneNote is not in the foreground. To inspect your setup from File Explorer, run **[Tablet Doctor](tools/onenote/tablet-doctor/README.md)**.

---

## Quick start (first OneNote button in 4 steps)

1. **Install the suite.** [Verify the SHA-256 checksum](docs/installation.md#verify-the-download), extract `onenote-suite-v1.1.0.zip` into a new empty folder, and run `.\Install.ps1` in PowerShell.
2. **Back up & select profile.** [Export your Huion `.cfg`](docs/tablet-setup.md#1-back-up-your-profile), then open HuionTablet → select `ONENOTE.EXE` → **Pen Tablet → Press Key**.
3. **Bind a launcher.** Enable a key, choose **Run Program → Browse**, select `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe`, and leave **Arguments** blank.
4. **Test in OneNote.** Switch to a blank page on **Draw** with at least one editable pen, select the eraser, and press the bound key—your first editable pen becomes active.

<details>
<summary><strong>Installed OneNote folder layout (C:\GraphicTabletTools\OneNote — 20 files total)</strong></summary>

```text
C:\GraphicTabletTools\OneNote\
├── Eraser.exe                ├── Pen Menu.exe              ├── Switch Pens.exe
├── Insert Space.exe          ├── Pen-Eraser.exe            ├── Tablet Doctor.exe
├── Laser Pointer.exe         ├── Select and Type.exe       ├── Text Pen.exe
├── Lasso Select.exe          ├── Panning Hand.exe          ├── Zoom 100.exe
├── Pair.txt                  └── Slots\
                                  ├── Slot 01.exe .. Slot 07.exe
```

</details>

---

## <img src="docs/assets/icon-onenote.png" width="32" align="absmiddle" alt=""> OneNote tool catalog

![OneNote Desktop Draw and View ribbon toolbar map comparing 8 native OneNote icons with 5 custom suite tools](docs/assets/onenote-tools-banner.png)

All **12 action tools** (`18` launchers) and **Tablet Doctor** below are built specifically for **Microsoft OneNote Desktop (`ONENOTE.EXE`)** and install into `C:\GraphicTabletTools\OneNote\`.

- **OneNote Ribbon vs Custom Tools:** Built-in actions mirror OneNote's actual **Draw** / **View** ribbon icons (`Eraser`, `Lasso Select`, `Select and Type`, `Panning Hand`, `Insert Space`, `Text Pen`, `Laser Pointer`, `Zoom 100`). **Custom** tools (`Pen Slots`, `Pen Menu`, `Switch Pens`, `Pen/Eraser`, `Tablet Doctor`) add custom workflows and overlays on top of OneNote.
- **ZIP vs EXE:** Every tool ships as a **ZIP** (includes `Install.ps1`). 11 tools also ship a standalone **EXE**—[rename hyphenated downloads](docs/installation.md#standalone-exe) to the exact installed path below (for example, `Pen-Menu.exe` → `Pen Menu.exe`).
- **ZIP-only tools:** **Pen Slots** (7 files) and **Switch Pens** (includes `Pair.txt`).

### <img src="docs/assets/icon-pens.png" width="24" align="absmiddle" alt=""> OneNote Draw · Pens & Erasers

| Icon | Tool | Action | Version | OneNote UI & Type | Installed path | Source | Download |
|---|---|---|---|---|---|---|---|
| <img src="tools/onenote/pen-slots/assets/icon.png" width="32" alt="Pen Slots icon"> | [Pen Slots](tools/onenote/pen-slots/README.md) | Select an editable Draw tool by its current position. | 1.0.0 | **Custom** · Draw → Pens `1..N` | `Slots\Slot 01.exe` – `07.exe` | [C#](tools/onenote/pen-slots/src/PenSlot.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-slots%40v1.0.0/onenote-pen-slots-v1.0.0.zip) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-slots%40v1.0.0) |
| <img src="tools/onenote/pen-menu/assets/icon.png" width="32" alt="Pen Menu icon"> | [Pen Menu](tools/onenote/pen-menu/README.md) | Choose one of the first six editable tools by hovering over a wheel. | 1.0.0 | **Custom UI** · Draw → Pens `1–6` | `Pen Menu.exe` | [C#](tools/onenote/pen-menu/src/PenMenu.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-menu%40v1.0.0) |
| <img src="tools/onenote/switch-pens/assets/icon.png" width="32" alt="Switch Pens icon"> | [Switch Pens](tools/onenote/switch-pens/README.md) | Alternate between two slots configured in Pair.txt. | 1.0.0 | **Custom** · Draw → Pens (`Pair.txt`) | `Switch Pens.exe` | [C#](tools/onenote/switch-pens/src/SwitchPens.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-switch-pens%40v1.0.0/onenote-switch-pens-v1.0.0.zip) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-switch-pens%40v1.0.0) |
| <img src="tools/onenote/eraser/assets/icon.png" width="32" alt="OneNote Eraser icon"> | [Eraser](tools/onenote/eraser/README.md) | Select the current eraser and keep it selected on repeated presses. | 1.0.0 | **OneNote** · Draw → Eraser | `Eraser.exe` | [C#](tools/onenote/eraser/src/Eraser.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/onenote-eraser-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-eraser%40v1.0.0/Eraser.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-eraser%40v1.0.0) |
| <img src="tools/onenote/pen-eraser/assets/icon.png" width="32" alt="Pen/Eraser icon"> | [Pen/Eraser](tools/onenote/pen-eraser/README.md) | Alternate between the eraser and the last editable pen slot. | 1.0.0 | **Custom** · Draw → Pens ↔ Eraser | `Pen-Eraser.exe` | [C#](tools/onenote/pen-eraser/src/PenEraser.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/onenote-pen-eraser-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-eraser%40v1.0.0/Pen-Eraser.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-pen-eraser%40v1.0.0) |

### <img src="docs/assets/icon-canvas.png" width="24" align="absmiddle" alt=""> OneNote Draw & View · Canvas, Selection & Zoom

| Icon | Tool | Action | Version | OneNote UI & Type | Installed path | Source | Download |
|---|---|---|---|---|---|---|---|
| <img src="tools/onenote/lasso-select/assets/icon.png" width="32" alt="OneNote Lasso Select icon"> | [Lasso Select](tools/onenote/lasso-select/README.md) | Activate Lasso Select to draw a boundary around ink. | 1.0.0 | **OneNote** · Draw → Lasso Select | `Lasso Select.exe` | [C#](tools/onenote/lasso-select/src/LassoSelect.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/onenote-lasso-select-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-lasso-select%40v1.0.0/Lasso-Select.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-lasso-select%40v1.0.0) |
| <img src="tools/onenote/select-and-type/assets/icon.png" width="32" alt="OneNote Select and Type icon"> | [Select and Type](tools/onenote/select-and-type/README.md) | Switch from drawing to selecting objects or typing text. | 1.0.0 | **OneNote** · Draw → Select & Type | `Select and Type.exe` | [C#](tools/onenote/select-and-type/src/SelectAndType.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/onenote-select-and-type-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-select-and-type%40v1.0.0/Select-and-Type.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-select-and-type%40v1.0.0) |
| <img src="tools/onenote/panning-hand/assets/icon.png" width="32" alt="OneNote Panning Hand icon"> | [Panning Hand](tools/onenote/panning-hand/README.md) | Activate the hand tool to drag the page without drawing. | 1.0.0 | **OneNote** · Draw → Panning Hand | `Panning Hand.exe` | [C#](tools/onenote/panning-hand/src/PanningHand.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/onenote-panning-hand-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-panning-hand%40v1.0.0/Panning-Hand.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-panning-hand%40v1.0.0) |
| <img src="tools/onenote/insert-space/assets/icon.png" width="32" alt="OneNote Insert Space icon"> | [Insert Space](tools/onenote/insert-space/README.md) | Activate Insert Space to adjust the gap between notes. | 1.0.0 | **OneNote** · Draw → Insert Space | `Insert Space.exe` | [C#](tools/onenote/insert-space/src/InsertSpace.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/onenote-insert-space-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-insert-space%40v1.0.0/Insert-Space.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-insert-space%40v1.0.0) |
| <img src="tools/onenote/zoom-100/assets/icon.png" width="32" alt="OneNote Zoom 100% icon"> | [Zoom 100](tools/onenote/zoom-100/README.md) | Set the current page zoom to 100%. | 1.0.0 | **OneNote** · View → 100% | `Zoom 100.exe` | [C#](tools/onenote/zoom-100/src/Zoom100.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/onenote-zoom-100-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-zoom-100%40v1.0.0/Zoom-100.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-zoom-100%40v1.0.0) |

### <img src="docs/assets/icon-modes.png" width="24" align="absmiddle" alt=""> OneNote Draw · Built-in Ink Modes

| Icon | Tool | Action | Version | OneNote UI & Type | Installed path | Source | Download |
|---|---|---|---|---|---|---|---|
| <img src="tools/onenote/text-pen/assets/icon.png" width="32" alt="OneNote Text Pen icon"> | [Text Pen](tools/onenote/text-pen/README.md) | Select the built-in Text Pen for handwriting that converts to text. | 1.0.0 | **OneNote** · Draw → Text Pen | `Text Pen.exe` | [C#](tools/onenote/text-pen/src/TextPen.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-text-pen%40v1.0.0) |
| <img src="tools/onenote/laser-pointer/assets/icon.png" width="32" alt="OneNote Laser Pointer icon"> | [Laser Pointer](tools/onenote/laser-pointer/README.md) | Select the laser pointer for temporary marks. | 1.0.0 | **OneNote** · Draw → Laser Pointer | `Laser Pointer.exe` | [C#](tools/onenote/laser-pointer/src/LaserPointer.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/onenote-laser-pointer-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-laser-pointer%40v1.0.0/Laser-Pointer.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-laser-pointer%40v1.0.0) |

### <img src="docs/assets/icon-doctor.png" width="24" align="absmiddle" alt=""> OneNote Suite · Diagnostics

| Icon | Tool | Action | Version | OneNote UI & Type | Installed path | Source | Download |
|---|---|---|---|---|---|---|---|
| <img src="tools/onenote/tablet-doctor/assets/icon.png" width="32" alt="Tablet Doctor icon"> | [Tablet Doctor](tools/onenote/tablet-doctor/README.md) | Check installed launchers, pen settings and visible OneNote controls. | 1.0.0 | **Custom UI** · OneNote + Install | `Tablet Doctor.exe` | [C#](tools/onenote/tablet-doctor/src/TabletDoctor.cs) | [ZIP](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/onenote-tablet-doctor-v1.0.0.zip) · [EXE](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-tablet-doctor%40v1.0.0/Tablet-Doctor.exe) · [Release](https://github.com/Mahendra2409/graphic-tablet-tools/releases/tag/onenote-tablet-doctor%40v1.0.0) |

### Custom tool UI previews

Two custom tools render their own Windows UI on top of or beside OneNote. Below are the actual rendered outputs from [`PenPalette.Render`](tools/onenote/pen-menu/src/PenMenu.cs) and [`DoctorForm`](tools/onenote/tablet-doctor/src/DoctorForm.cs):

| <img src="tools/onenote/pen-menu/assets/icon.png" width="22" align="absmiddle" alt=""> [Pen Menu (`Pen Menu.exe`)](tools/onenote/pen-menu/README.md) — Actual radial wheel | <img src="tools/onenote/tablet-doctor/assets/icon.png" width="22" align="absmiddle" alt=""> [Tablet Doctor (`Tablet Doctor.exe`)](tools/onenote/tablet-doctor/README.md) — Actual window |
|---|---|
| ![Actual rendered Pen Menu radial wheel over OneNote canvas](tools/onenote/pen-menu/assets/rendered-view.png) | ![Actual Tablet Doctor Windows Forms window](tools/onenote/tablet-doctor/assets/rendered-view.png) |

<details>
<summary><strong>Animated interaction demo (Pen Menu 72 ms hover selection)</strong></summary>

![Animated hover selection demo for Pen Menu](tools/onenote/pen-menu/assets/pen-menu-hover.gif)

</details>

---

## Example OneNote layout: Huion Inspiroy H1060P

[![Suggested OneNote layout for 12 press keys, 16 soft keys, two pen buttons, and six Quick Menu tiles](configs/huion-h1060p/example-onenote/tablet.svg)](configs/huion-h1060p/example-onenote/README.md)

All 36 positions are **suggestions for manual setup** (`status: suggested`). No binary `.cfg` driver export is bundled—see the [H1060P layout guide](configs/huion-h1060p/example-onenote/README.md) for the full icon-annotated key table and [backup instructions](docs/tablet-setup.md).

---

## Repository structure

```text
├── configs/        Device layout JSON, suggested H1060P keymap, and generated tablet.svg
├── docs/           Installation, driver setup, migration, troubleshooting, build & design guides
├── scripts/        PowerShell build (csc.exe), package, install, render, and validate scripts
├── tests/          Unit behavior checks (Behavior.cs), ribbon probe, and live checklist
└── tools/onenote/  13 independent OneNote tool packages, suite.json, and shared _core automation
```

[Contributing](CONTRIBUTING.md) · [Design Guide](docs/DESIGN.md) · [OneNote Suite Index](tools/onenote/README.md)
