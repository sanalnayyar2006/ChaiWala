# Development Handoff Log

A running log written during development sessions, so a separate documentation session can bring every doc up to date without the original conversation. Newest entries go at the bottom.

**Docs to update from this log:**
- `Docs/Project_Decisions.html` (decisions only, no commit ids)
- `Docs/UI_Backlog.md`
- `Game-Producer-Portfolio/` (local only: Decision_Log, Milestones, Risk_Register, Changelog, Task_Board, Sprint_Log, the 04_Features pages, and Architecture if needed)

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

---

## Docs are current up to here
**As of 2026-12-08**, all docs cover:
- Epics 00–02
- Stage 1 content (D015)
- the in-editor test bridge (D016)
- Epic 03 deliverable 1, rush logic (D017)
- Epic 03 deliverable 2, playable Game scene (D018)
- the portfolio, through Decision Log entry 19

Everything below this line still needs documenting.

---

---

## 2026-12-08 · Epic 03, deliverable 3 of 3: save and resume (mid-rush)

**User's decision:** closing the app during a rush resumes it **exactly** where it stopped: the queue, patience, stove, the chai wala's position, the clock and the day's counters. The alternatives offered were "replay the day" (recommended) and "keep coins, replay the day".

**Built:**
- **`Gameplay/Progress`:**
  - `ProgressData` (save key `progress`) holds coins, day, clock time, stage id, and a `RushSnapshot` when a rush is in progress.
  - `ProgressStore` loads, repairs and writes the save. A new game uses `EconomyConfig.StartingCoins` and the lowest-numbered stage; an unknown stage id falls back to the first stage with a warning.
  - `ProgressService` (`IProgressService`) restores the clock at startup. If the rush was still open, the clock stays **paused** until the Game scene resumes it, so time doesn't pass on the main menu. It hands out the pending rush once (`TakePendingRush`) and saves with `Save(rush)`.
- **`Gameplay/Rush/Snapshots`:** `RushSnapshot`, `CustomerSnapshot`, `StoveSnapshot`, `CharacterSnapshot` and `ServiceSnapshot`.
  - These are plain `[Preserve]` DTOs. Content is stored by id, and positions as floats rather than Unity types.
- **`RushSession.CaptureSnapshot()` / `Resume(snapshot, content)`:**
  - Each rush part has small internal `Restore` methods.
  - Customers or recipes missing from content are dropped. If the customer for the order in progress is gone, the service resets to idle and the stove is emptied, so no uncollectable cup is left behind.
- **`PendingTap`** is now a public enum, so the remembered tap is saved too.
- **`IGameClock.Restore(day, time, active)`** puts the clock back without raising events. An inactive day sits at the end hour, so the next day is day + 1.
- **`Core/Lifecycle`:** `IAppLifecycle.Suspending`, raised by `AppRoot` on app pause or quit. A failing listener doesn't stop the others.
- **`AppRoot`:** the wallet now starts from the saved coins. `AppServices` gained `Progress` and `Lifecycle`.
- **`GamePresenter`:**
  - `Begin()` resumes the saved rush, or starts the next day.
  - It saves (with no rush) when a day finishes, and saves the live snapshot on `Suspending`.
  - Only the Game scene saves, so the main menu can never overwrite a pending rush.
- **`GameInstaller`:** the stage now comes from `Progress.Stage`.

**Behaviour to know:**
- Exiting Play Mode in the editor counts as quitting, so the editor resumes mid-rush on the next Play. To reset, delete `<persistentDataPath>/saves/progress.json`. A reset option could be part of the Debug Console later.
- If the app is killed while the summary is showing, the day was already saved as finished. The next launch starts the next day without showing that summary again.
- The random sequence isn't saved, so arrivals after a resume differ from what would have come.

**Tests:**
- 220 EditMode, including new `RushSnapshotTests`, `ProgressServiceTests` and clock `Restore` tests, plus the `FakeSaveService` and `FakeContentDatabase` fakes.
- 3 PlayMode. `GameSceneTests` moves any real progress save aside and restores it afterwards.
- All passing.

