# ADR-0002: Deterministic Domain Boundary

- **Status:** Accepted by Studio Director
- **Date:** 2026-08-20

## Context

Flip-Flop Freddy requires reliable puzzle rules, rapid automated testing, replayable defects, and both Windows and WebGL presentation. Coupling rules to animations, frames, or Unity objects would make results difficult to test and reuse.

## Decision

Implement rules as synchronous plain C# transformations from state plus command to next state plus ordered immutable events. The domain references no Unity types or platform services. Unity presents events asynchronously but never determines their logical outcome.

**Approval:** Studio Director approved First Playable Architecture v0.1 for implementation on 2026-08-20.

## Consequences

- Rules are fast to test and deterministic.
- Presentation can accelerate or skip animations without changing results.
- Additional adapter code is required between Unity views and the domain.
- Future mechanics must enter through explicit commands, state, rules, and events rather than view-side mutation.
