<div align="center">

# Distancer+

**Lightweight Windows mortar distance calculator & 200 CPS autoclicker in a single ~38 KB portable executable.**

[🇹🇷 Türkçe](README.tr.md) · [📥 Download Latest Release](https://github.com/Makroselo/Distancer_/releases/latest)

<br>

![Distancer+ Preview](assets/preview.png)

</div>

---

## Features

- **Coordinate Distance Calculator (`F7` / `F8`):** Captures `x..., y...` coordinate strings (e.g., `x98.43, y110.38`), computes the 2D Euclidean distance, and automatically copies the result to your clipboard.
- **200 CPS AutoClicker (`F6`):** Hardware-level left mouse clicking via `SendInput` with a simple toggle button and global hotkey.
- **Portable & Tiny (~38 KB):** Built on `.NET Framework 4.8` (pre-installed on Windows 10 & Windows 11) — no installer or extra runtime downloads required.
- **Auto-Updater:** Automatically checks [GitHub Releases](https://github.com/Makroselo/Distancer_/releases) on startup and prompts to update in place.
- **Remembers State:** Saves your active/standby toggle states across restarts.

---

## Quick Start

1. Download the latest executable from **[Releases](https://github.com/Makroselo/Distancer_/releases/latest)**.
2. Place it anywhere (e.g., Desktop) and double-click to run.
   > *If Windows SmartScreen appears on first launch, click **More info → Run anyway**.*

---

## How to Use

| Hotkey | Action |
| :---: | --- |
| **`F7`** | Select/highlight the **Mortar Coordinates** text (e.g. `x98.43, y110.38`) and press `F7` to capture. |
| **`F8`** | Select/highlight the **Target Coordinates** text and press `F8` to capture, calculate distance, and copy the result to clipboard. |
| **`F6`** | Start / stop the **200 CPS AutoClicker** (when enabled in the app). |

> Both features have dedicated toggle buttons in the window so you can enable or disable their global hotkeys anytime.

---

## Requirements

- **OS:** Windows 10 / Windows 11
- **Runtime:** .NET Framework 4.8 *(included with Windows)*

---

## Building from Source

1. Open `Distancer_.slnx` in Visual Studio 2022+ (or use MSBuild):
   ```powershell
   msbuild Distancer_\Distancer_.csproj /t:Restore,Build /p:Configuration=Release
   ```
2. Output is generated at `Distancer_\bin\Release\net48\Distancer+.exe`.
