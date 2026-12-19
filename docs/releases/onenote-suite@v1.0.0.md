## OneNote suite v1.0.0

Use **onenote-suite-v1.0.0-setup.exe** for an offline installation with all 18 launchers, including Tablet Doctor. Setup stores identical Pen Slot executables once, which reduces the download size while installing all seven separate files. Use **onenote-suite-v1.0.0.zip** if you prefer to extract and install the files yourself.

- **Verify your download.** Save the matching `.sha256` file and compare its first field with the full SHA-256 hash of the downloaded file. For Setup, run `certutil -hashfile onenote-suite-v1.0.0-setup.exe SHA256` in Command Prompt. The files are unsigned.
- **Install.** Keep `C:\GraphicTabletTools\OneNote` or select your existing installation folder. Setup preserves an existing `Pair.txt`.
- **Update Pen Slot assignments.** This build uses `Slots\Pen Slot 01.exe` through `Slots\Pen Slot 07.exe`. If your driver points to `Slots\Slot NN.exe` from an earlier suite, select the new file for each corresponding button and keep the previous files for rollback.

Requires Windows with .NET Framework 4.5 or later and desktop OneNote with English ribbon controls.
