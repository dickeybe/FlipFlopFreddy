# Work Package WP-0101 — Unity Shell

- **Status:** Blocked — awaiting interactive Unity Hub license/project initialization
- **Owner/role:** Unity Engineer / Technical Architect
- **Milestone:** 1 — Technical Walking Skeleton
- **Objective:** Create a reproducible Unity 6000.0.42f1 project shell with architectural folder boundaries and evidence that the editor can open it in batch mode.
- **In scope:** Unity project creation; version pin; package manifest; domain/application/presentation/test folders and assembly definitions; placeholder documentation; module and batch-start verification.
- **Out of scope:** Puzzle rules, playable board, final assets, paid packages, OpenRouter paid calls, Windows/WebGL player builds, publication.
- **Dependencies:** First Playable Architecture v0.1 and ADR-0001/0002 approved by Studio Director.
- **Cost class:** No-cost
- **Approved purchase request:** None required
- **Files/areas allowed:** `games/flip-flop-freddy/unity/FlipFlopFreddy`, project-state records
- **Risks:** Unity-generated file volume; package resolution; platform-specific batch-mode behavior.
- **Acceptance criteria:**
  1. Project pins Unity 6000.0.42f1.
  2. Unity opens the project in batch mode without compilation errors.
  3. Domain, Application, Unity Presentation, and test assembly boundaries exist.
  4. Domain and Application definitions do not reference Unity presentation assemblies.
  5. Windows and WebGL playback-engine modules remain installed.
  6. No paid dependency or external publication is introduced.

## Completion record

- **Attempt 1:** Unity returned exit code 0 after a cache-database exception but created no project.
- **Mitigation:** Granted narrowly scoped Unity Local/Roaming cache access.
- **Attempt 2:** Cache initialization advanced and Unity launched its Licensing Client, but IPC connection to `LicenseClient-dicke` timed out after 60 seconds.
- **Editor result:** Exit code 199; no Unity project created.
- **Cause:** Codex executes as an isolated Windows sandbox identity and cannot complete the interactive Unity Hub licensing channel owned by the Studio Director's desktop session.
- **Required action:** Studio Director creates/opens the project once through the licensed Unity Hub using Unity 6000.0.42f1 at the approved path. Codex then resumes structural setup and verification.
- **Files/state changed by Unity:** None.
- **Direct monetary cost:** USD $0.
- **Paid model usage:** None.
