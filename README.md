# Muattim · مُعتّم

[العربية](README.ar.md) · [Download Muattim V1 for Windows](https://github.com/Bakrmurshid/Muattim/releases/download/v1.0.0/Muattim.exe)

Control brightness from the Windows taskbar. One slider adjusts the display from 100% to 0%, then dims the image down to −95% with a black overlay. Raising Windows brightness above zero removes the overlay.

<img src="docs/brightness.png" alt="Brightness at −30%" width="320"> <img src="docs/settings-en.png" alt="English settings" width="320">

## Get started

1. Save **Muattim.exe** in a permanent folder and run it. No installer is required. V1 is unsigned.
2. Hover over the sun to open the slider, scroll to adjust brightness, or drag the indicator along the taskbar.
3. Double-click to clear dimming. Right-click for settings, position lock, or exit.

English is the default. Switch to Arabic in **Settings**. Launch at sign-in is on by default. Disable it before moving or deleting the file.

## Compatibility

Tested on Windows 11 with an internal laptop display. Requires .NET Framework 4.x and WMI brightness support. External displays without WMI are unsupported. The overlay covers all connected screens.

## Build

Run `./build.ps1` in PowerShell on 64-bit Windows with the .NET Framework 4.x compiler. It produces `Muattim.exe`.
