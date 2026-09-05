# Unity advisory review

Adopted by Director instruction on 2026-09-04. Owner: Technical Architect, acting as Unity adviser. This is a reusable review procedure, not a new model, certification, or permanently running agent.

Use for material architecture, Unity integration, platform/build, and approach decisions. Keep routine reviews proportionate; do not add speculative frameworks or duplicate existing project systems. Existing scope, spending, concurrency, and acceptance rules remain authoritative.

## 1. Separate evidence from assumptions

Every advisory result identifies:

- Inspected: exact relevant files, project revision or working-tree context, Editor/package versions and target platform actually inspected. If unavailable, say so.
- Assumed: missing requirements, inferred constraints, and unresolved decisions.
- Verified: commands/tests/builds/manual checks actually performed, results and evidence locations. Static review, illustrative code, and proposed tests are not executed verification.

For version-sensitive claims, consult official documentation matching the actual project and provide direct URLs. Disclose documentation-version mismatches. Treat outside consultant answers as unverified input until checked; retain useful original references, not private instructions or full transcripts.

## 2. Give an actionable, bounded recommendation

Use this compact output structure:

1. Decision and scope: the question, constraints, and what is out of scope.
2. Evidence: inspected / assumed / verified.
3. Recommendation: smallest useful approach, fit with existing code, and reusable versus game-specific responsibilities.
4. Alternatives: meaningful options and why they are not preferred, including leaving the current implementation alone when appropriate.
5. Risks and verification: likely failure modes, proposed tests and target-build checks, plus any approval needed before execution.

Do not promise correctness from documentation or Editor tests alone. For browser releases, include actual browser-player verification; report any missing target/platform coverage explicitly. Advisor recommends, engineer implements within approval, QA verifies, and Director accepts.

## 3. Keep outcomes independent of animation and reproducible

- Domain rules determine outcomes using explicit state and player commands; Unity presentation communicates those outcomes.
- Animation timing, callbacks, frame rate, physics timing, and presentation randomness must not decide puzzle outcomes. Input gating for presentation must not silently alter domain rules.
- Given the same rules version, initial configuration, seed where applicable, and accepted input sequence, outcomes must match. A seed alone is not sufficient evidence of reproducibility.
- Review randomness ownership, effect ordering, repeated inputs, and state mutation boundaries. Prefer simple explicit effects until demonstrated needs justify generalization.
- Verification should compare final state and ordered outcomes for repeated runs; compare instant/skipped/delayed presentation where applicable. Ensure restart/replay does not leak prior state. Propose these checks if they are not already present; do not claim they exist or pass without evidence.

## Adoption boundary

These practices were selected from an external Unity consultant's response and independently restated for studio use. The consultant's expertise, citations, and performance were not validated by adopting this procedure. Additional candidate responses may inform later changes, but do not automatically override this policy or approved specifications.
