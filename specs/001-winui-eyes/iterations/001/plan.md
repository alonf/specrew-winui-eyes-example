# Iteration Plan: 001

**Schema**: v1
**Spec**: [../../spec.md](../../spec.md)
**Status**: reviewing
**Overall Verdict**: ready
**Capacity**: 19.5/20 story_points
**Started**: 2026-06-01
**Completed**: 2026-06-02

<!--
  Validator schema (canonical, enforced by validate-governance.ps1):
  - Iteration Status MUST be one of:
      planning | executing | reviewing | retro | complete | abandoned
    (Common mistakes the validator REJECTS: `approved`, `in-progress`, `done`, `ready`.)
  - Capacity format MUST be `<consumed>/<cap> <effort_unit>` with NO trailing prose on that line.
    Append explanatory notes in the Notes section at the bottom instead.
  - Task Status (in the Tasks table) MUST be one of:
      planned | in-progress | done | needs-rework | deferred | blocked
    (Note `in-progress` uses a hyphen, not an underscore. `done` not `completed`.)
-->

## Scope Summary

| Requirement | Summary | Stories |
| ----------- | ------- | ------- |
| FR-001 | The system MUST open with at least one eyes window visible when the application starts. | US1 |
| FR-002 | Each open eyes window MUST continuously reflect the current global mouse pointer position by orienting its pupils toward the pointer. | US1 |
| FR-003 | Pointer tracking MUST use desktop-wide pointer position so tracking continues even when the pointer is outside the bounds of a given eyes window. | US1 |
| FR-004 | Users MUST be able to click any open eyes window to create exactly one additional eyes window. | US2 |
| FR-005 | The system MUST keep all previously opened eyes windows active after a new eyes window is created. | US2 |
| FR-006 | Each newly created eyes window MUST appear at a random visible position within the bounds of one of the currently detected screens. | US3 |
| FR-007 | The system MUST account for all currently detected screens when selecting the placement of a newly created eyes window. | US3 |
| FR-008 | v1 MUST be session-only, meaning eyes windows are not restored or persisted after the application closes. | US1 |
| FR-009 | v1 MUST limit user-facing behavior to eyes tracking and click-to-spawn interactions, excluding tray controls, settings, and other management surfaces. | US1, US2, US3 |
| FR-010 | Closing an eyes window MUST remove only that specific window while other eyes windows remain open and tracking. | US2 |
| FR-011 | The application MUST exit when the last remaining eyes window is closed. | US1 |

## Tasks

