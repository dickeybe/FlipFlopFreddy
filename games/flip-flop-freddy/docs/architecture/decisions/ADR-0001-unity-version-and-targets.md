# ADR-0001: Unity Version and Initial Build Targets

- **Status:** Accepted by Studio Director
- **Date:** 2026-08-20

## Context

The workstation has Unity 6000.0.42f1 with Windows Standalone and WebGL modules, and Unity 6000.4.10f1 with Windows Standalone only. The first playable requires both Windows and browser builds while avoiding unnecessary installation work.

## Decision

Use Unity **6000.5.9f1** for the initial project. Target Windows development builds and WebGL development builds from the walking skeleton onward.

**Approval history:** The Studio Director initially approved 6000.0.42f1, then explicitly selected the latest installed final Unity 6.5 patch before project creation. Unity 6000.5.9f1 was verified with Windows and WebGL modules before the project was created on 2026-08-20.

## Consequences

- Both targets use verified installed modules.
- The project pins its Unity editor version in `ProjectVersion.txt`.
- Upgrades require a separate ADR, clean baseline build, test comparison, and Director approval when risk or cost is material.
- Browser constraints are tested early rather than deferred.
