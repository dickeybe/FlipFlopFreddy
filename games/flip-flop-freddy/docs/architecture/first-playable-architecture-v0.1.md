# First Playable Architecture

**Version:** 0.1  
**Status:** Proposed implementation baseline  
**Date:** 2026-08-20  
**Governing design:** Smallest Playable Puzzle Specification v1.0

## 1. Objective

Define the smallest technical architecture that supports a deterministic, tested 4×4 puzzle in Windows and WebGL builds while preserving a clean path to later mechanics. This architecture deliberately excludes premature framework work, Steam integration, procedural generation, and production assets.

## 2. Solution boundaries

```text
FlipFlopFreddy.Domain
  Immutable value types, game state, commands, rules, events
  No Unity references, filesystem, clock, network, animation, or platform APIs

FlipFlopFreddy.Application
  Session orchestration, command sequencing, level loading contract, replay capture
  Depends on Domain only

FlipFlopFreddy.Unity
  MonoBehaviours, input, board view, UI, animation/audio adapters, composition root
  Depends on Application and Domain

FlipFlopFreddy.Domain.Tests
  Fast deterministic unit and replay tests

FlipFlopFreddy.Unity.Tests
  Edit Mode and focused Play Mode integration tests
```

The Unity project will live under `games/flip-flop-freddy/unity/FlipFlopFreddy`. Plain-C# domain source remains inside the Unity project as assembly-definition-controlled code so Unity can compile it, while its tests prove that it has no Unity dependency.

## 3. Domain vocabulary

### Value types

- `PanelCoordinate(X, Y)` — zero-based immutable coordinate
- `BoardSize(Width, Height)` — validates positive dimensions
- `FlipCount` — nonnegative integer value
- `LevelId` and `LevelVersion`

### Enumerations

- `PanelContent`: Empty, ExtraFlip, Key, Exit
- `PanelVisibility`: Concealed, Revealed
- `PuzzleStatus`: Preview, AwaitingInput, Resolving, Won, Lost

### Aggregate state

`PuzzleState` owns:

- level identity and board dimensions;
- immutable/authored panel contents;
- revealed-coordinate set;
- remaining flips;
- key possession;
- puzzle status;
- monotonically increasing turn/event sequence.

No presentation object may mutate domain state directly.

## 4. Commands and results

Initial commands:

- `StartPuzzle(level)`
- `CompletePreview()`
- `RequestPanelFlip(coordinate)`
- `RestartPuzzle()`

Each accepted command returns a `CommandResult` containing:

- the next `PuzzleState`;
- ordered domain events;
- rejection information when a command is invalid.

Expected invalid input—outside the board, already revealed, or wrong status—is represented as a rejected/no-change result, not an exception. Invalid level data and broken invariants are errors and may throw during development.

## 5. Deterministic resolution order

For `RequestPanelFlip`:

1. Validate status, coordinate, visibility, and remaining flips.
2. Emit `PanelFlipRequested`.
3. Deduct one flip and emit `FlipSpent`.
4. Reveal the panel and emit `PanelRevealed`.
5. Apply content effect and emit its events.
6. Evaluate win.
7. If not won, evaluate loss.
8. Otherwise return to AwaitingInput.

The entire logical resolution happens synchronously without waiting for Unity animation. Unity presents the returned event list sequentially and disables input until presentation completes. This prevents frame timing from changing rules.

## 6. Event payload contract

Events are immutable records and include a sequence number. Minimum payloads:

- `PreviewStarted(LevelId)`
- `PreviewCompleted()`
- `PanelFlipRequested(PanelCoordinate)`
- `FlipSpent(Previous, Current)`
- `PanelRevealed(PanelCoordinate, PanelContent)`
- `ContentEffectApplied(PanelCoordinate, PanelContent)`
- `FlipGranted(Previous, Current, Amount)`
- `KeyCollected(PanelCoordinate)`
- `ExitFoundLocked(PanelCoordinate)`
- `ExitUnlocked(PanelCoordinate)`
- `PuzzleWon(RemainingFlips)`
- `PuzzleLost()`

