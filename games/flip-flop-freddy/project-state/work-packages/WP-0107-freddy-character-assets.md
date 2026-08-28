# Work Package WP-0107 — Freddy Character Assets

- **Status:** Accepted — Complete
- **Acceptance Date:** 2026-08-28
- **Studio Director Approval:** "As Studio Director, I accept WP-0107 based on 109 automated tests passed, 0 failed, and successful manual verification of Freddy's colors, reaction animations, scene persistence, and Restart-to-Idle behavior. The temporary hand/finger quality and final placement refinement are accepted as future cleanup."
- **Owner/role:** Art asset / Unity integration
- **Objective:** Produce and integrate a locally generated Freddy character prototype: geometry generation, corrected color/UV assets, humanoid rigging, nine reaction animations, a reusable Unity prefab and Animator Controller, and integration into the playable scene — while preserving the accepted playable placeholder as fallback and all earlier assets for rollback.
- **Authorization:** Studio Director requested all steps required to produce Unity assets for Freddy Flip-Flop; later approved proceeding with the selected prototype, accepted the temporary three-finger/hand-quality limitation, and approved playable-scene integration.
- **Cost classification:** Local Modly/Blender generation: $0. VS Code Kimi integration work: metered MoonshotAI Kimi authorized within the cumulative USD $30.00 cap; exact incremental spend unknown pending OpenRouter review. No auto top-up or additional purchase was authorized by this work.
- **Dependencies:** Accepted WP-0105; Studio Director-provided Freddy character sheet; approved transparent Freddy idle image; official Modly v0.4.1, Hunyuan3D 2 Mini, Mesh Optimizer, and Mesh Exporter; Blender 5.2.1 LTS.

## In scope

- Generate deterministic high-detail Freddy geometry locally from the approved transparent image; optimize to the prototype budget.
- Multiview selection of the corrected prototype and UV/color correction (`UnityBake` as primary UV channel).
- Rigging (21-bone humanoid-style armature), skin weights, and nine reaction clips (Idle, Anticipation, Empty, ExtraFlip, Key, Locked, Unlocked, Win, Loss).
- Reusable Unity Animator Controller and `Freddy_SelectedPlaceholder.prefab`.
- `FreddyView` connection via optional animated-character configuration with preserved placeholder fallback.
- Deterministic `SceneBuilder` persistence: every generated playable scene includes exactly one connected `Freddy3D`.
- Automated EditMode/PlayMode tests and manual Play Mode verification.
- Preserve source geometry outside Unity's import tree and all earlier Freddy assets for rollback.
- Document provenance, reproducibility, limitations, risks, and next required production stages.

## Out of scope

- Production-quality hand/finger refinement (accepted temporary limitation; future refinement).
- Professional retopology and manual weight-paint cleanup.
- Final art-direction placement, scale, and framing (current values are a reversible starting point).
- Unrelated gameplay/domain changes.

## Acceptance criteria

1. Corrected colored model imports into Unity with proper color/UV display. — **Satisfied** (UnityBake primary UV; verified in scene).
2. Humanoid/skinned model with exactly nine logical reaction clips. — **Satisfied** (validated by `FreddyAssetValidationTests` and `FreddyCharacterIntegrationTests`).
3. Reusable Animator Controller and prefab. — **Satisfied** (`Freddy_SelectedPlaceholder.controller` / `.prefab`).
4. Every `FreddyReaction` maps to an animation state. — **Satisfied** (total mapping; tests cover the table and coverage).
5. `SceneBuilder` preserves exactly one connected `Freddy3D` across generation and reload. — **Satisfied** (extended `SceneBuilderValidationTests`).
6. 74 EditMode and 35 PlayMode tests pass. — **Satisfied** (109 passed, 0 failed, Director-run).
7. Manual verification: reactions animate during gameplay; Restart returns Freddy cleanly to Idle. — **Satisfied** (Director manual Play Mode verification).
8. Provenance, cost, limitations, and rollback assets are recorded. — **Satisfied** (this record and Freddy asset README).

## Work record — 2026-08-28 (verification evidence)

- **Automated verification (Director-run):**
  - EditMode: 74 passed, 0 failed. `Freddy3D` remained present after the EditMode suite rebuilt the playable scene.
  - PlayMode: 35 passed, 0 failed. `Freddy3D` remained present after PlayMode verification.
  - Total automated verification: 109 passed, 0 failed.
- **Manual Play Mode verification (Director):**
  - Freddy is visible with the corrected colors.
  - Freddy's reaction animations move as expected during gameplay.
  - Restart returns Freddy cleanly to the Idle pose without disappearing or remaining stuck.
  - Earlier Freddy assets remain preserved for rollback.
  - Temporary hand/finger quality is accepted for this prototype and remains future refinement.
- **Cost classification:** Metered MoonshotAI Kimi usage authorized within the cumulative USD $30.00 cap; exact incremental spend remains unknown pending OpenRouter review.
- **Status note:** Studio Director milestone acceptance has NOT been granted; this record is verification evidence only.

## Work record — 2026-08-28 (scene-generation persistence fix)

