# Work Package WP-0108 — First Playable Build and Viability Playtest

- **Status:** Viability playtest complete — Studio Director directed a pivot; Windows acceptance remains unmet
- **Director Approval:** 2026-08-28. Additional $30 Kimi allocation authorized, raising the cumulative Kimi cap from $30 to $60. Current OpenRouter balance: $32.80. No auto top-up; no additional purchase authorized.
- **Owner/role:** Build engineer / QA
- **Milestone:** 2 — Smallest Playable Puzzle (carries forward the unstarted build-and-acceptance intent originally numbered WP-0106 in First Playable Architecture v0.1 §12, renumbered WP-0108 at Director request)
- **Objective:** Produce launchable Windows and, when locally supported, WebGL development builds; verify the complete game loop outside the Unity Editor; conduct a short structured viability playtest; and provide evidence for a Studio Director continue/pivot/stop decision on further development.
- **Dependencies:**
  - Accepted WP-0104 (Unity board integration), WP-0105 (Freddy placeholder reactions), WP-0107 (animated Freddy character, Accepted — Complete)
  - Current verification baseline: 74 EditMode + 35 PlayMode = 109 passed, 0 failed
  - First Playable Architecture v0.1 (§9 build smoke tests, §12 work packages)
  - Smallest Playable Puzzle Specification v1.0 (§13 Unity/manual validation)
- **Assumptions:**
  - The playable 4×4 puzzle, preview/conceal flow, limited flips, Key/Exit objective, win/loss, restart, and animated Freddy reactions are complete and accepted.
  - All Freddy character refinement is explicitly deferred. Freddy geometry, textures, materials, rig, animations, controller, prefab, placement, and presentation are NOT modified unless a build-blocking defect makes the existing accepted character unusable; any such defect is recorded and reported before action.
  - Unity is currently open; no batch-mode builds while the Editor is in use unless the Director closes it or directs otherwise.
  - The shortest path to a standalone playable game is the goal; scope is deliberately minimal.

## In scope

1. Verify Unity build-module availability (Windows, WebGL) using only what is already installed; install nothing.
2. Configure build-safe scene inclusion and platform settings only where necessary for a launchable build.
3. Produce a Windows development build.
4. Produce a WebGL development build only if the currently installed Unity version already includes the WebGL module; otherwise record WebGL as blocked without installing anything.
5. Keep generated builds under the repository's ignored `games/flip-flop-freddy/builds/` area; never commit build binaries.
6. Smoke-test in the built game: launch, objective readability, preview, panel input, flip counter, Key/Exit flows, win, loss, restart, Freddy visibility/reactions, and clean shutdown where applicable.
7. Add only essential usability fixes discovered during build testing:
   - clear game title/objective;
   - readable controls/instructions;
   - reliable restart;
   - sensible window/resolution behavior;
   - a Windows quit control only if needed for a standalone build.
8. Preserve deterministic domain behavior and all 109 existing tests.
9. Conduct a short structured Director playtest using the form below.
10. Produce a known-issues report (severity-classified) and a final viability recommendation; the continue/pivot/stop decision remains with the Studio Director.

## Structured playtest form (Director)

Record answers during/after play:

1. Did the player understand the objective without explanation?
2. Was preview duration understandable?
3. Did choices feel meaningful or random?
4. Was the flip economy understandable?
5. Were win and loss understandable?
6. Was Freddy helpful, distracting, or neutral?
7. Did the player want to try again?
8. Would additional levels/mechanics seem worthwhile?
9. Continue, pivot, or stop recommendation with reasons.

## Out of scope

- Freddy character or animation refinement (deferred per WP-0107 acceptance).
- New content types, puzzle rules, progression systems, level select, save data, achievements, monetization, analytics, networking, storefront work, public release, or external publication.
- Installing Unity modules or other software without separate Director approval.
- Paid services, purchases, or auto top-up.
- Committing generated build binaries.
- WP-0109 or later planning.

## Acceptance criteria