Presentation may derive visual cues from these events but may not reinterpret their logical meaning.

## 7. Level data

The first level uses a versioned JSON document imported as a Unity text asset. Required fields:

```json
{
  "schemaVersion": 1,
  "levelId": "first-flip-001",
  "levelVersion": 1,
  "width": 4,
  "height": 4,
  "initialFlips": 4,
  "previewSeconds": 3.0,
  "panels": []
}
```

`panels` contains exactly 16 coordinate/content entries. Validation rejects duplicate/missing/out-of-range coordinates, unknown content, negative flips, incorrect panel count, or failure to contain exactly one Key and one Exit. Solvability validation for the preview-memory tutorial is an authored-data test rather than runtime search.

## 8. Unity presentation

### Composition

- `GameBootstrapper` constructs adapters and starts the session.
- `PuzzlePresenter` submits commands and presents returned events.
- `BoardView` creates/binds 16 `PanelView` instances.
- `PanelView` owns clickable/tappable visuals and flip animation only.
- `FreddyView` maps domain events to temporary reaction clips/states.
- `HudView` shows objective, flips, and terminal overlay.
- `ReactionSequencePlayer` plays events in order and reports presentation completion.

### Input

Use Unity's Input System package only if already available in the selected editor/project template without adding a paid dependency. One pointer interaction abstraction must support mouse and touch. Input is gated by presenter state and cannot call the domain while an event sequence is playing.

### Timing

Preview and reaction durations are presentation configuration. Tests can replace delays with immediate completion. Domain state never reads `Time`, coroutines, or animation state.

## 9. Testing strategy

### Domain tests

- All acceptance cases from the approved design specification
- Event order and payloads
- No-change rejection behavior
- Level validation
- Deterministic replay comparison
- Invariants after every accepted command

### Unity tests

- Level JSON loads into valid domain data
- Board binds all 16 coordinates once
- Pointer interaction sends one command
- Input gating prevents double activation
- Event-to-reaction mapping covers every initial content/event type
- Accelerated presentation yields the same final domain state

### Build smoke tests

- Windows development build launches and completes/restarts the level
- WebGL development build loads in a local HTTP server and completes/restarts the level
- Build metadata identifies Git commit, Unity version, target, and timestamp

## 10. Error handling and diagnostics

- Domain rejections are inspectable values.
- Invariant violations fail loudly in development/test builds.
- Unity logs include level ID/version and event sequence without secrets or personal data.
- A development-only event-history panel or export may be added if it remains out of production builds.
- No telemetry or network logging is included.

## 11. Dependency policy

- Unity packages must be pinned in `Packages/manifest.json` and reviewed.
- No third-party runtime package is required for the first slice.
- Test framework packages supplied through Unity are permitted.
- Steamworks, analytics, ads, cloud saves, external DI containers, tween libraries, and custom payment code are excluded.

## 12. Implementation work packages

1. **WP-0101 — Unity shell:** create Unity 6000.0.42f1 project, assembly definitions, folders, and empty Windows/WebGL build checks.
2. **WP-0102 — Domain foundation:** value types, level validation, state, commands, results, and initial tests.
3. **WP-0103 — Rule implementation:** content effects, win/loss, event ordering, restart, and replay tests.
4. **WP-0104 — Unity board integration:** board/panel views, input gating, HUD, and event presentation.
5. **WP-0105 — Freddy placeholder reactions:** distinct temporary states with configurable/accelerated timing.
6. **WP-0106 — Build and acceptance:** Windows/WebGL development builds, smoke tests, known-issues report, and Director playtest.

Only one implementation work package may write overlapping Unity assets at a time.

## 13. Implementation gate

Before WP-0101 begins:

- approve this architecture or record changes;
- confirm Unity 6000.0.42f1 as project standard;
- verify Unity license activation;
- preserve the USD $0 automatic-spending rule;
- leave OpenRouter optional rather than blocking.