- **Root cause:** `SceneBuilderValidationTests` calls `SceneBuilder.BuildScene()`, which reconstructed `Assets/Scenes/FlipFlopFreddy.unity` with the legacy cube placeholder but did not integrate `Freddy3D`. Running the otherwise-successful EditMode suite removed the corrected Freddy model from the scene and cleared `FreddyView`'s animated-character references.
- **Correction:**
  - `FreddyCharacterIntegration` refactored for reuse: `EnsureAssets()` (validate FBX + nine clips, create/update Animator Controller and prefab) and `IntegrateIntoOpenScene(prefab, scene)` (adds/replaces only `Freddy3D` in an already-open scene, connects Animator to `FreddyView`, disables only the legacy body Image; no scene open/close/save). Menu command `Integrate()` uses both and owns the save lifecycle for manual runs: marks the scene dirty, saves explicitly to `ScenePath`, saves generated assets, leaves the scene open, and logs success only after saving succeeds. The unsupported close-last-loaded-scene behavior is removed.
  - `SceneBuilder.BuildScene()` now calls `EnsureAssets()` + `IntegrateIntoOpenScene` on its already-open new scene before saving, so every generated playable scene includes the corrected Freddy integration: `Freddy3D` exactly once from `Freddy_SelectedPlaceholder.prefab` at (6.5, -3.65, 5) rotY 180 scale 1.35, Animator connected to the generated `FreddyView`, legacy body Image disabled but retained as fallback. No recursive rebuild/reopen; unrelated scene content untouched.
  - `SceneBuilderValidationTests` extended: after generation and reload — `Freddy3D` exists exactly once with recorded placement; `FreddyView.HasAnimatedCharacter` true; serialized `freddyAnimator`/`freddyModelRoot` survive reload; legacy body Image disabled; generated Animator Controller contains the nine required logical states.
- **Files changed:**
  - `Assets/_Project/Editor/FreddyCharacterIntegration.cs` (refactored for reuse; close-last-scene removed)
  - `Assets/_Project/Editor/SceneBuilder.cs` (integrates corrected Freddy into every generated scene)
  - `Assets/_Project/Tests/EditMode/Unity/SceneBuilderValidationTests.cs` (Freddy3D persistence checks)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0107-freddy-character-assets.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Verification:** Language-server diagnostics — no errors in all 3 modified C# files. Unity Test Runner NOT run; Play Mode not entered; no successful-verification claim is made.
- **Cost classification:** Metered MoonshotAI Kimi usage authorized within the cumulative USD $30.00 cap; exact incremental spend unknown pending OpenRouter activity review. No additional purchase, auto top-up, or other paid service authorized or used.

## Work record — 2026-08-28 (corrected colored model integration)

- **Objective:** Integrate the corrected colored Freddy model (`Freddy_SelectedPlaceholder_UnityCorrected.fbx`, UnityBake primary UV) into the existing playable scene, preserving `Freddy_Rigged` and all earlier assets for rollback and keeping the tested `FreddyView` placeholder as fallback.
- **Assumptions:**
  - The corrected FBX contains a humanoid rig and exactly nine clips: Idle, Anticipation, Empty, ExtraFlip, Key, Locked, Unlocked, Win, Loss.
  - Unity is currently open; no batch-mode execution. The integration menu command is NOT executed by the agent; the Director runs it.
  - The currently modified scene is preserved; the integration adds/replaces only the generated scene object `Freddy3D` and disables only the old colored placeholder body image.
  - Temporary hand-quality limitations of the prototype are accepted for this integration step.
- **Files changed:**
  - `Assets/_Project/Presentation/FreddyView.cs` (extended — optional serialized `freddyAnimator`/`freddyModelRoot`; `ConfigureAnimatedCharacter(Animator, GameObject)`; `AnimationStateFor(FreddyReaction)` total mapping to the nine clips; `ShowReaction`/`ResetToIdle` drive the Animator when configured; existing `Configure(Image, Text, GameObject)` API and all placeholder behavior preserved as fallback)
  - `Assets/_Project/Editor/FreddyCharacterIntegration.cs` (new — menu command **Flip-Flop Freddy > Art > Integrate Corrected Freddy Character**: validates FBX + nine clips with normalized clip-name matching (suffix after final `|`; both `Freddy_Idle` and `Freddy_Rig|Freddy_Idle` resolve to logical `Freddy_Idle`; exactly one imported clip per logical name; clear errors on missing/duplicate/unexpected clips), creates/updates reusable Animator Controller with state names exactly `Freddy_Idle`…`Freddy_Loss`, creates `Freddy_SelectedPlaceholder.prefab`, adds/replaces only scene object `Freddy3D` at position (6.5, -3.65, 5), Y rotation 180, uniform scale 1.35 (initial reversible placement for visual review), connects Animator to existing `FreddyView`, disables only the old colored placeholder body image while retaining fallback references; does not reconstruct unrelated scene content)
  - `Assets/_Project/Tests/EditMode/Unity/FreddyCharacterIntegrationTests.cs` (new — 10 tests: corrected model presence, exactly nine logical clips via normalization without assuming unprefixed AssetDatabase names, prefixed/unprefixed normalization cases, validation resolving either form, integrated prefab presence, Animator Controller with exactly nine states, every `FreddyReaction` has an animation mapping, required mapping table, fallback placeholder behavior without a configured 3D model, null-animator clearing)
  - `games/flip-flop-freddy/project-state/work-packages/WP-0107-freddy-character-assets.md` (this record)
  - `games/flip-flop-freddy/project-state/agent-logs/vscode-agent-log.md` (coordination log)
