# WP-STUDIO-0002 — Discovery prototype specialist handoff

Date: 2026-09-04. Status: In progress; preparation only, not milestone acceptance.

## Authority and scope

Director requested returning to game development and putting the studio agent team into operation. Earlier direction favors item discovery over route memorization. This bounded package prepares the design and technical handoff; it does not silently replace WP-0109's still-recorded memory-preview acceptance criteria.

Acceptance: obtain a concrete design consultation, document the specification delta, assign non-overlapping implementation and QA responsibilities, and present any material unresolved choice before runtime changes.

No paid API calls, new purchases, publication, commits, character rework, or WP-0110 planning. Current local playable remains untouched.

## Team protocol

- Main agent acts as coordinator: inspect existing state, consolidate proposals, record scope and evidence.
- Game Designer: read-only bounded proposal for clues, flips, pickups, hazards, water crossing, solvability and win/loss order.
- Technical Architect / Unity adviser: next review of approved design against current code using `../policies/unity-advisory-review.md`; distinguish inspected, assumed and verified claims.
- Unity Engineer: only after specification reconciliation, implement approved domain/presentation changes in assigned files; preserve prior prototype.
- QA Engineer: after implementation, independently review deterministic outcomes, target build, reset, regressions and player feedback; no implementation acceptance inferred from role labels.
- At most two active tasks including coordinator. Specialists run sequentially beside coordination, not as simultaneous overlapping writers.

## Execution record

- Main agent inspected WP-0109, current design, JourneySession and JourneyPrototypeView entry points, and existing architect/engineer/QA role definitions.
- Game Designer consultation launched read-only. No other specialist is claimed active.
- Provider: OpenAI Codex, inherited session model; exact model variant unavailable. No Kimi/OpenRouter calls. Included session usage not cost-measured.
- Time: interactive preparation pass; elapsed time not separately measured.
- No runtime verification performed; existing test totals are historical.
- Risks: discovery mechanics change the current specification; exact rules require reconciliation before coding. Adviser procedures alone do not establish team effectiveness.

## Designer consultation result

Read-only consultation completed. Proposed isolated discovery mode retains the existing board, connections, camera and character; memory mode remains unchanged. Per row, choose at most one of two supplies (+2 flips or one plank), then cross dry terrain, marked rough terrain (one extra flip cost), or water (one plank required). Supply choices may be skipped. All clues remain visible and truthful; this tests resource planning rather than hidden random penalties.

Each valid flip costs one; apply its complete effect before checking final-island win, then zero-budget loss. Invalid/repeated actions and water without a plank cost nothing. Unrecoverable missing-plank state must produce an explained loss. Retry resets the round; restart clears the set. Teach energy, then water, then combined terrain over no more than three rounds. Budgets/layouts and at least two final-round winning plans require verification, not assumed solvability.

Historical proposal only: Director subsequently rejected exact visible contents and approved hidden discovery implementation. Superseded by `games/flip-flop-freddy/docs/design/journey-discovery-v0.1.md` and `games/flip-flop-freddy/project-state/work-packages/WP-0109-discovery-amendment.md` (paths relative to repository root). Game Designer completed that revision; Technical Architect review follows. Documentation readback completed; no runtime test evidence belongs to this preparation record.
