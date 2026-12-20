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

---

## Docs are current up to here
**As of 2026-12-10**, all docs cover:
- Epics 00–03 (D001–D019)
- Epic 04 deliverable 1, equipment upgrades (D020), and its kettle rework (D021)
- Epic 04 deliverable 2, reputation (D022)
- the 3D isometric camera decision (D023)
- the portfolio, through Decision Log entry 24

The UI mockups (`UI_Mockups/`) are deliberately not documented yet.

Everything below this line still needs documenting.

---

## Epic 04, deliverable 4: Stage 2 snacks, a fryer and more customers

**Agreed rules:**
- **Snacks:** Samosa and Pakoda, unlocked with Stage 2 at no cost (no coin unlock).
- **Fryer:** a second station that cooks **one snack at a time**, like the stove. It appears free at Stage 2, with no upgrade line yet. Snacks cook at their base time (no speed upgrades).
- **Orders:** a Stage 2 customer orders a drink, a snack, or both, each equally likely. The chai wala still does one job at a time. For a both-order he collects each item, holds it, then serves everything in one visit for the combined price plus the tip.
- **Customers:** two new Stage 2 types, College Student and Shopkeeper. The Stage 1 customers keep ordering chai only.

**Built:**
- **Recipes:** `RecipeDefinition.Kind` (`RecipeKind.Drink` or `Snack`, default Drink so old assets are unchanged). The kettle picker lists drinks only.
- **Rush:**
  - A second `Stove` instance is the fryer, with `RushSession.Fryer`, `TapFryer` and `HasFryer`.
  - `Customer` has `Order` (drink, may be null), `Snack` (may be null) and `Price`.
  - `CustomerSpawner` picks drink, snack or both.
  - `ServiceFlow` gains the steps `WalkingToFry` and `Frying`, the tap `Fryer`, and "in hand" flags.
  - `ServiceLayout` has a fryer point.
- **Save:** `RushSnapshot.Fryer`, `CustomerSnapshot.SnackId` (null in older saves), and `ServiceSnapshot.HasDrink` and `HasSnack`. Older saves still load.
- **UI:** `StoveView` has an `_isFryer` option, so the same view serves both stations. `RushView` shows the fryer only when snacks are on the menu. The customer's order text reads "Cutting Chai + Samosa".
- **Content:** `Recipe_Samosa` (12 coins, 4 s), `Recipe_Pakoda` (15 coins, 5 s), `Customer_Student`, `Customer_Shopkeeper`, all in the catalog. These values are placeholders to tune.
- **Tests:** `SnackOrderTests` (snack-only order, drink-plus-snack order, spawner choices, a customer with no order) and the existing tests updated for the new constructors. 281 EditMode and 5 PlayMode pass.

**Known gaps:** no test yet for saving and resuming a rush with a snack customer. Fryer visuals are placeholder blocks and the fryer position hasn't been checked in the Game view.

## Epic 04, deliverable 5: Chotu, the first employee

**Agreed rules:**
- **Job:** once hired, Chotu **takes orders**. The chai wala no longer walks to the counter: tapping the front customer starts a short order-taking wait, then he goes straight to the stove, kettle or fryer.
- **Hiring:** a one-time **500 coins** at Stage 2 (a placeholder in `Employee_Chotu.asset`). Then he can be trained, one level at a time, with coins. Training makes order-taking faster through `StatType.OrderSpeed`. This effect is my assumption: levels 1 to 4, base cost 100, growth 1.5, each level ×1.25 speed.
- **Out of scope:** Chotu brewing or frying, and a wage.