**Epic 03 (First Playable) is complete.**

**Open or deferred:**
- Offline idle earnings (`EconomyConfig` idle rate and cap) aren't applied yet.
- There's no "new game" or reset option.
- Next: Epic 04 (upgrades and effects).

---

## 2026-12-10 · Epic 04, deliverable 1 of 5: equipment upgrades

**User's decisions:**
- **When to buy:** the upgrade screen opens from the **HUD during the rush** and from the **day summary**.
- **The rush keeps running** while the screen is open, so time and patience keep ticking. Upgrading mid-rush has a cost.
- **Stove upgrades apply from the next brew:** a cup already brewing keeps its original time.
- **Kettle "batch size +1":** one brew makes N cups of the recipe, and leftovers stay ready on the stove. The next customer with the **same** order gets one: tap the customer, tap the stove, and he walks over, takes the cup and serves with no brewing. A **different** order throws the leftovers away and brews fresh.

**Built:**
- **`Gameplay/Equipment`:**
  - `OwnedEquipment` (tier index and level).
  - `IEquipmentInventory`/`EquipmentInventory`: one entry per equipment line. A new game owns each free first tier (unlock cost 0) at level 1. `Capture`/`Restore` clamp to content and ignore unknown ids.
  - `EquipmentSaveEntry`.
- **`Gameplay/Upgrades`:** `UpgradeOffer` (LevelUp, UnlockTier, Maxed or NeedsStage) and `IUpgradeService`/`UpgradeService` (`GetOffer`, `TryBuy`, `Purchased`). The rules:
  - Levels rise one at a time, with level gates by stage.
  - The next tier needs max level and the tier's stage, and resets the level to 1 (D015).
  - Purchases are final, with no refunds.
- **`Gameplay/Stats`:** `IStatProvider` and `EquipmentStats`. Base effects apply once per owned tier, and per-level effects once per level above 1. Adds are summed; multipliers compound (Gas Stove ×0.75 per level: level 3 = ×0.5625).
- **`Gameplay/Rush`:**
  - `IBrewRules`/`BrewRules` read `BrewTime` and `BatchSize` when a brew starts. The minimum brew is 0.05 s.
  - `Stove` now brews batches (`Cups`, `Discard`, and the brew time fixed at start).
  - `ServiceFlow` serves leftovers.
  - `RushConfig.CupsPerBrew` (1) is the base batch.
  - `StoveSnapshot` gains `BrewSeconds` and `Cups`. Older saves load as the base time and 1 cup.
  - Resuming without the order's customer now keeps the batch on the stove, because leftovers are valid.
- **Progress:** `ProgressData.Equipment` is saved and loaded through `ProgressService`.
- **`AppServices`:** gained `Equipment`, `Upgrades` and `Stats`.
- **UI** (`UI/Upgrades`):
  - `UpgradeScreenView` (panel, Close, rows copied from an inactive template row).
  - `UpgradeRowView` (name, level, and a Buy button showing the cost, Buy tier, Max, or Stage N; formats in the Inspector).
  - `UpgradePresenter`, which refreshes on coin and equipment changes.
  - The HUD has a bottom-left **Upgrades** button, and the summary card has an **Upgrades** button above Next day.
  - The stove label shows "Recipe xN" when a batch has more than one cup.
  - **Every purchase saves immediately** (with the rush snapshot if one is running).

**Tests:**
- New: `UpgradeServiceTests`, `EquipmentStatsTests` (including `BrewRules`), stove batch tests, and leftover-serving tests in `ServiceFlowTests`.
- New PlayMode test: open from the HUD and buy a stove level.
- New helpers: `EquipmentBuilder` and `FixedBrewRules`.

**Open or deferred:**
- Rows don't describe the effect yet (for example "Brew time −25%").
- There's no purchase feedback (sound, haptics, pop); that's the Tap UX and polish backlog.
- Only Stage 1 content exists, so tier unlocks and stage gates are tested but not yet visible in game.

