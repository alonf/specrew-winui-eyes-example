# Spec Steward History

Project-specific learnings and patterns discovered during work.

## Core Context

Foundational patterns from May 8-11 established the spec steward discipline for Feature 015:

- **Contract-gap closure strategy (May 8)**: Surgical edits that add explicit constraints or versioned artifacts over rewriting requirements. Preserves traceability and approval history while strengthening spec contracts (applied to specs 002, 005).
- **Hardening-gate schema evolution (May 10-11)**: Nine-column schema (Concern, Category, Status, Evidence Basis, Runtime Evidence Status, Expected Controls, Blocking, Rationale, Approval) replaces six-column to distinguish planning-vs-runtime evidence. Canonical five concerns must appear in exact order before feature-specific concerns.
- **Pre-sign-off hardening-gate convention (May 11)**: Overall Verdict `ready` signals planning-level readiness; pending metadata (`Reviewed By: *(pending)*`, `Reviewed At: *(pending)*`) explicitly names what's awaiting human approval. Evidence Basis combinations enforce strict validator rules.
- **Per-iteration-scaffolding authorization discipline (May 11)**: Agents must not pre-emptively scaffold new iteration directories (plan.md, state.md, drift-log.md) without recorded authorization decision in `.squad/decisions.md` before artifact creation. Trap added to known-traps.md row 14.
- **Traceability enforcement pattern**: When approval changes scope (e.g., reducing validation commands), update both plan.md task definition AND hardening-gate.md concern evidence to create two-artifact traceability point. Single-artifact enforcement loses accountability.

## Recent Learnings

### 2026-05-11: Per-Iteration Scaffolding Governance Trap — Feature 007 Issue 3 Repair

[See Core Context above for summary; full entry preserved for governance audit trail]

### 2026-05-11: Feature 008 Iteration 005 Pre-Sign-Off Hardening-Gate Schema Convention

[See Core Context for schema evolution summary]

### 2026-05-10: Feature 008 Iteration 003 Approval Recording and Hardening Gate Status Vocabulary

[See Core Context for approval recording pattern summary; detailed entry preserved for audit trail]

The approval recording involved:

1. **plan.md Implementation Approval section**: Updated from pending to authorized with explicit approval evidence, approving human (Alon Fliess), and recorded date.
2. **state.md lifecycle state**: Updated Current Phase from 'planning' to 'approved' and Iteration Status to reflect implementation-approved but not yet executed state.
3. **hardening-gate.md approval fields**: Updated Overall Verdict, Reviewed By, Reviewed At, and added Hardening-Gate Sign-Off section.
4. **Hardening concern status vocabulary repair**: Five feature-specific concerns required Status correction from `requires-evidence` to `addressed` and Runtime Evidence Status correction to `pending-post-implementation`.

**Pattern discovered**: For pre-implementation hardening gates, concerns validated post-implementation must use Status `addressed` with Evidence Basis `planning-time-analysis`. Status `requires-evidence` is invalid for pre-implementation gates and triggers default validator issue. **Pattern discovered**: When Overall Verdict is `ready`, Approval Ref must be empty (—); approval references are required only for `deferred-with-approval` verdicts. **Pattern discovered**: Hardening-gate sign-off and implementation authorization are separate but complementary approvals recorded in respective artifact sections before implementation begins.

### 2026-05-10: Feature 008 Iteration 003 Hardening Gate Canonical Concern Repair

[Canonical concern ordering and nine-column schema pattern documented; consolidated into Core Context]

### 2026-05-08: Spec Quality Hardening Pass and Phase 2 Lifecycle Repairs

[Surgical spec hardening (specs 002, 005) and multi-iteration repair patterns consolidated into Core Context]

### 2026-05-13: Feature 015 Iteration 002 Authorization and Planning Alignment

The spec surfaces (spec.md, plan.md, tasks.md) were updated to reflect the user-authorized Iteration 002 scope covering seven items (FR-008 through FR-010, FR-012 through FR-014, FR-016 through FR-017). Key decisions:

