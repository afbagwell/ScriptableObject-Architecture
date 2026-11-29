# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A Unity project that hosts the **ScriptableObject-Architecture** library: Variables, Game Events, Listeners, References and Collections built on ScriptableObject assets (based on Ryan Hipple's Unite 2017 talk). The library itself is the UPM package rooted at `Assets/SO Architecture/` (`package.json`, name `com.danieleverland.scriptableobjectarchitecture`). Users install it from the `release/stable` branch, OpenUPM, or the Asset Store. Everything else in the repo is the host project (Unity 6000.0.68f1).

`package.json` still declares `"unity": "2019.2"`, but the code now uses `UnityEngine.Pool.ListPool` (Unity 2021.1+).

## Commands

There is no command-line build. Code compiles inside the Unity Editor, driven with the Unity CLI through the project's `com.unity.pipeline` package. The Editor must be open on this project (`unity open .`, then `unity status --until-ready`).

```bash
unity recompile --project-path .                                  # compile; reports C# errors
unity command test run --mode editor \
  --filter ScriptableObject-Architecture.Tests.Editor --filter-type Assembly --async-tests true
unity command test run --mode editor --filter CodeCreatedObjectsTests --async-tests true   # one class or test name
unity command test status --detail failures                       # poll until "status":"completed"
```

All tests are EditMode tests in `Assets/SO Architecture/Tests/Editor/`. Some still enter and exit Play mode with `[UnityTest]`.

Runtime code must also compile for players, without `UNITY_EDITOR`. The Editor doesn't check this. Keep editor-only code (`UnityEditor`, `SessionState`, `SOArchitecturePreferences`) inside `#if UNITY_EDITOR`.

## Assemblies

- `ScriptableObject-Architecture` (runtime, package root). `AssemblyInfo.cs` gives the Editor assembly access to its `internal` members (`InternalsVisibleTo`).
- `ScriptableObject-Architecture.Editor` (`Editor/`, Editor platform only): inspectors, property drawers, the code generator.
- `ScriptableObject-Architecture.Tests.Editor` (`Tests/Editor/`, define constraint `UNITY_INCLUDE_TESTS`).

## Architecture

**Variables are events.** The class chain is `SOArchitectureBaseObject` (ScriptableObject) → `GameEventBase` → `BaseVariable` → `BaseVariable<T>` → `BaseVariable<T, TEvent>` → concrete `IntVariable` and so on. Setting a value raises the variable as a GameEvent only when the value changed. Listeners, `AddListener(Action)` and the variable's own serialized `UnityEvent` all fire from that raise.

**Events.** `GameEventBase` keeps untyped listener and action lists. `GameEventBase<T>` adds typed lists, and `Raise(T)` calls all four. `InvokeAll` iterates a pooled snapshot, so a callback may add or remove listeners during a raise.

**Listeners** are MonoBehaviours (`BaseGameEventListener<TEvent, TResponse>` and `<TType, TEvent, TResponse>`). They register with their event in `OnEnable`, unregister in `OnDisable`, and invoke a serialized UnityEvent "response". `DebuggableGameEventListener` draws gizmos and records stack traces.

**References** (`BaseReference<TBase, TVariable>`) hold either a constant or a Variable. The non-generic `BaseReference` exists only so one property drawer (`BaseReferenceDrawer`) can target every reference type.

**Collections** (`BaseCollection` → `Collection<T>`) are serialized lists. They raise no events.

**One type spans up to six files.** A type `X` has `XVariable` (its `XEvent : UnityEvent<X>` is declared in the same file), `XGameEvent`, `XUnityEvent` (in `Events/Responses/`, used by listeners), `XGameEventListener`, `XReference` and `XCollection`. The code generator (`Window > SO Code Generation`) writes them from the templates in `Editor/Code Generation/Templates/`. It writes to the folder set in the `SOArchitecture_Settings` asset, which it creates under `Assets/` if none exists. Keep the templates in sync when changing a base class's generic signature.

**Play-mode restore (Editor only).** `SOArchitectureBaseObject` snapshots an asset's serialized state into `SessionState` with `EditorJsonUtility` when Play starts, and restores it on exit. It uses SessionState because the domain reload on entering Play mode wipes non-serialized fields. Subclasses opt in by calling `StartPlayModeRestore()` / `StopPlayModeRestore()` from `OnEnable` / `OnDisable`, and override `OnPlayModeStateRestored()` to resync non-serialized state. `BaseVariable` uses that hook for `_oldValue`.

**Debug features** (stack traces on raise, listener gizmos) are toggled in Preferences > SOArchitecture. `SOArchitecturePreferences` caches the values, and stack traces are capped at `StackTraceEntry.MAX_ENTRIES`.

## Code style

- In code files, avoid emdash `—`, unicode arrow `→` or any unicode characters: `×`, `…` ; use ASCII equivalents instead: `-`, `->`, `x`, `...`
- Do NOT split a line into multiple lines mid-sentence, do NOT try to force the line to fit a fixed number of characters
- `.cs` files should use 4-space indentation and LF line endings (`.editorconfig`), and should not start with a UTF-8 BOM. Convert any files that don't conform to this as you work on them.
- Code comments:
    - Keep them concise (usually 1-2 lines), only where the code is not self-explanatory
    - Write code first, then add comments only where needed
    - Do not hard-wrap to a fixed column width
    - Use ASD-STE100 Simplified Technical English, simple wordings (write like cavemen if needed)
    - Do not add comments to code copied from elsewhere
    - Do not reference the user's task or conversation; comments must make sense to any future reader
    - Note: Remind yourself of this point regularly, as it often gets lost between context compactions


## Things that bite

- Inspectors and drawers find fields by their private names through `SerializedObject` and reflection: `_value`, `_event`, `_response`, `_debugValue`, `_constantValue`, `_list`, and others. Renaming a serialized field breaks those lookups and the data in existing `.asset` files.
- Unity fills serialized fields only when it loads an object. Anything made with `CreateInstance` or `AddComponent` keeps its field initializers. That is why the UnityEvent fields `_event` / `_response` are created with `= new()` in their declaration (the `new()` constraint on `TEvent` / `TResponse` allows this). In tests, set private fields with `SerializedObject` plus `ApplyModifiedPropertiesWithoutUndo` (see `TestVariables.CreateInt`).
- Read-only blocks only game-code writes. `OnValidate` and the default-value reset still apply through the private `ApplyValue`.
- The Test Framework re-runs `[SetUp]` after the domain reload in a `[UnityTest]` that enters Play mode. Play-mode tests keep their SetUp idempotent and store original state in `SessionState`.

