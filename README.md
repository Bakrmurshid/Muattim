<div align="center">

![Muattim for Windows](docs/cover-en.png)

[![Download Portable · ZIP](https://img.shields.io/badge/Download%20Portable%20%C2%B7%20ZIP-126897?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Bakrmurshid/Muattim/releases/download/v1.2.0/Muattim-Portable.zip) &nbsp; [![Download Setup · EXE](https://img.shields.io/badge/Download%20Setup%20%C2%B7%20EXE-203B52?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Bakrmurshid/Muattim/releases/download/v1.2.0/Muattim-Setup.exe)

[![Download latest release](https://img.shields.io/github/v/release/Bakrmurshid/Muattim?label=download&color=0879cc)](https://github.com/Bakrmurshid/Muattim/releases/download/v1.2.0/Muattim-Portable.zip) [![Total downloads](https://img.shields.io/github/downloads/Bakrmurshid/Muattim/total?label=downloads&color=008990)](https://github.com/Bakrmurshid/Muattim/releases) [![Windows 11](https://img.shields.io/badge/Windows-11-1475ba)](#compatibility) [![MIT](https://img.shields.io/badge/license-MIT-659800)](LICENSE) [![Build status](https://img.shields.io/github/actions/workflow/status/Bakrmurshid/Muattim/build.yml?branch=main&label=build)](https://github.com/Bakrmurshid/Muattim/actions/workflows/build.yml)

[العربية](README.ar.md) · [Release notes](https://github.com/Bakrmurshid/Muattim/releases/tag/v1.2.0)

</div>

## Choose an edition

- **Portable (recommended)** · Extract the ZIP to a writable folder and run `Muattim-Portable.exe`. Preferences stay in `settings.json` beside the app. Move the folder to take them with you.
- **Setup** · Run `Muattim-Setup.exe` to install for your account with a Start menu shortcut and launch at sign-in. Uninstall from Windows Settings.

Exit the previous copy from its indicator before switching. Disable its startup option first if moving to Portable. Both downloads are unsigned.

## Adjust brightness

Hover over the sun and scroll. Still too bright at zero? Drag the slider left for up to 95% extra dimming. Double-click the indicator to clear dimming.

Drag the indicator to move it or right-click to lock it. Switch between English and Arabic in **Settings**.

## Appearance

Dark mode and transparency are on by default. In **Settings**, turn off **Dark mode** for a light panel. Turn off **Transparency** for a solid background. Muattim remembers both choices. Windows High Contrast disables transparency.

<img src="docs/brightness-en.png" width="45%" alt="Dark mode"> <img src="docs/brightness-en-light.png" width="45%" alt="Light mode">

<details>
<summary>Preview settings</summary>

<img src="docs/settings-en.png" width="45%" alt="Portable edition settings"> <img src="docs/settings-en-light.png" width="45%" alt="Light settings">

</details>

## Compatibility

Designed for Windows 11 laptops. Requires .NET Framework 4.x and a display with WMI brightness control. The dimming overlay covers all connected screens.

## Build

Run `./build.ps1` in PowerShell on 64-bit Windows. To also build Setup, pass `-InnoCompiler "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"`. Outputs are in `dist`.

[MIT License](LICENSE) © 2026 Bakr