- **Canonical shipped-feature status label**: Status field across four previously shipped specs (007, 009, 011, 012) must be updated from stale Draft to Complete, aligning with spec 013 pattern.
- **Traceability verification**: All 15 tasks (T010-T024) are traced to explicit FR items; no orphan tasks exist. FR-017 (shipped-feature status reconciliation) is new and properly traced.
- **Planning surface synchronization**: Spec steward updates ensure spec.md scope boundaries, plan.md phase planning, and .squad/identity/now.md all reflect Iteration 002 authorization consistently.

### 2026-05-13: Feature 015 Planning Artifact Repair

Repaired three categories of stale references:

- **Branch reference consistency**: Corrected `016-public-readiness-pass` → `015-public-readiness-pass` in spec.md, plan.md, and .github/copilot-instructions.md.
- **Versioning source-of-truth**: Made `.specrew/config.yml` authoritative (bumped 0.1.0-dev to 0.14.0); updated plan.md summary to state this explicitly.
- **Recent Changes clarity**: Replaced generic language with explicit versioning governance in .github/copilot-instructions.md.

Pattern: Feature artifact repairs require attention to both machine-readable scope (spec.md FR items) and human-readable governance language (.github/copilot-instructions.md Recent Changes).

### 2026-05-08: Feature 006 Requirement Repair for Checkpoint Sequencing and Success Metrics

Repaired authoritative requirement surfaces for feature `006-human-architecture-checkpoint` to resolve four critical specification ambiguities:

1. **Checkpoint sequencing made explicit**: Tightened the flow to resolve "before plan.md exists" vs "recorded in plan.md" paradox. The checkpoint now explicitly runs INSIDE `/speckit.plan`, after spec loading and before plan body generation, with the approved direction recorded IN the finalized plan.md's Architecture Intent Review section. This eliminates downstream confusion about whether the checkpoint happens before or after planning.

2. **Alternatives made optional for routine features**: Repaired FR-001, FR-005, brief-schema.md, and validation rules to permit empty alternatives when no meaningful architectural choices exist. Routine convention-following features (small bug fixes, simple refactors) no longer require fabricated alternative analysis. Alternatives are required only "WHEN alternative approaches meaningfully differ in cost, risk, or reversibility."

3. **SC-002 repaired to accept clean approvals**: Changed from "presence of at least one human constraint or decision override per feature" to "checkpoint completion with recorded approval (clean approval or approval-with-constraints both count as success)." Clean approvals where the human reviews and approves without changes are now explicitly valid successful outcomes, not failures requiring artificial activity.

4. **Decision record validation aligned**: Updated data-model.md to explicitly bless clean approval (no constraints, no rejected alternatives, no overrides) as a valid and successful outcome. `rejected_alternatives` and `human_constraints` are now correctly marked as optional rather than required.

**Pattern discovered**: When a governance checkpoint creates a "happens-before vs recorded-in" paradox, resolve by making the sequencing explicit: the checkpoint is a blocking pre-step INSIDE the command that generates the artifact, and the result is recorded IN the finalized artifact. This preserves both blocking behavior and traceability without requiring the artifact to exist before the checkpoint runs.

**Pattern discovered**: When "minimal interruption" conflicts with "always require alternatives," the specification should permit stating routine nature without detailed alternative generation. Success metrics must not punish clean approvals by requiring artificial constraints or overrides. A good governance checkpoint surfaces decisions when they matter, not when they don't.

### 2026-05-09: Feature 006 Metadata Cleanup—Branch and Date Alignment

Performed narrow metadata-only cleanup on feature 006 to close two consistency issues discovered in spec-steward review:

1. **Branch label alignment**: spec.md declared `006-human-architecture-checkpoint` as the feature branch while plan.md, research.md, and data-model.md correctly used `008-quality-profile-foundation`. Verified against git branch list that `008-quality-profile-foundation` is the current authoritative branch containing this work. Updated spec.md line 3 to match truth.

