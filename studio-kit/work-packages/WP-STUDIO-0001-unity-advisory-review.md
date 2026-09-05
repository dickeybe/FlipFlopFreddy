# WP-STUDIO-0001 — Unity advisory review practices

- Date: 2026-09-04
- Authority: Director requested adoption of the three proposed Unity-adviser practices.
- Scope: repository guidance and reusable review policy only. No game implementation, public GPT integration, agent/model configuration changes, builds, commits, or publication.
- Cost classification: existing Codex session; no additional paid API/service calls or purchases. Exact underlying model variant and session cost unavailable; no claim of zero subscription cost.
- Agent/provider: main Codex agent / OpenAI. No subagents launched.
- Assumption: the existing Technical Architect owns Unity advice; no duplicate role is needed.

## Acceptance criteria

1. Evidence distinguishes inspected facts, assumptions, and executed verification.
2. Advice includes a bounded recommendation, alternatives, risks, and verification requirements.
3. Guidance requires presentation-independent deterministic outcomes and replay evidence.
4. Repository rules route relevant contributors to the policy, without changing existing authority.

## Files

- `AGENTS.md`: required advisory-policy routing.
- `studio-kit/policies/unity-advisory-review.md`: reusable procedure.
- `studio-kit/README.md`: discoverability.
- This work record: scope, evidence, cost, and limitations.

## Verification and status

- Documentation implemented; acceptance remains with the Director.
- Verification: policy and work-record readback confirmed all four criteria are documented; repository routing and README links checked. `git diff --check` passed for tracked changes (line-ending notices only); new Markdown files manually reviewed. No independent agent review performed.
- Runtime tests not applicable: no game/runtime assets or code changed.
- Time: one interactive documentation pass; exact elapsed time not measured.
- Risks: written guidance does not establish adviser quality or prove future compliance; evaluate on actual reviews. External candidate claims remain unverified.
- Deferred: compare further consultant responses when supplied. No gameplay work or milestone acceptance implied.
