# Work Package WP-0102 — Domain Foundation

- **Status:** Complete (pending Studio Director milestone acceptance)
- **Owner/role:** Technical Architect / Unity Engineer
- **Milestone:** 2 — Smallest Playable Puzzle
- **Objective:** Establish the deterministic, Unity-independent value types, validated level definition, state, commands/results, preview/restart transitions, and foundation tests.
- **In scope:** Plain-C# domain types; schema-v1 level validation; initial puzzle state; command rejection values; preview completion; restart; automated foundation tests.
- **Out of scope:** Accepted panel-flip resolution, content effects, win/loss rules, replay comparison (WP-0103); Unity views/input; assets; builds; publication.
- **Dependencies:** Smallest Playable Puzzle Specification v1.0; First Playable Architecture v0.1; ADR-0002.
- **Cost class:** No-cost (USD $0)
- **Approved purchase request:** None required
- **Files/areas allowed:** Domain and EditMode test assemblies; project-state records.
- **Acceptance criteria:**
  1. Domain assembly has no Unity dependency.
  2. Value types, puzzle vocabulary, commands, results, and immutable-observable state compile.
  3. Level validation rejects unsupported schema, malformed coverage, duplicates, invalid coordinates/content, and incorrect Key/Exit counts.
  4. Starting a puzzle creates 16 concealed panels, four flips, Preview status, and an ordered `PreviewStarted` event for the approved first-level shape.
  5. Completing preview enables input without changing flips and emits `PreviewCompleted`.
  6. Invalid-state and outside-board selections are rejected with the same state, no events, and no cost.
  7. Restart returns an equivalent logical initial state.
  8. Automated tests pass, or any environment limitation and substitute evidence are documented.
  9. No paid service, metered API, or external publication is used.

## Work record

- **Assumptions:**
  - WP-0103 owns all accepted flip/content/win/loss transitions; `PuzzleDomain.ValidateFlipRequest` intentionally throws `NotSupportedException` for an otherwise-valid accepted flip until WP-0103 lands.
  - Schema version 1 is the only supported runtime schema.
  - The approved first-level shape is a 4×4 board with exactly one Key, one Exit, and one ExtraFlip panel, four initial flips, and a 3-second preview.
  - Restart is defined as re-running `Start` on the same `LevelDefinition` instance; logical equivalence (not event-history identity) is the acceptance bar.
- **Files changed:**
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/BoardSize.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/PanelCoordinate.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/LevelIdentity.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/PuzzleTypes.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/LevelDefinition.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/PuzzleState.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/Commands.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/CommandResult.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/DomainEvents.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/PuzzleDomain.cs` (new)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Domain/FlipFlopFreddy.Domain.asmdef` (new; `noEngineReferences: true`, no references)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Tests/EditMode/DomainFoundationTests.cs` (new; NUnit constraint-model syntax after compatibility corrections)
  - `games/flip-flop-freddy/unity/FlipFlopFreddy/Assets/_Project/Tests/EditMode/FlipFlopFreddy.Domain.Tests.asmdef` (new)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0102-domain-foundation.md` (this record)
- **Verification results:**
  - All 8 Unity EditMode tests in `DomainFoundationTests` pass, manually verified by the Studio Director in the Unity Test Runner after NUnit compatibility corrections (constraint-model `Assert.That`, `Is.Zero`/`Is.SameAs`/`Is.Empty`/`Is.TypeOf<>`, `Assert.Throws<>`).
  - Acceptance criteria 1–9 reviewed against the code on 2026-08-20: domain assembly has no Unity dependency (`noEngineReferences: true`, empty `references`, no `UnityEngine` usings); level validation rejects unsupported schema, malformed coverage, duplicates, invalid coordinates/content, and wrong Key/Exit counts; start/preview-complete/reject/restart transitions behave as specified.
  - No automated test run was executed by this agent (Unity Editor required); the Studio Director's manual Test Runner verification is the substitute evidence per criterion 8.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Paid-model usage:** Authorized within the cumulative USD $10.00 MoonshotAI Kimi cap set by the Studio Director.
- **Direct monetary cost:** Unknown within the authorized $10 cap (exact usage display unavailable in this environment).
- **Paid API usage:** MoonshotAI Kimi only, within the authorized cap; no other paid service used.
- **Risks:**
  - Accepted-flip path throws `NotSupportedException` by design until WP-0103; any caller reaching it before then will fault. Mitigated by status/validation rejections covering all WP-0102-observable paths.
  - Test verification rests on manual Studio Director run; no CI gate exists yet.
- **Unresolved decisions:**
  - Whether restart should reset or preserve event history across sessions (currently resets to a fresh `PreviewStarted` sequence 0; deferred to WP-0103 replay work).
  - CI-based EditMode test execution remains unscheduled.
