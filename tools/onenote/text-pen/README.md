# <img src="assets/icon.png" width="32" alt=""> Text Pen

Write by hand and let OneNote convert your writing to text.

![OneNote converts a handwritten word to typed text with Text Pen active.](assets/illustration.svg)

**[Assign a button](../../../docs/tablet-setup.md#assign-a-button)** to this file (default path).

```text
C:\GraphicTabletTools\OneNote\Text Pen.exe
```

Leave arguments blank. Keep desktop OneNote in front.

## Write as text

![OneNote Draw tab with Text Pen outlined in blue.](../../../docs/assets/onenote/text-pen.svg)

1. Check that **Text Pen** is available in **Draw** and handwriting recognition is enabled.
2. Press the button and handwrite a word in a blank area. Pause for OneNote to convert it.
3. Select an editable pen to resume ordinary ink.

OneNote performs recognition. The launcher cannot enable a missing or disabled Text Pen. This fixed tool is excluded from [Pen Slots](../../../docs/pen-slots.md).

<a id="install-and-assign-v100"></a>

## Download v1.0.0

[Get the OneNote suite and checksums](../../../docs/installation.md).

[All shortcuts](../../../README.md#available-shortcuts) · [Troubleshooting](../../../docs/troubleshooting.md)

<details>
<summary>Source and build</summary>

**Text Pen** · Select the built-in Text Pen for handwriting that converts to text.

[Entry point](src/TextPen.cs) · [Manifest](tool.json) · [Changelog](CHANGELOG.md)

Run in PowerShell from the [repository root](../../../docs/development.md#requirements). The second command installs the build.

```powershell
.\scripts\build.ps1 -Tool text-pen
.\scripts\install.ps1 -Tool text-pen
```

</details>