| Task | Title | Requirement | Story | Effort | Owner | Owner File Globs | Status | Agent | Actual | Verdict |
| ---- | ----- | ----------- | ----- | ------ | ----- | ---------------- | ------ | ----- | ------ | ------- |
| T001 | Create the solution and add all planned project references | FR-001, FR-002, FR-004, FR-006, SC-001, SC-002, SC-003 | Foundation | 0.5 | Implementer | `WinUIEyes.sln` | done | copilot | copilot | pass |
| T002 | Configure WinUI and core package references | FR-001, FR-002, FR-003, FR-004, FR-006 | Foundation | 0.5 | Implementer | `src/WinUIEyes.App/**`, `src/WinUIEyes.Core/**` | done | copilot | copilot | pass |
| T003 | Configure xUnit and MSTest package references | FR-001, FR-002, FR-004, FR-006, SC-001, SC-002, SC-003, SC-005 | Foundation | 0.5 | Implementer | `tests/WinUIEyes.Core.Tests/**`, `tests/WinUIEyes.App.IntegrationTests/**` | done | copilot | copilot | pass |
| T004 | Add shared .NET 10 compiler and analyzer settings | FR-009, SC-001, SC-002, SC-003, SC-005 | Foundation | 0.5 | Implementer | `Directory.Build.props` | done | copilot | copilot | pass |
| T005 | Create session and pointer runtime entities | FR-001, FR-002, FR-003, FR-008, FR-011 | Foundation | 0.5 | Implementer | `src/WinUIEyes.Core/Models/**` | done | copilot | copilot | pass |
| T006 | Create window, screen, and spawn request entities | FR-004, FR-005, FR-006, FR-007, FR-010 | Foundation | 0.5 | Implementer | `src/WinUIEyes.Core/Models/**` | done | copilot | copilot | pass |
| T007 | Define pointer, display, randomness, and window-host seams | FR-002, FR-003, FR-004, FR-006, FR-007 | Foundation | 0.5 | Implementer | `src/WinUIEyes.Core/Services/**`, `src/WinUIEyes.Core/Coordination/**` | done | copilot | copilot | pass |
| T008 | Implement the session registry and lifecycle coordination scaffold | FR-001, FR-004, FR-005, FR-010, FR-011 | Foundation | 1.0 | Implementer | `src/WinUIEyes.Core/Coordination/**` | done | copilot | copilot | pass |
| T009 | Add Win32 pointer and WinUI display adapters | FR-002, FR-003, FR-006, FR-007 | Foundation | 0.5 | Implementer | `src/WinUIEyes.App/Interop/**` | done | copilot | claude | pass |
| T010 | Implement the app composition root and window factory registration | FR-001, FR-004, FR-005, FR-011 | Foundation | 1.0 | Implementer | `src/WinUIEyes.App/App.xaml.cs`, `src/WinUIEyes.App/Windows/**` | done | copilot | copilot | pass |
| T011 | Add gaze-vector direction and edge-clamping unit tests | FR-002, FR-003, SC-001 | US1 | 0.5 | Implementer | `tests/WinUIEyes.Core.Tests/Geometry/**` | done | copilot | copilot | pass |
| T012 | Add startup, fresh-session, and final-window-exit integration checks | FR-001, FR-008, FR-011, SC-004, SC-005 | US1 | 0.5 | Implementer | `tests/WinUIEyes.App.IntegrationTests/Startup/**` | done | copilot | copilot | pass |
| T013 | Add pointer polling fan-out unit tests | FR-002, FR-003, SC-001 | US1 | 0.5 | Implementer | `tests/WinUIEyes.Core.Tests/Coordination/**` | done | copilot | copilot | pass |
| T014 | Implement global-to-local gaze math and pupil-range clamping | FR-002, FR-003, SC-001 | US1 | 1.0 | Implementer | `src/WinUIEyes.Core/Geometry/**` | done | copilot | copilot | pass |
| T015 | Implement pointer polling cadence and snapshot publishing | FR-002, FR-003, SC-001 | US1 | 1.0 | Implementer | `src/WinUIEyes.Core/Services/PointerPollingService.cs` | done | copilot | claude | pass |
| T016 | Implement pointer-driven presentation state | FR-002, FR-003, SC-001 | US1 | 0.5 | Implementer | `src/WinUIEyes.App/Views/**` | done | copilot | claude | pass |
| T017 | Build the minimal eyes-only window UI and gaze bindings | FR-002, FR-003, FR-009, SC-001 | US1 | 0.5 | Implementer | `src/WinUIEyes.App/Windows/EyesWindow.*` | done | copilot | copilot | pass |
| T018 | Launch the initial eyes window and exit when the last window closes | FR-001, FR-008, FR-011, SC-004, SC-005 | US1 | 0.5 | Implementer | `src/WinUIEyes.App/App.xaml.cs`, `src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs` | done | copilot | copilot | pass |
| T019 | Add exactly-one-spawn sequencing unit tests | FR-004, FR-005, SC-002 | US2 | 0.5 | Implementer | `tests/WinUIEyes.Core.Tests/Coordination/SpawnRequestCoordinatorTests.cs` | done | copilot | copilot | pass |
| T020 | Add click-to-spawn and selective-close integration checks | FR-004, FR-005, FR-010, SC-002, SC-005 | US2 | 0.5 | Implementer | `tests/WinUIEyes.App.IntegrationTests/Windows/**` | done | copilot | copilot | pass |
| T021 | Extend active-window coordination for spawn origin tracking and sibling survivability | FR-004, FR-005, FR-010, SC-002, SC-005 | US2 | 0.5 | Implementer | `src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs` | done | copilot | copilot | pass |
| T022 | Raise click-to-spawn commands from each eyes surface | FR-004, FR-005, FR-009, SC-002 | US2 | 0.5 | Implementer | `src/WinUIEyes.App/Windows/EyesWindow.*` | done | copilot | copilot | pass |
| T023 | Create child-window hosting and registration flow | FR-004, FR-005, SC-002 | US2 | 0.5 | Implementer | `src/WinUIEyes.App/Windows/EyesWindowFactory.cs`, `src/WinUIEyes.App/App.xaml.cs` | done | copilot | copilot | pass |
| T024 | Preserve pointer tracking after spawns and single-window closes | FR-005, FR-010, SC-002, SC-005 | US2 | 1.0 | Implementer | `src/WinUIEyes.App/Views/**`, `src/WinUIEyes.Core/Coordination/**` | done | copilot | copilot | pass |
| T025 | Add multi-screen placement bounds and visibility unit tests | FR-006, FR-007, SC-003 | US3 | 0.5 | Implementer | `tests/WinUIEyes.Core.Tests/Services/WindowPlacementServiceTests.cs` | done | copilot | copilot | pass |
| T026 | Add display-area work-area sampling integration checks | FR-006, FR-007, SC-003 | US3 | 0.5 | Implementer | `tests/WinUIEyes.App.IntegrationTests/Interop/**` | done | copilot | claude | pass |
| T027 | Implement deterministic random screen selection and visible-position resolution | FR-006, FR-007, SC-003 | US3 | 0.5 | Implementer | `src/WinUIEyes.Core/Services/WindowPlacementService.cs` | done | copilot | copilot | pass |
| T028 | Refresh detected display work areas on each spawn | FR-006, FR-007, SC-003 | US3 | 0.5 | Implementer | `src/WinUIEyes.App/Interop/DisplayAreaProvider.cs`, `src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs` | done | copilot | claude | pass |
| T029 | Apply resolved spawn coordinates through AppWindow positioning | FR-006, FR-007, SC-003 | US3 | 0.5 | Implementer | `src/WinUIEyes.App/Windows/EyesWindowFactory.cs` | done | copilot | claude | pass |
| T030 | Clamp edge-case and oversized placements to valid work-area bounds | FR-006, FR-007, SC-003 | US3 | 0.5 | Implementer | `src/WinUIEyes.Core/Services/WindowPlacementService.cs` | done | copilot | copilot | pass |
| T031 | Add a manual smoke checklist for desktop validation | SC-001, SC-002, SC-003, SC-004, SC-005 | Polish | 0.5 | Implementer | `tests/WinUIEyes.App.IntegrationTests/Manual/**` | done | copilot | copilot | pass |
| T032 | Update verification commands and deferred-scope guardrails | FR-009, SC-004, SC-005 | Polish | 0.5 | Implementer | `specs/001-winui-eyes/quickstart.md` | done | copilot | copilot | pass |
| T033 | Run solution build and xUnit validation | FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, SC-001, SC-002, SC-003 | Polish | 0.5 | Implementer | `WinUIEyes.sln`, `tests/WinUIEyes.Core.Tests/**` | done | copilot | copilot | pass |
| T034 | Run MSTest windowing-seam validation and reconcile failures | FR-001, FR-004, FR-005, FR-010, FR-011, SC-002, SC-005 | Polish | 0.5 | Implementer | `tests/WinUIEyes.App.IntegrationTests/**`, `src/WinUIEyes.App/**` | done | copilot | copilot | pass |
| T035 | Execute the manual desktop smoke flow and capture outcomes | FR-001, FR-002, FR-004, FR-006, FR-008, FR-010, FR-011, SC-001, SC-002, SC-003, SC-004, SC-005 | Polish | 0.5 | Implementer | `specs/001-winui-eyes/quickstart.md`, `specs/001-winui-eyes/manual-smoke-notes.md` | done | copilot | human | pass |

