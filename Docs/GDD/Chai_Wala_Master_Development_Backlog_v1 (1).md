# Chai Wala - Master Development Backlog (v1.0)

> Living document. This backlog is intentionally lightweight so
> development can begin immediately. It will be expanded after each
> completed Epic.

## Development Principles

-   Build one complete, production-ready system at a time.
-   Update this backlog continuously as the project evolves.
-   Every Epic ends with a playable, stable build.
-   No temporary code.
-   Continuous refactoring within each feature before moving on.

------------------------------------------------------------------------

# Epic 00 --- Project Setup

## Goal

Create a production-ready Unity project.

### Tasks

-   Create Unity project
-   Configure Git repository
-   Create folder structure
-   Install required packages
-   Configure project settings
-   Create Assembly Definitions
-   Define coding standards
-   Define naming conventions
-   Create documentation folders

### Definition of Done

-   Project opens without errors
-   Git connected
-   Folder structure finalized
-   First commit completed

------------------------------------------------------------------------

# Epic 01 --- Core Framework

## Goal

Build the foundation all future systems depend on.

### Tasks

-   Bootstrap
-   Scene Manager
-   Event Bus
-   Save Manager
-   Audio Manager
-   Settings Manager
-   Time Manager
-   Input System
-   Debug Console

### Definition of Done

-   Bootstrap loads correctly
-   Scenes transition correctly
-   Save system functional
-   Event system operational
-   Settings persist
-   Audio routed through manager

------------------------------------------------------------------------

# Epic 02 --- Data Layer

## Goal

Make gameplay data-driven.

### Tasks

-   CustomerData
-   RecipeData
-   EquipmentData
-   UpgradeData
-   EmployeeData
-   StageData
-   EconomyData

### Definition of Done

-   Configurable using ScriptableObjects where appropriate
-   No unnecessary hardcoded gameplay values
-   New content can be added without modifying core systems

------------------------------------------------------------------------

# Epic 03 --- First Playable

## Goal

Deliver the first complete gameplay loop.

### Tasks

-   Customer spawning
-   Queue system
-   Order generation
-   Brewing
-   Serving
-   Coin rewards
-   Basic HUD
-   End-of-day summary

### Definition of Done

Player can: - Start game - Serve customers - Earn coins - Finish a day -
Save progress - Resume later

------------------------------------------------------------------------

# Epic 04 --- Progression

-   Upgrades
-   Reputation
-   Stall improvements
-   Recipe unlocks
-   First employee

------------------------------------------------------------------------

# Epic 05 --- Idle Gameplay

-   Idle income
-   Offline rewards
-   Daily login rewards
-   Return bonuses

------------------------------------------------------------------------

# Epic 06 --- Polish

-   Animations
-   VFX
-   Audio polish
-   UI polish
-   Tutorial
-   Performance optimization

------------------------------------------------------------------------

# Epic 07 --- Backend (Launch Scope)

-   Anonymous authentication
-   Cloud Save
-   Analytics
-   Crash Reporting
-   Remote Config

------------------------------------------------------------------------

# Epic 08 --- Monetization

-   Rewarded Ads
-   Remove Ads purchase
-   Restore purchases

------------------------------------------------------------------------

# Epic 09 --- Launch

-   QA testing
-   Bug fixing
-   Store assets
-   Privacy policy
-   Play Store release

------------------------------------------------------------------------

## Immediate Milestone

Create a simple playable build where the player can: 1. Open the game.
2. Receive one customer. 3. Brew one chai. 4. Serve it. 5. Earn coins.
6. Buy one upgrade. 7. Save and continue later.
