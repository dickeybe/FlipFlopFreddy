# Journey discovery v0.1 — bounded implementation specification

Date: 2026-09-04. Scope: Director-approved hidden discoveries, no timed route preview; environmental hints permitted. Concrete layouts and budgets below are design assumptions for playtest, not milestone acceptance. Preserve the existing memory mode and its tests unchanged. This specification supersedes memory rules only for the new isolated discovery mode.

## Goal and information

Presentation amendment, 2026-09-04: Director requested small symbols instead of board words. Board uses `?` supplies, `!?` risky debris, `+` energy, `=` plank/bridge, `!` hazard, `~` water, `>` crossing, `o` start and `*` destination. The HUD retains a compact legend and plain-language outcome explanations. Symbols are deliberately font-safe placeholders; no hidden effect is encoded before reveal. This changes presentation only.

Guide Freddy to the finish by crossing every row in order. Three panels per row: lane 1 is a visibly marked crossing; lanes 0 and 2 are hidden caches. The crossing marker is not an item reveal. Show dry/water crossings throughout the board so the resource goal is understandable. Only the current row is selectable. Freddy advances automatically on crossing; completed-row caches cannot be collected afterward.

No countdown or safe-route preview. Before play explain: "Reach the finish. Crossings and searches cost 1 flip. Search covered caches for energy or planks. Water needs a plank. Storm debris may cost extra flips."

Cache contents stay hidden until flipped. No exact item icons, item-specific colors, accessibility labels, hover text, or pre-reveal animations. Two truthful environmental hint categories:

- Washed-up supplies: may contain energy or a plank, never a hazard.
- Storm debris: may contain energy or a hazard, never a plank.

Use the same appearance for both possible contents within a category. Show the category legend permanently. These are possibilities, not probabilities: layouts are authored, never randomized in this slice. Contents naturally become known on retry; do not claim endless replayability.

Both caches in a row may be searched, once each, before crossing. Searching is optional. This replaces the earlier proposed one-cache restriction: an unlucky first search must not lock out the needed plank. On a water row, supplies guarantee a local plank; resource foresight remains useful but does not require guessing which cache is essential. The player chooses whether to explore, accept a disclosed hazard risk, or preserve flips and cross.

## State and action order

State: ready/playing/won/lost, round index, completed rows, remaining flips, plank count, and per-panel revealed flags. Ready has an explicit Start action, not a timer. Initial planks = 0. No inventory capacity, crafting interface, manual movement, physics-driven rules, or special abilities beyond the two resources in v0.1.

Every selection resolves atomically in plain C#:

1. Reject outside Playing, non-current row, invalid lane, or previously revealed panel with no changes or cost.
2. Reject a water crossing with zero planks, without revealing/spending; explain "Search the supplies for a plank." The player may still search its caches.
3. Spend 1 flip and mark the panel revealed.
4. Resolve exactly one effect: Energy adds 2 flips; Plank adds 1 plank; Hazard subtracts 1 additional flip (floor 0); Dry crossing advances one row; Water crossing consumes 1 plank and advances one row.
5. Reaching the finish wins even at zero flips. Otherwise zero flips loses, with a reason showing the last cost/effect. RemainingFlips never goes negative. Only successful crossing changes Freddy's position.
6. Return authoritative outcome/events for the presentation. Animation does not spend resources or determine success. The view gates clicks while presenting an outcome; domain terminal and duplicate guards still apply.

Examples: Energy with 1 flip leaves 2 (`1 - 1 + 2`), so it prevents loss. Hazard with 1 flip leaves 0 and loses. Water with 1 flip and 1 plank wins if it is the final row. A blocked water attempt never consumes the last flip.

No new score/rank economy: display current round, completed rounds, row progress, flips, and planks. Next Round only after a win; final win completes the three-round set. Retry restores the current authored round, all caches, initial flips, and zero planks; it preserves completed earlier rounds. Restart Set clears progress and starts round 1 in Ready. Terminal input cannot farm resources. No persistence across sessions.

## Authored layouts (zero-based rows and lanes)

Notation: E = Energy, P = Plank, H = Hazard; S = washed-up supplies, D = storm debris. The table is implementation data, not player-facing content. Lane 1 is always the crossing. Each cache's hint is explicitly included.

| Round | Initial flips | Row | Lane 0 cache | Crossing | Lane 2 cache |
| --- | ---: | ---: | --- | --- | --- |
| 1: First discoveries | 6 | 0 | E / D | Dry | H / D |
| 1 | 6 | 1 | H / D | Dry | E / D |
| 1 | 6 | 2 | E / D | Dry | H / D |
| 2: Supplies for water | 5 | 0 | E / D | Dry | H / D |
| 2 | 5 | 1 | P / S | Water | E / S |
| 2 | 5 | 2 | H / D | Dry | E / D |
| 3: Two bridges | 6 | 0 | H / D | Dry | E / D |
| 3 | 6 | 1 | E / S | Water | P / S |
| 3 | 6 | 2 | E / D | Dry | H / D |
| 3 | 6 | 3 | P / S | Water | E / S |

Manual witness sequences (C = cross, L/R = search that side; semicolons separate rows):

- Round 1: `C; C; C` ends with 3 flips. One optional hazard plus all crossings still succeeds with 1 flip.
- Round 2: `C; L,C; C` ends with 1 flip. Searching both water supplies in either order instead ends with 2 flips.
- Round 3: `C; R,C; C; L,C` wins on the last flip. Searching both supplies at each water row, in either order, ends with 2 flips.

These witnesses are arithmetic design checks, not executed test results. Essential plank discovery never has a hazardous alternative in the same row. A player can fail by spending too much on optional, explicitly risky debris, but not because the necessary water supplies require a blind hazardous guess. Energy opportunities may be skipped; that is a deliberate budget decision, not a required secret path.

## Acceptance checks and playtest hypotheses

- Automated: all witnesses win; both search orders for every necessary supply pair win when optional debris is skipped; the final round's last-flip win works.
- Automated: cost before reward, hazard floor, blocked water no-op, duplicate/out-of-row rejection, plank consumption, terminal guards, retry, next round, restart, and deterministic replay.
- Presentation: hidden content has no exact-content leak; cache flip shows item and signed budget effect; water bridge appears before Freddy crosses; rejected crossing gives actionable text. HUD updates from resolved state.
- Regression: memory mode remains separately accessible and unchanged. Keep current camera/mouse controls and Freddy assets; no unrelated art, build-setting, or published-site changes.
- Manual target-platform verification remains required; Editor tests alone are not WebGL verification.
- Hypothesis: hidden rewards plus honest broad hints are more engaging than memorization. Ask whether searches feel chosen or arbitrary, whether players can explain a loss, and whether an extra search is interesting rather than busywork. If not, revise the design before adding more items or maps.

## Work record

Owner: Game Designer consultation; sole file ownership for this document. Provider: OpenAI/Codex; exact model variant not exposed to this agent. Cost classification: local documentation only, no separately invoked metered API, purchases, Unity execution, or publication. Time: 2026-09-04 consultation turn; precise duration not measured. Verification: read current AGENTS.md and prior journey rules; manually checked resource arithmetic above. Unresolved: Director fun/readability acceptance, final budgets, and whether risk/reward is sufficiently meaningful. No implementation or test-pass claim.
