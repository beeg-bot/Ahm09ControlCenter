# Ahm09ControlCenter

An open-source Windows WPF desktop utility for managing audio settings, multi-band Equalizer presets, and RGB lighting controls for the **Ajazz Ahm09 Max** gaming headset.

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-blue)
![Framework](https://img.shields.io/badge/.NET-WPF%20%7C%20C%23-purple)
![License](https://img.shields.io/badge/License-MIT-green)

## Overview
Many budget and mid-range gaming headsets lack lightweight, bloat-free control software or official open-source drivers on Windows. **Ahm09ControlCenter** replaces heavy proprietary utilities with a fast, native WPF interface built on C# and `NAudio`.

## Key Features
- **Real-Time Equalizer:** Custom frequency band adjustments and quick-switch audio presets (FPS Gaming Boost, Bass & Music, Cinema Surround, Flat).
- **Audio & Microphone Control:** Fine-grained master volume balancing and real-time microphone sidetone powered by `NAudio`.
- **RGB Lighting Engine:** Direct customization of headset earcup LED lighting modes and color profiles.
- **Lightweight Footprint:** Native WPF UI designed for minimal background CPU and RAM usage.

## Tech Stack
- **Language:** C#
- **UI Framework:** Windows Presentation Foundation (WPF / XAML)
- **Audio Engine:** NAudio

## Getting Started

### Prerequisites
- Windows 10 or Windows 11
- .NET 8.0 SDK (Windows Desktop)

### Build & Run
```bash
git clone [https://github.com/beeg-bot/Ahm09ControlCenter.git](https://github.com/beeg-bot/Ahm09ControlCenter.git)
cd Ahm09ControlCenter
dotnet restore
dotnet build
dotnet run
