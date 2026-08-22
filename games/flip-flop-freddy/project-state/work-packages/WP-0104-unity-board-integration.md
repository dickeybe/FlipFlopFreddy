# Work Package WP-0104 — Unity Board Integration

- **Status:** Accepted — Complete
- **Acceptance Date:** 2026-08-22
- **Studio Director Approval:** Confirmed
- **Verification (retained):** 47 EditMode passed, 17 PlayMode passed, successful manual playthrough
- **Deferred nonblocking cleanup:** two Unity warnings (`FindObjectOfType` deprecation warning, last-scene-close console warning)
- **Owner/role:** Unity Engineer
- **Milestone:** 2 — Smallest Playable Puzzle
- **Objective:** Wire the deterministic domain to Unity board/panel views, pointer input gating, HUD display, and sequential event presentation so the puzzle is playable in the editor scene.
- **Dependencies:**
  - Smallest Playable Puzzle Specification v1.0 (§4 preview, §5 turn rules, §8 interface requirements, §9 manual validation,
    §13 acceptance tests)
  - First Playable Architecture v0.1 (§8 Unity presentation, §9 testing strategy)
  - ADR-0001 (Unity 6000.5.9f1; Windows + WebGL targets)
  - ADR-0002 (Unity presents events asynchronously; Unity never determines logical outcome)
  - WP-0101 (Unity shell, assembly definitions, folder structure)
  - WP-0102/WP-0103 (accepted domain foundation and rules)
- **Assumptions:**
  - Unity scene, UI, view components, prefabs, and the authored level TextAsset are created/modified only within this package; single-writer rule applies to Unity assets per AGENTS.md.
  - Freddy placeholder reactions are WP-0105 scope; this package provides event-to-view hooks only.
  - The first level is a versioned JSON document imported as a Unity TextAsset per architecture §7.
  - `Packages/manifest.json` already contains `com.unity.inputsystem 1.20.0`; this package uses it behind one pointer abstraction without adding or changing package versions.
  - `FlipFlopFreddy.Application` owns the Unity-independent level-loading contract and DTO→`LevelDefinition` mapping; `FlipFlopFreddy.Unity` owns TextAsset access, Unity JSON APIs, and Input System.
- **In scope:**
  - `GameBootstrapper` composition root
  - `PuzzlePresenter` command sequencing and event presentation
  - `BoardView` binding 16 `PanelView` instances
  - `PanelView` clickable/tappable visuals and reveal flip placeholder
  - `HudView` objective text, flip counter, terminal overlay with Restart
  - Ordered event presentation completion gate
  - Application-side level document contract (DTO) and Unity-independent mapping to `LevelDefinition` under `Assets/_Project/Application`
  - Unity TextAsset/JSON adapter under `Assets/_Project/Presentation` (compiled into `FlipFlopFreddy.Unity`) reading a TextAsset, producing the Application DTO, and obtaining a validated `LevelDefinition`
  - One authored level JSON TextAsset (approved first-flip-001 shape)
  - Input System package used behind one mouse/touch pointer abstraction (`FlipFlopFreddy.Unity.asmdef` only)
  - Input gating (disabled during preview, event presentation, and terminal states)
  - EditMode/PlayMode tests for binding, input gating, and presentation completion
  - Preview timing (≈3 s) via configurable presenter setting; accelerated test path
- **Out of scope:**
  - Freddy reactions (WP-0105)
  - Windows/WebGL build smoke tests (WP-0106)
  - New production art, audio, externally acquired assets
  - Unrelated editor/player/project settings changes
  - Domain rule changes, new content types, win/loss rule tweaks
  - Package version changes or additions
  - Publication
- **Files/areas allowed:**
  - `Assets/_Project/Application` (level document DTO, contract interface, DTO→`LevelDefinition` mapping — e.g. `LevelDocument.cs`, `ILevelLoader.cs`, `LevelDefinitionFactory.cs`)
  - `Assets/_Project/Presentation` (Unity views and TextAsset/JSON adapter — e.g. `TextAssetLevelSource.cs`)
  - `Assets/_Project/Presentation/Levels/first-flip-001.json` + `.meta` (authored level TextAsset)
  - `Assets/_Project/Tests/PlayMode` and `Assets/_Project/Tests/EditMode` when exercising Unity components or Application loader
  - `Assets/Scenes` (single authored scene)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0104-unity-board-integration.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
  - `Unity.InputSystem` may be referenced only by `FlipFlopFreddy.Unity.asmdef`; `FlipFlopFreddy.Application.asmdef` remains `noEngineReferences: true` and must not reference UnityEngine or Unity.InputSystem.