1. Existing 109 tests (74 EditMode + 35 PlayMode) remain passing.
2. Windows development build completes and launches outside the Unity Editor.
3. WebGL development build completes and launches locally if the module is already installed; otherwise recorded as blocked without installing anything.
4. At least one complete win, one complete loss, and restart are verified in the Windows build.
5. Freddy remains visible and reactions do not change puzzle outcomes.
6. No red runtime errors during smoke testing.
7. Structured playtest answers are recorded in this package.
8. Known issues are classified by severity.
9. A concise continue/pivot/stop recommendation is presented to the Director; the decision remains the Director's.
10. No completion or milestone-acceptance claim is made without Director verification.

## Verification plan

- Confirm build-module availability via Unity Hub/editor installation inspection only (no installs).
- Build Windows (and WebGL if supported) into `games/flip-flop-freddy/builds/` (ignored; binaries never committed).
- Run the existing EditMode/PlayMode suites after any essential usability fix; all 109 must pass.
- Manual smoke checklist in the Windows build covering every item in scope item 6, including one full win, one full loss, and restart.
- Record any red runtime errors; none are acceptable for acceptance.
- Record structured playtest answers, severity-classified known issues, and the viability recommendation in this package.

## Cost classification

- Build and local testing: $0.
- No credit purchases, module installs, or auto top-up.
- Metered MoonshotAI Kimi usage for proposal/implementation work is authorized within the cumulative USD $60.00 cap (raised from $30 on 2026-08-28). Current OpenRouter balance: $32.80. Exact incremental spend unknown pending OpenRouter review. No auto top-up or additional credit purchase authorized.

## Risks

- WebGL module may not be installed; recorded as blocked rather than installing without approval.
- Essential usability fixes could touch scene/UI; kept minimal and re-verified against all 109 tests.
- Build-only defects (e.g., font rendering, input module behavior in standalone) may appear that Editor testing did not reveal; recorded as known issues with severity.
- Single-player, single-tester playtest is directional evidence, not statistical proof; recommendation is framed accordingly.

## Unresolved decisions

- Whether WebGL is attempted (depends on installed modules; resolved at implementation time without installs).
- Exact window/resolution defaults if adjustment proves necessary during smoke testing.

## Work record

### Phase 1 — build readiness (implemented 2026-08-28; no builds run; Unity tests not run)

- **Module availability (read-only local inspection, nothing installed):**
  - Unity 6000.5.9f1 at `C:\Program Files\Unity\Hub\Editor\6000.5.9f1`.
  - Windows standalone module: **installed** (`Editor/Data/PlaybackEngines/windowsstandalonesupport`).
  - WebGL module: **installed** (`Editor/Data/PlaybackEngines/WebGLSupport`).
  - Read-only inspection also detected Unity 6000.0.42f1 and 6000.4.10f1 installed alongside; project uses 6000.5.9f1.
- **Build pipeline:**
  - `Assets/_Project/Editor/BuildUtility.cs` (new) — deterministic development-build utility with menu commands and command-line entry points: `Flip-Flop Freddy > Build > Windows Development Build` and `Flip-Flop Freddy > Build > WebGL Development Build`; `BuildWindowsFromCommandLine` / `BuildWebGLFromCommandLine`. Validates the approved playable scene (`Assets/Scenes/FlipFlopFreddy.unity`) is enabled in `EditorBuildSettings` before building; outputs only under the ignored `games/flip-flop-freddy/builds/` directory (`windows-dev` / `webgl-dev`); fails clearly when a platform/module is unavailable. Neither build was executed.
  - Recorded build-blocking issue (found, then corrected): `EditorBuildSettings.asset` originally listed only `SampleScene.unity`. This was found during Phase 1 and then corrected by intentionally enabling only `Assets/Scenes/FlipFlopFreddy.unity` and removing `SampleScene.unity`; no unrelated settings changed. `BuildUtility.ValidatePlayableSceneIncluded()` still enforces correct inclusion for future regressions.
- **Essential standalone usability (only genuinely absent items added):**
  - Game title text ("Flip-Flop Freddy") added to the generated HUD in `SceneBuilder.BuildScene()`.
  - Mouse-control instruction ("Click a panel to flip it. Find the Key, then the Exit.") added.
  - `Assets/_Project/Presentation/QuitControl.cs` (new) — terminal-overlay Quit button with platform-boundary behavior: no-op in Editor and WebGL (where `Application.Quit` is unsupported), calls `Application.Quit()` on standalone. Safe and presentation-only; domain untouched.
  - Objective text and Restart already existed; left unchanged.
