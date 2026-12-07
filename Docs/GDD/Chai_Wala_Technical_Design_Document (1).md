# Chai Wala - Technical Design Document (TDD)

> Living document. Update whenever an architectural decision changes.

# 1. Vision

Build a production-quality, scalable Unity game using free-tier tools
initially while keeping every external dependency replaceable.

# 2. Engineering Principles

-   Continuous Refactoring
-   No Temporary Code
-   Production-Ready Systems
-   Data-Driven Design
-   Composition over Inheritance
-   SOLID Principles
-   Performance First
-   Mobile First
-   Documentation First

# 3. Tech Stack

-   Unity 6 LTS
-   C#
-   Git + GitHub
-   Markdown documentation
-   Firebase/Supabase (free tier, replaceable)
-   Firebase Analytics & Crashlytics
-   AdMob (launch phase)
-   Unity IAP

# 4. High-Level Architecture

Presentation - UI - Animation - VFX

Gameplay - Customers - Recipes - Queue - Economy - Reputation - Staff

Core - Save - Audio - Events - State Machine - Scene Management

Infrastructure - Backend - Analytics - Authentication - Cloud Save

# 5. Folder Structure

Assets/ Docs/ Art/ Audio/ Prefabs/ Scenes/ ScriptableObjects/ Scripts/
UI/ Addressables/

# 6. Production Phases

0.  Pre-production
1.  Foundation
2.  Core Framework
3.  Data Layer
4.  Economy
5.  Gameplay Systems
6.  Progression
7.  UI/UX
8.  Save & Persistence
9.  Backend
10. Live Operations
11. Monetization
12. Polish
13. Testing
14. Publishing

# 7. Definition of Done

Every system must include: - Architecture - Implementation - Testing -
Continuous Refactoring - Performance Review - Documentation - Stable API

# 8. Workflow

Design -\> Architecture -\> Implement -\> Test -\> Refine -\> Optimize
-\> Document -\> Merge

# 9. Rules

-   No Temporary Code
-   No Placeholder Architecture
-   One Responsibility Per System
-   Single Source of Truth
-   Optimize While Building
-   Build -\> Validate -\> Refine -\> Lock -\> Extend
-   Every commit should remain shippable.

# 10. Living Documents

-   Game Design Document
-   Technical Design Document
-   Production Bible
-   Live Operations Bible
