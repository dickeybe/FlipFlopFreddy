# Work Package WP-0105 — Freddy Placeholder Reactions

- **Status:** Accepted — Complete
- **Phase 1 Acceptance Date:** 2026-08-22
- **Acceptance Date:** 2026-08-22
- **Studio Director Approval:** Confirmed — all automated tests passing; successful manual verification of Freddy's placeholder reactions, input gating, restart cleanup, and playable-scene behavior
- **Owner/role:** Unity Engineer
- **Milestone:** 2 — Smallest Playable Puzzle
- **Objective:** Add Freddy's distinct placeholder reaction states driven by the real domain-event stream so every content type and outcome has a visible, distinguishable reaction, with configurable/accelerated timing, full input gating during reaction playback, and complete restart cleanup — without touching domain rules or production art.
- **Dependencies:**
  - Smallest Playable Puzzle Specification v1.0 (§4 turn flow, §8 Freddy presentation contract, §11 required domain events, §13 acceptance tests — including Unity/manual criterion 4: every content type has a distinct Freddy reaction; criterion 5: reactions cannot cause extra flips or duplicate effects; criterion 7: no gameplay rule changes when reaction speed is accelerated)
  - First Playable Architecture v0.1 (§8 Unity presentation: `FreddyView` maps domain events to temporary reaction clips/states; `ReactionSequencePlayer` plays events in order and reports presentation completion; §9 testing strategy: event-to-reaction mapping covers every initial content/event type, accelerated presentation yields the same final domain state)
  - ADR-0002 (deterministic domain boundary: Unity presents events asynchronously; Unity never determines logical outcome; presentation never mutates or reinterprets domain state)
  - Accepted WP-0104 (board/panel views, HUD, input gating, and the `PuzzlePresenter.EventPresented` hook that emits each actual `DomainEvent` with its sequence number)
- **Assumptions:**
  - This package is planning-complete before any code is written; implementation begins only after Studio Director approval.
  - Single-writer rule applies to Unity scenes/prefabs per AGENTS.md; no other package writes overlapping Unity assets concurrently.
  - All reactions are temporary placeholder visuals (primitive shapes, colors, scale/position tweens via plain coroutines, and Unity built-in UI). No purchased art, audio, tween libraries, or external assets.
  - `FreddyView` and `ReactionSequencePlayer` live in `FlipFlopFreddy.Unity`; Domain and Application assemblies remain Unity-independent.
  - Reaction timing is presentation configuration only; domain state never reads `Time`, coroutines, or animation state.
