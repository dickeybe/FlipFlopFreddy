# Smallest Playable Puzzle Specification

**Version:** 1.0  
**Status:** Approved for architecture planning  
**Milestone:** 2 — Smallest Playable Puzzle  
**Working title:** The First Flip

**Approval record:** Approved by the Studio Director in the Codex task on 2026-08-20 with the instruction “please proceed.” This approval authorizes architecture planning only; it does not authorize paid assets, external publication, or expansion beyond the specified slice.

## 1. Purpose

This slice proves the complete interaction loop, deterministic domain model, Freddy reaction sequencing, win/loss communication, restart, and Windows/WebGL delivery. It is a tutorial-sized walking slice, not proof that the final puzzle system has sufficient depth.

## 2. Player goal

Reveal the **Key**, then reveal the **Exit**, before the flip counter reaches zero.

The Exit is locked until the Key has been revealed. The player may reveal the Exit early, but doing so does not complete the puzzle; it stays revealed and unlocks automatically after the Key is found. This avoids charging twice for the same panel and makes the result deterministic.

## 3. Board and contents

- Board size: 4 columns × 4 rows
- Initial flip budget: 4
- Authored deterministic level; no runtime random placement
- Contents:
  - 1 Key
  - 1 Exit
  - 1 Extra Flip
  - 13 Empty panels

Coordinates use zero-based `(x, y)`, with `(0, 0)` at the top-left. The exact authored layout belongs in level data and is fixed for the prototype.

## 4. Planning preview

To ensure the slice tests a choice rather than blind luck:

1. On first load and every restart, all panel contents are visible during a three-second planning preview.
2. Input is disabled during preview.
3. Panels then conceal simultaneously and the flip budget appears as 4.
4. The player must remember or reason from the preview.

This is a prototype teaching mechanism, not a commitment that the commercial game will be memory-based. Mechanical viability testing will compare alternative clue systems later.

## 5. Turn rules

1. The player selects one concealed panel with mouse or touch.
2. If the game is awaiting input and at least one flip remains, one flip is deducted immediately.
3. The selected panel becomes revealed and cannot be selected again.
4. Freddy performs the reaction associated with the content.
5. The content effect resolves.
6. Win/loss conditions are evaluated.
7. If the puzzle continues, input becomes available again.

Inputs received during flip/reaction/effect resolution are ignored. A single selection can never consume more than one base flip.

## 6. Content behavior

### Empty

- Freddy gives a brief neutral/disappointed reaction.
- No resource or objective effect.

### Extra Flip

- Freddy gives a positive reaction.
- Add exactly one flip after the base flip cost is deducted.
- Net flip change for revealing this panel is zero.

### Key

- Freddy collects/displays the Key.
- Set `HasKey = true`.
- If the Exit was previously revealed, unlock it and complete the puzzle after the Key reaction.

### Exit

- If `HasKey = true`, Freddy celebrates and the puzzle completes.
- If `HasKey = false`, show a locked reaction and keep the Exit revealed.
- A revealed locked Exit unlocks automatically when the Key is later revealed.

## 7. Win and loss

### Win

The puzzle is won when both conditions are true:

- the Key has been revealed; and
- the Exit has been revealed.

On win, disable board input and show a success overlay with Restart.

### Loss

After all effects and win checks resolve, the puzzle is lost when:

- remaining flips equal zero; and
- the win condition is false.

On loss, disable board input and show a failure overlay with Restart. Remaining concealed contents may be shown only after the loss state is final.

Win takes precedence over loss when the final flip satisfies the objective.

## 8. Freddy presentation contract

The first slice may use primitive or temporary visuals. Freddy needs distinguishable states, not production animation:

- Idle/ready
- Flip anticipation
- Empty reaction
- Extra-flip reaction
- Key reaction
- Locked-exit reaction
- Win celebration
- Loss reaction

Reaction duration must be data-configurable. A developer option may accelerate or skip reactions for testing. Game rules must not depend on animation timing.

## 9. Interface requirements

- Clearly show current flip count.
- Clearly state “Find the Key, then reveal the Exit.”
- Distinguish concealed, revealed, disabled, and selected/resolving panels.
- Support mouse click and single-finger tap.
- Prevent accidental double activation.
- Provide Restart during terminal states; an always-visible Restart is optional for this slice.
- Fit without scrolling at the supported minimum browser viewport selected during implementation.

## 10. Deterministic domain state

Minimum domain state:

- level identifier and version;
- board dimensions and authored contents;
- revealed coordinates;
- remaining flips;
- `HasKey`;
- puzzle status: Preview, AwaitingInput, Resolving, Won, or Lost;
- ordered domain-event history for diagnostics/replay.

Given identical level data and ordered valid selections, the domain-event sequence and final state must be identical.

## 11. Required domain events

- `PreviewStarted`
- `PreviewCompleted`
- `PanelFlipRequested`
- `FlipSpent`
- `PanelRevealed`
- `ContentEffectApplied`
- `FlipGranted`
- `KeyCollected`
- `ExitFoundLocked`
- `ExitUnlocked`
- `PuzzleWon`
- `PuzzleLost`

Names may change in the architecture ADR, but observable meanings and order must remain testable.

## 12. Edge-case decisions

- Selecting outside the board: ignored, no event, no cost.
- Selecting a revealed panel: ignored, no cost.
- Selecting while previewing/resolving/terminal: ignored, no cost.
- Extra Flip on the last available flip: effect resolves before loss evaluation, so play continues with one flip.
- Key on the last flip with Exit already revealed: win.
- Exit on the last flip with Key already held: win.
- Key on the last flip without Exit revealed: loss after Key effect, because the objective remains incomplete.
- Restart: resets every domain and presentation state and begins a new identical preview.

## 13. Acceptance tests

### Domain automation

1. Initial state has 16 concealed panels and 4 flips.
2. Preview completion enables input without changing flips.
3. Valid reveal deducts exactly one flip.
4. Re-revealing or invalid-state input changes nothing.
5. Extra Flip produces a net-zero flip change.
6. Key then Exit wins.
7. Exit then Key wins and emits locked/unlock events in order.
8. Final-flip win is Won, never Lost.
9. Zero flips without both objective panels is Lost.
10. Restart restores byte-for-byte equivalent logical initial state.
11. Replaying the same valid selections produces the same ordered events.

### Unity/manual validation

1. A tester can state the objective after reading the screen.
2. Preview visibly exposes all contents for approximately three seconds and blocks input.
3. Mouse and touch each activate exactly one panel.
4. Every content type has a distinct Freddy reaction.
5. Reactions cannot cause extra flips or duplicate effects.
6. Win, loss, and restart work in Windows and WebGL development builds.
7. No gameplay rule changes when reaction speed is accelerated.

## 14. Explicit exclusions

- Bombs, springs, hazards, chains, procedural generation, scoring, progression, saves, achievements, Steam integration, final art/audio, localization, analytics, controller input, purchases, and online services
- Final clue system or proof of long-term puzzle depth
- Public deployment

## 15. Open design questions after this slice

1. Replace or supplement preview memory with deduction clues?
2. Should an early Exit remain revealed, reconceal, or impose a consequence?
3. How should Freddy occupy or move across the board, if at all?
4. Which objective families create sufficient depth for mechanical viability?
5. What target turn and level duration supports the intended commercial price?

## 16. Approval and change control

The specification is approved for architecture planning. Material changes to rules, scope, acceptance tests, or exclusions require a recorded revision and Studio Director approval.

