The first public release includes 12 OneNote actions, 18 launchers and Tablet Doctor for Windows desktop OneNote with English controls.

- Select seven pen positions, open a six-pen wheel, toggle between pens or return from the eraser.
- Use Lasso Select, Panning Hand, Select and Type, Text Pen, Laser Pointer, Insert Space and Zoom 100.
- Run Tablet Doctor to check installed tools, pen preferences, the Huion process and visible ribbon commands.

### Install

1. Download **onenote-suite-v1.1.0.zip** and its **.sha256** file below. The source archives are for building from source.
2. Run `Get-FileHash .\onenote-suite-v1.1.0.zip -Algorithm SHA256` and compare the full hash with the checksum file. The executables are unsigned.
3. Extract the ZIP and run `.\Install.ps1` in PowerShell from the extracted folder. Existing `Pair.txt` settings are preserved.
4. In your driver's OneNote profile, assign a program such as `C:\GraphicTabletTools\OneNote\Slots\Slot 01.exe`. Leave the arguments empty.

The H1060P diagram is a manual example. No driver backup is included. Some commands depend on your OneNote version and ribbon visibility. Expand Draw or View before running the corresponding diagnostics.

[Installation guide](https://github.com/Mahendra2409/graphic-tablet-tools/blob/main/docs/installation.md) · [Tablet setup](https://github.com/Mahendra2409/graphic-tablet-tools/blob/main/docs/tablet-setup.md) · [Troubleshooting](https://github.com/Mahendra2409/graphic-tablet-tools/blob/main/docs/troubleshooting.md)
