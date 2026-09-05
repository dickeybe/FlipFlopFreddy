# WP-0109 — Hidden discovery amendment

Date: 2026-09-04. Status: implementation authorized; in progress, not accepted.

## Authority and scope

Director explicitly chose hidden panel contents, then approved proceeding. This supersedes the timed-memory-preview and no-pickups restrictions for a new isolated discovery variant only. Preserve the existing memory variant, accepted legacy game and Freddy assets. No WP-0110 planning or public deployment is authorized.

Implement at most three small authored rounds: discover helpful resources and hazards, spend flips, reach the exit; retain elevated camera/mouse-keyboard exploration and clear outcome feedback. Environmental hints may suggest possibilities but must not reveal exact hidden panel contents before the first reveal. Specific layout/budget choices are prototype assumptions, subject to Director playtest.

## Acceptance criteria

1. No timed preview or exact item leakage through unrevealed labels/materials; results become visible only after accepted flips.
2. Goal, remaining flips, inventory, revealed effect and movement result are readable.
3. Plain C# domain commits complete outcomes before animation; identical initial state and accepted command sequence yields identical outcomes.
4. Invalid/repeated inputs cost nothing; helpful final-flip effects resolve before loss; final exit takes precedence over zero-budget loss.
5. Each authored round has a tested solution; loss and retry are explained; restart/set progression reset inventory and panels correctly.
6. Preserve current memory mode and its tests. Add focused domain/presentation tests and verify a local WebGL build before claiming browser readiness.
7. Director reviews fun/fairness; no milestone acceptance inferred from automated tests.

## Team, cost and exclusions

Main agent coordinates, records, and runs verification. Game Designer owns the new design document; Unity adviser reviews approach; Unity Engineer owns implementation; QA independently checks it. Maximum two active tasks including coordinator. No overlapping writers.

OpenAI Codex session only; exact inherited model variant and session cost unavailable. No OpenRouter/Kimi calls, purchases, installs, publication, commits or pushes. No new character art, persistence, accounts or general-purpose effect scripting framework.

## Evidence

- Existing domain/view/builder and tests inspected. Unity process check found no running Editor at start.
- Game Designer delivered `../../docs/design/journey-discovery-v0.1.md`: hidden side caches, energy/plank/hazard, visible dry/water crossings, budgets 6/5/6, no preview, atomic effects and restart rules. Arithmetic witnesses are not executed tests. Technical review underway.
- Time: interactive development pass, exact elapsed per role not separately measured.

## Technical handoff

Technical Architect completed static review of existing domain/view/builder/camera and new design. Recommended isolated DiscoverySession, DiscoveryPrototypeView and DiscoveryPrototypeBuilder; reuse camera and accepted prefab unchanged. Temporary duplicate visual helpers are preferable to broad refactoring in this experiment. Domain must return rejection/effect/deltas/movement/outcome; blocked water needs an actionable explanation. Unsearched caches remain hidden even after losing. No documentation search or execution was needed for this project-local structural recommendation; no version compatibility certification claimed.

Unity Engineer assigned new domain/view/builder and focused test files only. Main coordinator owns Unity execution, generated new scene, work records and local preview. Existing memory output stays in `builds/journey-webgl`; discovery goes in `builds/discovery-webgl`. Independent QA follows implementation. No public-site change.

Coordinator independently enumerated the authored design's optional per-row cache orders using an in-memory arithmetic model. All three rounds have winning sequences, including the final round's zero-flip finish; multiple winning sequences exist. This checks design arithmetic only, not the C# implementation, UI, fairness, or blind-player strategy. Runtime tests remain required.

## Implementation and verification in progress

- Engineer added five new C# files: DiscoverySession, DiscoveryPrototypeView, DiscoveryPrototypeBuilder, DiscoverySessionTests and DiscoveryPrototypeTests. Unity imported their metadata. No existing Journey source modified.
- First sandboxed Unity launch could not open its log; authorized elevated retry succeeded. Focused EditMode run: 25 passed, 0 failed (`builds/discovery-editmode.xml`), covering new discovery and existing Journey domain classes. Not a full-suite rerun.
- Independent QA static review found no P0/P1; flagged missing full view-driven set/water coverage and the loss test's direct-domain bypass, plus misleading 'other cache' wording after both caches were used. Coordinator strengthening tests/feedback before readiness claim. QA did not run Unity or certify browser behavior.
- Final focused PlayMode run: 14 passed, 0 failed (`builds/discovery-playmode-final.xml`), including complete view-driven set/water/restart and real loss-concealment checks plus nine Journey regressions. Combined current focused total: 39 passed, 0 failed. Full legacy suite not rerun.
- QA re-reviewed the fixes and confirmed its reported static gaps addressed; actual browser verification still required.
- New `Assets/Scenes/FreddyDiscovery.unity` generated by the new builder; serialized view/prefab GUIDs checked against their metadata. Local WebGL build succeeded (`builds/discovery-build.log`).

## Local handoff

### Symbol revision — Director requested 2026-09-04

Replace board words with small font-safe symbols: hidden supplies `?`, hidden risky debris `!?`, energy `+`, plank/bridge `=`, hazard `!`, water `~`, crossing `>`, start `o`, destination `*`. HUD retains plain-language explanation and a symbol legend. No rule or content changes; exact cache effects still hidden. Bounded presentation-only revision in DiscoveryPrototypeView and its PlayMode tests; verification/rebuild pending. Main agent only, existing Codex session; no paid API calls or publication. Exact time/model variant not measured.

Symbol revision evidence: all five focused DiscoveryPrototypeTests passed (`builds/discovery-symbol-tests.xml`). The first symbol WebGL build showed compact labels in overhead and Freddy-eye views with no prior word overlap and no error-level console entries. Destination-marker occlusion found in overhead view was lifted above the island; final WebGL rebuild succeeded (`builds/discovery-symbol-final-build.log`). Automated tests precede this marker-position-only followup; final raised-marker browser inspection remains pending. Earlier browser evidence below describes the preceding word-label build.

- Browser verified on localhost:8933: Ready with hidden category labels; Start; energy reveal increases flips by net one without moving Freddy; crossing creates trail and advances; round-one win/Next Round; blocked water preserves flips; plank reveal updates inventory; water consumes plank and advances with bridge; V viewpoint/R reset and Restart-to-Ready. No error-level console entries during these checks. Full three-round browser playthrough, mouse wheel/drag hardware gestures and cross-browser testing were not performed in this pass; complete-set flow passed automated PlayMode tests.
- Known P2 presentation limitation: long cache labels crowd/overlap in optional Freddy-eye view. Default overhead board is readable; close-up label sizing needs a later presentation pass. Existing nonfatal FSR shader/postprocessing warning persists; no global rendering settings changed.
- Local preview: `http://localhost:8933/?mode=hidden-discovery`, loopback-only Python server PID 50580 at launch. Separate output `builds/discovery-webgl`. Public Sites release unchanged. Existing memory build preserved.
- SHA-256 before/after checks confirm unchanged memory domain/view/camera, both existing game scenes, and ProjectSettings.asset. Unrelated dirty files remain user work, not cleaned up.
- Implementation ready for Director local playtest, not milestone accepted. No commit/push or publication.