- **Files changed:**
  - `Assets/_Project/Editor/BuildUtility.cs` (new)
  - `Assets/_Project/Editor/SceneBuilder.cs` (title, controls instruction, quit button, HUD height adjusted)
  - `Assets/_Project/Presentation/QuitControl.cs` (new)
  - `Assets/_Project/Tests/EditMode/Unity/BuildUtilityTests.cs` (new — 9 tests: validation passes when playable scene enabled, clear failure naming the scene when missing/disabled, side-effect-free committed-settings check, exact path destinations with no duplicated segment, working-directory independence (capture + restore in `finally`), containment acceptance/rejection, Windows executable name, QuitControl safe no-op in Editor)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0108-first-playable-build-and-viability-playtest.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Explicitly not changed:** Freddy geometry/textures/materials/rig/animations/controller/prefab/placement/reactions; Domain and Application assemblies remain Unity-dependency-free; `Packages/manifest.json`; `ProjectSettings/SceneTemplateSettings.json` (treated as unrelated); untracked experimental Freddy art-source files preserved unstaged/unmodified; build binaries not produced or committed; WP-0109 not started.
- **Review corrections applied 2026-08-28 (pre-Keep):**
  - `BuildUtility` rewritten with one canonical absolute builds-root resolver from the Unity project location (`<repo>/games/flip-flop-freddy/builds`; no hard-coded machine prefix, no duplicated `games/flip-flop-freddy` segment); Windows → `builds/windows-dev/FlipFlopFreddy.exe`, WebGL → `builds/webgl-dev`; absolute paths passed to `locationPathName`; containment check rejects escaping outputs; helpers exposed for focused tests.
  - Tests corrected: `EditorBuildSettings.scenes` mutations capture and restore the complete original list in `finally`; new side-effect-free test asserts committed Build Settings contain exactly the approved enabled playable scene; path tests verify exact destinations, containment, no duplicated segment, Windows executable name.
  - `ProjectSettings/EditorBuildSettings.asset` intentionally updated: `Assets/Scenes/FlipFlopFreddy.unity` enabled; `SampleScene.unity` removed; no unrelated settings changed.
- **Verification allowed during Phase 1:** read-only module inspection; language-server diagnostics — no errors in all modified C# files. No Unity tests run, no Unity builds run, no Play Mode entered, no test-pass claim made (Director runs them later in Unity).
- **Cost:** Metered MoonshotAI Kimi usage within the cumulative USD $60.00 cap; current OpenRouter balance $32.80; exact incremental spend unknown pending OpenRouter activity review.

### Phase 2 — WebGL build (2026-08-29; SUCCEEDED and locally validated)

- **Preflight (all passed):**
  - Git: `main...origin/main` in sync; only WP-0108 working-tree changes present.
  - Unity Editor confirmed NOT running (no Unity processes).
  - Project Unity version: 6000.5.9f1.
  - WebGL module: installed (`Editor/Data/PlaybackEngines/WebGLSupport`). Nothing installed.
  - `EditorBuildSettings.asset` enables only `Assets/Scenes/FlipFlopFreddy.unity`.
  - Previously Director-reported suites: 74 EditMode + 35 PlayMode = 109 passed, 0 failed (recorded; not re-run).
  - `games/flip-flop-freddy/builds/` confirmed Git-ignored.
- **Build command (exact):**
  - `"C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "C:\GameDev\GameStudio\FlipFlopFreddy\games\flip-flop-freddy\unity\FlipFlopFreddy" -executeMethod FlipFlopFreddy.EditorTools.BuildUtility.BuildWebGLFromCommandLine -logFile "C:\GameDev\GameStudio\FlipFlopFreddy\games\flip-flop-freddy\builds\webgl-build.log"`
  - Unity version: 6000.5.9f1. Entry point: `BuildUtility.BuildWebGLFromCommandLine`.