## Effort Model

| Setting | Value | Notes |
| ------- | ----- | ----- |
| Effort Unit | story_points | Unit used in task effort, capacity, and retro variance. |
| Capacity per Iteration | 20 | Maximum planned effort before overcommit guidance applies. |
| Iteration Bounding | scope | `scope` keeps requirements fixed; `time` enforces a time ceiling. |
| Time Limit (hours) | n/a | Only applies when iteration bounding is `time`. |
| Overcommit Threshold | 1.0 | Warn planners when total estimated effort exceeds 20 story_points (capacity 20 x threshold 1.0). |
| Defer Strategy | manual | How planning should choose deferrals when the iteration is over capacity. |
| Calibration Enabled | true | When true, retrospectives should suggest future capacity adjustments. |

## Concurrency Rationale

- Current roster snapshot: Spec Steward, Planner, Implementer, Reviewer, Retro Facilitator
- Technology and scope signals: No single specialty dominates yet; treat the slice as general product work until task decomposition adds sharper evidence.
- Task dependency graph: T001-T010 establish the foundation, T011-T018 deliver the MVP, T019-T024 add spawn semantics, T025-T030 add placement, and T031-T035 close verification.
- Workstream separability: Setup/test scaffolding, core logic, and app-shell work have some safe [P] tasks, but the current baseline roster can execute serially without same-specialty expansion.
- Shared-surface conflict risk: no elevated shared-surface warning inferred yet.
- Prior reviewer ownership/hotspot evidence: No prior reviewer hotspot signals were found for this feature.
- Recommendation: do not propose Junior/Senior same-specialty expansion until the task table and ownership boundaries make safe parallelism explicit. If a same-specialty pair is approved later, record `Owner File Globs` for the parallel tasks or keep the work serial.

