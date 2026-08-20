# Model Routing Baseline

**Version:** 0.1  
**Status:** Working baseline; no local model approved for autonomous production changes  
**Date:** 2026-08-20  
**Cost:** USD $0

## Purpose

Establish a conservative starting route for AI-assisted work using installed, no-cost local models and existing included Codex capability. This is not a permanent model selection; models are promoted by task class only after representative benchmarks and human review.

## Authority constraints

- Paid OpenRouter use is not authorized.
- OpenAI API use is not authorized.
- `kimi-k2.7-code:cloud` is excluded from local/no-cost routing because its manifest is cloud-backed.
- Local inference may be used for bounded benchmarks and low-risk drafts.
- No local model may commit code, approve spending, publish, or accept milestones autonomously.

## Verified local candidates

| Candidate | Approximate local size | Proposed task class | Initial status |
|---|---:|---|---|
| qwen2.5-coder:latest | 4.36 GB | Small C#/test drafts, code explanation | Candidate; supervision required |
| starcoder2:3b | 1.59 GB | Very small completion/format tasks | Unbenchmarked |
| codellama:latest | 3.56 GB | Legacy comparison baseline | Unbenchmarked; lower priority |
| gemma3:4b | 3.11 GB | Summaries, classification, formatting | Unbenchmarked |
| gemma3:12b | 7.59 GB | Design/document review | Unbenchmarked |
| gpt-oss:20b | 12.85 GB | Reasoning and adversarial review | Candidate; output-budget configuration unresolved |
| deepseek-r1:14b | 8.37 GB | Reasoning comparison | Unbenchmarked |
| deepseek-r1:32b | 18.49 GB | High-cost local reasoning comparison | Deferred; exceeds GPU VRAM footprint |
| qwen3.6:latest | 22.29 GB | General/code reasoning | Deferred; exceeds GPU VRAM footprint |
| llama3.3:latest | 39.60 GB | General reasoning | Deferred; substantially exceeds GPU VRAM footprint |

Vision models and project-specific custom models are excluded from the initial text/code route.

## Initial benchmark evidence

### MB-001 — Qwen 2.5 Coder

- Task: produce a plain-C# immutable coordinate, pure orthogonal-neighbor function, and five concise edge-case test names
- Settings: temperature 0, output budget 500
- Runtime: 14.11 seconds
- Result: generated a plausible Unity-independent C# record and correct basic neighbor logic
- Defects: ignored “test names only,” emitted full xUnit-style bodies, omitted required using/context, and exhausted the output budget mid-test
- Assessment: useful for bounded drafts, but instruction/format compliance and completion must be checked by tests and human review

### MB-002 — GPT-OSS 20B

- Task: identify the largest design flaw in an overly random 4×4 key/exit puzzle and recommend a minimal deterministic fix
- Settings: temperature 0; output budgets of 250, 350, and 800 across diagnostic attempts
- Runtime: 2.90 to 23.36 seconds per substantive attempt
- Result: the model consumed the available generation budget in its `thinking` field and returned an empty final response; an 80-token exact-`OK` control succeeded
- Assessment: model installation and API operation are healthy, but it is unsuitable for routine routing until thinking/output-budget behavior is configured and benchmarked

## Provisional routing table

| Work type | Primary route | Fallback | Required controls |
|---|---|---|---|
| Producer synthesis and Director-facing decisions | Included Codex | Human Studio Director | Durable records; explicit decisions |
| Architecture and high-risk code | Included Codex | Qwen draft only | Tests, review, ADR; one writer |
| Small plain-C# draft | Qwen 2.5 Coder candidate | Included Codex | Compile/test and human review |
| Formatting/classification | Gemma 3 4B candidate | Included Codex | Schema validation |
| Game-design draft | Gemma 3 12B candidate | Included Codex | Designer rubric and Director review |
| Adversarial reasoning review | GPT-OSS 20B after configuration | Included Codex | Must return complete final answer |
| Visual analysis | Deferred | Included vision-capable tool | Provenance and privacy review |
| Commercial/current research | Included Codex with authoritative web sources | None yet | Citations; current sources |

“Included Codex” means existing plan capacity, not the separately funded OpenAI API.

## Promotion criteria

A model may be promoted for a task class only after at least three representative tasks demonstrate:

1. complete instruction following;
2. acceptable factual/coding correctness;
3. passing automated validation where applicable;
4. no undisclosed external/cloud execution;
5. acceptable runtime and local resource use;
6. lower effective cost than the fallback after review and rework.

## Next benchmark tranche

1. Qwen 2.5 Coder: compile and test a small domain task with a strict output schema.
2. Gemma 3 4B: structured extraction/status-summary task.
3. Gemma 3 12B: design critique against an explicit rubric.
4. GPT-OSS 20B: configure reasoning budget so a complete answer is returned.
5. Codex: use the same tasks as the quality reference, recording included-plan usage as direct monetary cost USD $0.

No paid-provider benchmark is proposed at this stage.

