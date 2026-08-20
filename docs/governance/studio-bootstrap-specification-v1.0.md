# Flip-Flop Freddy Studio Bootstrap Specification

**Version:** 1.0  
**Status:** Approved Milestone 0 baseline  
**Date:** 2026-08-20  
**Owner:** Studio Director  
**Working title:** Flip-Flop Freddy (alternate: Freddy Flip Flop)

**Approval record:** Approved by the Studio Director in the Codex task **Flip Flop Freddy - Studio Bootstrap** on 2026-08-20. This approval authorizes Milestone 0 setup under the financial and authority limits in this specification. It does not authorize spending, paid API use, external publication, or commercial commitments.

## 1. Purpose

This document establishes a disciplined, affordable, AI-assisted game studio and uses **Flip-Flop Freddy** as its first project. It is both:

1. a reusable operating framework for future games; and
2. the initial product and delivery plan for Flip-Flop Freddy.

The immediate objective is not to build the full commercial game. It is to reach a series of inexpensive, evidence-based viability decisions while preserving the option to stop, revise, or advance.

## 2. Foundational principles

1. **The Studio Director retains authority.** The human owner approves scope, spending, public releases, commercial commitments, and milestone advancement.
2. **No unapproved expenditure.** Every new monetary commitment requires explicit approval, regardless of amount.
3. **Evidence before scale.** Mechanics, technology, presentation, and market interest are validated in that order before substantial spending.
4. **Playable increments.** Important milestones end in a build the Studio Director can play, preferably both Windows and web.
5. **Durable project memory.** Decisions, specifications, costs, test evidence, and agent outputs live in version-controlled files rather than only in chat.
6. **Provider-neutral AI.** Work is routed among local Ollama models, included ChatGPT/Codex capacity, OpenRouter, and optionally the OpenAI API according to suitability, measured quality, and approved cost.
7. **Separate logic from presentation.** Core game rules remain deterministic, testable plain C#; Unity presents the game and integrates platform services.
8. **Reuse proven practices, not speculative abstractions.** Studio mechanisms become reusable only after Flip-Flop Freddy demonstrates their value.

## 3. Scope boundaries

### 3.1 In scope for bootstrap

- Studio governance and agent responsibilities
- Spending and model-routing controls
- Repository and documentation conventions
- Product vision and first playable definition
- Unity architecture and build strategy
- Windows and browser build feasibility
- QA, time, cost, risk, and decision tracking
- Milestone gates through mechanical and market validation
- A future public website and private studio dashboard plan

### 3.2 Out of scope until approved

- Paid assets, subscriptions, APIs, contractors, advertising, or hosting
- Steam Direct registration or store-page publication
- Public website deployment
- Analytics, mailing lists, or collection of personal information
- Microtransactions, custom checkout, or custom payment processing
- Full production content or final art before viability gates pass

## 4. Product vision: Flip-Flop Freddy

### 4.1 High concept

Flip-Flop Freddy is a compact puzzle game played on a grid of facedown panels. The player spends a limited number of flips to reveal panels. Each reveal may expose an item, hazard, mechanism, or objective component. Freddy appears and reacts to the result, turning an abstract tile puzzle into a character-driven sequence of discoveries and chain reactions.

### 4.2 Intended player experience

The game should create a repeating rhythm:

1. inspect the board and infer possibilities;
2. choose a panel;
3. enjoy a clear flip and Freddy reaction;
4. resolve an item or chain reaction;
5. reconsider the remaining puzzle;
6. complete the objective with limited resources.

The desired emotions are curiosity, anticipation, surprise, comprehension, and satisfaction—not arbitrary luck or opaque failure.

### 4.3 Candidate panel contents

- Empty or neutral panel
- Extra flip
- Key or collection item
- Exit or goal
- Spring that redirects or moves Freddy
- Bomb that affects neighboring panels
- Hazard that removes capability or consumes flips
- Switch, lock, multiplier, teleporter, or pattern marker

These are candidates, not commitments. New elements enter production only when they create distinct decisions and can be taught clearly.

### 4.4 Candidate objective families

- Collect a specified set of items
- Reveal or reproduce a pattern
- Reach an exit after satisfying prerequisites
- Guide Freddy through a sequence
- Trigger mechanisms in the correct order
- Solve within a flip budget

The initial prototype uses one objective family. Additional families are evaluated after the core loop is enjoyable.

### 4.5 Design constraints

