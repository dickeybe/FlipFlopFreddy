# Work Package WP-0109 — Interactive Top-Down Progression Prototype

- **Status:** Implemented and published for Director playtest — acceptance pending
- **Director approval:** Director instructed implementation and agreed to automatic movement tied to successful flips. Recorded 2026-09-02. Subsequently approved replacing the existing public Sites game with Island Crossing. No additional spending authorized.
- **Owner/role:** Game design, technical architecture, Unity presentation, and QA
- **Milestone:** 2 pivot validation
- **Objective:** Validate whether a small fixed-camera top-down 3D slice with a clear journey, consequential panel interactions, board-integrated Freddy feedback, and visible set/rank progression is substantially more understandable and engaging than the WP-0108 first playable.

## Evidence and design intent

### Desktop camera input revision — 2026-09-03

Director approved replacement of camera buttons: right-drag rotates, wheel zooms, R resets view, V toggles Freddy/board view; left-click still flips stones. Retain two gameplay buttons and a compact discoverability hint. Scope: JourneyCameraRig input/focus/board bounds, JourneyPrototypeView UI and click separation, WebGL canvas-only context-menu suppression, focused tests and local browser verification. No puzzle/publication changes, purchases or new assets. Touch camera controls deferred by this desktop-input request. Acceptance: camera gestures/keys work without spending flips, no camera motion when unfocused or right-drag starts outside board, reset/toggle preserved, no runtime errors. Main Codex only; $0 incremental external-service spend.

Verification: 9 focused PlayMode tests passed, 0 failed (`builds/journey-input-tests.xml`); WebGL build succeeded (`builds/journey-input-build.log`). Browser confirms button removal, hint, R/V behavior and zero runtime errors. Right-drag/wheel checked through automated input-signal tests, with physical mouse feel/context-menu interaction pending Director review. Local handoff: http://localhost:8932/?controls=mouse-keyboard. Public site unchanged.

### Camera exploration revision — 2026-09-03

Director requested an elevated side view for the future larger field, rotation, zoom, and possible Freddy perspective, then approved proceeding. Bounded implementation: perspective camera at 38-degree elevation, limited yaw/zoom, visible buttons and Reset View, optional Freddy-eye mode looking along the public left-to-right route. No larger map, new clues, rules, art or publication. View changes must not spend flips, reveal hidden safe lanes, or modify progression. Reset/round transition returns to fitted board view. Character renderers hidden only in eye mode and restored on exit. Acceptance: controls clamp/reset, entire board fits default view, unchanged puzzle state, browser playtest. Main Codex only; no incremental external-service spend. Director review required.

Verification: 8 focused PlayMode tests passed, 0 failed (`builds/journey-camera-tests.xml`); WebGL build succeeded (`builds/journey-camera-build.log`). Browser verified all six controls, preview/safe crossing from Freddy View, character restoration and restart; zero runtime errors in isolated test (existing nonfatal FSR warning remains). Local-only handoff at http://localhost:8932/?camera=side-view. No public deployment or milestone acceptance.

### Browser startup defect — 2026-09-03

Director reported the depth build stops after water and first shore layer. Browser console confirms stripped CapsuleCollider followed by NullReferenceException during runtime primitive creation. Approved repair: narrowly preserve runtime primitive component types for IL2CPP and guard optional decorative collider access; rebuild and verify actual WebGL initialization, safe/wrong choices, restart and win. P1 blocks readiness until browser verification passes. No public publication, new features, spending or character changes. Previous Editor tests did not establish browser correctness.

Resolution: WebGL rebuilt successfully (`builds/journey-stripping-fix-build.log`); actual browser verified complete scene/UI, wrong-stone consequence, safe/diagonal crossings, win, next-round cleanup and restart. Isolated test console contained zero errors; nonfatal unsupported FSR shader warning remains. Tested startup defect resolved; no whole-game acceptance inferred. Local preview http://localhost:8932/ updated; public site unchanged.

### Dimensional presentation pass — Director approved 2026-09-02

Bounded scope: raised island/stone foundations above water, layered shores, bridge planks/supports, stronger directional lighting and requested shadows, retaining the fixed camera, existing celebration, deterministic rules and all prior visibility improvements. No character edits, new puzzles, tools, purchases or public publication. Acceptance: foundations visually connect surfaces to water, bridge details cannot intercept clicks, reset removes generated detail, focused tests pass. Director visual review still required. Cost: no incremental external-service spend; main OpenAI Codex only.

Verification: 7 focused PlayMode tests passed, 0 failed (`builds/journey-depth-tests.xml`); WebGL build succeeded (`builds/journey-depth-build.log`). New local preview at http://localhost:8932/ returns HTTP 200. No Sites deployment or visual acceptance claimed. File/change/provider/risk record in coordination log.

### Director playtest and bounded revision — 2026-09-02