- **In scope:**
  - `FreddyView` MonoBehaviour with clear, distinguishable placeholder states:
    - Idle/ready (neutral pose)
    - Flip anticipation (brief wind-up before reveal resolution)
    - Empty reaction (mild shrug/droop — neutral/disappointed per spec §5)
    - ExtraFlip reaction (positive bounce/spin)
    - Key reaction (collect/display motion toward a placeholder key prop)
    - Locked-exit reaction (shake/rattle at the locked exit)
    - Exit-unlocked reaction (unlock flourish)
    - Win celebration (distinct celebratory loop until restart)
    - Loss reaction (distinct deflated pose until restart)
  - `ReactionSequencePlayer` that:
    - Receives each accepted command's ordered `DomainEvent` list directly from `PuzzlePresenter` (explicit hand-off, not event subscription)
    - Presents those actual events sequentially, mapping each event type to a `FreddyView` state, strictly in domain sequence order
    - Reports a completion signal when the full sequence has finished playing
    - Guarantees each event is presented exactly once — no double presentation and no duplicate Freddy reactions
  - Distinct reaction coverage for the full event set:
    - Content reactions: `PanelRevealed` with `Empty`, `ExtraFlip`, `Key`, or `Exit` content
    - Additional event reactions: `KeyCollected`, `ExitFoundLocked`, `ExitUnlocked`, `PuzzleWon`, `PuzzleLost`
    - Preview events: `PreviewStarted` and `PreviewCompleted` map explicitly to Idle/no-op states; they add no delay to the configured ≈3-second preview unless explicitly configured to do so
    - Remaining non-reaction events (`PanelFlipRequested`, `FlipSpent`, `ContentEffectApplied`, `FlipGranted`) map to anticipation/idle/no-op states explicitly — the mapping is total, never silently skipped
  - Configurable reaction timing:
    - Per-reaction duration settings exposed via a serializable settings object or `Configure(...)` API
    - Accelerated/immediate test path (zero-duration or skip mode) that produces identical event ordering and final view states, only faster
  - `PuzzlePresenter` integration (one authoritative sequencing path):
    - `PuzzlePresenter` explicitly hands each accepted command's ordered `DomainEvent` list to `ReactionSequencePlayer`
    - `ReactionSequencePlayer` presents those actual events sequentially and reports completion
    - `PuzzlePresenter` awaits that completion before enabling input, updating terminal presentation (terminal overlay), or accepting another command
    - `PuzzlePresenter.EventPresented` remains an observation-only hook, raised when each event is actually presented; it is not the mechanism used for completion gating and carries no passive asynchronous gating responsibility
    - Exactly one presentation path per event: no double presentation, no duplicate Freddy reactions
  - Terminal ordering (recorded decision):
    - The `PuzzleWon`/`PuzzleLost` Freddy reaction completes before the terminal overlay appears
    - Input remains disabled throughout the entire terminal sequence (reaction then overlay)
    - Tests verify this exact ordering
  - Restart behavior:
    - Restart cancels any active mid-reaction sequence (pending queues cleared, active coroutines stopped) before the fresh `PreviewStarted` event begins
    - Restart clears every Freddy/reaction state: `FreddyView` returned to Idle, terminal reaction loops ended, no stale placeholder props (e.g., displayed key) left visible
  - Nonblocking cleanup (re-deferred by default): the two deferred WP-0104 Unity warnings (`FindObjectOfType` deprecation warning, last-scene-close console warning) remain deferred; they may be cleaned only if the fixes are isolated, risk-free record/test-API changes that do not complicate reaction implementation or scene wiring
  - EditMode/PlayMode tests per the verification plan below
- **Out of scope:**
  - Domain rule changes, new content types, new events, or win/loss rule tweaks
  - Production art, animation assets, audio, purchased assets, or third-party tween/animation packages
  - Freddy board movement/occupancy decisions (deferred per spec §15 open question)
  - Build smoke tests (WP-0106)
  - Package version changes or additions
  - WP-0106 acceptance/playtest activities
  - Publication
- **Files/areas allowed:**
  - `Assets/_Project/Presentation/FreddyView.cs` (new)
  - `Assets/_Project/Presentation/ReactionSequencePlayer.cs` (new)
  - `Assets/_Project/Presentation/PuzzlePresenter.cs` (modification — explicit reaction hand-off, completion gating, and terminal ordering only; no change to domain command flow)
  - `Assets/_Project/Presentation/ReactionSettings.cs` or equivalent serializable timing configuration (new, if not folded into player/view)
  - `Assets/_Project/Presentation` placeholder Freddy GameObject/prefab additions (generated Freddy placeholder prefab and its serialized references)
  - `Assets/Scenes` (single authored scene — generated-scene references wiring `FreddyView` and `ReactionSequencePlayer`; single-writer rule applies)
  - `Assets/_Project/Editor/SceneBuilder.cs` (modification — wire `FreddyView` and `ReactionSequencePlayer` into the generated scene/prefab)
  - `Assets/_Project/Tests/EditMode/Unity/SceneBuilderValidationTests.cs` (modification — verify scene generation, save, and reload preserve all Freddy/player serialized references without altering existing board/HUD wiring)
  - `Assets/_Project/Tests/PlayMode` and `Assets/_Project/Tests/EditMode` (new tests exercising reaction mapping, ordered playback, gating, acceleration, terminal ordering, restart cleanup)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0105-freddy-placeholder-reactions.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
  - `FlipFlopFreddy.Domain`, `FlipFlopFreddy.Application`, and all asmdef files remain unchanged: no new Unity references, `noEngineReferences: true` preserved
