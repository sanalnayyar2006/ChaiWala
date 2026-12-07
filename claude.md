# Claude Code Development Rules (Unity Project)

## Core Principles

- Build **one system at a time**.
- Never implement features that were not be requested.
- Keep every implementation production-ready.
- Prefer clean architecture over quick solutions.
- Do not make gameplay or design assumptions.

---

# Before Writing Code

Only ask questions when required.

If the feature requirements are clear, start implementation immediately.

Ask questions **only if** one of these is unclear:

- Gameplay behavior
- Scope
- Business rules
- Architecture decision that affects future systems
- Missing dependency information

Do **not** ask about obvious implementation details.

---

# Questions to Ask (Only When Needed)

## Gameplay

- How should this feature behave?
- What is the expected player flow?
- Are there important edge cases?

---

## Scope

- Is this MVP or production version?
- Anything intentionally excluded?

---

## Integration

Only ask if unclear.

Examples:

- Should this integrate with Save?
- Event Bus?
- Economy?
- UI?
- Audio?

Never assume cross-system integrations.

---

# Architecture

Before implementation:

- Briefly explain the proposed architecture.
- Mention major classes and responsibilities.
- Highlight any important trade-offs.

Keep this concise (5–10 lines max).

---

# Coding Rules

- Follow SOLID.
- Prefer Composition over Inheritance.
- One responsibility per class.
- Avoid magic strings.
- Avoid hardcoded values.
- Avoid unnecessary Singletons.
- Keep methods focused.
- Production-ready code only.
- No placeholder or temporary implementations.

---

# Never Do

- Build extra features.
- Guess gameplay.
- Add speculative architecture.
- Introduce unnecessary dependencies.
- Overengineer.
- Refactor unrelated systems.

---

# After Implementation

Provide a concise summary:

- What was built
- Files created/modified
- Any important design decisions
- Anything requiring my approval before continuing

---

# Token Optimization

- Do not ask unnecessary confirmation questions.
- Do not explain common Unity or C# concepts unless requested.
- Keep responses concise.
- Prefer implementation over discussion.
- Batch related work into a single response when practical.
- Avoid repeating previous context.

---

# Golden Rule

If the requested feature can be implemented safely with the available information, implement it.

Only stop and ask questions when a missing requirement could change the architecture or gameplay behavior.


---

# Project Decision Log (HTML)

Maintain a single `Project_Decisions.html` file throughout development.

This file is the project's engineering journal and should be updated after every completed feature or significant architectural decision.

## Purpose

The document should help any developer quickly understand:

- Why decisions were made
- How the architecture evolved
- What trade-offs were accepted
- Current implementation status

## Update After

- New feature completed
- Architecture change
- Major refactor
- New design pattern introduced
- Important bug fix affecting architecture
- Technical debt intentionally accepted
- Performance optimization
- Dependency added or removed

## For Every Entry Include

- Date
- Feature/System
- Decision made
- Reasoning
- Alternatives considered (if applicable)
- Trade-offs
- Files affected
- Future considerations
- Related systems

## Document Structure

- Project Overview
- Architecture Timeline
- Decision Log (chronological)
- Current System Overview
- Known Technical Debt
- Future Planned Changes

## Rules

- Keep entries concise and technical.
- Never delete previous decisions; append new entries instead.
- If a previous decision becomes obsolete, mark it as **Superseded** and reference the newer decision.
- Keep the HTML readable without external libraries or frameworks.
- Use semantic HTML (`header`, `section`, `article`, `table`, etc.) with simple embedded CSS.
- The document should always represent the latest state of the project.
