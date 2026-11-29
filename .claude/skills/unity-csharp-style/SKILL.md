---
name: unity-csharp-style
description: The project's Unity C# style guide (based on Unity's Unity 6 C# style e-book), covering what .editorconfig cannot check, such as naming meaning, member order, Inspector fields, events, methods and comments. Use it whenever you write, edit, review or refactor any C# file in this repo (runtime scripts, MonoBehaviours, ScriptableObjects, editor code, tests), even if the user does not mention style, and whenever someone asks if code follows the style guide.
---

# Unity C# style

These rules come from Unity's e-book "Use a C# style guide for clean and scalable game code" (Unity 6 edition, 2025). `.editorconfig` at the repo root already checks formatting, braces, spacing, `var`, expression bodies, access modifiers and identifier casing, and the IDE or `dotnet format` can fix most of those automatically. This skill covers the rules a tool cannot check. When you write code, follow both. When you review code, report both (see "Reviews").

## Precedence

1. `CLAUDE.md` wins over this skill. Its comment rules, its "no unicode" rule and its "do not hard-wrap lines" rule apply as written.
2. Project choices win over the e-book:
   - Private and protected fields use `_camelCase` (not `m_`). Constants use `PascalCase` (not `k_`). Write `private` explicitly.
   - Never rename a serialized field only to fix style. Inspectors find fields by name, and `.asset` files store the name, so a rename silently loses data. If a rename is truly needed, add `[FormerlySerializedAs("oldName")]` and update every `FindProperty` / reflection lookup. The same goes for any string that is stored outside the code, such as `EditorPrefs` keys or `SessionState` keys: keep the exact value, typos included.
3. Apply these rules to code you write or change. Do not restyle untouched code in the same change unless asked.

## Naming meaning

The casing is checked by `.editorconfig`. The meaning is not:

- Variables, fields and properties are nouns: `movementSpeed`, not `getMovementSpeed`.
- Booleans ask a yes/no question with a verb prefix: `isDead`, `hasDamageMultiplier`, `canScroll`. Methods that return `bool` do the same: `IsGameOver()`, `HasStartedTurn()`.
- Methods start with a verb: `GetDirection`, `FindTarget`, `RaiseEvent`.
- Classes and structs are nouns or noun phrases. Interfaces are `I` plus an adjective where it reads well: `IKillable`, `IDamageable<T>`.
- Use full, searchable words. No abbreviations (`hp`, `mvmtSpeed`, `tName`, `Pref`), except single letters for loop counters and math. Put the unit in the name when it is not obvious: `elapsedTimeInDays`, `GetDistanceInMeters`.
- Compound words keep their capitals: `fieldRect`, not `fieldrect`.
- No redundant names: in class `Player`, use `Score`, not `PlayerScore`.
- No jokes or puns in names.
- Enums: singular noun (`WeaponType`), no prefix or suffix. `[Flags]` enums are plural (`AttackModes`).
- Namespaces: PascalCase, no underscores. Sub-namespaces with `.` may follow the folder structure.
- Constants are PascalCase (`MaxEntries`), not UPPER_CASE (`MAX_ENTRIES`). Visual Studio's naming check accepts UPPER_CASE as PascalCase, so check this by hand. Existing UPPER_CASE constants in this repo are older code; use PascalCase for new ones.
- Prefer readable word order: `HorizontalAlignment`, not `AlignmentHorizontal`.
- No special or unicode characters in identifiers.

## Events

- Name C# events with a verb phrase. Use the present participle for "before" and the past tense for "after": `OpeningDoor`, `DoorOpened`.
- Prefer `System.Action` / `Action<T>` delegates for events.
- The method in the subject that raises the event starts with `On`: `OnDoorOpened()` calls `DoorOpened?.Invoke()`.
- An observer's handler may be named `Subject_Event`, for example `GameEvents_DoorOpened`. A plain verb name such as `TakeDamage` is also fine.
- Create a custom `EventArgs` type (class or read-only struct) only when the event must pass custom data.
- In this library, the ScriptableObject GameEvent assets (`XGameEvent`, `Raise()`) are the main event system. These rules apply to plain C# `event` members.

## Fields and serialization

