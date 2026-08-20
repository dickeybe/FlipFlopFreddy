# OpenRouter Integration

**Status:** Active under PR-0001  
**Verified:** 2026-08-20

## Secret handling

- The API key is stored only in local ignored file `secrets/openrouter.key`.
- The key file is excluded by the repository's `secrets/` ignore rule.
- The key must never be printed, logged, committed, placed in Unity assets, or shipped in Windows/WebGL builds.
- Automation reads the key only for the lifetime of a request and removes the in-process variable afterward.
- Rotate/revoke the key through OpenRouter if exposure is suspected.

The file approach is necessary because Codex commands run under an isolated Windows account that cannot inherit the Studio Director's user environment variables.

## Connectivity

Windows Schannel calls from the sandbox fail before HTTP with `SEC_E_NO_CREDENTIALS`. Python 3.13's OpenSSL-backed `urllib` path successfully reaches OpenRouter and is the approved local transport until the environment changes.

## Free-route smoke results

| Route | Result | Tokens | Reported cost |
|---|---|---:|---:|
| `moonshotai/kimi-k2.6:free` | Unavailable; OpenRouter reports paid slug only | 0 generated | USD $0 |
| `poolside/laguna-s-2.1:free` | HTTP 429 free-tier rate limit before generation | 0 generated | USD $0 |
| `cohere/north-mini-code:free` | Passed exact `READY` control | 44 total | USD $0 |

## Active route

1. Local benchmarked Ollama model when adequate.
2. `cohere/north-mini-code:free` for appropriate free coding work while available.
3. Other live free candidates only after a bounded smoke test.
4. Included Codex capacity for integration and high-risk synthesis.
5. `moonshotai/kimi-k3` for approved paid escalation under PR-0001.

Free availability and pricing are dynamic and must be checked at call time. A free-route failure is not permission to switch to paid automatically; the task must justify escalation and remain within the purchase request.