- **Explicitly not changed:** Domain, Application, asmdefs, packages, puzzle rules, `Freddy_Rigged` and all earlier assets (preserved for rollback), existing `FreddyView` placeholder behavior and tests, unrelated scene content. The integration menu command was NOT executed; Play Mode not entered; no other work package begun.
- **Verification:**
  - Language-server diagnostics: no errors in all 3 new/modified C# files.
  - Unity Test Runner NOT run; integration menu command NOT executed; no completion or successful-verification claim is made. Two prefab-dependent tests (`IntegratedPrefab_Exists`, `IntegratedPrefab_HasAnimatorWithControllerAndNineStates`) will fail until the Director runs the integration menu command.
- **Model/provider:** GitHub Copilot / MoonshotAI Kimi K3.
- **Cost classification:** Metered MoonshotAI Kimi usage authorized within the Studio Director's cumulative USD $30.00 cap. Exact incremental cost unknown until checked in OpenRouter activity. No additional purchase, auto top-up, or other paid service was authorized or used by this work.
- **Risks:**
  - Initial placement (6.5, -3.65, 5) / rotY 180 / scale 1.35 is a reversible starting point for visual review, not final art direction; orthographic framing may need adjustment.
  - Temporary hand-quality acceptance: prototype fingers/weights remain coarse per prior record.
  - Scene integration correctness (Freddy3D wiring, body-image disable) unverified until the Director runs the menu command and tests.
- **Unresolved decisions:**
  - Final placement/scale after visual review.
  - Whether the UGUI placeholder body image remains disabled permanently or is re-enabled for specific fallback scenarios.

## Work record — 2026-08-27

- **Model/provider:** Hunyuan3D 2 Mini through official Modly v0.4.1; local RTX processing; no cloud model.
- **Cost:** $0.
- **Generation:** 50 inference steps, octree 512, guidance 7.5, seed 20260827, texture generation disabled because no texture process was available.
- **Raw output:** 440,593 vertices / 881,262 triangles; 15,863,052-byte GLB; no material, texture, UV, normal, skin, or animation data.
- **Optimized output:** 24,976 vertices / 50,000 triangles; bounds approximately 0.794 × 1.997 × 0.698 units; 900,516-byte GLB and 1,689,498-byte OBJ.
- **Unity output:** `Freddy_Prototype.mat` and `Freddy_Static.prefab` generated successfully by Unity 6000.5.9f1.
- **Blender rigging pass:** Blender 5.2.1 LTS repaired/validated the optimized mesh, generated one UV layer, assigned five prototype materials, created a 21-bone humanoid-style armature with deterministic weights, authored nine reaction actions, and exported `Freddy_Rigged.fbx` plus the reproducible `Freddy_Rigged.blend` source.
- **Unity rigged output:** `Freddy_Rigged.fbx` imported with a valid humanoid Avatar, `SkinnedMeshRenderer`, and nine reaction clips; `Freddy_Rigged.prefab` created successfully.
- **Files added/changed:** Freddy image/model/material/prefab assets and metadata; `FreddyAssetBuilder.cs`; this work-package record; Freddy asset README.
- **EditMode verification:** 64 passed, 0 failed, including `FreddyAssetValidationTests` for humanoid Avatar validity, skinned mesh presence, prefab presence, and exactly nine clips.
- **PlayMode verification:** two consecutive runs each produced 33 passed, 2 failed. Reproducible failures are existing reaction tests: `ReactionIntegration_MidReactionRestart_CancelsSequenceAndResets` and `ReactionIntegration_TerminalOrdering_ReactionBeforeOverlay`. The art-only changes do not modify runtime presentation code, but acceptance remains blocked under repository quality rules until the failures are resolved or explicitly accepted as risk.
- **Incidental Unity change:** the EditMode scene-validation test regenerated `Assets/Scenes/FlipFlopFreddy.unity`. Its content was restored to the committed version after verification (the Git-filtered hash exactly matches `HEAD`); Git may still display a worktree-only modified marker because `core.autocrlf=true` and the raw line endings differ.

## Risks and unresolved decisions

- Single-image geometry may contain incorrect hidden/back-side anatomy despite valid topology; addressed by visual review during verification, but production review remains future work.
- Temporary hand/finger quality: accepted deferred cleanup, not a blocker (Director acceptance 2026-08-28).
- Final art-direction placement/scale/framing: accepted deferred cleanup, not a blocker (Director acceptance 2026-08-28); current values remain a reversible starting point.
- Whether the UGUI placeholder body image remains disabled permanently or is re-enabled for specific fallback scenarios.