- One variable declaration per line.
- Do not initialize fields to their default value (`= 0`, `= null`, `= false`, `= default(T)`). It is noise, because the runtime does it already. Exceptions: in this repo UnityEvent fields are created with `= new()` on purpose (see `CLAUDE.md`), and non-default values such as `-1` or `100f` are fine. If a `[SerializeField]` field then gets warning CS0649 ("never assigned"), wrap the fields in `#pragma warning disable 0649` / `restore 0649`, as `SceneVariable.cs` does.
- Prefer `[SerializeField] private` over `public` fields for Inspector data, so other scripts cannot overwrite it.
- Limit numeric Inspector values with `[Range(min, max)]`, or `[Min(value)]` when there is no natural maximum.
- Use `[Tooltip("...")]` instead of a comment to explain a serialized field. Designers see the tooltip in the Inspector; they never see the comment.
- Group related Inspector data in a `[Serializable]` class or struct.
- Use properties for simple get/set, methods for logic or costly work.

## Class layout

A fixed order lets a reader find any member without searching.

- Keep classes small with one responsibility. Split a class that mixes data, input, logic and output.
- Order members in this sequence:
  1. Fields (constants first, then static fields, then instance fields)
  2. Properties
  3. Events / delegates
  4. Constructors, including static constructors
  5. MonoBehaviour messages (`Awake`, `OnEnable`, `Start`, `Update`, `OnDisable`, `OnDestroy`, ...)
  6. Public methods (overrides such as `OnGUI` and `GetPropertyHeight` count as public)
  7. Private methods
  8. Nested types
- Inside each group, put high-level methods first and the helpers they call below them ("newspaper" order). Keep related methods next to each other.
- A file that holds a MonoBehaviour (or ScriptableObject) has the same name as that class, and holds only one of them.
- Do not use `#region` to hide size. Split the class instead.
- Put extension methods in a static class named after the extended type: `TransformExtensions`, `Vector3Extensions`.

## Methods

- One method does one action or answers one question, not both.
- Keep the parameter count low, and remove parameters the method does not use.
- Avoid many overloads. If you overload, give each overload a different parameter count.
- No hidden side effects. Use `out` / `ref` only when returning through them is the method's purpose.
- No `bool` flag parameters that switch between two behaviours. Write two methods: `GetAngleInDegrees()` and `GetAngleInRadians()`.
- Do not repeat logic (DRY). Extract shared logic into one method. Use the constants that exist instead of repeating their literal values.

## Control flow

- Replace a long `if` / `else if` chain with a `switch` when it reads better.
- Give every `switch` a `default` case, even if all known values are handled.

## Comments

These add to the comment rules in `CLAUDE.md`:

- Explain "why", not "what". If code needs a comment to be understood, first try to make the code clearer.
- Put comments on their own line, not at the end of a code line.
- Use `//` near the code it explains. Use `/// <summary>` on public API members, not on private ones.
- One space after `//`. Start with a capital letter.
- No boxes or banners of `*` or other characters around comments.
- Delete commented-out code. Source control keeps the history.
- No journals, change logs or bylines in comments.
- Keep `TODO` comments current. Delete a `TODO` that nobody will do.

## Dead code

Unused private members, unused parameters, unused `using` directives and `#if` checks that are always true (such as `UNITY_2018_3_OR_NEWER` on Unity 6) are clutter. During a cleanup or refactor you may delete them, and in a review report them. Check with a repo-wide search first, and name each deletion in your summary, because it is more than a format change. Never delete public or protected members this way: code outside the repo can use them.

## UI Toolkit (if UXML / USS is added)

- Name USS classes with BEM in kebab-case: `block-name__element-name--modifier-name`, for example `navbar-menu__shop-button--small`.
- Name by role and state, not by type or look: `button-quit`, not `button-red` or `my-button`.
- Prefix classes of reusable elements to avoid clashes. Add classes with `AddToClassList()` in the element constructor.

## Reviews

When asked to review or check code style:

- Report every finding in one list, both the rules in this skill and the rules `.editorconfig` covers (field prefixes, missing access modifiers, braces, casing). The reader may not have the IDE open, and the two kinds of issue are often linked: for example, a field without `_` is what makes a parameter shadow it.
- Give each finding a line number, the rule it breaks, and the fix. Mark items the IDE or `dotnet format` can fix automatically with "(auto-fix)", so the reader knows which ones cost no effort.
- Call out any string that must keep its value when the code around it is renamed: serialized field names, `FindProperty` / `FindPropertyRelative` arguments, `EditorPrefs` / `SessionState` keys.
- Group findings by theme (naming, layout, methods, comments, dead code) with the most important first.
