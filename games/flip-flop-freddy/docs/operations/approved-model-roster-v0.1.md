# Approved Model Roster

**Version:** 0.1  
**Date:** 2026-08-20

## Local candidates installed by approval

| Model | Verified local size | Intended use | Status |
|---|---:|---|---|
| qwen2.5-coder:14b | 8.37 GB | Plain-C# drafts, tests, refactoring, code review | Installed; smoke test passed; representative benchmarks required |
| qwen3.5:9b | 6.14 GB | Design drafts, extraction, QA ideas, summaries, possible visual review | Installed; smoke test passed with reasoning budget; representative benchmarks required |

Installation and smoke testing incurred USD $0 direct monetary cost. Neither model is authorized to make unsupervised production changes, approve costs, publish, or accept milestones.

## Hosted escalation candidates

PR-0001 authorizes up to USD $10.00 total OpenRouter consumption under its limits. No call is permitted until the Studio Director names the permitted model(s), secure key configuration is complete, and the existing-balance record is complete.

| Previously proposed model | Intended use |
|---|---|
| qwen/qwen3-coder-30b-a3b-instruct | Routine hosted code escalation |
| qwen/qwen3-coder-next | Harder agentic/multi-file coding |
| deepseek/deepseek-v3.2 | Architecture and adversarial QA/reasoning |

Current prices must be checked at execution time. The purchase-request ceiling overrides model/provider defaults.

The table above is retained for comparison only. The Studio Director's named-model restriction controls actual usage.

## Default routing

1. Use the smallest benchmarked local model that meets the task class.
2. When OpenRouter is needed, use a capable free model before any metered model.
3. Use included Codex capacity for integration, higher-risk work, and Director-facing synthesis.
4. Use the Director-named paid OpenRouter model only when free/local/included routes are inadequate and the call fits PR-0001.
5. Compile, test, or independently review all material output.

Current proposed free OpenRouter benchmark: `moonshotai/kimi-k2.6:free`. Current paid-model name supplied by the Director is “MoonshotAI: Kimi A3,” which requires exact-slug confirmation before use.