**Built:**
- **`Gameplay/Staff`:** `StaffRoster` (`IStaffRoster`) with `OwnedStaff` and `StaffSaveEntry`. It uses the same offer rules as equipment (`UpgradeOffer`), with stage gating. `LevelProgression.RequiredStageForLevel` is now shared with `UpgradeService`.
- **Stats:** `StaffStats` and `CompositeStats` (equipment, then staff). Order speed is 0 with nobody hired, so a helper is present exactly when it is above 0.
- **Rush:** `IBrewRules` gains `HasOrderHelper` and `HelperOrderSeconds` (`RushConfig.HelperOrderSeconds` ÷ order speed). `ServiceFlow` has the new step `HelperTakingOrder`. The time left is saved in `ServiceSnapshot`.
- **Save:** `ProgressData.Staff`, restored and saved by `ProgressService`.
- **UI:** a Chotu row on the upgrade screen (hire, then train) and a placeholder Chotu block at the counter, shown once he is hired.
- **Tests:** `StaffRosterTests` (hire, stage gate, cost, training, stats, save and restore), a helper order-taking test in `ServiceFlowTests`, and the PlayMode row count. 288 EditMode and 5 PlayMode pass.

**Known gaps:** no test for saving and resuming mid-order with the helper. The Chotu block position and the tuning values are unchecked in the Game view.

## Epic 05, deliverable 1: Idle income while the app is closed

**Agreed rules:**
- **Earns only while the app is closed** (backgrounded or quit), not between rush days. Capped at **8 hours** (`EconomyConfig.IdleCapHours`).
- **Rate:** `EconomyConfig.IdleBaseCoinsPerHour` (50, already in the asset) × reputation × **hired staff count**. With nobody hired there is no income, as in the GDD ("idle income starts" with the first hire at Stage 2). Reputation counts as 1x at 3.0 stars (the starting reputation), so stars ÷ 3.
- **Result:** one Chotu at neutral reputation earns 400 coins for a full 8 hours. The rate is my pick, tunable in the economy asset.
- **Out of scope:** daily login rewards, return bonuses, the rewarded-ad double.

**Built:**
- **`Gameplay/Idle`:** `IdleIncomeService` (`IIdleIncome`) with `MarkAway`, `Collect`, an `Earned` event and `TakePending`. It adds coins to the wallet and rounds down.
- **Time away:** saved with progress as `ProgressData.SavedAtUtcTicks`, written on every save (including on suspend), and read at start. In a session, `AppRoot.HandleAppSuspending` marks away and the new `HandleAppResumed` (from `Bootstrapper.OnApplicationPause(false)`) collects.
- **UI:** `IdleEarningsView` and `IdleEarningsPresenter` show "While you were away (Xh Ym) the stall earned N coins" with an OK button, from a popup in the Game scene.
- **Tests:** `IdleIncomeTests` (rate × hours × staff, no staff, the cap, a clock set backwards, reputation scaling, mark and collect once). 294 EditMode and 5 PlayMode pass.

**Known gaps:** the device clock decides the time away, so a clock set forward earns up to the cap. The cap limits the abuse, and a server time check is later backend work (Epic 07). The popup position and text are unchecked in the Game view.

## Epic 06, deliverable 1: UI polish, settings screen and pause menu

**Agreed rules:** (UI polish was the first Epic 06 item picked; the rest of Epic 06 is animations, VFX, audio polish, the tutorial and a performance pass.)
- **Settings screen:** music slider, sound effects slider and a vibration switch, from `ISettingsService`. Changes apply at once; closing the screen saves them. Reachable from the **main menu** (new Settings button) and from the **pause menu**.
- **Pause:** a Pause button under the HUD bar opens a menu with Resume, Settings and Main menu. While paused the rush and the day clock stand still. This is my design, not a spec: say if you want a different set of buttons.
- **Main menu button:** saves progress, then loads the main menu.

**Built:**
- **`UI/Settings`:** `SettingsScreenView` and `SettingsPresenter`.
- **`UI/Pause`:** `PauseMenuView` and `PausePresenter` (pauses the clock, `IsPaused` read by `GamePresenter.Tick`, and a `LeavingToMenu` event that `GamePresenter` answers with a save).
- **Fix:** `ProgressService.Save` now keeps the saved rush as the one to resume. Without it, coming back from the main menu in the same session would have lost the rush in progress.
- **Scenes:** `Game.unity` (regenerated) and `MainMenu.unity` (patched, with the existing objects kept).
- **Tests:** a PlayMode test for the pause menu (pause freezes the clock, settings opens and closes, resume), an EditMode test for the saved rush, and the existing PlayMode tests now click the Play button by name because the menu has two buttons. 295 EditMode and 6 PlayMode pass.

