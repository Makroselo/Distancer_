<div align="center">

# Distancer+

**Lightweight Windows mortar distance calculator & adjustable AutoClicker for Wardogs in a single portable executable.**

[🇹🇷 Türkçe](README.tr.md) · [📥 Download Latest Release](https://github.com/Makroselo/Distancer_/releases/latest)

<br>

<p align="center">
  <img src="assets/lobby.png" alt="Distancer+ Lobby" width="320" />
  &nbsp;&nbsp;&nbsp;
  <img src="assets/settings.png" alt="Distancer+ Settings" width="320" />
</p>

</div>

---

## Features

- **In-Game Coordinate Capture (`F7` / `F8`):** Cuts the `x..., y...` coordinate written into Wardogs chat by **Mark the coordinates**, calculates the mortar distance in meters, automatically pastes the result (`...m`) back into the chat, and restores your previous clipboard contents afterward.
- **Adjustable AutoClicker (`F6`):** Hardware-level left mouse clicking via `SendInput` with a custom CPS slider in **Settings** (`5–50 CPS`, default `20 CPS`), global hotkey, and dedicated toggle button.
- **Unified Tabbed Interface:** Single compact window with **Lobby**, **Settings**, and **Help** tabs — no extra popup windows cluttering your screen.
- **Multi-Language & Theme Support:** Built-in **English**, **Türkçe**, and **Deutsch** (auto-detected on first launch) with **Dark** and **Light** themes.
- **Launch with Wardogs (Steam):** Copies the launch command and opens Steam Game Properties so Distancer+ starts automatically with Wardogs and closes when the game exits.
- **Recommended Setup & Start Menu Shortcut:** Optional one-click setup moves the executable to `%LocalAppData%\Programs\Distancer+\`, enables recommended settings, and keeps a shortcut in the Windows Start Menu so you never lose track of it.
- **System Tray Support:** Always minimizes cleanly to the system tray, with an optional **Hide when start** toggle.
- **Auto-Updater:** Checks [GitHub Releases](https://github.com/Makroselo/Distancer_/releases) on startup — updates silently when **Auto update** is enabled, or prompts you first when disabled.
- **Portable & Tiny:** Built on `.NET Framework 4.8` (pre-installed on Windows 10 & Windows 11) — no installer or extra runtime downloads required.

---

## Quick Start

1. Download the latest executable from **[Releases](https://github.com/Makroselo/Distancer_/releases/latest)**.
2. Run `Distancer+.exe` from anywhere (e.g., Desktop).
   > *If Windows SmartScreen appears on first launch, click **More info → Run anyway**.*
3. *(Optional)* Follow the first-launch **Recommended Setup** prompt to move it into `%LocalAppData%\Programs\Distancer+\` and link it to Wardogs via Steam.

---

## How to Use

1. While playing **Wardogs**, open the map, right-click any point, and click **Mark the coordinates**.
   - This opens the in-game chat and automatically writes the coordinate text (e.g., `x98.43, y110.38`).
2. With the chat still open, press:
   - **`F7`** to capture your **Mortar Coordinates**, or
   - **`F8`** to capture your **Target Coordinates**.
3. Once both coordinates are captured, **Distancer+** validates the format, calculates the distance in meters, and **automatically pastes the result back into the chat**.
4. Enable **F6** in the **Lobby** tab (Standby) and press **`F6`** anytime in-game to start or stop the **AutoClicker**. Adjust the click speed anytime from the **Settings** tab.

---

## Requirements

- **OS:** Windows 10 / Windows 11
- **Runtime:** .NET Framework 4.8 *(included with Windows)*

---

## Building from Source

1. Open `Distancer_.slnx` in Visual Studio (or use MSBuild):
   ```powershell
   msbuild Distancer_\Distancer_.csproj /t:Restore,Build /p:Configuration=Release
   ```
2. Output is generated at `Distancer_\bin\Release\net48\Distancer+.exe`.

---

## License & Acknowledgements

- Licensed under the **GNU General Public License v3.0 (GPLv3)** — see [LICENSE](LICENSE) for details.
- UI button styling (`RButton`) is adapted from [G-Helper](https://github.com/seerge/g-helper) (GPLv3).