- **Acceptance criteria:**
  1. `FreddyView` exposes distinct, visually distinguishable placeholder states for Idle, flip anticipation, Empty, ExtraFlip, Key, locked-exit, exit-unlocked, win, and loss.
  2. `ReactionSequencePlayer` receives each accepted command's ordered `DomainEvent` list directly from `PuzzlePresenter`, presents those actual events strictly in domain sequence order, and reports completion; each event is presented exactly once (no double presentation, no duplicate reactions).
  3. Every content type (Empty, ExtraFlip, Key, Exit) produces a distinct Freddy reaction (spec §13 manual criterion 4).
  4. `KeyCollected`, `ExitFoundLocked`, `ExitUnlocked`, `PuzzleWon`, and `PuzzleLost` each produce clear, distinct reactions beyond the base content reactions.
  5. Reaction durations are data-configurable, and an accelerated/immediate test path produces the same ordered reaction states and the same final domain and view state (spec §13 criterion 7).
  6. `PuzzlePresenter` awaits reaction-sequence completion before enabling input, showing terminal presentation, or accepting another command; no extra flips or duplicate effects can be triggered by reactions (spec §13 criterion 5). `EventPresented` remains observation-only and is not used for gating.
  7. `PreviewStarted`/`PreviewCompleted` map to explicit Idle/no-op states and do not extend the configured preview duration; restart cancels any active mid-reaction sequence before the fresh `PreviewStarted` event begins, leaving no queued reactions, no running coroutines, no stale props, and `FreddyView` back to Idle.
  8. Terminal ordering: the `PuzzleWon`/`PuzzleLost` Freddy reaction completes before the terminal overlay appears; input remains disabled throughout; a test verifies this ordering.
  9. Scene generation, save, and reload preserve all `FreddyView` and `ReactionSequencePlayer` serialized references and do not alter the existing board/HUD wiring (verified via `SceneBuilderValidationTests`).
  10. No presentation code mutates or reinterprets domain state; all reactions derive only from the actual event stream (ADR-0002).
  11. Placeholder visuals only — no purchased art, audio, or external assets added; no `Packages/manifest.json` changes.
  12. All 64 currently passing tests (47 EditMode + 17 PlayMode) continue to pass; new EditMode/PlayMode tests for event mapping, ordered playback, completion gating, accelerated equivalence, terminal ordering, restart cleanup, and scene-reference persistence pass.
  13. Assembly boundaries preserved: Domain and Application remain `noEngineReferences: true` with no `UnityEngine`/`Unity.InputSystem` references; asmdef files unchanged.
  14. No paid or metered service is used except MoonshotAI Kimi within the authorized cumulative $30 cap.
