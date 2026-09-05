# Studio Agent Rules

These rules apply to every contributor and agent in this repository.

## Authority

- The Studio Director alone approves spending, paid API usage, external publication, commercial commitments, and milestone acceptance.
- Automatic spending authority is USD $0.
- Existing balances and subscriptions are not authorization to consume metered funds.
- Never store credentials, tokens, payment data, or private keys in the repository.

## Work protocol

- Work from a bounded work package with acceptance criteria and a cost classification.
- Record assumptions, files changed, verification, time, model/provider, cost, risks, and unresolved decisions.
- Keep at most two agent tasks active concurrently.
- Do not use parallel writers on overlapping Unity scenes, prefabs, settings, or code.
- Preserve user work and report failed verification honestly.

## Architecture and quality

- Keep puzzle rules in deterministic plain C# without Unity dependencies.
- Given the same level, seed, and input sequence, domain outcomes must be identical.
- Put platform-specific behavior behind interfaces.
- Do not claim completion without tests or documented manual verification.
- P0/P1 defects block milestone acceptance unless the Studio Director accepts the risk.
- Approved specifications and decision records outrank chat discussion.

## Unity advisory reviews

- The Technical Architect serves as Unity adviser; use `studio-kit/policies/unity-advisory-review.md` before material Unity approach recommendations. Unity implementers and QA use the same evidence and determinism checks when reviewing the resulting work.
- This review requirement does not authorize new agents, paid usage, implementation, publication, or milestone acceptance.