- Boards are authored or generated deterministically from a known seed.
- A level must be solvable under its stated rules.
- Player failure must be understandable.
- Randomness may vary presentation or controlled content, but should not invalidate reasoning.
- Freddy’s behavior communicates game state; animation must not obscure rules or slow repeated play.
- Input should work with mouse and touch from the beginning. Controller support is evaluated later.

### 4.6 Presentation direction

The recommended target is a **2.5D presentation**: 2D puzzle logic with a fixed-camera, stylized 3D or layered visual board. This provides expressive panel flips and Freddy reactions while keeping navigation, physics, and camera complexity low.

The first prototype may use primitives, icons, text, and temporary audio. Final art direction is deliberately deferred until mechanical viability is demonstrated.

## 5. Product and commercial assumptions

- Initial commercial platform: Steam on Windows
- Secondary validation/distribution format: browser build
- Initial business model: premium purchase
- Preliminary price exploration: USD $9.99–$14.99
- Initial recommendation: no ads, consumable purchases, loot boxes, or live-service dependency
- Steam should handle storefront checkout, supported payment methods, delivery, refunds, and platform reporting; the game should not implement a custom payment system

All pricing and sales forecasts are planning hypotheses and must be refreshed with current market evidence before commercial commitments.

## 6. Studio organization

The studio is one human supported by specialized AI roles. An agent role is a responsibility boundary, not necessarily a permanently running model.

### 6.1 Studio Director (human)

Accountable for:

- product vision and final priority decisions;
- approval or rejection of every expenditure;
- acceptance of milestones;
- approval of public communication and releases;
- ownership of accounts, credentials, intellectual property, and business records;
- resolution of decisions that materially alter scope, budget, schedule, or risk.

### 6.2 Producer/Orchestrator

Accountable for:

- maintaining the delivery plan and current status;
- converting approved goals into bounded work packages;
- selecting the appropriate specialist role;
- ensuring dependencies, approvals, and acceptance criteria are satisfied;
- consolidating agent output into a coherent recommendation;
- escalating decisions to the Studio Director.

The Producer cannot approve spending or public release.

### 6.3 Game Designer

Owns rules, player goals, progression, level-design grammar, onboarding, difficulty, economy of flips, and playtest hypotheses. Produces testable specifications rather than unconstrained idea lists.

### 6.4 Technical Architect

Owns architecture, dependency boundaries, technical decision records, platform abstraction, data formats, build strategy, and technical risk. Protects deterministic domain logic from Unity-specific coupling.

### 6.5 Unity Engineer

Implements approved, acceptance-tested slices in Unity and C#. Maintains buildability, small changes, diagnostics, and automated tests. Does not independently redefine game rules.

### 6.6 QA Engineer

Creates risk-based test plans, validates acceptance criteria, reproduces defects, checks deterministic behavior, and independently challenges implementation assumptions. QA evidence accompanies milestone builds.

### 6.7 Art and Asset Director

Defines visual requirements, temporary-asset strategy, asset provenance, consistency, and production briefs. Recommends whether an asset should be generated, licensed, commissioned, or built procedurally. Any paid acquisition requires approval.

### 6.8 Commercial Manager

Owns positioning, audience hypotheses, competitive research, store-page strategy, wishlist experiments, launch planning, press materials, and post-launch measurement. Cannot publish or spend without approval.

### 6.9 Financial Controller

Owns budget records, purchase requests, cost categorization, forecast-to-complete, and expense evidence. It verifies financial authorization but cannot authorize its own request.

### 6.10 Model Router

Chooses the least expensive model/provider that has demonstrated adequate performance for the task. Records provider, model, estimated or actual cost, result quality, retries, and escalation rationale.

### 6.11 Web Experience Engineer

Owns the private studio dashboard, public marketing-site implementation, browser-build integration, accessibility, performance, and deployment recommendations. Cannot publish or purchase hosting without approval.

## 7. Agent operating protocol

### 7.1 Standard work cycle

1. Producer creates a work package with objective, scope, dependencies, acceptance criteria, and cost class.
2. Model Router recommends provider and model using benchmark evidence.
3. Financial Controller checks whether the task introduces a monetary commitment.
4. Studio Director approves any expenditure before work incurs it.
5. Assigned specialist performs the work and records artifacts.
6. QA independently validates relevant acceptance criteria.
7. Producer integrates results and prepares a playable build when applicable.
8. Studio Director accepts, rejects, or requests changes.

