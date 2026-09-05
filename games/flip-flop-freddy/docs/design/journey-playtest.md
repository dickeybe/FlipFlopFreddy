# Island Crossing — WP-0109 playtest

## Open in Unity

Use **Flip-Flop Freddy > Journey > Open Top-Down Prototype**, then press Play. Alternatively open `Assets/Scenes/FreddyJourney.unity`. This is a separate scene; the legacy playable scene and default build list stay unchanged.

1. Read the goal: guide Freddy from START to FINISH.
2. Press **SHOW ME THE ROUTE**. Memorize the gold + stones, one per row, left to right.
3. After the countdown, click a stone in the highlighted next row. A safe flip moves Freddy automatically; a wrong flip spends a flip without moving him.
4. Reach FINISH for a celebration and **NEXT ROUND**. Out of flips? Review the revealed route, then **RETRY THIS ROUND**.
5. Complete all three rounds for your set score and rank. **RESTART SET** clears all in-session progress. Closing the game also clears it; saves and online ranking are not implemented.

Score: 100 per won round plus 25 per unused flip. Maximum 400; Gold 400, Silver 350 or more, Bronze below 350. Retrying a failed round keeps prior completed-round scores. Won rounds cannot be repeatedly collected for score within the same set.

## Local browser build

Use **Flip-Flop Freddy > Journey > Build Local WebGL Prototype**. Output is in the ignored `games/flip-flop-freddy/builds/journey-webgl/` directory. Serve it through a local HTTP server, not a file URL. The build command does not publish to Sites or change the legacy build scene list.

## Director review

Visibility revision: check that the larger board is comfortable to read, safe crossings make one continuous path including START/FINISH, misses do not create bridges, and Restart/Next Round clear old crossings. The existing memory rules and celebration are retained; tool-based obstacles are a future extension.

- Is START-to-FINISH and the next available row clear without explanation?
- Does the preview tell you what to remember?
- Do safe and wrong flips communicate different consequences?
- Does Freddy's automatic movement make him part of the puzzle?
- Does the spare-flip explanation make the limit feel justified?
- Are win/loss, next round, and set completion unmistakable?
- Does completing a set and receiving a rank make you want another round?
- Is the fixed-camera presentation readable at your browser/window size?
- Continue with this direction, adjust it, or stop? Why?

This is an intentionally small, primitive-based presentation prototype. Character artwork and animation clips are reused unchanged. New sets, persistent progress, final environment art/audio, and publication changes remain out of scope.