- **Verification plan:**
  - Language-server diagnostics on all new/modified C# files before any Unity run; verify Domain/Application asmdefs unchanged.
  - EditMode tests:
    - Event-to-reaction mapping is total: every `DomainEvent` type in the domain assembly has an explicit mapping (reflection-based coverage test so future events fail loudly)
    - Reaction settings validation (durations non-negative, acceleration factor bounds)
  - PlayMode tests:
    - Ordered playback: scripted domain-event sequences produce the exact ordered Freddy state transitions; each event presented exactly once (no double presentation)
    - Completion gating: `PuzzlePresenter` awaits `ReactionSequencePlayer` completion before input re-enables, terminal overlay shows, or another command is accepted; double activation still impossible; `EventPresented` fires observationally per presented event without driving gating
    - Accelerated equivalence: accelerated/immediate mode yields identical final domain state, identical ordered reaction states, and identical HUD/board state as normal timing
    - Terminal ordering: `PuzzleWon`/`PuzzleLost` reaction completes before the terminal overlay appears; input disabled throughout; test asserts the recorded ordering
    - Preview behavior: `PreviewStarted`/`PreviewCompleted` produce Idle/no-op reactions and do not extend the configured preview duration
    - Restart cleanup: mid-reaction restart cancels the active sequence before the fresh preview; post-terminal restart clears all state; no queued reactions, no running coroutines, no stale props, Idle restored
  - Scene validation (EditMode, `SceneBuilderValidationTests`):
    - Scene generation, save, close, and reload preserve all `FreddyView` and `ReactionSequencePlayer` serialized references
    - Existing board/HUD wiring (GameBootstrapper references, PanelView prefab configuration, HudView references, level TextAsset) is unaltered by the Freddy additions
  - Manual editor validation checklist:
    1. Preview plays with Freddy in Idle; input blocked.
    2. Flip an Empty panel: distinct neutral/disappointed reaction; exactly one flip deducted.
    3. Flip the ExtraFlip panel: distinct positive reaction; net-zero flip change.
    4. Flip the Key panel: collect/display reaction; key placeholder visibly held.
    5. Flip the Exit without the Key: locked reaction; exit stays revealed; no win.
    6. Collect Key after Exit revealed: unlock flourish, then win celebration completes before the terminal overlay appears; input disabled throughout.
    7. Reach zero flips without the objective: loss reaction completes before the terminal overlay appears; input disabled throughout.
    8. Restart from mid-reaction: active sequence cancels before the fresh preview; restart from terminal: all Freddy state cleared; fresh preview plays; no stale props.
    9. Enable accelerated timing (developer option): identical playthrough outcomes, faster.
    10. Confirm all 64 prior tests still pass plus new tests.
  - Warning posture: the two deferred WP-0104 warnings (`FindObjectOfType` deprecation, last-scene-close console warning) remain re-deferred by default; clean only if isolated and risk-free, with no change to reaction implementation or scene wiring.
  - Assembly-boundary verification: Domain/Application compile with `noEngineReferences: true`; only `FlipFlopFreddy.Unity` references Unity APIs.
- **Cost classification:** Authorized-paid — MoonshotAI Kimi within the cumulative USD $30.00 cap (raised from $15 on 2026-08-22; $15.00 allocated from the $20.00 OpenRouter account-credit purchase, $5.00 unallocated and not available to this project). No other paid or metered service may be used. Auto top-up remains disabled; no further credit purchase is authorized.
- **Approved purchase request:** Studio Director cumulative USD $10.00 MoonshotAI Kimi authorization (chat, 2026-08-20), raised to cumulative USD $15.00 on 2026-08-21, raised to cumulative USD $30.00 on 2026-08-22.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Risks:**
  - Reaction sequencing could accidentally couple to `WaitForSeconds` timing in ways that break accelerated equivalence — mitigated by driving all sequencing from reaction-completion signals, with timing only inside `FreddyView`/player delay steps.
  - Mid-reaction restart could leak coroutines or queued events — mitigated by explicit cancellation before the fresh `PreviewStarted` and dedicated restart-cleanup tests.
  - Overlap between presenter's event-presentation delay (0.3 s) and reaction durations could double-wait — mitigated by one authoritative sequencing path: presenter hands the event list to the player and awaits its completion as the sole input re-enable condition.
  - Scene wiring additions could regress the verified generated scene — mitigated by `SceneBuilderValidationTests` proving Freddy/player references persist across save/reload without altering board/HUD wiring.
- **Unresolved decisions:**
  - Exact placeholder visual forms (primitive shapes vs. UI sprites) — default: primitives/UGUI already in the project.
  - Whether Freddy occupies/moves across the board (spec §15 open question) — default: stationary Freddy adjacent to the board; no board occupancy.
  - Whether the two WP-0104 warnings are cleaned here — default: re-deferred; clean only if isolated and risk-free.

## Work record

### Phase 1 — reaction foundation (implemented and Unity-verified 2026-08-22; 91 passed, 0 failed)