### 7.2 Concurrency rules

- Default maximum: two active agent tasks at once.
- Only one agent may make overlapping changes to Unity scenes, prefabs, or the same code area at a time.
- Parallel work should be independent and read-mostly, such as design review and test planning.
- The Producer resolves conflicts; agents do not silently overwrite one another.

### 7.3 Agent deliverable requirements

Every material agent result should state:

- the request and acceptance criteria;
- assumptions;
- files or project state changed;
- verification performed;
- unresolved risks or decisions;
- time spent;
- provider/model and monetary cost, if any.

## 8. Financial governance

### 8.1 Absolute rule

**No agent may spend money, activate a paid service, consume paid API credit, initiate a trial that converts to paid, purchase an asset, register a store product, or publish paid advertising without an explicit Studio Director approval tied to a purchase request.**

Existing ChatGPT Plus fees are treated as an existing studio capability, not a new project purchase. The funded OpenAI API balance is a financial asset, not an authorization to consume it.

### 8.2 Purchase request format

Each request receives an ID and records:

- requested item/service;
- business purpose and milestone supported;
- vendor/provider;
- one-time and recurring cost, taxes if known, and currency;
- cancellation or renewal terms;
- alternatives considered, including a zero-cost option;
- expected benefit and evidence;
- maximum authorized amount;
- expiration date of approval;
- decision and Studio Director approval text;
- receipt/invoice location and actual cost.

Suggested authorization syntax:

`APPROVE PR-#### up to USD $X.XX for [purpose], expires YYYY-MM-DD.`

Approval is specific; unused authority does not transfer to another item.

### 8.3 Initial controls

- Auto-authorized project spending: **$0**
- Automatic API recharge: **disabled**
- Paid retry after a failed model call: **not authorized by default**
- Recurring subscriptions: require separate explicit approval
- Pre-viability cash ceiling: **TBD by Studio Director**
- Labor-time accounting rate: **TBD; actual hours are tracked regardless**

### 8.4 Time and expense accounting

Track human and agent-assisted work by date, category, milestone, task, duration, and notes. Expense records should distinguish:

- software and subscriptions;
- API/model usage;
- assets and licenses;
- contractors;
- hardware attributable to the project;
- platform and filing fees;
- hosting/domain/marketing;
- other business expenses.

Records support management and later professional accounting; they do not substitute for tax or legal advice.

## 9. AI provider and model policy

### 9.1 Provider order

For each task, consider providers in this order unless benchmark evidence supports a different route:

1. suitable local Ollama model;
2. capability included in the existing ChatGPT Plus/Codex plan;
3. free or already authorized OpenRouter use;
4. paid OpenRouter model with purchase approval;
5. OpenAI API with purchase approval.

No provider receives secrets in version control. Credentials remain in user-level secret storage or environment configuration.

### 9.2 Routing criteria

The Model Router evaluates:

- task type and risk;
- demonstrated accuracy;
- compilation and test success;
- hallucination or unsupported-claim rate;
- context and tool requirements;
- latency and reliability;
- number of retries;
- human review and rework time;
- direct monetary cost and local compute cost.

The cheapest call is not necessarily the lowest-cost result. Effective cost includes rework and review.

### 9.3 Benchmark suite

Before relying on a model for autonomous work, test it on small representative tasks:

- C# domain implementation with tests;
- Unity integration change;
- game-rule analysis;
- adversarial QA review;
- structured planning/status synthesis;
- commercial research synthesis with citations.

Store prompts, expected outcomes, results, duration, token/cost information where available, defects, and reviewer score. Promotion to a task class requires acceptable results; failure routes upward to a stronger model or to human review.

### 9.4 Configuration assumptions to validate

- Inventory locally installed Ollama models and available hardware.
- Test Codex/Ollama interoperability with a no-cost benchmark.
- Test OpenRouter compatibility in a controlled no-cost or explicitly approved experiment; use an adapter if direct protocol support is incomplete.
- Do not expose provider keys to game builds or browser clients.

## 10. Development and project-management system

### 10.1 Recommended stack

- Engine: installed Unity version, upgraded or standardized only after inspection
- Language: C#
- Rendering: Unity URP, fixed camera, 2.5D target
- Source control: Git
- Remote hosting and planning: GitHub repository and GitHub Projects when authorized/configured
- Large binary management: Git LFS when asset volume warrants it
- Specifications: Markdown in the repository
- Architecture decisions: numbered ADRs
- Automated testing: plain C# domain tests plus Unity Edit Mode/Play Mode tests where appropriate
- Continuous integration: introduced after local builds are stable

