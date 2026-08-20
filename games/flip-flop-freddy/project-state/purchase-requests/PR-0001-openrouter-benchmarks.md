# Purchase Request PR-0001 — Controlled OpenRouter Benchmarks

- **Status:** Active
- **Approved:** 2026-08-20 by Studio Director in the Codex task
- **Item/service:** Metered OpenRouter model usage
- **Business purpose:** Benchmark inexpensive coding and reasoning models and provide controlled escalation through Milestone 1
- **Milestone/work package:** Milestone 0 model routing and Milestone 1 technical walking skeleton
- **Vendor/provider:** OpenRouter
- **One-time maximum:** USD $10.00 total consumption (increased by Studio Director on 2026-08-20)
- **Recurring cost:** None authorized
- **Per-request ceiling:** USD $0.10 estimated maximum
- **Budget review threshold:** Stop and review at USD $1.50 cumulative usage
- **Automatic retries:** Not authorized when they could exceed the per-request ceiling
- **Automatic recharge:** Not authorized
- **Approval expiration:** 2026-10-01
- **Zero-cost alternative:** Local Ollama models and included ChatGPT/Codex capacity
- **Expected benefit:** Determine whether inexpensive hosted models reduce effective implementation/review cost
- **Credential policy:** Key must remain in user-level secret storage and must never enter Git, chat, logs, builds, or client-side code
- **OpenRouter account balance reported by Director:** USD $16.15 on 2026-08-20
- **Project-authorized portion:** Maximum USD $10.00; the remaining balance is outside project authority
- **Preconditions before paid call:** Confirm current Kimi K3 price and estimate the request below the USD $0.10 per-request ceiling
- **Actual spend to date:** USD $0.00
- **Authorized budget remaining:** USD $10.00
- **Routing rule:** Use a capable free OpenRouter model first. Escalate to the Director-named paid model only when the free result fails the task acceptance criteria or benchmark threshold.

## Approved OpenRouter route

- First currently verified free coding route: `cohere/north-mini-code:free`, while available and benchmark-capable
- Preferred paid model: `moonshotai/kimi-k3`

Another paid model requires a recorded amendment or a new purchase request.

**Director restriction added 2026-08-20:** The Studio Director restricts paid OpenRouter usage to MoonshotAI Kimi K3, which previously performed well during the Ms. Pac-Man project. “Less expensive” is measured primarily against Anthropic's current flagship tier, not against every lower-cost model.

**Name confirmed:** `moonshotai/kimi-k3`.

**Free-route update:** `moonshotai/kimi-k2.6:free` was reported unavailable by OpenRouter on 2026-08-20. `cohere/north-mini-code:free` completed the no-cost integration smoke test.

At approval-time verification, OpenRouter listed Kimi K3 at approximately USD $2.90/M input and $14/M output versus Anthropic Claude Opus 5 at $5/M input and $25/M output. Prices must be rechecked before calls.