**Known gaps:** `Docs/UI_Backlog.md` still lists the Settings screen and the pause button as owed. That's your file, so I left it. The new screens use basic placeholder styling, and no sound or haptic plays when you change a slider.

## Epic 06, deliverable 2: Tutorial

**Agreed rules:**
- **Guided first day:** short prompts with a pointer on what to tap: take the first order, tap the stove to brew, tap the stove again to serve. The day clock and the rush **wait** while a tap is due and nothing is moving (before the customer tap, and before the stove tap). Once the first order is served, the guided steps end.
- **Later topics:** a one-time info card with an OK button the first time each topic matters: kettle (after the guided steps), upgrades and reputation (first day summary), moving up a stage (first time you can), snacks (first rush with a fryer), and hiring Chotu (first time he can be hired). The rush pauses while a card is open.
- **Skip:** a Skip button on the guided prompt ends the guided steps for good. No replay.
- **Wording:** the prompts and cards are my placeholders in `TutorialConfig.asset`.

**Built:**
- **`Gameplay/Tutorial`:** `GuidedTutorial` (step and hold logic, testable without views), `TutorialProgress` (`ITutorialProgress`, saved as `ProgressData.Tutorial`), `TutorialTopic`, and `TutorialConfig` (the text, with `CollectErrors`).
- **`UI/Tutorial`:** `TutorialView` (prompt, world pointer, card) and `TutorialPresenter` (triggers, card queue, and pausing the clock while holding). `GamePresenter` stands still while `IsHolding`.
- **Scene:** a prompt under the HUD with Skip, a yellow pointer block, and an info card popup. `RushView` exposes the stove and front-customer positions for the pointer.
- **Tests:** `GuidedTutorialTests`, `TutorialConfigTests`, and a PlayMode test (the first step shows and the clock waits, then Skip). The other PlayMode tests now skip the tutorial and dismiss the kettle card. 299 EditMode and 7 PlayMode pass.

**Known gaps:**
- A player who quits during the very first rush resumes without the guided steps (a resumed rush skips them).
- Players with existing saves see each card once.
- The tutorial pointer is a plain block, and the layout is unchecked in the Game view.

## UI and camera pass, step 1 of 5: 3D isometric blockout

**Agreed (D023 plus the answers on 2026-12-12):**
- A 3D blockout now; your custom models replace the blocks later.
- A fixed **orthographic isometric** camera (35° down, 45° turned). No panning yet.
- Style C, world-first UI. Five steps: (1) 3D blockout and camera, (2) world rings and pips, (3) glass screen HUD, (4) serve feedback, (5) upgrade arrows and cards on equipment. No day banner and no expansion plots.

**Built:**
- **Renderer:** URP now uses `Settings/UniversalRenderer.asset` (the 3D forward renderer) instead of `Renderer2D.asset`. The 2D asset is left in place but no longer used.
- **Taps:** `TapTargetResolver` raycasts from the camera through 3D colliders and picks the nearest `ITappable`. `TapContext.WorldPosition` is now the 3D hit point.
- **Ground plane:** the rush logic still runs in 2D. `RushView` maps world (x, z) to logic (x, y), and `ChaiWalaView` maps back.
- **Views:** they tint 3D renderers through `RendererTint` (a `MaterialPropertyBlock` `_BaseColor`) instead of `SpriteRenderer.color`. `CustomerSlotView` uses a 3D `Collider`.
- **Scene:**
  - Placeholder shapes in URP Lit materials (`Art/Placeholder/Materials/Block_*.mat`): box stove, fryer and counter crates, a cylinder kettle, and capsule-and-sphere people.
  - A directional sun with soft shadows.
  - The layout is set in screen terms (stall upper-middle, queue running down toward the thumb zone), while the blocks sit on the world grid so they read as iso diamonds.
  - World labels and bars face the camera. They are temporary until step 2 replaces them with rings and pips.