### 10.2 Proposed reusable repository structure

```text
studio-kit/
  agents/
  templates/
  policies/
  schemas/
  scripts/
  dashboard/
games/
  flip-flop-freddy/
    docs/
      product/
      design/
      architecture/
      decisions/
      testing/
      commercial/
    unity/
    builds/
    project-state/
```

The physical structure may be adjusted for Unity and Git conventions during repository initialization. The conceptual boundary must remain: reusable studio operations versus game-specific product work.

### 10.3 Source-of-truth hierarchy

1. Approved specifications and decision records
2. Version-controlled project state and financial ledgers
3. Tested implementation and build artifacts
4. Issue/project board derived from the above
5. Chat discussion and exploratory agent output

Chat is the command surface, but it is not the sole permanent record.

### 10.4 Work package states

`Proposed → Approved → Ready → In Progress → Verification → Director Review → Accepted`

`Blocked`, `Rejected`, and `Cancelled` may be used with a recorded reason.

### 10.5 Definition of ready

A work package is ready only when it has:

- a bounded objective and explicit exclusions;
- acceptance criteria;
- dependencies resolved;
- a named owner/agent role;
- a cost classification and required authorization;
- known validation method.

### 10.6 Definition of done

A work package is done only when:

- acceptance criteria pass;
- relevant tests/builds pass;
- documentation and decision records are updated;
- time, model use, and expenses are recorded;
- known defects and risks are disclosed;
- the Producer integrates it and, when required, the Studio Director accepts it.

## 11. Technical architecture

### 11.1 Layering

```text
Unity Presentation
  visuals, animation, input, audio, camera, UI
            ↓ commands / ↑ events
Application Layer
  use cases, level lifecycle, sequencing, save/load coordination
            ↓
Deterministic Domain Model
  board, panels, items, flips, objectives, rules, outcomes
            ↓
Platform Interfaces
  persistence, telemetry, achievements, storefront/platform services
```

The domain model must not reference Unity types. Given the same level definition, seed, and input sequence, it must produce the same outcomes.

### 11.2 Example domain events

- `PanelFlipRequested`
- `PanelFlipped`
- `ItemRevealed`
- `FlipBudgetChanged`
- `SpringActivated`
- `BombTriggered`
- `PanelAffected`
- `ObjectiveProgressed`
- `PuzzleCompleted`
- `PuzzleFailed`

Names are illustrative and will be finalized in the architecture specification.

### 11.3 Data-driven content

Level definitions should describe board dimensions, panel contents, initial state, objective, flip budget, and presentation identifiers. Data must be validated for schema correctness and, where feasible, solvability.

### 11.4 Platform abstraction

Steam, browser, and desktop-specific behavior sits behind interfaces. Core puzzle rules do not depend on Steamworks, filesystem paths, web APIs, or a particular payment provider.

## 12. Builds, websites, and interaction surfaces

### 12.1 Working interfaces

- **Codex/ChatGPT task:** decisions, approvals, direction, and Producer conversation
- **Private project dashboard:** read-only overview of phase, budget, decisions, builds, tests, agent runs, risks, and time
- **VS Code:** direct inspection of specifications, code, tests, and diffs
- **Unity:** visual review and interactive playtesting
- **Git/GitHub:** durable history and collaboration record

### 12.2 Build policy

Each significant playable increment should produce:

- a Windows development build;
- a Unity browser build when platform constraints permit;
- build metadata including commit/version, date, known issues, and test result.

Browser feasibility will be validated early with a minimal build. Particular attention goes to WebAssembly compatibility, asset size, compression/MIME behavior, browser storage, audio initialization, touch input, and performance.

### 12.3 Website separation

Two websites have different audiences and security requirements:

1. **Private studio dashboard:** initially local and read-only; no secrets in client-side files.
2. **Public game site:** later includes positioning, playable demo or link, instructions, updates, press kit, credits, privacy information, and Steam wishlist link.

A hosted shell may embed or link to separately hosted Unity Web artifacts if the chosen website platform cannot reliably serve the build files. Hosting is not selected or purchased until the feasibility spike and an approved purchase request.

## 13. Quality strategy

### 13.1 Test layers

