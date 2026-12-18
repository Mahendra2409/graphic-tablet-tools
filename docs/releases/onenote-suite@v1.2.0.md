## Windows Setup for OneNote

Download **onenote-suite-v1.2.0-setup.exe** for the complete suite. Double-click it to install all 18 action launchers and Tablet Doctor. Setup works offline and requires no PowerShell script. The OneNote actions are unchanged.

1. Download the matching **.exe.sha256** file. In Command Prompt in your download folder, run `certutil -hashfile onenote-suite-v1.2.0-setup.exe SHA256`. Compare the full hash with the first field in the checksum file. Stop if they differ.
2. Close Tablet Doctor and Pen Menu. Open Setup, keep `C:\GraphicTabletTools\OneNote` and select **Install**. If you already use a custom folder, select it again to keep your tablet bindings.
3. Select **Finish**. Open `Tablet Doctor.exe` in that folder to check for 18/18 launchers and 7/7 pen slots.

Setup keeps your existing `Pair.txt` and attempts to restore replaced files if an upgrade fails. It leaves the tablet driver and Windows execution policy unchanged.

Requires Windows with .NET Framework 4.5 or later and desktop OneNote with English Draw controls. These downloads are unsigned. Windows may show an unknown publisher warning.

For manual installation, use **onenote-suite-v1.2.0.zip** and its matching checksum. The ZIP still includes `Install.ps1` for users who prefer it.
