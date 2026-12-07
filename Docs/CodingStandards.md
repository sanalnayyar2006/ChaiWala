# ChaiWala (codeword): Coding Standards

## Assemblies and dependencies

| Assembly | Namespace root | May reference |
|---|---|---|
| `ChaiWala.Core` | `ChaiWala.Core` | Unity packages only |
| `ChaiWala.Gameplay` | `ChaiWala.Gameplay` | Core |
| `ChaiWala.UI` | `ChaiWala.UI` | Core, Gameplay |
| `ChaiWala.Tests.*` | `ChaiWala.Tests.*` | Everything |

Core never references Gameplay or UI. Gameplay never references UI.

## Namespaces

Namespace = assembly root + folder path. For example, `Scripts/Core/Save/SaveService.cs` uses `ChaiWala.Core.Save`.

## Naming

| Element | Style | Example |
|---|---|---|
| Class, struct, enum, method, property, event | PascalCase | `CustomerQueue`, `OnOrderServed` |
| Interface | `I` + PascalCase | `ISaveService` |
| Private field | `_camelCase` | `_queue` |
| Serialized private field | `[SerializeField] private` + `_camelCase` | `_brewDuration` |
| Local, parameter | camelCase | `orderCount` |
| Constant, static readonly | PascalCase | `MaxQueueSize` |
| ScriptableObject data class | `*Data` / `*Config` | `RecipeData` |
| ScriptableObject asset | `<Type>_<Name>` | `Recipe_CuttingChai` |
| Prefab | PascalCase | `Customer.prefab` |
| Scene | PascalCase | `Bootstrap.unity` |

One public type per file. The file name matches the type name.

## Rules

- Prefer plain C# classes. Use MonoBehaviour only for Unity lifecycle or scene presence.
- Put configuration and content in ScriptableObjects. Gameplay values are not hardcoded.
- No public fields. Expose a read-only property or `[SerializeField] private`.
- No magic strings. Keep scene names, keys and IDs in typed constants or data assets.
- Don't use `FindObjectOfType` or `GameObject.Find` at runtime. Inject dependencies instead.
- Avoid singletons unless one is justified in `Project_Decisions.html`.
- Avoid per-frame allocations in `Update`, such as LINQ, boxing, string concatenation or `new`.
- Remove event subscriptions symmetrically (`OnEnable`/`OnDisable`, or `Dispose`).
- Use `var` only when the type is obvious from the right-hand side.
- Use braces on every `if`/`for`/`while`.

## Folder rules

- Project content lives under `Assets/_Project/`. Third-party assets stay outside it.
- Art and audio are only placeholder blocks until final assets arrive. Reference visuals through prefabs or data so they can be swapped without code changes.
- Editor-only code goes in an `Editor/` folder with its own Editor-only asmdef.

## Git

- Commit only a shippable state. Commit messages are imperative and present tense, e.g. `Add save service`.
- Never commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, builds, keystores or service config files (see `.gitignore`).

## Running tests

Run `Tools/run-tests.sh` from the project root. It runs both the EditMode and PlayMode suites, prints a summary, and exits with 0 if everything passed.

- **Unity open on this project:** the editor's test bridge (`Scripts/Editor/Testing/`) refreshes assets, recompiles and runs the tests in place, so there's no need to close Unity. Save open scenes and stay out of Play Mode first; otherwise the run reports `busy`.
- **Unity closed:** the script runs the same tests in batch mode.

Results and logs are written to `Logs/TestBridge/`, which git ignores. You can also run tests by hand from **Window → General → Test Runner**.