- Domain unit tests for flip budgets, reveal rules, items, chains, objectives, win/loss, and deterministic replay
- Property/invariant tests where valuable, such as nonnegative resources and stable replay
- Level validation for schema and solvability constraints
- Unity Edit Mode tests for adapters and serialization
- Unity Play Mode tests for critical interaction and presentation integration
- Manual playtest scripts for clarity, pacing, feel, and browser behavior
- Build smoke tests for Windows and web

### 13.2 Defect priorities

- **P0:** data loss, security exposure, unplayable build, unauthorized spending/publishing
- **P1:** incorrect puzzle result, blocker, nondeterminism, broken save/progression
- **P2:** significant usability, presentation, or compatibility failure
- **P3:** minor polish or low-impact issue

P0 and P1 defects block milestone acceptance unless the Studio Director explicitly accepts the risk.

## 14. Milestone roadmap and gates

### Milestone 0 — Studio bootstrap

Deliverables:

- approved bootstrap specification;
- repository structure and project rules;
- decision, risk, time, expense, purchase-request, and model-run records;
- initial agent definitions;
- initial project dashboard shell or report;
- documented local development inventory.

Exit gate: the Studio Director can see what is being built, who/what agent owns work, how money is controlled, and where durable records live.

### Milestone 1 — Technical walking skeleton

Deliverables:

- Unity project foundation;
- deterministic plain-C# domain assembly;
- minimal panel flip interaction;
- automated test and local build commands;
- empty/minimal Windows and browser builds;
- build/version metadata.

Exit gate: one command or documented action reliably produces tested runnable builds without paid dependencies.

### Milestone 2 — Smallest playable puzzle

Initial proposed scope:

- 4×4 board;
- Freddy represented by a temporary character marker;
- limited flip budget;
- panel flip and clear feedback;
- empty, extra-flip, key, and exit panel types;
- one deterministic authored level;
- clear win and loss states;
- restart;
- mouse and touch input.

Exit gate: an unfamiliar tester can understand the goal, play, lose or win, and explain the result.

### Milestone 3 — Mechanical viability prototype

Candidate additions are introduced one at a time: spring, bomb, chain reaction, hazard, alternate objective, and limited information cues. Each addition requires a design hypothesis and test evidence.

Exit gate decision:

- **STOP:** the loop is not promising relative to cost;
- **ITERATE:** a bounded design question remains worth testing;
- **ADVANCE:** the core loop warrants visual and commercial validation.

### Milestone 4 — Visual feasibility slice

Deliverables:

- defined art direction;
- representative Freddy design and reactions;
- representative board/panel treatment;
- audio direction and sample feedback;
- performance-acceptable Windows and browser slice;
- asset production estimate and licensing plan.

Exit gate: the presentation supports the mechanic at an acceptable projected cost.

### Milestone 5 — Market validation

Deliverables may include:

- public landing page;
- short playable demo;
- trailer or gameplay capture;
- store positioning and capsule-art exploration;
- wishlist or playtest campaign;
- updated revenue/cost scenarios.

Exit gate: evidence supports stopping, revising, or funding production. All publication and spending require Studio Director approval.

### Milestone 6 — Production planning

Only after prior gates pass: define content volume, progression, final asset pipeline, accessibility, localization, Steam integration, release plan, support expectations, production budget, and schedule.

## 15. Initial risk register

| ID | Risk | Likelihood | Impact | Initial response |
|---|---|---:|---:|---|
| R-001 | Core reveal mechanic feels random or shallow | Medium | High | Deterministic levels; prototype objective variants; early external playtests |
| R-002 | Freddy animation slows puzzle pacing | Medium | Medium | Skippable/accelerated repeat animations; measure interaction time |
| R-003 | Solo scope expands beyond viable capacity | High | High | Milestone gates, explicit exclusions, small work packages |
| R-004 | Art/audio quality cannot be achieved affordably | Medium | High | Placeholder-first; visual feasibility gate; asset briefs and provenance |
| R-005 | AI output creates rework or architectural drift | Medium | High | Benchmarks, bounded roles, one writer, tests, independent QA |
| R-006 | Model/API costs leak through retries or defaults | Medium | High | $0 auto-authority, disabled recharge, usage ledger, explicit approvals |
| R-007 | Unity browser build or hosting is unreliable | Medium | Medium | Early minimal Web build and hosting feasibility spike |
| R-008 | Project knowledge remains trapped in chat | Medium | High | Version-controlled specifications, state records, and decision logs |
| R-009 | Commercial assumptions are overly optimistic | High | High | Scenario planning, comparable research, wishlist/playtest evidence |
| R-010 | Third-party/generated assets create licensing risk | Medium | High | Provenance registry; license review; no unapproved acquisition |

