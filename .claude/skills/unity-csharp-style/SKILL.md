---
name: unity-csharp-style
description: The project's Unity C# style guide (based on Unity's Unity 6 C# style e-book), covering what .editorconfig cannot check, such as naming meaning, member order, Inspector fields, events, methods and comments. Use it whenever you write, edit, review or refactor any C# file in this repo (runtime scripts, MonoBehaviours, ScriptableObjects, editor code, tests), even if the user does not mention style, and whenever someone asks if code follows the style guide.
---

# Unity C# style

These rules come from Unity's e-book "Use a C# style guide for clean and scalable game code" (Unity 6 edition, 2025). `.editorconfig` at the repo root checks formatting, braces, spacing, `var`, expression bodies, access modifiers and identifier casing. The IDE or `dotnet format` fixes most of these. This skill covers the rules that a tool cannot check. When you write code, obey both. When you review code, report both (see "Reviews").

## Precedence

1. If `CLAUDE.md` and this skill conflict, `CLAUDE.md` wins.
2. Project choices win over the e-book:
   - Private and protected fields use `_camelCase` (not `m_`). Constants use `PascalCase` (not `k_`). Always write `private`.
   - Do not rename a serialized field only to fix style. Inspectors find fields by name, and `.asset` files store the name. A rename loses the data without a warning. If you must rename, add `[FormerlySerializedAs("oldName")]` and update each `FindProperty` and reflection lookup. Strings stored outside the code (`EditorPrefs` keys, `SessionState` keys) also keep their exact value, typos included.
3. Apply these rules to code that you write or change. Do not restyle other code in the same change unless asked.

## ASCII only

Code files (identifiers, strings, comments) use only ASCII characters. Replace `—` with `-`, `→` with `->`, `×` with `x` and `…` with `...`.

Exception: a string that the running application shows to the user (UI text, Inspector labels and tooltips, dialog and menu text) can use non-ASCII characters when the text needs them, for example `°`, `©` or accented letters. Log messages, exception messages, asset paths and keys stay ASCII.

## Naming meaning

`.editorconfig` checks the casing, but not the meaning:

- Variables, fields and properties are nouns: `movementSpeed`, not `getMovementSpeed`.
- Booleans ask a yes/no question with a verb prefix: `isDead`, `hasDamageMultiplier`, `canScroll`. Methods that return `bool` also do this: `IsGameOver()`, `HasStartedTurn()`.
- Methods start with a verb: `GetDirection`, `FindTarget`, `RaiseEvent`.
- Classes and structs are nouns. Interfaces are `I` plus an adjective where it reads well: `IKillable`, `IDamageable<T>`.
- Use full, searchable words. No abbreviations (`hp`, `mvmtSpeed`, `tName`, `Pref`). Single letters are fine for loop counters and math. Put the unit in the name if it is not clear: `elapsedTimeInDays`, `GetDistanceInMeters`.
- Compound words keep their capitals: `fieldRect`, not `fieldrect`.
- No repeated context: in class `Player`, use `Score`, not `PlayerScore`.
- No jokes or puns in names.
- Enums: singular noun (`WeaponType`), no prefix or suffix. `[Flags]` enums are plural (`AttackModes`).
- Namespaces: PascalCase, no underscores. Sub-namespaces can follow the folder structure.
- Constants are PascalCase (`MaxEntries`), not UPPER_CASE (`MAX_ENTRIES`). Visual Studio accepts UPPER_CASE as PascalCase, so check this yourself. Old UPPER_CASE constants exist in this repo; new constants use PascalCase.
- Use natural word order: `HorizontalAlignment`, not `AlignmentHorizontal`.

## Events

- Name C# events with a verb phrase: present participle for "before", past tense for "after": `OpeningDoor`, `DoorOpened`.
- Use `System.Action` / `Action<T>` delegates for events.
- The method that raises the event starts with `On`: `OnDoorOpened()` calls `DoorOpened?.Invoke()`.
- An observer's handler can be named `Subject_Event` (`GameEvents_DoorOpened`) or a plain verb (`TakeDamage`).
- Make a custom `EventArgs` type (class or read-only struct) only if the event must send custom data.
- In this library, the GameEvent assets (`XGameEvent`, `Raise()`) are the main event system. These rules are for plain C# `event` members.

## Fields and serialization

- One variable declaration per line.
- Do not set fields to their default value (`= 0`, `= null`, `= false`, `= default(T)`). The runtime does this already. Exceptions: UnityEvent fields use `= new()` on purpose (see `CLAUDE.md`), and non-default values such as `-1` or `100f` are fine. If a `[SerializeField]` field then gets warning CS0649 ("never assigned"), put the fields between `#pragma warning disable 0649` and `restore 0649`, as in `SceneVariable.cs`.
- Use `[SerializeField] private` instead of `public` fields for Inspector data, so other scripts cannot change it.
- Limit numeric Inspector values with `[Range(min, max)]`, or `[Min(value)]` if there is no maximum.
- Use `[Tooltip("...")]`, not a comment, to explain a serialized field. Designers see tooltips in the Inspector, but not comments.
- Put related Inspector data in a `[Serializable]` class or struct.
- Use properties for simple get/set. Use methods for logic or slow work.
- When the type is already written on the left (field, property initializer, local with an explicit type), use target-typed `new()`: `private readonly List<int> _items = new();`, not `new List<int>()`. Keep the type name where it is not written nearby, such as `return new Foo();` or a method argument. With `var`, the type stays on the right: `var items = new List<int>();`.

