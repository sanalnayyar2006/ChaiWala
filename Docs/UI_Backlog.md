# UI Backlog

UI still needed for systems that already work in code. Each item names the service it uses, so the screen only has to call it. Add an item whenever a system ships without its UI, and remove it once the UI is built.

The UI stack is uGUI + TextMeshPro on a portrait 1080×1920 canvas (see D004 in `Project_Decisions.html`).

## Pending

### Settings screen
- **Service:** `ISettingsService` (`Scripts/Core/Settings/`)
- **Controls:**
  - Music volume slider (0–1) → `SetMusicVolume`
  - Sound effects volume slider (0–1) → `SetSfxVolume`
  - Vibration toggle → `SetVibrationEnabled`
- **Entry point:** a Settings button on the main menu. Decide later whether it's also reachable during gameplay.
- **On close:** call `ISettingsService.Save()`. Saving on app pause or quit is already handled.
- **Note:** the volume sliders take effect live, because `AudioService` listens to `Changed`. The vibration toggle takes effect immediately, because `HapticsService` checks the setting on every pulse. A light pulse when vibration is switched on would confirm the change to the player.
- **Added:** 2026-12-07 (D006)

### Main menu polish
- **Current state:** a "ChaiWala" title (codeword) and a Play button, both basic blocks.
- **Needs:**
  - The final game title or logo, once the name is decided
  - Real art and button styling
  - The Settings button (see above)
- **Added:** 2026-12-07 (D004)

### Day and clock display (game HUD)
- **Service:** `IGameClock` (`Scripts/Core/Clock/`)
- **Shows:** the day number (`Day`) and the in-game time (`TimeOfDayHours`, e.g. 8:30). It could also show a day progress bar (`DayProgress`).
- **Reacts to:** `DayStarted` and `DayEnded`, e.g. a "Day 3" banner.
- **Open question:** decide where and how it appears when the Game scene HUD is designed (Epic 03).
- **Added:** 2026-12-07 (D009)

### Tap UX pass
- **Service:** `ITapInputService` (`Scripts/Core/Interaction/`)
- **Current state:** works as a basic foundation. It detects taps on objects with a `Collider2D` and an `ITappable` component, and ignores taps that start on UI.
- **To decide:**
  - Tap feedback: sound, haptic and visual pop on every tap. The global `Tapped` event already exists for this.
  - Which object wins when several overlap (sorting order?).
  - Hold or drag gestures, if gameplay needs them.
  - Tuning `TapConfig`: 0.35 s and 2% of screen height for now.
- **Added:** 2026-12-07 (D010)

## Done

_(nothing yet)_