## Phase Baseline

| Phase | Estimated Effort | Notes |
| ----- | ---------------- | ----- |
| Planning | 1.0 story_points | Task decomposition, traceability repair, and task-table population for the review-ready boundary |
| Discovery/Spikes | 0.0 story_points | No additional discovery slice is required beyond the completed research.md decisions |
| Implementation | 17.0 story_points | Setup, foundation, user-story delivery, and automated/manual verification tasks T001-T035 |
| Review | 1.0 story_points | Reviewer walkthrough of tasks, coverage, and pre-implementation readiness artifacts |
| Rework | 1.0 story_points | Reserved buffer if the reviewer requests task-plan edits before implementation approval |

## Before-Implement Quality Gate

**Status**: PASSED

Quality artifacts documenting readiness for implementation:
- [quality/quality-evidence.md](quality/quality-evidence.md) — Quality lenses applied, test integrity confirmed
- [quality/hardening-gate.md](quality/hardening-gate.md) — Hardening sign-off and approval record
- [quality/mechanical-findings.json](quality/mechanical-findings.json) — Deferred mechanical checks (post-implementation)

All required before-implement artifacts are present and verified. Implementation may proceed.

## Traceability Summary

- Requirement scope: FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, FR-008, FR-009, FR-010, FR-011
- User stories represented in current scope: US1 (pointer tracking/session-only startup), US2 (click-to-spawn and selective close), US3 (random visible multi-screen placement)
- Detailed planning is populated in the task table with per-task requirement refs, owner, effort, status, and agent routing.
- All tasks T001-T035 are done. The six previously needs-rework tasks (T009, T015, T016, T026, T028, T029) were reworked on 2026-06-02 with automated evidence, and T035 passed via the manual desktop smoke the same day. Review-signoff is accepted.

## Notes

- Iteration plan now has full task decomposition with requirement traceability and effort estimates.
- Every task row is traceable to at least one FR/SC and assigned to a baseline owner role.
- Status is "reviewing" with review-signoff **accepted** (2026-06-02). The first review found blocking runtime gaps in T009, T015, T016, T026, T028, T029, and T035; the 2026-06-02 rework resolved the six code-level gaps (build/tests/governance/mechanical all green) and the T035 manual desktop smoke then passed all five checks on a real Windows 11 desktop, clearing the last blocker. Next gate: retro.
- Current plan fits the configured capacity exactly; any added scope should defer from the lowest-priority slices first (US3, then polish work that does not alter requirement coverage).
- Quality artifacts have been generated and are ready for reviewer validation during the review phase.
- Implementation is complete for T001-T035, including the 2026-06-02 rework of T009/T015/T016/T026/T028/T029 and the passing T035 manual desktop smoke. A packaging gap surfaced during T035 (unpackaged framework-dependent launch failed on the test machine; ran self-contained) — recorded as a decision and reconciled in plan.md.
- Re-validation evidence (2026-06-02): `dotnet build WinUIEyes.sln` 0/0; Core xUnit 13/13; App MSTest 8/8; `validate-governance.ps1` PASS; mechanical checks no findings.