- **Build result: SUCCEEDED.**
  - Build log line 8756: `WebGL development build succeeded: C:\GameDev\GameStudio\FlipFlopFreddy\games\flip-flop-freddy\builds\webgl-dev`; line 8786: `Exiting batchmode successfully now!` (verified line citations; no total line count claimed).
  - Shader and scene processing progressed into Unity's Bee incremental player-build pipeline; final observed work included the WebGL player build program and Burst compiler activity; batch mode exited successfully (return code 0).
  - Output artifacts present in `builds/webgl-dev/`:
    - `index.html` (0.01 MB)
    - `Build/webgl-dev.loader.js` (0.06 MB)
    - `Build/webgl-dev.framework.js` (0.67 MB)
    - `Build/webgl-dev.data` (14.18 MB)
    - `Build/webgl-dev.wasm` (99.61 MB — large; under GitHub's 100 MB limit and Git-ignored regardless)
    - `TemplateData/` (favicon, style.css, progress-bar images, Unity logos)
  - Note: an earlier agent reading incorrectly reported the output directory as empty due to a PowerShell path-handling error; the artifacts were in fact produced. This record corrects that. (The earlier interrupted-run concern is superseded: the build completed and logged success.)
- **Local validation (performed):**
  - Served `builds/webgl-dev/` via temporary local HTTP server (`python -m http.server 8931 --bind 127.0.0.1`).
  - `http://127.0.0.1:8931/index.html` responded HTTP 200, 7900 bytes, Unity/WebGL content confirmed.
  - Temporary server stopped after validation.
  - Browser gameplay checks (Unity loader start, first playable screen, console errors, input) NOT performed by agent — left for the Director.
- **Warnings/errors:** None blocking. The 99.61 MB wasm is large (initial WebGL build, no compression/minification tuning); recorded as a known size consideration, not a defect.
- **Publication:** None. Nothing uploaded, deployed, shared externally, or hosted. No public URL created. Local server only, stopped after validation.
- **Remaining Director smoke-test requirements:** Browser load to first playable screen, console-error check, input acceptance, win, loss, restart, Freddy reactions, and usability verification — all require the Director to open the served build in a browser.
- **Cost:** Metered MoonshotAI Kimi usage within the cumulative USD $60.00 cap; exact incremental spend unknown pending OpenRouter activity review.
- **Status:** WP-0108 remains `Approved — Phase 1 build readiness in progress`; Phase 2 WebGL build produced and locally validated. NOT marked complete or accepted.

### Phase 2 audit and cleanup (2026-08-29)

- **Log verification (direct):** the success marker `WebGL development build succeeded: ...builds\webgl-dev` is at **line 8756**, and the batch-mode exit marker `Exiting batchmode successfully now!` is at **line 8786**. No total line count is claimed.
- **Tracked settings audit:** Five files modified by the batch build were inspected. All diffs were Unity build-target serialization churn (URP prefilter keyword re-evaluation, volume-profile override additions, runtime-settings list population, `preloadedAssets` re-serialization) — none required to reproduce the build. All five restored to pre-build Git state (preserving every other user change):
  - `Assets/Settings/DefaultVolumeProfile.asset`
  - `Assets/Settings/Mobile_RPAsset.asset`
  - `Assets/Settings/PC_RPAsset.asset`
  - `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`
  - `ProjectSettings/ProjectSettings.asset`
- **Generated `Data` folder audit:** `unity/FlipFlopFreddy/Data` contained only Burst generated artifacts (`Data/Plugins/lib_burst_generated.cpp`, `Data/Plugins/lib_burst_generated.wasm`, 1.82 MB). Absolute path verified inside the Unity project and NOT the ignored `builds` directory; safely removed.
- **Confirmation:** `builds/webgl-dev` present with 19 artifact files and still Git-ignored; artifacts uncommitted; no generated binary approaching staging; nothing published/uploaded/hosted; no Freddy/experimental files touched. Remaining modified files are the intentional WP-0108 changes (log, scene, SceneBuilder, EditorBuildSettings).

*(Phase 2 build record above updated for consistent line citation.)*

### Phase 3 — compressed WebGL publication (2026-08-30)

- **Director authorization:** After confirming the game ran locally, the Studio Director authorized publication through Sites and then explicitly authorized public access.
- **Compressed release build:** Unity 6000.5.9f1 produced a Brotli-compressed WebGL build with Decompression Fallback enabled. The build log records success at line 5237 and successful batch-mode exit at line 5268.
- **Hosted artifact sizes:** `webgl-dev.wasm.unityweb` 7,933,141 bytes; `webgl-dev.data.unityweb` 6,797,168 bytes; loader 118,133 bytes; framework 65,470 bytes. Every hosted file is below the Sites 25 MiB per-file limit.
- **Verification:** The compressed build responded HTTP 200 locally, and the Studio Director reported that it ran successfully.
- **Publication result:** Published publicly at `https://flip-flop-freddy.bedlam33.chatgpt.site/`.
- **Repository boundary:** Generated Unity builds remain ignored and uncommitted. The Sites deployment checkout remains an isolated nested repository and is excluded from this game-repository commit. Experimental Freddy assets remain excluded.
- **Tests:** The Studio Director reported that all EditMode and PlayMode tests passed. Exact updated suite counts were not supplied, so this record does not invent a new total.
- **Cost:** Metered Kimi usage remains authorized only within the cumulative USD $60.00 cap. Current OpenRouter balance last reported as $32.80; exact incremental spend remains unknown. No auto top-up or further purchase authorized.
- **Remaining WP-0108 work:** Windows standalone build/smoke verification and the structured viability-playtest answers remain pending. WP-0108 is not marked complete or accepted.

### Phase 4 — structured Director viability playtest and decision (2026-08-30)

#### Director answers

1. **Was the objective clear?** No. There was no clear path or goal, and feedback did not show how the player was doing.
2. **Was the preview understandable?** The reveal-and-memorize action was understood, but its purpose needed explanation. The game should explicitly state what to find or establish a Point A-to-Point B goal; important targets should flash or otherwise receive emphasis.
3. **Did choices feel meaningful or random?** Insufficiently meaningful. A flipped panel did not provide enough interaction or visibly communicate its effect on the overall game.
4. **Was the flip economy understandable?** Yes. The Director noticed the remaining count and understood why each flip reduced it, but the permitted number felt arbitrary.
5. **Were win and loss understandable?** Not clearly enough. Freddy's reactions did not communicate the outcome. A win should have unmistakable celebration such as Freddy jumping and confetti; loss also needs distinct feedback.
6. **Was Freddy helpful, distracting, or neutral?** Mostly neutral and low-value. Freddy would add more value as part of the game board, physically interacting with the player and the consequences of each action.
7. **Did the player want to try again?** No. Individual rounds did not show progression or contribute to a larger goal.
8. **Would additional levels/mechanics seem worthwhile?** Yes, when rounds are organized into sets, completing a set unlocks the next set, and performance builds an overall ranking.
9. **Continue, pivot, or stop?** **Pivot to a more interactive top-down 3D progression concept.** Focus future work on that direction rather than merely polishing the current gray-panel presentation.

#### Known issues

- **P1 — Core objective and progress are unclear:** the player lacks a visible goal path and meaningful status feedback. This blocks acceptance of the present design as a viable gameplay direction.
- **P1 — Actions lack communicated consequences:** panel flips do not create enough visual, animated, or systemic feedback to feel meaningful.
- **P1 — No replay/progression motivation:** rounds are isolated; no sets, unlock path, persistent rank, or larger journey encourage another play.
- **P2 — Freddy is disconnected from play:** reactions are not legible and Freddy is not physically integrated into the board interaction.
- **P2 — Presentation is visually unengaging:** the board is dominated by gray panels and does not deliver the expected top-down 3D experience.
- **P2 — Outcome feedback is weak:** win/loss should use unmistakable animation, text, color, effects, and optionally sound.
- **P2 — Flip allowance feels arbitrary:** its relationship to level design, goal, and intended strategy is not explained.

#### Viability recommendation and Director decision

- **Recommendation:** Pivot. Preserve the deterministic puzzle foundation and proven build pipeline, but validate a more interactive fixed-camera top-down 3D experience before adding content at scale.
- **Director decision:** Pivot approved in principle through the completed playtest response. A bounded WP-0109 proposal will be prepared for separate approval; no WP-0109 implementation is authorized by this record.
- **WP-0108 closure note:** The WebGL viability objective and structured playtest are complete. Windows standalone build, one Windows win/loss/restart smoke test, and clean shutdown remain unverified, so WP-0108 is not marked fully complete or milestone-accepted.