---

## Epic 04, deliverable 1 (rework): the kettle as storage

**Why:** in playtesting, a Kettle upgrade made the stove brew two cups for every order. The user wants the stove to brew only what the customer ordered, and the kettle to be a store of ready cups that the player fills on purpose. The kettle batches described in the entry above are **superseded** by this.

**Agreed rules:**
- **The stove brews 1 cup per brew**, always. Batches and leftovers are gone.
- **The kettle stores ready cups of one recipe.** Capacity is 1 + 1 per Kettle level (the line's max level is 10, so 10 cups). Capacity is read live, so an upgrade applies at once.
- **Filling:**
  1. With no order in hand, tap the stove. The **recipe picker** opens.
  2. Pick a recipe. The chai wala walks to the stove and brews 1 cup.
  3. When it's ready, tap the kettle. He carries the cup over and pours it in.
  - The picker lists the recipes customers can order at this stage. Recipes the kettle can't take are greyed out (it holds a different recipe or it's full), and when the kettle is full the stove tap does nothing.
- **Serving from the kettle:** holding an order, tap the kettle. If it holds that recipe, he takes a cup and serves it, and the stove stays free. A kettle with a different recipe ignores the tap.
- **Emptying:** tap the kettle with nothing in hand while it holds cups. An **"Empty the kettle?"** confirm opens; Empty throws the cups away.
- Taps made while he's walking or brewing are remembered (one only), including kettle taps.
- **Assumption to confirm:** the kettle starts each day empty, since it's part of the day's rush.

**Built:**
- **`Gameplay/Rush`:**
  - New `Kettle`: `Recipe`, `Cups`, a live `Capacity`, `CanPour`, `HasCupOf`, internal `Pour`/`TakeCup`/`Empty`/`Restore`, and a `Changed` event.
  - `Stove` is back to a single cup (`StartBrew(recipe, seconds)`), with no `Cups` and no `Discard`.
  - `IBrewRules.CupsPerBrew` is now `KettleCapacity`, and `RushConfig._cupsPerBrew` is now `_kettleCapacity` (1).
  - `StatType.BatchSize` is renamed `KettleCapacity`. The value is still 2, so assets are unchanged.
- **`ServiceFlow`:**
  - Two new steps: `WalkingToKettle` (fetching a cup for an order) and `WalkingToPour` (carrying a filled cup). `PendingTap` gains `Kettle`. Both are appended, so saved numbers keep their meaning.
  - `FillRecipe` holds the recipe of a fill in progress.
  - Two new events: `FillRecipeRequested` and `EmptyKettleRequested`.
  - New methods: `TapKettle`, `TryStartFill`, `TryEmptyKettle`, and `HasJobFor` for save validation.
- **`RushSession`:** adds `Kettle`, `FillRecipes` (distinct orders from the spawner), `TapKettle`, `TryStartFill` and `TryEmptyKettle`.
- **`ServiceLayout`:** adds a `Kettle` point.
- **Save:**
  - `RushSnapshot.Kettle` (recipe id and cups) and `ServiceSnapshot.FillRecipeId` are new. `StoveSnapshot.Cups` is removed.
  - On resume, the stove's brew is restored only when the service is mid-brew. A job whose customer or recipe is gone is dropped, along with its cup.
- **UI:**
  - World: `KettleView`, which shows "Recipe n/capacity" or "Empty 0/capacity" and is tappable. It sits next to the stove, and `RushView` gains `_kettle` and `_kettlePoint`.
  - Popups: the `UI/Brewing` folder holds `RecipePickerView` (options copied from a template, plus Cancel), `RecipeOptionView` and `KettlePresenter`. `UI/Common/ConfirmDialogView` is a reusable yes/no popup.
  - The rush keeps running while either popup is open. `GamePresenter` binds the kettle popups to each rush and closes them when the rush ends.
  - The stove label no longer shows "xN".