Director likes the direction; goal and wrong-stone consequences were clear; choices felt like memory rather than guessing; rank motivated another set. Visibility needs work because outer framing made the board small. Stones looked disconnected. Preserve the liked win celebration. Director requested changes.

Revision scope: expand the playable area in Unity and its web wrapper, tighten camera framing, replace dotted trails with continuous raised crossing segments including start/finish, preserve rules/rounds/scoring/celebration. Acceptance: board viewport at least 75% of canvas height; responsive browser canvas rather than fixed 960x600; successful crossing creates continuous non-interactive geometry before movement; misses create no path; restart/next round remove paths; focused regression tests pass. Public deployment requires fresh explicit approval. $0 incremental external spending; main Codex only.

Obstacle/tool puzzles (water gap, planks, bridge building) and clue-led decisions are recorded as the next design extension, not implemented in this visibility revision. No milestone acceptance inferred.

Revision verification: 6 focused PlayMode tests passed, 0 failed (`builds/journey-visibility-tests.xml`). WebGL build succeeded (`builds/journey-visibility-build.log`) and Sites build succeeded. Local preview at http://localhost:3000 loads the new `journey-connected` output; original public release unchanged pending explicit publication approval. Director visual/playability review remains required. Work records in coordination log contain files, assumptions, cost/provider and exclusions.

- WP-0108 proved the deterministic puzzle loop can run in Unity and WebGL.
- The Director found the gray-panel presentation boring, the objective and player status unclear, flip consequences weak, Freddy disconnected, win/loss reactions ambiguous, and isolated rounds insufficient motivation to replay.
- The approved Game Vision already calls for a character-driven puzzle with fixed-camera 2.5D presentation, understandable chain reactions, and Freddy reacting to each reveal.
- This package validates the pivot with one bounded vertical slice before authorizing multiple levels, production art, or a progression system at scale.

## Proposed player experience

1. The player receives a concise goal: move Freddy from a visible start to a visible destination, satisfying an intermediate objective when required.
2. A short preview highlights important information and explicitly tells the player what to remember.
3. Each panel interaction produces an immediate, readable board consequence through motion, color, effects, and state feedback.
4. Freddy occupies the play space and reacts directly to discoveries, setbacks, low remaining flips, win, and loss.
5. A visible tracker explains the current objective, remaining flips, and progress.
6. Completing rounds contributes to a three-round prototype set and updates a simple displayed set score/rank.

## In scope

- Write a concise pivot design specification defining the top-down camera, Point A-to-Point B goal, preview purpose, panel-result vocabulary, feedback hierarchy, Freddy's gameplay-facing role, and set/rank rules.
- Produce one graybox top-down 3D board using repository-native Unity primitives and existing approved assets.
- Reuse the accepted Freddy asset as-is; reposition or drive existing reactions only where necessary for the prototype.
- Implement a single prototype set of three small authored rounds that share the same deterministic domain rules and demonstrate increasing challenge.
- Add clear objective/progress UI, emphasized preview targets, immediate per-flip feedback, unmistakable win/loss presentation, and a simple in-session set score/rank.
- Preserve deterministic outcomes for identical level, seed, and input sequences.
- Add focused domain and Unity tests for any new rules, mappings, scene persistence, and reset behavior.
- Produce a local/WebGL playtest build and compare it against the WP-0108 findings.
- Stop for Director review before expanding content or declaring the pivot successful.

## Out of scope

- Freddy mesh, hands, textures, rig, animation-authoring, or final placement refinement.
- Production environments, final effects, final audio, voice acting, cinematics, or a full art pass.
- More than three prototype rounds or one prototype set.
- Persistent save data, online ranking, accounts, analytics, achievements, monetization, networking, storefront work, or public marketing.
- Replacing deterministic domain logic with Unity-dependent rules.
- Paid purchases, new services, module installation, auto top-up, or publication changes.
- WP-0110 or later planning.

## Proposed acceptance criteria

1. Before interaction, a first-time player can state the current objective and identify the start, destination, and any intermediate target.
2. The preview explicitly communicates what must be remembered and visually emphasizes relevant targets.
3. Every panel flip produces a visible result and updates the objective/progress display where applicable.
4. Freddy is visibly part of the play space and has distinct, understandable reactions for positive progress, setback/low flips, win, and loss.
5. Win and loss are unmistakable without relying on Freddy animation alone; win includes a clear celebratory treatment.
6. Three authored rounds form one set; completion visibly advances set progress and produces a simple overall score/rank.
7. Restart and round transitions reset state cleanly without changing deterministic puzzle outcomes.
8. Existing accepted tests remain passing, and focused new tests pass with zero failures.
9. A Director playtest reports whether objective clarity, action meaning, Freddy value, and replay interest improved relative to WP-0108.
10. No completion claim is made without Director verification and acceptance.

## Cost classification