## 16. Decision log

### Accepted working decisions

| ID | Decision | Status |
|---|---|---|
| D-001 | Establish a reusable AI-assisted studio framework with Flip-Flop Freddy as the first project | Working decision |
| D-002 | Studio Director is the sole spending and publication authority | Working decision |
| D-003 | Every new expenditure requires explicit approval | Working decision |
| D-004 | Use Unity and C#, subject to installed-version inventory | Working decision |
| D-005 | Target deterministic 2D rules with 2.5D fixed-camera presentation | Working decision |
| D-006 | Build Windows and browser versions during development | Working decision |
| D-007 | Use local Ollama, included Codex capacity, OpenRouter, and approved API providers through model routing | Working decision |
| D-008 | Keep game rules independent from Unity presentation and platform services | Working decision |
| D-009 | Treat the game as premium rather than ad- or microtransaction-driven initially | Working decision |
| D-010 | Keep the private studio dashboard separate from the public game website | Working decision |

### Decisions requiring Studio Director input

| ID | Decision needed | When required |
|---|---|---|
| Q-001 | Final project title: Flip-Flop Freddy or Freddy Flip Flop | Before public branding |
| Q-002 | Maximum cash budget through mechanical viability | Before any purchase request |
| Q-003 | Whether and how to assign a labor rate for internal cost accounting | During Milestone 0 |
| Q-004 | Repository location/name and whether to create a private GitHub repository | During Milestone 0 |
| Q-005 | Preferred local dashboard format and later remote access policy | During Milestone 0 |
| Q-006 | Which installed Unity version becomes the project standard | After environment inventory |
| Q-007 | Which Ollama models and hardware are available | Before model benchmarks |
| Q-008 | OpenRouter balance, models, and maximum permitted experiment cost | Before paid provider testing |

## 17. Milestone 0 proposed backlog

No item below authorizes spending.

| Order | Work package | Owner | Acceptance evidence |
|---:|---|---|---|
| 1 | Review and approve Bootstrap Specification v0.1 | Studio Director | Recorded approval/change requests |
| 2 | Initialize reusable repository skeleton | Producer/Architect | Version-controlled structure and README |
| 3 | Create project operating rules and agent definitions | Producer | Validated configuration and role boundaries |
| 4 | Create structured logs/templates | Financial Controller/Producer | Decision, risk, time, expense, purchase, model, and build templates |
| 5 | Inventory Unity, .NET, Git, Ollama, hardware, and relevant tools | Architect | Reproducible environment report |
| 6 | Establish baseline local build/test conventions | Architect/Engineer | Documented commands and successful smoke test |
| 7 | Benchmark candidate no-cost models on representative tasks | Model Router/QA | Scorecard with routing recommendations |
| 8 | Create read-only local studio dashboard/report | Web Experience Engineer | Current project state visible without secrets |
| 9 | Write smallest-playable product specification | Game Designer | Approved rules and acceptance tests |
| 10 | Prepare Milestone 1 plan and estimate | Producer | Director-ready gate proposal |

## 18. Reuse policy for future games

The following are intended to become part of the Studio Kit:

- governance and approval policies;
- agent role definitions and work-package protocol;
- decision, risk, time, expense, purchase, model, and build schemas;
- model benchmarking and routing framework;
- repository and specification templates;
- deterministic C# architectural patterns that prove broadly useful;
- build metadata and reporting tools;
- private dashboard foundation;
- milestone gate templates.

Game rules, Freddy-specific art, levels, branding, narrative, and product-specific marketing remain in the game project. A component moves into the Studio Kit only after successful use and a documented reuse case.

## 19. Approval and change control

This document was approved by the Studio Director on 2026-08-20. Therefore:

- it becomes the working baseline for Milestone 0;
- the next authorized action is creation of the local repository skeleton, logs/templates, and agent configuration;
- no expenditure, external publication, paid API use, or commercial commitment is authorized.

Material changes to governance, spending authority, product scope, milestone gates, or architecture require a recorded change proposal and Studio Director approval. Minor editorial clarifications may be recorded in version history without changing the approved intent.
