# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Pen Menu

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/PenMenu.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **Custom Radial Wheel Overlay** *(not a built-in OneNote button)* · Windows · `v1.0.0`

Choose one of the first six editable tools by hovering over a wheel.

![Six slots in counterclockwise order from the top. Hover for 72 ms.](assets/illustration.svg)

## Rendered wheel view

Actual output from `PenPalette.Render` in [`PenMenu.cs`](src/PenMenu.cs) over a OneNote canvas, alongside the `"Show pen tools"` fallback shown when no editable pens are exposed:

![Actual rendered Pen Menu wheel over OneNote canvas and empty-gallery fallback](assets/rendered-view.png)

## Hover interaction demo

![Animated demo showing key press, hover into Sector 2 for 72 ms, and pen selection](assets/pen-menu-hover.gif)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Custom Suite UI** (DPI-scaled `WS_POPUP` layered overlay) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Pen Menu.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Pen-Menu.exe` as `Pen Menu.exe`) |
| **Target UI** | **Draw → Pens gallery** (first `6` editable slots) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-pen-menu-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/onenote-pen-menu-v1.0.0.zip.sha256)
- **[Standalone EXE (`Pen-Menu.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-pen-menu%40v1.0.0/Pen-Menu.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Pen Menu.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- At least one editable tool in the **Draw** gallery

## How it works

1. **Counterclockwise layout:** Opens a DPI-scaled radial wheel centered on your cursor—**Slot 1** is at the top (12 o'clock), followed counterclockwise by **Slots 2–6**. Clamps inside the OneNote window/monitor near screen edges.
2. **Hover-only selection:** Keep the stylus tip **raised** (hovering) and move outward into a sector for **`72 ms`**—no click needed. Returning inside the center hub clears the highlight.
3. **Live pen previews:** Reads English pen names and OneNote 16 registry pen colors (`HKCU\Software\Microsoft\Office\16.0\OneNote\InkToolboxPens`, read-only), including `#RRGGBB` custom colors and gradient ink effects (`Ocean`, `Lava`, `Galaxy`, `Rainbow`, `Rose Gold`, `Gold`, `Silver`, `Bronze`).
4. **Instant cancellation:** Dismisses without changing tools on a **second button press**, launching any other suite tool, switching away from OneNote, pressing a key, clicking/touching the stylus tip down, or timing out after **`6 s`** (`1.5 s` if empty).

> **Note:** **Pen Menu** (`Pen Menu.exe`) is distinct from Huion's built-in 6-tile **Quick Menu** configured in HuionTablet. Both operate independently.

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Pen-Menu.exe` as `C:\GraphicTabletTools\OneNote\Pen Menu.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** (or a stylus barrel button under **Digital Pen**).
3. Choose **Run Program → Browse**, select `C:\GraphicTabletTools\OneNote\Pen Menu.exe`, leave **Arguments** blank, and confirm.

## Troubleshooting

- **`"Show pen tools"` appears:** No editable pens are currently exposed (`1.5 s` timeout). Expand **Draw** or exit Full Page View (`F11`) if the floating toolbar is hidden.
- **Wheel disappears immediately:** Keep the pen tip lifted above the tablet (`WM_INPUT` tip contact cancels the menu) and keep the cursor over OneNote.
- **Slot 7 and above:** Use [Pen Slots](../pen-slots/README.md).
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool pen-menu
.\scripts\install.ps1 -Tool pen-menu
```