- **Acceptance criteria:**
  1. JSON loader accepts valid schema-v1 level documents into a `LevelDefinition` identical to the approved first-level shape.
  2. JSON loader rejects malformed JSON, wrong schema version, duplicate/missing/out-of-range coordinates, unknown content, negative flips, incorrect panel count, and incorrect Key/Exit counts.
  3. Bootstrap loads the authored TextAsset and presents the initial `PreviewStarted` event for exactly one session.
  4. Exactly 16 `PanelView` instances bind to the 16 board coordinates.
  5. All 16 contents are visible during the ≈3-second preview and become concealed when preview completes.
  6. Input remains blocked throughout preview and event presentation; a pointer selection issues exactly one `RequestPanelFlip` command and double activation is prevented.
  7. HUD shows `Find the Key, then reveal the Exit.` and the current flip count at all times.
  8. Events are presented in domain sequence order; input re-enables only after presentation completes.
  9. Won/Lost terminal states block further input and offer Restart via overlay; restart resets views without stale revealed panels.
  10. All 24 existing domain EditMode tests continue to pass; new JSON loader, EditMode, and PlayMode tests pass.
  11. No paid or metered service is used except MoonshotAI Kimi within the authorized cumulative $30 cap (raised from $15 on 2026-08-22).
  12. Domain and Application assemblies remain Unity-independent: both compile with `noEngineReferences: true` and no `UnityEngine`/`Unity.InputSystem` references; the Application loader contract/mapping runs without Unity types.
- **Verification plan:**
  - Language-server diagnostics before Unity run; verify `FlipFlopFreddy.Application.asmdef` unchanged (still `noEngineReferences: true`, Domain-only references).
  - Unity Test Runner: new loader/Application EditMode tests (valid acceptance + rejection cases), PlayMode tests (16-panel binding, preview/concealment, input gating, ordered presentation, terminal blocking, restart reset), and regression of the 24 domain cases.
  - Assembly-boundary verification: only `FlipFlopFreddy.Unity.asmdef` references `Unity.InputSystem`; Application loader runs without Unity types.
  - Manual playthrough checklist in the editor scene covering preview timing, single activation, HUD accuracy, ExtraFlip/Key/Exit flows, win, loss, and restart.
  - Input System integrations exercised behind the pointer abstraction; accelerated presenter setting used for automated tests.
- **Cost classification:** Authorized-paid — MoonshotAI Kimi within the cumulative USD $30.00 cap (raised from $15 on 2026-08-22). No other paid or metered service may be used. Auto top-up remains disabled. On 2026-08-22, the Studio Director manually purchased $20.00 in additional OpenRouter account credits after the prior balance was exhausted; $15.00 of that purchase is allocated to Flip-Flop Freddy (raising the cumulative Kimi cap to $30.00) and the remaining $5.00 is unallocated and not available to this project. No further credit purchase is authorized. Paid Kimi work may resume only within the cumulative $30 cap.
- **Approved purchase request:** Studio Director cumulative USD $10.00 MoonshotAI Kimi authorization (chat, 2026-08-20), raised to cumulative USD $15.00 on 2026-08-21, raised to cumulative USD $30.00 on 2026-08-22 via a $15.00 allocation from the $20.00 OpenRouter credit purchase ($5.00 unallocated). Auto top-up remains disabled; no further credit purchase authorized.
- **Risks:**
  - Unity asset collisions if multiple writers edit scenes/prefabs concurrently — mitigated by single-writer rule and serialized prefabs/scene checked in stages.
  - Event presentation timing bugs could violate domain latency assumptions — mitigated by presentation never altering logical outcomes (ADR-0002).
  - PlayMode test complexity — mitigated by accelerated presenter settings and focused binding/gating assertions.
- **Unresolved decisions:**
  - Whether Freddy view hooks ship with placeholder panels here or wait for WP-0105 (default: hooks only, no reactions).

## Work record

- **Assumptions (Phase 1, corrected):**
  - Level document DTO uses public fields (not auto-properties) with camelCase names matching the JSON, compatible with Unity's `JsonUtility.FromJson<T>()`.
  - Validation is centralized in the Domain `LevelDefinition` constructor; the factory adds null guards for `panels` and individual panel entries.
  - `ILevelLoader` exposes the composition-facing `Load()` operation; the Unity adapter implements it.
  - A separate Unity EditMode test assembly (`FlipFlopFreddy.Unity.EditMode.Tests`) under `Tests/EditMode/Unity/` holds adapter end-to-end tests because the existing `FlipFlopFreddy.Domain.Tests` assembly has `noEngineReferences: true`.
  - OpenRouter spending baseline: USD $5.93 used / USD $9.07 remaining (pre-correction; cumulative Kimi cap USD $15.00; no auto top-up or credit purchases; further usage unknown until dashboard check).