- Proposal and local planning: $0 incremental external spend.
- No metered model usage, asset purchase, module installation, credit purchase, or auto top-up is authorized by this proposal.
- Any implementation using metered Kimi must remain within separately confirmed Studio Director authority and the cumulative project cap; exact remaining attributable spend must be reviewed before use.

## Risks and decisions required

- A Point A-to-Point B journey may require extending the current memory-panel domain rather than only changing presentation; the design specification must resolve this before implementation.
- Three-round set progression should remain an in-session prototype, not prematurely become a save/progression framework.
- Existing Freddy animations may not fully communicate the proposed actions; the prototype must prefer clear UI/effects and reuse what exists rather than starting character refinement.
- **Director decision required:** Playtest the implemented three-round prototype and accept or request revisions. Scope and automatic movement were approved; milestone acceptance has not been granted.

## Verification plan

- Design review against WP-0108 findings and the approved Game Vision.
- Deterministic domain tests for any approved rule extensions.
- EditMode/PlayMode tests for feedback mappings, objective state, round transitions, rank calculation, restart, and scene persistence.
- Manual smoke test of all three rounds, including win, loss, restart, set completion, Freddy reactions, and zero red runtime errors.
- Repeat the nine-question structured playtest and compare answers with WP-0108.

## Implementation record — 2026-09-02

- **Design:** `docs/design/top-down-journey-prototype-v0.1.md` resolves automatic movement as a row-by-row stepping-stone route. Each row has one safe lane; correct flips move Freddy, misses spend a flip without movement. New isolated route rules replace Key/Exit only in the Journey prototype; legacy domain code is unchanged. Layouts and scoring are prototype assumptions for Director review.
- **Files:** `JourneySession.cs`; `JourneyPrototypeView.cs`; `JourneyPrototypeBuilder.cs`; `Assets/Scenes/FreddyJourney.unity`; `JourneySessionTests.cs`; `JourneySceneTests.cs`; `JourneyPrototypeTests.cs`; their Unity metadata; `docs/design/journey-playtest.md`; this work package, decision log, and coordination log. Two timeout loops in existing `BoardIntegrationTests.cs` now use five-second real-time deadlines rather than 300 frames.
- **Features:** Three authored rounds; explicit preview start/countdown; safe-route + versus wrong-stone X; highlighted next row; start/finish islands; automated Freddy hops; safe trail; miss reaction; win animation/hops/confetti; clear outcome text; retry/next round/restart set; non-farmable in-session scoring and Gold/Silver/Bronze rank.
- **Unity compilation and scene generation:** Succeeded. Initial generation failed because Unity started with an untitled scene; builder now refuses dirty untitled scenes and opens the existing saved scene only when the untitled scene is clean. New scene creation is additive and refuses to overwrite an existing Journey scene.
- **Automated verification:** Full EditMode suite: 99 passed, 0 failed (`builds/journey-editmode.xml`). First PlayMode run: 37 passed, 2 failed in legacy frame-count timing checks; all four new Journey tests passed. After replacing those two legacy test limits with bounded real-time waits, full PlayMode suite: 39 passed, 0 failed (`builds/journey-playmode-retry.xml`). Final combined result: 138 passed, 0 failed. Tests cover preview blocking, accepted/rejected moves, last-flip win, loss, deterministic replay, score/advance/retry/reset, scene reference persistence, and animation input gates.
- **Preservation:** Four legacy assets regenerated by old tests were backed up byte-for-byte before running them. Only the old playable scene differed afterward and was restored from its pre-test backup; the other three assets matched. Existing unrelated settings, local configuration, experimental assets, and Sites checkout remain untouched by implementation.
- **Model/provider and cost:** OpenAI Codex. No OpenRouter calls, purchases, installs, or publication changes. No incremental external-service spend; subscription usage not measured. Local execution elapsed time not separately tracked.
- **WebGL follow-up:** Local build and HUD-fix rebuild succeeded. Browser verified safe movement/row advancement and identified stale HUD pixels outside the camera viewport; opaque header/footer backgrounds fix that repaint boundary. The final visual result still needs Director review. Full test counts above precede this presentation-only fix.
- **Sites:** Director approved public replacement. Existing site wrapper updated to load `/journey/index.html`, with goal/instruction copy and compressed Unity output; previous `/game` files retained for rollback. Sites build succeeded; publication pending. No parent-game repository commit or push.
- **Publication result:** Sites version 3 deployed successfully on 2026-09-02 to https://flip-flop-freddy.bedlam33.chatgpt.site. Sites-only source HEAD `5bc6222da06b4264551f9d713e7aea7a020cc158`; deployment `appgdep_6a97b22315808191a8114596f8068a05`. Non-shipping Unity debug text excluded from published output; original build retains it locally.
- **Remaining:** Director playtest/acceptance. No success-of-pivot or milestone-completion claim yet. Persistent progress, additional sets, final art/audio, and new character animation clips remain excluded.