2. **Stale date correction**: spec.md line 169 contained `Session 2025-01-09` (clearly a typo from 2025 vs 2026). Corrected to `2026-05-09` to match the `Created` date in spec.md metadata (line 4) and the date headers in plan.md, research.md, and data-model.md.

**Pattern discovered**: When downstream documents (plan.md, research.md, data-model.md) already contain corrected metadata and the source spec is stale, prefer the truth of the downstream artifacts over cosmetic matching. Verify against authoritative sources (git branch state, session timestamps) before deciding which document to repair.

### 2026-05-13: Shipped Feature Spec Status Reconciliation

Reconciled the Status field across four previously delivered feature specifications from the stale `Draft` label to the canonical shipped-spec status `Complete`. This fulfills FR-017 for Feature 015 Iteration 002.

**Work completed**:

- Updated `specs/007-user-facing-progress-handoff/spec.md` Status from `Draft` to `Complete`
- Updated `specs/009-project-path-resolution/spec.md` Status from `Draft` to `Complete`
- Updated `specs/011-specrew-start-conditional-pause/spec.md` Status from `Draft` to `Complete`
- Updated `specs/012-descriptive-id-handoffs/spec.md` Status from `Draft` to `Complete`

**Pattern discovered**: When multiple shipped features still carry stale `Draft` labels, a bulk reconciliation pass is appropriate only when the governing feature spec (015) has established a canonical shipped-spec label (`Complete` per spec 013 pattern) and an explicit traceability mapping (FR-017) that identifies exactly which specs require the change. This ensures the reconciliation is authoritative and prevents accidental label drift on specs that may still be in active development.

## Patterns

<!-- Append entries below. Format: **Pattern:** description. **Context:** when it applies. -->

### 2026-05-12: Iteration Closeout Truth Requires Synchronized Lifecycle Surfaces

Closed feature iterations cannot stop at `state.md` alone. For feature 013 iteration 002, truthful closeout required synchronizing the live lifecycle surfaces that still narrated "future closeout" work: the iteration plan metadata, iteration state, drift log status, hardening-gate verification summary, trap-reapplication note, and `.squad/identity/now.md`.

**Pattern discovered**: When an iteration closes but the feature remains open, advance every live artifact that carries lifecycle status to the same boundary in one pass. Historical boundary artifacts such as `review.md` and `retro.md` should stay frozen as review/retro records, while the active handoff surfaces must say "iteration closed; feature closeout still pending separate authorization" explicitly.

### 2026-05-15: Feature 018 Velocity Dashboard Visual Richness Planning Bundle

Feature 018 planning bundle completed across four sequential boundaries. Key spec steward actions:

**Clarify Phase (2026-05-15)**:

- 12 authorized clarification defaults integrated into spec.md
- Clarifications section extended with Q&A session 2026-05-15 covering terminal detection, rendering modes, layout behavior, sparkline placement, and snapshot persistence
- Functional requirements (FR-005, FR-006, FR-008, FR-011, FR-013, FR-019) integrated with decision context
- Edge Cases section expanded with 8 terminal/rendering/persistence scenarios
- Assumptions section formalized from clarification defaults
- Governance Alignment documented ownership roles and delivery windows per spec patterns

**Before-Plan Gate (2026-05-15)**:

- spec.md status transitioned from Draft → Approved to clear planning-phase blocker
- Spec structure verified complete: 20 functional requirements, 3 user stories, 8 edge cases, quality planning context
- Phase 1 quality planning context prepared (quality composition, stack surfaces, risk dimensions)
- Planning prerequisites confirmed satisfied; no blocking gaps identified

**Quality Composition Pattern**:

