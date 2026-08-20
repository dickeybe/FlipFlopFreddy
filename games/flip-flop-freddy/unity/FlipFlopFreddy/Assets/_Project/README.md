# Project Source Boundaries

- `Domain/` — deterministic plain C# rules and immutable events; no Unity references
- `Application/` — session/use-case orchestration; depends only on Domain
- `Presentation/` — Unity input, views, animation, audio, and composition
- `Tests/EditMode/` — domain/application tests run in the editor
- `Tests/PlayMode/` — focused Unity integration tests

Do not place game rules in MonoBehaviours or animation callbacks.

