# Purchase Request PR-0001 — Controlled OpenRouter Benchmarks

- **Status:** Approved; activation pending secure key configuration and balance record
- **Approved:** 2026-08-20 by Studio Director in the Codex task
- **Item/service:** Metered OpenRouter model usage
- **Business purpose:** Benchmark inexpensive coding and reasoning models and provide controlled escalation through Milestone 1
- **Milestone/work package:** Milestone 0 model routing and Milestone 1 technical walking skeleton
- **Vendor/provider:** OpenRouter
- **One-time maximum:** USD $2.00 total consumption
- **Recurring cost:** None authorized
- **Per-request ceiling:** USD $0.10 estimated maximum
- **Budget review threshold:** Stop and review at USD $1.50 cumulative usage
- **Automatic retries:** Not authorized when they could exceed the per-request ceiling
- **Automatic recharge:** Not authorized
- **Approval expiration:** 2026-10-01
- **Zero-cost alternative:** Local Ollama models and included ChatGPT/Codex capacity
- **Expected benefit:** Determine whether inexpensive hosted models reduce effective implementation/review cost
- **Credential policy:** Key must remain in user-level secret storage and must never enter Git, chat, logs, builds, or client-side code
- **Preconditions before first call:** Record approximate existing balance; configure key securely; verify cost capture; run one capped smoke request
- **Actual spend to date:** USD $0.00

## Approved candidate models

- `qwen/qwen3-coder-30b-a3b-instruct` for inexpensive routine coding
- `qwen/qwen3-coder-next` for harder agentic coding escalation
- `deepseek/deepseek-v3.2` for architecture and adversarial reasoning

Adding another paid model requires a recorded amendment or a new purchase request.

