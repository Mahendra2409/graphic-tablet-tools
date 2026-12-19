# <img src="assets/icon.png" width="36" align="absmiddle" alt=""> Text Pen

[All Tools](../../../README.md) · [OneNote Suite](../README.md) · [Source](src/TextPen.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

> **Microsoft OneNote Desktop (`ONENOTE.EXE`)** · **OneNote Ribbon Tool (`Draw → Text Pen`)** · Windows · `v1.0.0`

Select the built-in Text Pen for handwriting that converts to text.

![Select Text Pen then Write a word then Converted text](assets/illustration.svg)

## Quick reference

| Property | Value |
|---|---|
| **Target application** | **Microsoft OneNote Desktop (`ONENOTE.EXE`)** |
| **Tool origin** | **Native OneNote Ribbon Command** (mirrors OneNote's Pen + `A` Ink-to-Text icon) |
| **Installed path** | `C:\GraphicTabletTools\OneNote\Text Pen.exe` |
| **Package type** | Installer ZIP + Standalone EXE (save `Text-Pen.exe` as `Text Pen.exe`) |
| **Target UI** | **Draw → Pens gallery** (`Text Pen` fixed tool) |
| **Foreground required** | Yes (`ONENOTE.EXE`, exits `1` otherwise) |

## Download v1.0.0

- **[Installer ZIP (`onenote-text-pen-v1.0.0.zip`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/onenote-text-pen-v1.0.0.zip.sha256)
- **[Standalone EXE (`Text-Pen.exe`)](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe)** · [SHA-256](https://github.com/Mahendra2409/graphic-tablet-tools/releases/download/onenote-text-pen%40v1.0.0/Text-Pen.exe.sha256)

[Verify the SHA-256 checksum](../../../docs/installation.md#verify-the-download) first. If downloading the standalone EXE, save it as `C:\GraphicTabletTools\OneNote\Text Pen.exe`.

## Requirements

- Windows with **.NET Framework 4.x**
- **OneNote desktop (`ONENOTE.EXE`)** in the foreground with **English** Draw controls
- A OneNote build where **Text Pen** and handwriting recognition are enabled in **Draw**

## How it works

1. Selects OneNote's built-in **Text Pen** entry in the **Pens** gallery and returns focus to the canvas.
2. **Excluded from slot numbering:** Text Pen is treated as a fixed tool and never occupies a [Pen Slots](../pen-slots/README.md) number.
3. OneNote performs the handwriting-to-text conversion after you write and pause on a blank area of the page.

## Install & assign

1. Install via ZIP (`.\Install.ps1`) or save `Text-Pen.exe` as `C:\GraphicTabletTools\OneNote\Text Pen.exe`.
2. In HuionTablet, select `ONENOTE.EXE` → **Pen Tablet → Press Key** → **Run Program → Browse** → `C:\GraphicTabletTools\OneNote\Text Pen.exe`.
3. Leave **Arguments** blank and confirm.

## Troubleshooting

- If **Text Pen** is absent or disabled in your OneNote build/language pack, this launcher cannot enable it (returns exit code `4`).
- See [Troubleshooting & Exit Codes](../../../docs/troubleshooting.md) or run [Tablet Doctor](../tablet-doctor/README.md).

## Build from source

```powershell
.\scripts\build.ps1 -Tool text-pen
.\scripts\install.ps1 -Tool text-pen
```