## Class layout

A fixed order helps the reader find members fast.

- Keep classes small, with one responsibility. Split a class that mixes data, input, logic and output.
- Put members in this order:
  1. Fields (constants, then static fields, then instance fields)
  2. Properties
  3. Events / delegates
  4. Constructors, including static constructors
  5. MonoBehaviour messages (`Awake`, `OnEnable`, `Start`, `Update`, `OnDisable`, `OnDestroy`, ...)
  6. Public methods (overrides such as `OnGUI` and `GetPropertyHeight` count as public)
  7. Private methods
  8. Nested types
- In each group, put high-level methods first and their helpers below them. Keep related methods together.
- A MonoBehaviour or ScriptableObject file has the same name as its class, and holds only that class.
- Do not use `#region` to hide a large class. Split the class.
- Put extension methods in a static class named for the extended type: `TransformExtensions`, `Vector3Extensions`.

## Methods

- A method does one action or answers one question, not both.
- Use few parameters. Remove parameters that the method does not use.
- Avoid many overloads. If you overload, give each overload a different parameter count.
- No hidden side effects. Use `out` / `ref` only when the method exists to return through them.
- No `bool` parameters that switch between two behaviours. Write two methods: `GetAngleInDegrees()` and `GetAngleInRadians()`.
- Do not repeat logic. Move shared logic into one method. Use existing constants, not copies of their values.

## Control flow

- Use a `switch` instead of a long `if` / `else if` chain when it reads better.
- Give each `switch` a `default` case, even if it handles all known values.
- Guard clauses go on one line, without braces, when all of these are true:
  - The `if` has no `else` (and is not an `else if`).
  - The condition fits on the `if` line.
  - The body is one of: `return;`, `return` with a literal (`true`, `false`, `null`, `default`, `0`, `-1`, `"text"`), `return` with a single variable or parameter name, `continue;` or `break;`.

  ```csharp
  if (x < 0) return;
  if (x < 0) return -1;
  if (item == null) continue;
  ```
- All other `if` bodies use braces on their own lines. This includes `throw`, method calls, member access (`return x.Count;`), any other expression, and every branch of an `if` / `else` chain. `.editorconfig` allows any one-line body (`when_multiline`), so check this rule yourself.
- Loops (`for`, `foreach`, `while`, `do`) always use braces.

## Comments

- Write the code first. Then add comments only where the code is not clear. If code needs a comment to be understood, first try to make the code clearer.
- Explain "why", not "what". Keep comments short, usually 1-2 lines.
- Use ASD-STE100 Simplified Technical English: short sentences, simple common words. Write like a caveman if needed.
- Do not hard-wrap comments to a fixed width. Start a new line only for a new sentence or point.
- A comment must make sense to any future reader. Do not mention the user's task, the request or the conversation.
- Do not add comments to code copied from elsewhere.
- Put comments on their own line, not at the end of a code line.
- Use `//` near the code it explains. Use `/// <summary>` on public API members only.
- One space after `//`. Start with a capital letter.
- No boxes or banners of `*` or other characters.
- Delete commented-out code. Source control keeps the history.
- No journals, change logs or bylines in comments.
- Keep `TODO` comments current. Delete a `TODO` that nobody will do.

## Dead code

Unused private members, unused parameters, unused `using` directives and `#if` checks that are always true (such as `UNITY_2018_3_OR_NEWER` on Unity 6) are clutter. In a cleanup or refactor you can delete them. In a review, report them. Search the whole repo first, and name each deletion in your summary, because it is more than a format change. Do not delete public or protected members this way: code outside the repo can use them.

## UI Toolkit (if UXML / USS is added)

- Name USS classes with BEM in kebab-case: `block-name__element-name--modifier-name`, for example `navbar-menu__shop-button--small`.
- Name by role and state, not by type or look: `button-quit`, not `button-red` or `my-button`.
- Add a prefix to classes of reusable elements, to prevent name clashes. Add classes with `AddToClassList()` in the element constructor.

## Reviews

When asked to review or check code style:

- Report all findings in one list: the rules in this skill and the `.editorconfig` rules (field prefixes, missing access modifiers, braces, casing). The reader may not have the IDE open. Also, the two kinds of issue are often linked: for example, a field without `_` makes a parameter hide it.
- Give each finding a line number, the rule it breaks, and the fix. Mark items that the IDE or `dotnet format` can fix with "(auto-fix)", so the reader knows they cost no effort.
- Name each string that must keep its value when the code around it is renamed: serialized field names, `FindProperty` / `FindPropertyRelative` arguments, `EditorPrefs` / `SessionState` keys.
- Group findings by theme (naming, layout, methods, comments, dead code), most important first.