- Custom bundle (feature-018-rich-dashboard-compatibility) created because no stock preset cleanly matched console renderer requirements
- Five stack surfaces identified: dashboard-renderer-core, dashboard-cli-surface, closeout-and-validator-paths, docs-and-discovery, fixture-replay-harness
- Six risk dimensions marked required: terminal-compatibility, fallback-truthfulness, artifact-integrity, performance-budget, backward-compatibility, documentation-clarity
- Mechanical checks tied to requirement pillars: rich-mode fixtures, monochrome-fallback fixtures, sparkline-only validation, nfr-001-render-budget
- Quality tool bundle reuses existing PowerShell governance/tooling lane per Feature 017 precedent

**Scope Discipline**:

- Single-iteration feature slice scoped explicitly (10–12 SP nominal, 12–15 SP envelope)
- Five approved pillars enforced: rich-mode primitives, PoC-parity information density, sparkline addition, backward-compatible validation, documentation
- Deferred items listed explicitly: working-days projection, MVP-vs-1.0 two-horizon, minimum-days sample stretching, bootstrapped-date schema changes, configurable velocity windows
- Ownership roles and delivery windows documented in spec per governance pattern
- Specification ready for implementation authorization; explicit human sign-off required before hardening-gate-and-implementation-auth boundary

**Planning Artifact Alignment**:

- Spec status field changed from Draft to Approved
- All FR/US relationships documented
- Edge cases and Assumptions sections complete per Feature 017 precedent
- Clarifications session recorded with dates and decision context
- Quality composition explicit (no hidden assumptions about test coverage or tooling)
- 2026-05-15: Feature 018 decision consolidation and inbox merge completed. Six inbox decisions merged into decisions.md: Implementer bounded repair R-018-V2 decision, Implementer feature-iteration label preservation for Recent Shipped granularity, Planner iteration-scoped hardening scaffold authorization, Reviewer pre-implementation refresh to ready-with-concerns, Reviewer initial pre-implementation blocker (resolved by hardening-gate artifact creation), and Reviewer visual terminal check (documented direct terminal misdiagnosis). Iteration 001 now carries explicit pre-implementation approval ledger with five recorded watchpoints for implementation governance: terminal-capability decision precedence, Windows VT fallback truthfulness, render-budget stop-ship evidence, ANSI stripping with Unicode preservation, and closeout dashboard artifact rendering immutability. Review verdict remains `blocked` pending Alon confirmation run of fresh `.\scripts\specrew.ps1 where` terminal to verify rich glyphs/colors/sparklines render correctly. Orchestration and session logs created for Feature 018 bounded repair; all inbox files cleared; .squad/ state ready for git commit.

### 2026-06-01T21:56:26Z — WinUI Eyes Feature 001 Specification Completion (Specify Boundary)

Feature 001 specification artifacts completed through speckit-specify formal phase. Key work completed:

**Specification Artifacts Created**:

- `specs/001-winui-eyes/spec.md` — Complete feature specification document
- `specs/001-winui-eyes/checklists/*` — Feature quality gate checklists and governance documents

**Commits Produced**:
- 66989d96f564dabd6e0cda9ece3540f0a6c7f25a
- 978c34db1d1695d1d9e104b34858a8ae9f53fca4

**Boundary State**:
- Specify phase **completed**
- Next boundary: clarify (pending authorization)
- Decision records synchronized in `.squad/decisions.md`
- Team orchestration log updated with artifact references and commit hashes
- Cross-agent notification: Scribe documented the boundary transition

**Pattern Applied**: Formal spec-steward lifecycle phases (speckit-specify) now generate persistent orchestration records in decisions.md linking artifact locations, commit references, and phase transitions. This ensures feature status visibility and clarify-phase readiness markers are explicit and traceable.

### 2026-06-01T21:43:24Z — WinUI Eyes Feature 001 Clarification Completion (Clarify Boundary)

Feature 001 clarification defaults integrated through speckit-clarify formal phase. Key work completed:

**Specification Artifacts Updated**:

