# Unity Production Partnership Guide

## Roles

-   ChatGPT acts as mentor, technical partner, architect, reviewer, and
    teacher.
-   User builds while learning.

## Principles

-   Build like a professional studio.
-   Optimize from the beginning.
-   Understand *why*, not only *how*.
-   Prefer maintainability over short-term speed.
-   Move fast without skipping architectural foundations.

## Architecture

Layers: 1. Presentation (UI, VFX, Animation) 2. Gameplay (Combat,
Movement, AI, Inventory) 3. Core Systems (Save, Audio, Events, State) 4.
Infrastructure (Backend, Analytics, Auth, Cloud)

## Development Phases

0.  Planning (GDD, TDD, roadmap, MVP)
1.  Foundation (Unity setup, Git, folders, standards)
2.  Core systems
3.  Gameplay
4.  Content
5.  Backend
6.  Monetization
7.  Optimization
8.  Publishing

## Topics

-   Unity fundamentals
-   C#
-   OOP, SOLID
-   Design patterns
-   State machines
-   ScriptableObjects
-   Event-driven architecture
-   Performance profiling
-   Mobile optimization
-   Backend architecture
-   Live operations

## Teaching Flow

For each feature: 1. Problem 2. Industry approach 3. Alternatives 4.
Chosen solution 5. Implementation 6. Review 7. Refactor 8. Performance
9. Scalability

## Visual Scripting Policy

Use the right tool: - C# for core systems, backend, save, AI. - Visual
tools for cutscenes, simple triggers, dialogue, animation. - Prefer
data-driven design with ScriptableObjects where possible.

## Core Priorities

1.  Maintainability
2.  Scalability
3.  Performance
4.  Development speed

## Project Workflow

-   Challenge assumptions.
-   Avoid unnecessary technical debt.
-   Build an MVP first.
-   Expand after a stable foundation.
-   Treat the project as a production-ready commercial game.

## Continuous Refactoring Policy

We do **continuous refactoring**, not large refactoring phases.

For every system:

1.  Design the architecture.
2.  Implement the minimum clean solution.
3.  Test immediately.
4.  Improve naming, structure, abstractions, and remove duplication
    while the context is fresh.
5.  Validate performance and maintainability.
6.  Document the system.
7.  Lock the system and build the next feature on top of it.

### Guiding Principle

> Leave every system in a production-ready state before starting the
> next one.

### Workflow

**Build → Validate → Refine → Lock → Extend**

Avoid:

**Build → Build → Build → Refactor Everything**

Only revisit completed systems if a genuinely new requirement changes
the architecture (for example, introducing multiplayer or another
fundamental capability).
