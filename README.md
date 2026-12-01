<div align="center">

# Distancer+

**Lightweight Windows mortar distance calculator & 20 CPS autoclicker for Wardogs in a single ~38 KB portable executable.**

[🇹🇷 Türkçe](README.tr.md) · [📥 Download Latest Release](https://github.com/Makroselo/Distancer_/releases/latest)

<br>

![Distancer+ Preview](assets/preview.png)

</div>

---

## Features

- **In-Game Coordinate Capture (`F7` / `F8`):** Cuts the `x..., y...` coordinate written into Wardogs chat by **Mark the coordinates**, calculates the mortar distance in meters, automatically pastes the result (`...m`) back into the chat, and restores your previous clipboard contents afterward.
- **20 CPS AutoClicker (`F6`):** Hardware-level left mouse clicking via `SendInput` with a simple toggle button and global hotkey.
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

1. While playing **Wardogs**, open the map, right-click any point, and click **Mark the coordinates**.
   - This opens the in-game chat and automatically writes the coordinate text (e.g., `x98.43, y110.38`).
2. With the chat still open, press:
   - **`F7`** to capture your **Mortar Coordinates**, or
   - **`F8`** to capture your **Target Coordinates**.
3. Once both coordinates are captured, **Distancer+** validates the format, calculates the distance in meters, and **automatically pastes the result back into the chat**.
4. Press **`F6`** anytime (when enabled in the app) to toggle the **20 CPS AutoClicker**.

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

---

## License & Acknowledgements

- Licensed under the **GNU General Public License v3.0 (GPLv3)** — see [LICENSE](LICENSE) for details.
- UI button styling (`RButton`) is adapted from [G-Helper](https://github.com/seerge/g-helper) (GPLv3).
