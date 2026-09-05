# WP-0109 — Stepping-stone journey prototype

Implementation design, 2026-09-02. Director approved WP-0109 and automatic movement after useful flips. The specific route layouts below are prototype assumptions to validate, not final production design.

## Goal and interaction

Guide Freddy from the START island to the FINISH island. Each row has three stepping stones and exactly one safe stone. Study the illuminated route during a timed preview, then flip a stone in the highlighted next row. Correct flips move Freddy automatically; incorrect flips cost one flip but leave him in place. Future and completed rows cannot be selected. All rows must be crossed in order. There are no keyboard movement controls or physics-dependent rules.

The last safe stone is the destination. This replaces Key/Exit search only in the new isolated prototype, not the accepted legacy puzzle. Outcomes are deterministic plain C#; animation never decides success or advances the route. The input gate stays closed during preview and animation.

## Set and economy

One in-session set has three rounds, with safe lane sequences (zero-based): [1,0,2], [0,2,1,2], [2,0,1,0,2]. Initial flips are 5, 5, and 6 respectively. Preview lasts 6, 6, and 7 seconds. UI explains route length and the permitted mistakes, rather than displaying an unexplained flip allowance.

A safe move or a wrong flip costs one flip. Repeated reveals and invalid input cost nothing. Winning on the last flip takes precedence over loss. No resource pickups, secret scoring, or random board generation in this slice.

Each completed round awards 100 + 25 per unused flip (maximum set score 400). Rank is Gold for 400, Silver for at least 350, Bronze otherwise. Retry resets only the current round; won rounds cannot be farmed for score. Next Round is available only after a win; Set Complete only after round three. Restart Set clears all progress. Rank and progress are not saved between sessions.

## Presentation

Desktop input update 2026-09-03 supersedes the six camera buttons: right-drag over board rotates, wheel over board zooms, R resets, V toggles viewpoint. Only gameplay buttons remain; top hint lists controls and current toggle destination. Focus loss cancels drag, starting outside the board does not capture it, and left-click while right button is held cannot select a stone. Context menu suppressed only on the web canvas. No touch-camera gesture support in this desktop pass.

Camera revision approved 2026-09-03: default perspective projection, 38-degree elevation and 25-degree yaw; fit the current board at default zoom. Six on-screen camera controls support mouse/touch without capturing movement gestures. Yaw limited to -60..60 degrees; distance multiplier .8..1.4. Reset View restores the fitted board; new rounds reset camera. Optional Freddy View hides his renderers and positions the camera at approximate eye height, facing along the public route direction (not a hidden safe target). It is an exploratory view, not a new movement mode. Labels face the camera. Returning to Board View restores the character. No larger environment or clue mechanic introduced.

Fixed angled top-down camera; blue water, warm island bases, teal stones, gold safe-route symbols, coral mistakes. Start and destination remain visible. A persistent HUD shows route rows crossed, remaining flips, round/set score, next action, and result explanations. Text/symbols accompany colors. Player starts the preview explicitly after reading instructions.

Reuse the existing colored Freddy prefab and controller without editing art assets. A transform wrapper moves him between revealed safe stones. Wrong choices produce a clear shake/reaction; successful moves light a trail. Win uses existing animation, wrapper hops, celebratory particles and prominent text; loss uses existing reaction and an explicit retry explanation. This is prototype motion, not newly authored rig animation. Finish and set banners provide an outcome independent of Freddy's animation.

## Isolation and verification

### Visibility revision (Director requested, 2026-09-02)

Dimensional follow-up: rock foundations extend from below water to the stone caps; start/finish islands have layered shallows, rock, rounded shores and aligned landing surfaces. Bridges retain continuous decks with individual planks, longitudinal beams and four supports. All added detail colliders are disabled. Warm directional light requests soft shadows; cooler flat ambient light increases face contrast and is restored on view teardown. Actual shadow rendering depends on the existing URP platform asset; no global render-pipeline setting is modified. No water animation or new rules in this pass.

Retain the same three-round memory rules. Reduce header/footer occupancy so the board camera uses 76% of canvas height (previously 62%); tighten camera padding while keeping start/finish visible. Web canvas fills its available frame; site chrome becomes a compact header and thin border. Successful moves create continuous .55-unit-wide crossing decks before Freddy moves, with overlapping stone endpoints. Start and finish connections are included. Deck colliders are disabled; they must not intercept tile selection. Misses create no deck. Rebuilding a round clears all decks. Existing celebration motion/effects remain unchanged.

Next design topic, not part of this revision: clue-led route discovery with one water obstacle and a plank/tool interaction. No inventory or tool rules are introduced yet.

New Journey domain, view, editor menu, and scene; legacy puzzle rules, scene, build settings, and Freddy source assets remain untouched. Local build uses only the new scene and ignored build output. No Sites update. Test state transitions, blocked inputs, win-on-last-flip, retry, set advance, score, deterministic replay, and authored route solvability. Unity playtest and Director fun/readability assessment remain required before acceptance.