- **Files changed (Phase 1, corrected):**
  - `Assets/_Project/Application/LevelDocument.cs` (corrected — public fields, camelCase names)
  - `Assets/_Project/Application/ILevelLoader.cs` (corrected — `Load()` signature)
  - `Assets/_Project/Application/LevelDefinitionFactory.cs` (corrected — null guards, field names)
  - `Assets/_Project/Presentation/TextAssetLevelSource.cs` (corrected — removed unused `Load(document)` overload)
  - `Assets/_Project/Presentation/Levels/first-flip-001.json` (unchanged)
  - `Assets/_Project/Tests/EditMode/LevelLoadingTests.cs` (corrected — field names, added null-guard tests)
  - `Assets/_Project/Tests/EditMode/Unity/FlipFlopFreddy.Unity.EditMode.Tests.asmdef` (new — Unity test assembly, renamed to avoid duplicate with PlayMode assembly)
  - `Assets/_Project/Tests/EditMode/Unity/TextAssetLevelSourceTests.cs` (new — 8 adapter end-to-end tests including authored-asset verification)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0104-unity-board-integration.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Verification results (Phase 1, corrected):**
  - Language-server diagnostics: no errors in all 6 C# files.
  - Assembly boundaries verified: Domain unchanged; Application remains `noEngineReferences: true` with Domain-only references; Unity adapter holds all UnityEngine/JsonUtility references; no package changes.
  - **Unity verification completed 2026-08-21 by the Studio Director:** 24 existing domain cases + 13 factory cases + 8 adapter/asset cases = 45 passed, 0 failed. The `[Serializable]` correction was verified.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Paid-model usage:** MoonshotAI Kimi within cumulative authorization ($5.93 used / $9.07 remaining pre-correction; cumulative cap USD $30.00 as of 2026-08-22; auto top-up remains disabled).
- **Account funding purchased:** $20.00 (general OpenRouter account credits, 2026-08-22); $15.00 allocated to Flip-Flop Freddy raising the cumulative Kimi cap to $30.00; $5.00 unallocated and not available to this project; no further credit purchase authorized.
- **Project-attributable usage cost:** Unknown pending activity review.
- **Paid API usage:** MoonshotAI Kimi only; no other paid service.
- **Risks:**
  - `JsonUtility.FromJson` requires exact field-name matching; camelCase DTO fields now match the JSON.
  - Phase 2 (views/presenter) still pending; Phase 1 provides data only.
- **Unresolved decisions:**
  - Whether Freddy view hooks ship with placeholder panels in Phase 2 or wait for WP-0105.

## Phase 2 work record (final static correction)

- **Assumptions (Phase 2, final static correction):**
  - `PuzzlePresenter` now presents every event returned by `PuzzleDomain.Start` (including `PreviewStarted`), `CompletePreview` (including `PreviewCompleted`), and `RequestPanelFlip` via the same `EventPresented` hook.
  - `PreviewStarted` presented exactly once when each session/restart starts; input remains disabled; preview remains visible for configured duration.
  - `PreviewCompleted` presented before input is enabled.
  - Tests prove: one `PreviewStarted` per initial session, one additional per restart with no duplicate subscriptions, `PreviewCompleted` follows `PreviewStarted`, input enables only after `PreviewCompleted` presentation, actual flip events match domain-returned event types and sequence numbers.
  - Scene/prefab serialization fixes unchanged.
  - `Unity.InputSystem` reference added only to `FlipFlopFreddy.Unity.asmdef` and `FlipFlopFreddy.Editor.asmdef`.
- **Files changed (Phase 2, final static correction):**
  - `Assets/_Project/Presentation/PuzzlePresenter.cs` (corrected — present `PreviewStarted` and `PreviewCompleted` events)
  - `Assets/_Project/Tests/PlayMode/BoardIntegrationTests.cs` (corrected — added 5 new tests for preview events and flip event matching)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0104-unity-board-integration.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Verification results (Phase 2, final static correction):**
  - Language-server diagnostics: no errors in all 2 corrected C# files.
  - Assembly boundaries verified: Domain and Application unchanged; `Unity.InputSystem` referenced only by `FlipFlopFreddy.Unity` and `FlipFlopFreddy.Editor`; `FlipFlopFreddy.Editor` referenced by `FlipFlopFreddy.Unity.EditMode.Tests`.
  - **Unity verification completed 2026-08-22 by the Studio Director:** EditMode 47 passed, 0 failed; PlayMode 17 passed, 0 failed. Manual editor playthrough passed: 16-panel preview visible for approximately 3 seconds, panels concealed after preview, panel interaction deducts flips, HUD flip counter updates, terminal overlay appears on win/loss, restart resets to new preview. Nonblocking cleanup items: `FindObjectOfType` deprecation warning, last-scene-close console warning.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Paid-model usage:** MoonshotAI Kimi within cumulative authorization ($5.93 used / $9.07 remaining pre-correction; cumulative cap USD $30.00 as of 2026-08-22; auto top-up remains disabled). Paid Kimi work may resume only within the cumulative $30 cap.
- **Account funding purchased:** $20.00 (general OpenRouter account credits, 2026-08-22); $15.00 allocated to Flip-Flop Freddy raising the cumulative Kimi cap to $30.00; $5.00 unallocated and not available to this project; no further credit purchase authorized.
- **Project-attributable usage cost:** Unknown pending activity review.
- **Paid API usage:** MoonshotAI Kimi only; no other paid service.
- **Risks:**
  - PlayMode tests use programmatic UI setup; may differ from Editor-built scene behavior.
  - Event presentation delay is fixed at 0.3s; Freddy reactions (WP-0105) will need configurable timing.
  - Nonblocking cleanup: `FindObjectOfType` deprecation warning, last-scene-close console warning.
- **Unresolved decisions:**
  - None; SceneBuilder output verified by Director's successful manual playthrough.