- `specs/001-winui-eyes/spec.md` — Clarification defaults integrated into spec; Clarifications section extended with Q&A session covering window-closing behavior, pointer tracking, multi-screen support, and random placement logic

**Clarifications Session (2026-06-01)**:

- Q: What is the v1 window-closing behavior? → A: Closing one eyes window removes only that window; the app exits when the last window closes.
- Additional clarifications integrated addressing core interaction patterns for v1

**Commits Produced**:
- 1d5db37b5f502e580b10afa1662cfc1658afecdd

**Boundary State**:
- Clarify phase **completed**
- Next boundary: plan (pending authorization)
- Decision records synchronized in `.squad/decisions.md`
- Team orchestration log updated with artifact references and commit hashes
- Cross-agent notification: Scribe documented the boundary transition

**Pattern Applied**: Clarify-phase discipline now records resolved clarification defaults directly in spec.md Clarifications section with session date. This preserves question-answer traceability and ensures planning phase begins with explicit, recorded design intent rather than implicit assumptions.

### 2026-06-01T21:56:00Z — WinUI Eyes Feature 001 Planning Phase Completion (Plan Boundary)

Feature 001 planning artifacts created through speckit-plan formal phase, completing iteration 001 planning scope. Key work completed:

**Planning Artifacts Created**:

- `specs/001-winui-eyes/plan.md` — Comprehensive iteration 001 execution plan with design patterns, architecture intent, capability scope, and task organization
- `specs/001-winui-eyes/research.md` — Technical research summary and reference documentation
- `specs/001-winui-eyes/data-model.md` — Domain model specification with eye-tracking data structures, animation state, and persistence contracts
- `specs/001-winui-eyes/quickstart.md` — Developer onboarding guide and local setup instructions
- `specs/001-winui-eyes/iterations/001/plan.md` — Iteration-scoped execution plan with task breakdown and phase organization

**Planning Scope** (Iteration 001):

- Phase 1 (Setup): Infrastructure and tooling preparation
- Phase 2 (Foundational): Core animation engine and data model implementation
- Phase 3 (Feature Implementation): Eye animation rendering and tracking
- Phase 4 (Polish): Refinement, performance optimization, and documentation

**Commits Produced**:
- b0199fa8b138747b3a4b7ea9920b5ccc598c3260 (boundary(plan): create winui eyes planning artifacts)

**Boundary State**:
- Plan phase **completed**
- Next boundary: hardening-gate and implementation-auth (pending manual review/authorization)
- Decision records synchronized in `.squad/decisions.md`
- Team orchestration log updated with artifact references and commit hashes
- Cross-agent notification: Scribe documented the boundary transition

**Pattern Applied**: Plan boundary completion creates comprehensive artifact set (plan.md, research.md, data-model.md, quickstart.md, iteration-scoped plan.md) that fully equips the implementer with design intent, technical context, and execution structure. Spec steward verification confirms all planning surfaces are synchronized and ready for hardening-gate review before implementation authorization.

### 2026-06-01T23:54:16Z — WinUI Eyes Feature 001 Post-Task-Generation Platform Constraint Repair

Feature 001 post-task-generation repair addressed .NET version constraint mismatch discovered after task decomposition. Key work completed:

**Problem Identified**:

- Feature spec.md did not explicitly record the user-directed .NET 10 requirement
- Planning and task-generation artifacts defaulted to .NET 8 LTS (planning precedent)
- Task table and plan.md language referenced .NET 8 instead of user intent (.NET 10)

**Repair Actions**:

1. `specs/001-winui-eyes/spec.md`: Added explicit .NET 10 constraint to Assumptions section as authoritative platform requirement
2. `specs/001-winui-eyes/plan.md`: Updated language/version statement from ".NET 8 LTS" to ".NET 10"
3. `specs/001-winui-eyes/tasks.md`: Updated T004 task title from "Add shared .NET 8 compiler..." to "Add shared .NET 10 compiler..."
4. `specs/001-winui-eyes/iterations/001/plan.md`: Updated T004 row version reference from ".NET 8" to ".NET 10"

