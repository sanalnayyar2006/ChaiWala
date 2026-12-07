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

## Done

_(nothing yet)_
