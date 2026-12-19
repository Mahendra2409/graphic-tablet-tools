# Documentation style

[Guide index](README.md) · [Build and test](development.md) · [Example shortcut guide](../tools/onenote/pen-menu/README.md)

## Structure

- Start with a brand-neutral button test. Keep driver instructions in separate examples. Use **shortcut** for an assigned action, **launcher** for its EXE, **tool** for a OneNote feature and **utility** for Tablet Doctor.
- Match the guide title and first sentence to the four-column README table. Keep the exact installed path and one test above downloads. Preserve the original package name and summary under **Source and build**.
- Use **Pen Slot 01** for a position. Use `Slots\Pen Slot 01.exe` in instructions. Limit retired names to migration notes and release history. Check filename examples against the actual ZIP.
- Check behavior against the implementation and published filenames against the release assets. Label proposed layouts, example data and [recorded results](../tests/README.md#recorded-results) separately.

## Visuals

The [toolbar map](assets/onenote/toolbar.svg) and shortcut guides use captures of [Draw](assets/onenote/draw.png) and [View](assets/onenote/view.png) from desktop OneNote 16.0.20625.20232. The [zoom comparison](assets/onenote/zoom-example.svg) also uses a [210% capture](assets/onenote/view-210.png). Blue outlines and position numbers are annotations. The [pen swap](assets/onenote/reorder.svg) uses Office pen icons from the same build and shows both results with reduced motion enabled.

After changing a capture or pen icon, review the coordinates in [the renderer](../scripts/render-shortcuts.ps1), run `.\scripts\render-shortcuts.ps1` and inspect the previews. Check the highlighted pen, the three excluded tools and the difference between the zoom box and the 100% command. Run with `-Check` to compare the generated files without rewriting them.

| Asset | Convention |
|---|---|
| Shortcut icon | Use the local `assets/icon.png`. Leave alt text empty when the adjacent label repeats it. |
| Walkthrough | Lead each tool guide with a self-contained 920 × 286 SVG after the opening sentence. Show the starting state, action and result in three panels. Keep the walkthrough visible, put the ribbon capture beside the steps and repeat essential instructions in Markdown. |
| Demo | Keep animations optional. Provide a static example and describe the result in text. |
| H1060P diagram | Edit the [layout](../configs/_layouts/huion-h1060p.json) or [example bindings](../configs/huion-h1060p/example-onenote/keymap.json). Run `.\scripts\render-tablet.ps1` and then `.\scripts\validate-manifests.ps1`. |

Use Segoe UI with sans-serif fallbacks, a dark canvas (`#0b0d11`), light text (`#f3f5f8`) and blue selection outlines (`#0099ff`). Pair colors with labels. Keep scripts with non-ASCII characters in UTF-8 with a byte order mark for Windows PowerShell 5.1.

Microsoft OneNote and Office icons identify the corresponding controls. Keep personal screenshots, notebook titles, driver exports and local source artwork out of public commits.

## Privacy review

Capture only the ribbon or the individual control. Exclude the title bar, account menu, notebook list, page contents and notifications. Use blank test pages. Review the final pixels and metadata before adding an image, including each frame of an animation.

Validation flags personal home-directory paths and notebook links in Markdown and SVG. Review screenshots separately. Keep raw driver exports, local reference libraries and private test reports outside the public file set. Use the suggested [example profile](../configs/huion-h1060p/example-onenote/README.md) for published instructions.