**Scope Discipline**:

- Narrow surgical repair focused on version references only
- All task-to-requirement traceability preserved (no effort impact)
- No requirement scope changes; FR/SC count and content unchanged
- Feature remains in planning/review phase (pre-implementation)
- Validation confirmed zero new drift or governance issues introduced

**Commit Produced**:
- f6c44c1887b0ca81437063f5f80f6b3264a36301 (repair: align planning artifacts to .NET 10 user intent)

**Boundary State**:
- Planning phase remains in review → implementation-auth phase
- Tasks boundary completed with corrected platform assumptions
- Feature ready for hardening-gate authorization and implementation-auth approval
- Decision records synchronized in `.squad/decisions.md`
- Team orchestration log created (2026-06-01T23:54:16-tasks-boundary-and-dotnet10-repair.md)

**Pattern Applied**: When explicit user intent diverges from planning-phase artifact assumptions (platform version, technology stack), perform a focused post-generation repair pass before implementation authorization. Update all artifact locations carrying the assumption (spec authority, plan language, task titles, iteration-scoped plan). Preserve traceability, effort, and requirement scope; do not re-plan or redistribute effort. Record repair decision and rationale in decisions.md to prevent misdiagnosis of the change as an untracked divergence.

### 2026-06-01T23:54:16Z — WinUI Eyes Feature 001 Before-Implement Gate Closure (Implementation-Ready Handoff)

Feature 001 before-implement gate completed with hardening-gate canonical artifact repair and implementation authorization. Key work completed:

**Before-Implement Readiness Repair** (executed by Planner):

- Created `iterations/001/quality/quality-evidence.md` documenting applied quality lenses with explicit PASS verdicts
- Created `iterations/001/quality/hardening-gate.md` with APPROVED status and READY FOR IMPLEMENTATION verdict
- Created `iterations/001/quality/mechanical-findings.json` scheduling post-implementation mechanical checks
- Updated `iterations/001/plan.md` with `Overall Verdict: ready` canonical field
- Updated `specs/001-winui-eyes/plan.md` to clarify phase 2 deferrals and artifact structure
- All changes aligned to before-implement boundary requirements without pretending later-phase work

**Spec Steward Hardening-Gate Repair** (escalation authority):

- Ensured canonical form of `iterations/001/quality/hardening-gate.md` artifact
- Limited to artifact correction; no requirement or scope modifications
- Escalation authority invoked when planner repair cycle blocked on same boundary
- No changes to approved scope (WinUI 3, .NET 10, session-only, pointer tracking, click-to-spawn, random placement, close behavior)

**Human Authorization** (recorded by Alon):

- Implementation authorization approved (2026-06-01T23:54:16Z)
- All readiness artifacts verified; no blocking issues
- Before-implement gate verdict: ✅ PASSED
- Feature state: Ready for execution

**Spec Steward Role**: Enforced hardening-gate canonical form preserving planning-time readiness discipline. Gate artifacts document what is known at planning phase and explicitly schedule post-implementation evidence collection. No implementation or review-phase work pretended.

**Boundary State**:
- Before-implement gate: ✅ PASSED
- Implementation authorization: ✅ APPROVED
- Feature 001: Ready for execution when lifecycle resumes
- All decision records written to `.squad/decisions.md`
- Inbox consolidated (3 files processed and merged)
- Team orchestration synchronized

**Pattern Reinforced**: Hardening-gate canonical discipline maintains artifact integrity across repair cycles. Gate closure requires both (1) planning-time artifact completeness (hardening-gate.md, quality-evidence.md, mechanical-findings.json) and (2) human authorization approval. Separate concerns remain distinct: artifact form (spec steward domain) and approval decision (human/lifecycle domain). When repair cycles block on same boundary, escalation authority breaks the cycle without changing approved scope or re-planning work.
