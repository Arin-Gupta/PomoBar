# PomoBar vision

This document records PomoBar's long-term objectives. It is a direction for future work, not a commitment to implement every feature or a reason to expand the current milestone. [ROADMAP.md](ROADMAP.md) remains the step-by-step delivery plan for Objective 1.

## Objective 1 — Current priority: standalone Windows progress bar

Build a lightweight standalone Windows progress bar that:

- Reads Pomotroid's timer state through WebSockets.
- Reserves desktop space using the Windows AppBar API, so maximized windows leave room for the bar.
- Supports appearance customisation and matches Pomotroid themes.
- Can launch alongside Pomotroid.

This must be a fully functional independent product without requiring Anki or any other future integration. “Standalone” means PomoBar is its own application; Pomotroid still supplies the timer state.

Appearance settings, theme matching, and launching alongside Pomotroid belong to this objective, but do not expand the current milestone. Plan their implementation in small steps after the core behavior is reliable.

## Objective 2 — Future: study tasks and session records

Allow users to assign tasks to study sessions, categorise them by subject, and keep persistent local study session logs. Persistent means the records remain available after closing and reopening PomoBar.

## Objective 3 — Future: optional AnkiConnect integration

Offer an optional connection to Anki through AnkiConnect, allowing users to select decks, track review activity during Pomodoro sessions, and produce session summaries. PomoBar must remain usable without Anki or AnkiConnect.

## Objective 4 — Future: combined historical records

Read Pomotroid's historical SQLite session data and combine it with PomoBar's own task records and Anki review statistics when available. SQLite is a database stored in a local file. Access to Pomotroid's database must be read-only: PomoBar must never insert, update, or delete its data.

## Objective 5 — Future: planning and study insights

Explore study dashboards, workload predictions, daily planning, optional dual progress bars, and personalised study analytics based on available records. These remain future objectives; their detailed design and feasibility will be considered when that work is in scope.

## Architectural principles

- **Local-first:** keep core functionality and study records on the user's computer.
- **Privacy-conscious:** minimise collected data and make any data access clear to the user.
- **Lightweight:** keep resource use, dependencies, and complexity proportionate to the feature.
- **Modular integrations:** keep optional connections separate enough that the core progress bar works without them. Introduce that separation as real features need it.
- **Pomotroid is the timer source of truth:** reflect its session timing and state rather than creating a competing timer.
- **Never write directly to Pomotroid's database:** historical database access is strictly read-only.
- **Anki always remains optional:** no core feature may require it.
- **Avoid premature abstraction and overengineering:** add structure to solve current needs, not speculative future ones.

## Scope boundaries

Deliver Objective 1 before expanding into subsequent objectives. This vision does not authorise new application functionality, expand the current milestone, or justify restructuring working code solely for speculative future features. Never modify Pomotroid itself.