- **Tests:** `TapTargetResolverTests` rewritten for 3D raycasts, including a test that the nearest target wins. 300 EditMode and 7 PlayMode pass.

**Notes:** a temporary editor capture script (`Scripts/Editor/TempSceneCapture.cs`) renders the scene to PNG for layout checks during this pass. It is not for committing, and I'll delete it when the pass ends.

## UI and camera pass, step 2 of 5: world rings and pips (2026-12-20)
- Customers: patience ring (TimeRingView, world-space canvas, radial fill) above the head, green > 50%, orange to 25%, red + shaking "!" below (PatienceRingStyle, Inspector-tunable). "?" until the order is taken, then the drink icon (+ snack icon as a small badge). Ring freezes once the order is taken (patience stops draining). Name and order labels removed.
- Stove and fryer: orange brew ring with the recipe icon, hidden when empty.
- Kettle: CupPipsView, one pip per cup up to 6, above that a "cups/capacity" count; recipe icon when filled.
- RecipeDefinition.Icon (Sprite) added; placeholder coloured-circle icons in Art/Placeholder/Icons, a white Circle.png for ring parts. Swap for custom art later.
- ProgressBarView deleted (no users left).
- Tests: PatienceRingStyleTests, CupPipsViewTests; PlayMode kettle/stove asserts now read the pips and the ring. EditMode 308/308, PlayMode 7/7.

## UI and camera pass, step 3 of 5: glass HUD (2026-12-20)
- Hud restyled (Style C): glass coin pill + coin icon (top-left), reputation chip with star under it ("3.0"), glass day box top-centre ("DAY 1" + 12-hour "8:42 AM"), round cream pause button top-right (moved under Hud), saffron Upgrades disc bottom-left with arrow, label and red affordable-count badge. No day-progress bar (user choice).
- New Gameplay/Upgrades/AffordableUpgrades (+ IAffordableUpgrades) in AppServices: counts buyable + affordable equipment/staff offers, recounts on coins, purchases, staff and stage advance. HudPresenter shows it via HudView.SetAffordableUpgrades.
- ClockTime.To12Hour; HudView clock format "{0}:{1:00} {2}" with AM/PM text fields.
- Placeholder sprites: RoundedRect (9-slice), Coin, Star, ArrowUp.
- Tests: AffordableUpgradesTests, To12Hour cases, badge test; PlayMode HUD paths updated. EditMode 318/318, PlayMode 7/7.

## UI and camera pass, step 4 of 5: serve feedback (2026-12-20)
- Tip rule (gameplay change, user decision): a customer tips only if patience was >= RushConfig.TipMinPatience (0.5, i.e. ring still green) when the order was taken; patience freezes once the order is taken. IBrewRules.TipMinPatience; ServiceFlow.Serve pays price + tip only then. The UI ring threshold (PatienceRingStyle 0.5) is a separate value: keep them equal.
- ServeFeedbackView (screen space, pooled clones of inactive templates): tick over the served customer, "+price" with a coin and "+N tip" (only when a tip was paid) rising and fading, 3 coins flying in an arc to the coin pill. CoinsLanded raised once per serve when the first coin lands.
- ServeFeedbackPresenter: binds per rush (GamePresenter), light haptic on serve, HudPresenter.DeferCoins/ReleaseCoins hold the HUD count until the first coin lands, then HudView.BumpCoins scales the pill. Unbind/scene exit lands coins still in flight.
- RushView.FeedbackAnchor(customer) via CustomerSlotView.IsShowing/FeedbackAnchor (ring position).
- Art: Tick.png, TextOutline.mat (TMP outline material for pop-up text).
- Tests: ServiceFlowTests no-tip case, HudPresenterTests deferred coins. EditMode 320/320, PlayMode 7/7.