- **Scope delivered:**
  - `ReactionSettings` — configurable per-reaction durations with `ImmediateMode` test path (all durations zero; order and states unchanged); `Validate()` guards non-negative durations.
  - `ReactionMap` — total, explicit DomainEvent-to-`FreddyReaction` mapping: preview events map to Idle/no-op; `PanelFlipRequested` to anticipation; `FlipSpent`/`FlipGranted` to Idle; `PanelRevealed`/`ContentEffectApplied` to distinct per-content reactions; `KeyCollected`/`ExitFoundLocked`/`ExitUnlocked`/`PuzzleWon`/`PuzzleLost` to distinct reactions; unknown event types throw so future events are never silently skipped.
  - `FreddyView` — placeholder states with distinct color/label/scale per reaction, key placeholder prop visible only during Key reaction, `ResetToIdle()` clearing all reaction state and props. UGUI primitives only; no external assets.
  - `ReactionSequencePlayer` — ordered playback of actual `DomainEvent` lists, exactly-once presentation per event, `ReactionPresented`/`SequenceCompleted` signals, `Cancel()` stopping active sequences without completion signal, re-`Play` cancelling the previous sequence (no double presentation).
- **Files changed (Phase 1):**
  - `Assets/_Project/Presentation/ReactionSettings.cs` (new; corrected — public constructor accepting all durations plus immediate flag with per-argument negative validation; `[SerializeField]` fields retained)
  - `Assets/_Project/Presentation/ReactionMap.cs` (new; corrected — `ContentEffectApplied` maps to Idle/no-op so Freddy reacts once per reveal)
  - `Assets/_Project/Presentation/FreddyView.cs` (new)
  - `Assets/_Project/Presentation/ReactionSequencePlayer.cs` (new; corrected — `[SerializeField]` on `freddyView`/`settings`; deliberate initial frame yield so zero-duration sequences never complete synchronously before `activeSequence` assignment)
  - `Assets/_Project/Tests/EditMode/Unity/ReactionMapTests.cs` (new — 16 tests: mapping per event/content type, `ContentEffectApplied`→Idle for all contents, distinctness, null/unknown failure, reflection-based total coverage, settings validation, immediate-mode zero durations, custom constructor values, per-argument negative rejection, Default/ImmediateMode validity)
  - `Assets/_Project/Tests/PlayMode/ReactionSequencePlayerTests.cs` (new — 11 tests: ordered exactly-once playback, completion reporting, accelerated equivalence with isolated player instances, immediate-mode bounded-frame lifecycle, cancellation without completion, re-Play no-double-presentation, terminal last-state, reset cleanup, visual distinctness, unconfigured guards)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0105-freddy-placeholder-reactions.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Explicitly not changed (Phase 1 boundary):** Domain, Application, all asmdef files, `PuzzlePresenter`, `SceneBuilder`, prefabs, and scenes are untouched. No presenter integration, no scene wiring, no terminal-ordering wiring yet — that is Phase 2.
- **Verification results (Phase 1):**
  - Language-server diagnostics: no errors in all 6 new C# files (post-correction).
  - **Unity verification completed 2026-08-22 by the Studio Director:** EditMode 63 passed, 0 failed (47 existing + 16 new); PlayMode 28 passed, 0 failed (17 existing + 11 new); combined 91 passed, 0 failed. Reaction foundation verified; all 64 prior tests continue to pass.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Paid-model usage:** MoonshotAI Kimi within the cumulative USD $30.00 cap; auto top-up disabled; no further credit purchase authorized; no other paid service used.
- **Risks:**
  - None outstanding for Phase 1; Unity verification passed 91/91.
- **Unresolved decisions:**
  - None new; Phase 2 integration decisions (presenter hand-off shape, scene wiring) remain as recorded above.

### Phase 2 — integration (implemented 2026-08-22; Unity tests not yet run)

- **Assumptions (Phase 2):**
  - `PuzzlePresenter.Configure` signature change is internal to the Unity assembly; all call sites (GameBootstrapper, SceneBuilder-wired scene, PlayMode tests) updated together.
  - `ReactionSettings` constructed inside `Configure` from the `reactionDelay` scalar keeps the presenter/test-facing API minimal while the player remains the single authoritative sequencer.
  - Immediate `Idle` (0-duration) reactions for preview events add no frames beyond the configured preview duration; `PreviewRoutine` still `WaitForSeconds(previewSeconds)` before handing `PreviewCompleted` to the player.
  - Mid-reaction restart: `Restart` (via HUD callback) calls `RestartPuzzle`, which cancels the player, clears `isPresenting`, and starts exactly one fresh session; event subscriptions are attached once in `Configure`/`OnDestroy`, never per session.
