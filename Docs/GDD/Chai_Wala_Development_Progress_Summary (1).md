# Chai Wala --- Development Progress Summary

## Project Vision

Build **Chai Wala** as a production-quality commercial Unity 6.3 LTS
idle tycoon using clean architecture, SOLID, composition over
inheritance, data-driven design, and continuous refactoring.

## Development Philosophy

-   Build only systems that solve real problems.
-   Freeze responsibilities, not implementations.
-   Continuous refactoring:

```{=html}
<!-- -->
```
    Design → Implement → Test → Refine → Lock → Build Next System

## Project Setup (Completed)

-   Unity 6.3 LTS (URP 2D)
-   Android Build Support
-   Git + GitHub (SSH)
-   Force Text serialization
-   Linear Color Space
-   Company/Product configured
-   Folder structure created
-   Assembly Definitions:

```{=html}
<!-- -->
```
    Core
    ↑
    ├── Gameplay
    └── UI

## Current Folder Structure

``` text
Assets/
└── _Project/
    ├── Art/
    ├── Audio/
    ├── Prefabs/
    ├── Scenes/
    ├── Scripts/
    │   ├── Core/
    │   ├── Gameplay/
    │   └── UI/
    ├── ScriptableObjects/
    ├── Settings/
    └── Tests/
```

## Systems Built

### Bootstrap

-   MonoBehaviour entry point.
-   Starts application only.

### SceneLoader v1

-   Plain C# class.
-   Loads MainMenu.
-   Responsibility: scene transitions only.

Known technical debt: - `new SceneLoader()` -
`SceneManager.LoadScene("MainMenu")` (magic string)

### Application Initialization

Originally planned as `CompositionRoot`.

Decision: - Do **not** have both CompositionRoot and ApplicationRoot. -
Use a single application initialization layer.

A namespace/class naming collision occurred with `ApplicationRoot`, so
the class was renamed to **AppRoot**.

Current runtime flow:

``` text
Unity
│
▼
Bootstrapper
│
▼
AppRoot
│
▼
SceneLoader
│
▼
MainMenu
```

## SRP Responsibilities

### Bootstrapper

-   Unity lifecycle only.

### AppRoot

-   Creates long-lived services.
-   Wires dependencies.
-   Starts the application.

### SceneLoader

-   Loads scenes only.

## Frozen Core Framework

  System          Status
  --------------- ---------
  Bootstrap       ✅
  AppRoot         ✅
  SceneLoader     ✅
  Save Service    Planned
  Audio Service   Planned
  Input Service   Planned
  Event Bus       Planned
  Game State      Planned
  Logger          Planned
  Configuration   Planned

Implement only when required.

## Architectural Rules

1.  Core never depends on Gameplay.
2.  Core never depends on UI.
3.  Prefer plain C# classes.
4.  Use MonoBehaviour only for Unity lifecycle.
5.  Use ScriptableObjects for configuration/data.
6.  Avoid speculative architecture.
7.  Build production-ready systems incrementally.

## Current Codebase

``` text
Core/
├── Bootstrap/
│   └── Bootstrapper.cs
├── Application/
│   └── AppRoot.cs
└── SceneManagement/
    └── SceneLoader.cs
```

## Next Step

Build the **Main Menu**.

Target flow:

``` text
Bootstrap
    │
    ▼
AppRoot
    │
    ▼
Main Menu
```

## Living Document Policy

This document is the **single source of truth** for the project's
current architecture, implementation status, and engineering decisions.

After **every completed implementation**, update this document with:

-   What was built
-   Architectural decisions made
-   Responsibilities (SRP)
-   Trade-offs
-   Known technical debt
-   Refactors performed
-   Current runtime architecture
-   Next planned step

### Why

As the project grows, chat history and model context will eventually
reach their limits. Keeping this document continuously updated ensures
future conversations begin with an accurate understanding of the project
instead of relying on incomplete memory. This minimizes architectural
drift, repeated discussions, and inconsistent decisions.

**Rule:** Before starting any new implementation, review this document.
After finishing that implementation, immediately update it before moving
to the next system.