**Tests:**
- New: `KettleTests`, and in `ServiceFlowTests`: fill, serve from the kettle, picker and empty requests, and refusals.
- New `RushSnapshotTests` case: resume with the kettle and a fill in progress.
- New PlayMode test: a stove tap opens the picker and starts a fill.
- PlayMode tests now also set aside `progress.json.bak`. The game loads the backup when the main file is missing, so a real save used to leak into tests.

## Epic 04, deliverable 2: Reputation

**Agreed rules:**
- **Each customer gives a star rating:**

  | Outcome | Stars |
  |---|---|
  | Served, patience left when the order was taken ≥ 0.66 | 5 |
  | Served, 0.33 or more | 4 |
  | Served, below 0.33 | 3 |
  | Walked past (line full) | 2 |
  | Left waiting (out of patience, or still waiting at closing) | 1 |

- **Today's rating** is the average for the day. A day with no customers isn't recorded.
- **Reputation** is the average of the last 7 recorded days. A new game starts at 3.0. Reputation updates once, at the end of the rush.
- **Shown** in the HUD ("3.0 stars") and on the day summary (today's rating and the reputation change). The text says "stars" because LiberationSans SDF has no ★.
- **No gameplay effects yet.** Stage gates come in deliverable 3 and the income multiplier in Epic 05.

**Built:**
- **`Gameplay/Reputation`:**
  - `CustomerOutcome`.
  - `ICustomerRating`.
  - `ReputationConfig` (a ScriptableObject holding every threshold, star value, the window and the start value, plus `CollectErrors`), referenced from `AppConfig`.
  - `IReputationService`/`ReputationService` (`Stars`, `Days`, `Changed`, `RecordDay`, and an internal `Restore` that filters invalid values).
- **Rush:**
  - `RushSession` rates customers on miss, leave and serve.
  - `DaySummary` gains `Rating` and `RatedCustomers`.
  - `RushSnapshot` gains `RatingSum` and `RatingCount`, so a resumed rush keeps today's ratings.
- **Progress:** `ProgressData.ReputationDays` is saved and restored by `ProgressService`.
- **UI:**
  - The HUD has a reputation line.
  - The day summary has rating and reputation lines.
  - `GamePresenter` records the day, saves, then shows the summary with the before and after values.
- **Tests:**
  - New: `ReputationTests`.
  - `RushSessionTests` covers the day rating, a slower serve, walked-past and left-waiting customers, and a day with no customers.
  - Also covered: the snapshot round-trip, progress save and load, the HUD, the shipped config, and the PlayMode HUD text.

## Epic 04, deliverable 3: Stage progression

**Agreed rules:**
- **Moving up:** a button on the day summary, shown only when the next stage's requirements are met. A confirm popup comes first.
- **Cost:** the next stage's coins are **spent** on moving up.
- **Stage 2, "The Corner Stall":** needs 3.5 stars and 1,500 coins.
- **Reputation** is compared at the one decimal the player sees, so "3.5 stars" always meets a 3.5 requirement.
- **No story missions** for now.

**Built:**
- **`Gameplay/Progression`:** `IStageProgression`/`StageProgression` (`Current`, `Check`, `TryAdvance`, `Advanced`, and an internal `Restore`), plus `StageAdvanceCheck`.
- **Progress:** `ProgressService` restores and saves the stage through `StageProgression`. `IProgressService.Stage` is removed, so there is one source of truth. `UpgradeService` reads `stages.Current`.
- **UI:** `StageAdvanceView` and `StagePresenter` on the day summary, with an "advance stage" confirm popup. Moving up saves the game.
- **Content:** `Stage_CornerStall.asset`, added to the content catalog.
- **Rush:** the next day's `RushSession` reads the stage number when it is created, so a new stage applies from the next day without reloading the scene.
- **Tests:** new `StageProgressionTests` (starting stage, missing requirements, spending coins, the 1-decimal rounding, the final stage) and a stage save test in `ProgressServiceTests`.

**Known gap:** Stage 2 has no content yet (recipes, customers, equipment tiers), so moving up currently changes only the stall name and the gated upgrade offers. Recipe unlocks are deliverable 4.
