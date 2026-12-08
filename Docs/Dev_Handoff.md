# Development Handoff Log

A running log written during development sessions, so a separate documentation session can bring every doc up to date without the original conversation. Newest entries go at the bottom.

**Docs to update from this log:**
- `Docs/Project_Decisions.html` (decisions only, no commit ids)
- `Docs/UI_Backlog.md`
- `Game-Producer-Portfolio/` (local only: Decision_Log, Milestones, Risk_Register, Changelog, Task_Board, Sprint_Log, the 04_Features pages, and Architecture if needed)

---

## Docs are current up to here
**As of 2026-12-08**, all docs cover:
- Epics 00–02
- Stage 1 content (D015)
- the in-editor test bridge (D016)
- the portfolio setup

Everything below this line still needs documenting.

---

## 2026-12-08 · Epic 03, deliverable 1 of 3: rush logic (no visuals)

**Built** (plain C#, tested). Code is in `Gameplay/Rush/*`, plus:
- **Coin wallet:** `ICoinWallet`/`CoinWallet` (`Gameplay/Economy`). It's app-wide in `AppServices.Wallet` and starts from `EconomyConfig.StartingCoins`. It isn't saved yet; that's deliverable 3.
- **Randomness:** `IRandomSource`/`SystemRandomSource` (`Core/Randomness`).
- **`RushConfig` asset** (`ScriptableObjects/Rush/RushConfig`), referenced from `AppConfig`: 12 customers per rush, 6–14 s random arrival gaps, queue capacity 3, walk speed 6 units/s.
- **`TimeConfig` changed** to 8:00 → 10:00 over 150 s, so a day is the morning rush only.
- **`CustomerSpawner`:** the first customer arrives immediately, then at random gaps. Each is a random customer type unlocked at the stage, ordering a random unlocked recipe.
- **`Customer`, `CustomerQueue`:** patience runs only while waiting. A full queue makes an arrival "missed"; running out of patience makes them "lost".
- **`Stove`:** brews for the recipe's brew time; equipment effects aren't applied yet.
- **`ChaiWalaCharacter`:** position, walking at a constant speed. The `ChaiWala` name was avoided because it clashes with the root namespace.
- **`ServiceFlow`:** the order/brew/serve state machine. Coins = price + tip.
- **`RushSession`:** composes everything with `IGameClock` and reports a `DaySummary` (served, lost, missed, coins).
- **`Gameplay/AssemblyInfo.cs`:** `InternalsVisibleTo` for the EditMode tests.

**Decisions the user made** (proposed from the GDD, approved):
- **Day flow:** the first playable is the morning rush only (8–10am), then the summary, then the next day. Morning prep, idle and the evening rush come later.
- **Arrivals:** 12 per rush with random 6–14 s gaps, from the GDD's "10–15 customers per day" at Stage 1.
- **Queue:** at most 3 waiting, from the GDD's "3 customers/rush". A full queue means arrivals walk away ("missed").
- **Tap flow (user's own design):** 3 taps with a visible chai wala who walks:
  1. Tap the customer: he walks to the counter and takes the order.
  2. Tap the stove: he walks there and brews.
  3. Tap the stove again when it's ready: he takes the cup, walks back and serves.
- **Taps while walking:** one tap is remembered and runs on arrival. A stove tap during brewing collects the cup when it's ready.
- **One order at a time:** the next customer only after serving. This leaves multitasking for later upgrades (Chotu, the double burner).
- **Patience:** pauses once the order is taken.
- **Rush end (10:00):** no new arrivals. The order in progress can still be finished, and everyone else in line leaves ("lost").

**Tests:** 194 EditMode and 2 PlayMode, all passing.

**Open or deferred:**
- Stove and kettle effects aren't applied yet (Epic 04).
- About 30 s of the rush may be empty after the last arrival. That's a tuning knob in `RushConfig`/`TimeConfig`.
- Next: deliverable 2 (Game scene visuals, tapping, HUD, summary screen), then deliverable 3 (save and resume).

---

## 2026-12-08 · Epic 03, deliverable 2 of 3: playable Game scene

**Built:**
- **Game scene** (`Scenes/Game.unity`), using placeholder blocks (`Art/Placeholder/Square.png`, a white sprite tinted per object):
  - The stove sits at the top left, with the counter in the middle.
  - The chai wala walks between the counter and the stove.
  - The 3 queue slots stack on the right, front slot first.
  - The HUD bar at the top shows coins, the clock and the day.
  - The end-of-day summary panel has a **Next day** button.
- **World views** (`UI/Rush`):
  - `RushView` holds the walk points (`StartPoint`, `CounterPoint` and `StovePoint` are scene transforms, so they can be moved in the editor).
  - `CustomerSlotView` (×3) is bound to `Queue.Customers[i]`. It shows the customer's name, their order ("?" until it's taken) and a patience bar (shown only while waiting). It forwards taps.
  - `StoveView` shows the colour by state (empty, brewing or ready), the recipe name and a brew bar. It forwards taps.
  - `ChaiWalaView` follows `Character.Position`.
  - `UI/Common/ProgressBarView` is a sprite fill bar with a colour gradient.
- **HUD** (`UI/Hud`): `HudView` and `HudPresenter`. Coins update on `Wallet.Changed`, the day on `DayStarted`, and the clock only when the minute changes. `ClockTime` is the hours-to-minutes helper.
- **Summary** (`UI/Summary/DaySummaryView`): day title, served, lost ("left waiting"), missed ("walked past"), coins earned, and **Next day**.
- **Day loop** (`UI/Game/GamePresenter`): creates a fresh `RushSession` each day, binds the views, ticks it, shows the summary on `Finished`, and starts the next day on the button.
- **`App/Scenes/GameInstaller`** composes everything from `AppServices`. Play starts at the lowest stage number until save/resume exists.
- **`AppServices.RushConfig`** was added, passed in from `AppConfig`.
- **Text and colours** are serialized fields on the views (formats such as `Day {0}` and the state colours), so nothing is hardcoded in logic.
- **Assemblies:** UI and the test assemblies now reference `Unity.TextMeshPro`.

**Decisions:**
- **Layout:** approved by the user as proposed (stove top left, counter middle, queue on the right, HUD on top, summary panel with Next day).
- **World labels:** each one is a tiny world-space canvas with TMP, so it reuses uGUI text. There's no `GraphicRaycaster` on them, so world taps aren't blocked.
- **Queue slots:** fixed views bound by index, with no spawning or pooling. When the front customer leaves, the others shift forward instantly (no walk animation yet).

**Tests:** 203 EditMode (new: `ClockTimeTests`, `HudPresenterTests`) and 3 PlayMode (new: `GameSceneTests`, which loads the real scene and checks that day 1 starts with a customer shown). All passing.

**Open or deferred:**
- Tap feedback (sound, haptics, pop) is still the Tap UX backlog item.
- Customers have no walk-in or walk-out animation.
- There's no pause button or way back to the menu.
- Coins, day and stage aren't saved yet; that's deliverable 3.
- UI_Backlog: the HUD item is now partly built (coins, clock, day). Update it in the docs session.
