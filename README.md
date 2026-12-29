<div align="center">

[![Muattim for Windows](docs/cover-en.png)](https://github.com/Bakrmurshid/Muattim/releases/latest/download/Muattim.exe)

[![Download latest release](https://img.shields.io/github/v/release/Bakrmurshid/Muattim?label=download&color=0879cc)](https://github.com/Bakrmurshid/Muattim/releases/latest/download/Muattim.exe) [![Total downloads](https://img.shields.io/github/downloads/Bakrmurshid/Muattim/total?label=downloads&color=008990)](https://github.com/Bakrmurshid/Muattim/releases) [![Windows 11](https://img.shields.io/badge/Windows-11-1475ba)](#compatibility) [![MIT](https://img.shields.io/badge/license-MIT-659800)](LICENSE) [![Build status](https://img.shields.io/github/actions/workflow/status/Bakrmurshid/Muattim/build.yml?branch=main&label=build)](https://github.com/Bakrmurshid/Muattim/actions/workflows/build.yml)

**[Download Muattim for Windows](https://github.com/Bakrmurshid/Muattim/releases/latest/download/Muattim.exe)** · [العربية](README.ar.md)

</div>

## How it works

Screen still too bright at 0%? Drag the slider below zero to dim the image by up to 95% with a black overlay. Raising Windows brightness above zero removes the overlay.

## Get started

1. Save **Muattim.exe** in a permanent folder and run it. V1 is unsigned.
2. Hover over the sun to open the slider. Scroll to change brightness or drag the indicator along the taskbar to move it.
3. Double-click to clear dimming. Right-click to lock the position, open settings, or exit.

Switch to Arabic in **Settings**. Launch at sign-in is on by default. Turn it off before moving or deleting the file.

<details>
<summary>Show settings</summary>

<img src="docs/settings-en.png" alt="Muattim settings in English" width="320">

</details>

## Compatibility

Tested on Windows 11 with an internal laptop display. Requires .NET Framework 4.x and a display with WMI brightness support. The overlay covers all connected screens.

## Build

Run `./build.ps1` in PowerShell on 64-bit Windows with the .NET Framework 4.x compiler to create `Muattim.exe`.

[MIT License](LICENSE) © 2026 Bakr
