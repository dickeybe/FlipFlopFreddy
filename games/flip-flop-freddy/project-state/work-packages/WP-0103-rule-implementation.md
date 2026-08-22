# Work Package WP-0103 — Rule Implementation

- **Status:** Accepted by Studio Director on 2026-08-20 (Unity EditMode verification: 24 passed, 0 failed)
- **Owner/role:** Technical Architect / Unity Engineer
- **Milestone:** 2 — Smallest Playable Puzzle
- **Objective:** Implement accepted panel-flip resolution, panel content effects, flip-cost handling, win/loss transitions, deterministic event ordering, and replay/determinism behavior in the plain-C# domain.
- **In scope:** Accepted `RequestPanelFlip` resolution; Empty/ExtraFlip/Key/Exit content effects; flip deduction and grant; HasKey and Exit lock/unlock; Won/Lost transitions; ordered sequenced domain events; restart equivalence; deterministic replay tests.
- **Out of scope:** Unity views/input (WP-0104); Freddy reactions (WP-0105); level JSON loading (WP-0104 Application responsibility); builds and publication; any paid service usage.
- **Dependencies:** Smallest Playable Puzzle Specification v1.0 (§5–§7, §10–§12, §13); First Playable Architecture v0.1 (§5–§6); ADR-0002 (deterministic domain boundary); WP-0102 domain foundation.
- **Cost class:** Authorized-paid (MoonshotAI Kimi within cumulative USD $10.00 cap; no other paid service)
- **Approved purchase request:** Studio Director cumulative USD $10.00 MoonshotAI Kimi authorization (chat, 2026-08-20)
- **Files/areas allowed:** `Assets/_Project/Domain`, `Assets/_Project/Tests/EditMode`, WP-0102 and WP-0103 project-state records.
- **Acceptance criteria:**
  1. A valid `RequestPanelFlip` deducts exactly one flip, reveals the panel, and emits `PanelFlipRequested` → `FlipSpent` → `PanelRevealed` in sequence order.
  2. Empty content applies no resource/objective effect; ExtraFlip grants exactly one flip after the base cost (net zero) via `FlipGranted`.
  3. Key sets `HasKey` and emits `KeyCollected`; a previously locked-revealed Exit emits `ExitUnlocked`; the puzzle may then be won.
  4. Exit revealed with `HasKey == false` emits `ExitFoundLocked` and stays revealed; Exit revealed with `HasKey == true` completes the puzzle.
  5. Win takes precedence over loss on the final flip; loss requires flips == 0 after effects with win false; terminal status is `Won` or `Lost` with no further accepted flips.
  6. Rejections (wrong status, outside board, already revealed, terminal state) return the same state with no events and no cost.
  7. Event sequence numbers are monotonic and contiguous across accepted commands; `ContentEffectApplied` is emitted for every accepted flip including empty content.
  8. Restart returns an equivalent logical initial state with a fresh `PreviewStarted` event.
  9. Replaying the same level and the same ordered valid selections produces identical ordered event sequences and identical final state.
  10. No Unity dependency is introduced into the domain assembly; all existing WP-0102 tests continue to pass.
  11. Automated tests pass, or any environment limitation and substitute manual-verification steps are documented.

## Work record

- **Assumptions:**
  - Restart produces a logically equivalent initial state with a fresh `PreviewStarted` sequence 0; event history is not preserved across a restart (matches spec §12 "resets every domain and presentation state").
  - `ExitFoundLocked` records stay-revealed semantics; re-selection of a revealed locked Exit is rejected as `PanelAlreadyRevealed` — the spec's "unlocks automatically after the Key is found" is handled on Key reveal, not on re-selection.
  - `Resolving` remains in the vocabulary but is not assigned during synchronous WP-0103 resolution; architecture §5 synchronous resolution means final state is `AwaitingInput`/`Won`/`Lost` immediately.
- **Files changed:**
  - `Assets/_Project/Domain/ResolutionEvents.cs` (new — 11 sequenced domain events per architecture §6)
  - `Assets/_Project/Domain/PuzzleDomain.cs` (replaced WP-0102 `NotSupportedException` with full flip resolution: validation, flip spend, reveal, content effects, win/loss precedence, terminal status)
  - `Assets/_Project/Domain/PuzzleState.cs` (added internal `With(...)` immutable transition, `ExitCoordinate` lookup, event-history concatenation)
  - `Assets/_Project/Domain/CommandResult.cs` (added `Accept(PuzzleState, IReadOnlyList<DomainEvent>)` overload)
  - `Assets/_Project/Tests/EditMode/DomainResolutionTests.cs` (new — 14 test methods producing 16 Unity test cases because `InvalidStatusRejectsFlipWithoutPenalty` carries three `TestCase` entries; covers valid flip deduction, ExtraFlip net-zero, key/exit flows both orders, final-flip win precedence and loss, wrong-status/outside-board/already-revealed rejections, restart equivalence, event-sequence monotonicity, deterministic replay with full payload and state comparison)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0102-domain-foundation.md` (cost-record correction only)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0103-rule-implementation.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log, Director-authorized scope extension)
- **Verification results:**
  - Language-server diagnostics: no errors in all 5 changed/new C# files.
  - Build execution: attempted `dotnet build` was cancelled by the Studio Director; no build/test run performed in this environment.
  - Logic review against spec §5–§7 and architecture §5–§6: event ordering, flip economy (deduct → grant), content effects, win-before-loss precedence, same-state rejections, monotonic sequences, restart equivalence, and replay determinism verified by reading.
  - **Unity verification completed 2026-08-20 by the Studio Director:** 8 WP-0102 + 16 WP-0103 = 24 passed, 0 failed.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Paid-model usage:** Authorized within the cumulative USD $10.00 MoonshotAI Kimi cap.
- **Direct monetary cost:** Unknown within the authorized $10 cap.
- **Paid API usage:** MoonshotAI Kimi only; no other paid service.
- **Risks:**
  - Verification was manual/local in the Unity Test Runner; there is not yet a CI test gate for EditMode tests.
  - Events emitted by flips are returned via both `CommandResult.Events` and appended to `PuzzleState.EventHistory`; presentation must use `CommandResult.Events` for per-command sequencing.
- **Unresolved decisions:**
  - Whether `Resolving` should appear in observable state during asynchronous presentation (currently synchronous-only, spec-compliant; revisit in WP-0104).