- **Files changed (Phase 2):**
  - `Assets/_Project/Presentation/PuzzlePresenter.cs` (rewritten integration — single authoritative sequencing path: hand each ordered event list to `ReactionSequencePlayer`; `ReactionPresented` synchronously applies board presentation and raises `EventPresented` exactly once; `SequenceCompleted` drives HUD updates, terminal overlay (after terminal reaction), and input re-enable; old independent per-event delay path removed; input disabled before playback through completion; restart cancels active sequence, synchronously calls `FreddyView.ResetToIdle()` before the fresh session, clears presentation/input state, and starts the new preview)
  - `Assets/_Project/Presentation/GameBootstrapper.cs` (two new serialized fields `freddyView`/`reactionPlayer`; passes them to `Configure` — minimal necessary change)
  - `Assets/_Project/Editor/SceneBuilder.cs` (creates Freddy placeholder UGUI — body image, label, hidden key prop — plus `FreddyView` and `ReactionSequencePlayer` GameObjects; wires eight serialized references on GameBootstrapper; existing board/HUD/level/panel-prefab wiring preserved)
  - `Assets/_Project/Tests/EditMode/Unity/SceneBuilderValidationTests.cs` (extended — FreddyView/ReactionSequencePlayer existence, eight GameBootstrapper references survive save/reload, FreddyView configured + Idle + hidden key prop, player freddyView serialized reference persists; board/HUD/level/prefab assertions unchanged)
  - `Assets/_Project/Tests/PlayMode/BoardIntegrationTests.cs` (SetUp creates FreddyView/ReactionSequencePlayer; all 17 existing tests updated to new `Configure` signature and preserved; 7 new Phase 2 tests: handoff exactly-once presentation, completion gating, terminal ordering (reaction before overlay; input disabled throughout; deterministic bounded wait; overlay observed via `EventPresented` not a late `SequenceCompleted` subscriber), double-activation blocked during reaction, preview no-op mappings preserving ≈3s timing, mid-reaction restart with Freddy in non-Idle/visible-key-prop state asserting synchronous Idle reset + hidden key prop before any frame yield, old-sequence cancellation proven via exact type/count/sequence assertions on the two appended fresh-session events (PreviewStarted at fresh-session sequence 0, PreviewCompleted at sequence 1 — domain sequence numbers restart per session, so no cross-session sequence comparison; `IsPlaying` not asserted immediately post-restart since the fresh preview sequence legitimately starts), restart without duplicate subscriptions; accelerated `reactionDelay` used throughout)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0105-freddy-placeholder-reactions.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Explicitly not changed (Phase 2 boundary):** Domain, Application, all asmdef files, `Packages/manifest.json`, game rules, panel prefab structure, and external assets are untouched. The two WP-0104 warnings (`FindObjectOfType` deprecation, last-scene-close) remain re-deferred. WP-0106 not begun.
- **Verification results (Phase 2):**
  - Language-server diagnostics: no errors in all modified C# files.
  - **Unity verification completed 2026-08-22 by the Studio Director:** all automated tests passed (EditMode and PlayMode, including the corrected terminal-ordering, restart-cleanup, and PreviewCompleted-concealment fixes). Manual verification passed: Freddy's placeholder reactions distinct per content/outcome, input gating through reaction completion, restart cleanup (synchronous Idle reset, hidden key prop, cancelled sequence, no duplicate/stale events), and playable-scene behavior with generated Freddy wiring.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Paid-model usage:** MoonshotAI Kimi within the cumulative USD $30.00 cap; auto top-up disabled; no further credit purchase authorized; no other paid service used.
- **Risks:**
  - None outstanding; Unity verification and manual playthrough passed.
- **Unresolved decisions:**
  - None new.
