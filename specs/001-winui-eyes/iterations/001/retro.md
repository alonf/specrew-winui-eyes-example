# Retrospective: Iteration 001

**Schema**: v1
**Date**: 2026-06-02

## Estimation Accuracy

Per-task wall-clock was not time-tracked (AI-executed lifecycle), so task-level Actual/Delta are not measured (`n/t`). Effort variance is captured qualitatively in Phase Variance below; the headline is an unplanned rework loop across six tasks plus a packaging/runtime discovery during the manual smoke.

| Task | Estimated | Actual | Delta |
| ---- | --------- | ------ | ----- |
| T001-T008 | 4.5 | n/t | n/t |
| T009 (rework) | 0.5 | n/t | + rework |
| T010-T014 | 3.5 | n/t | n/t |
| T015 (rework) | 1 | n/t | + rework |
| T016 (rework) | 0.5 | n/t | + rework |
| T017-T025 | 5 | n/t | n/t |
| T026 (rework) | 0.5 | n/t | + rework |
| T027 | 0.5 | n/t | n/t |
| T028 (rework) | 0.5 | n/t | + rework |
| T029 (rework) | 0.5 | n/t | + rework |
| T030-T034 | 2.5 | n/t | n/t |
| T035 | 0.5 | n/t | + packaging/runtime fix |

**Average variance**: not measured (no wall-clock tracking); six tasks required an unplanned rework pass.

## Phase Variance

| Phase | Estimated | Actual | Delta | Notes |
| ----- | --------- | ------ | ----- | ----- |
| Planning | 1.0 | ~1.0 | ~0 | Task decomposition and traceability were sound; the plan correctly anticipated the Core/App split. |
| Discovery/Spikes | 0.0 | 0.0 | 0 | No spike; in hindsight a launch spike would have surfaced the packaging gap earlier. |
| Implementation | 17.0 | higher | + | First pass compiled and passed stubbed tests but left six tasks functionally hollow at runtime. |
| Review | 1.0 | higher | + | Review correctly blocked on runtime gaps; re-review added a second pass. |
| Rework | 1.0 | higher | + | Six-task rework + a packaging/runtime fix discovered during the manual smoke exceeded the 1.0 buffer. |

## Drift Summary

- Total drift events: 4
- Resolved via spec update: 0
- Resolved via revert: 0
- Deferred: 0
- Escalated to human decision: 4
- Note: all four were routed to human decision and resolved — DR-001/DR-002/DR-003 by the human-authorized implementation rework, and DR-004 by a passing manual desktop smoke. A fifth, non-drift finding (packaging/run model) surfaced during the smoke and was resolved + recorded as a decision.

## What Went Well

- **Clean Core/App separation paid off.** Because gaze math, placement, display mapping, and coordination already lived in `WinUIEyes.Core`, the rework was surgical and unit-testable; only thin WinUI adapters needed runtime verification.
- **Governance caught a real defect.** The reviewer block was correct: the first pass compiled and passed stubbed tests but did not work at runtime. The no-gap policy prevented shipping a hollow implementation.
- **Advisor-guided WinUI approach avoided rookie mistakes.** Using a UI-thread `DispatcherTimer` (never a threadpool timer) and treating `dotnet build` as the API-shape gate meant the uncertain WinUI APIs (DisplayArea, AppWindow, DispatcherTimer.Tick) compiled correctly the first time.
- **Honest verdict discipline held.** FR-002/003/006/007 and SC-001/003 were kept "code-complete, pending T035" rather than marked passed on headless green — which is exactly what made the final T035 evidence meaningful.
- **Self-contained run unblocked the smoke** after the unpackaged framework-dependent launch failed to resolve the runtime.

## What Didn't Go Well

- **"Green tests" masked a non-working app.** Six tasks were marked done on stubbed-test-green while the runtime behavior (continuous polling, real window geometry, live display enumeration, live-window placement) was absent. This was the dominant failure pattern and the reason for the block.
- **The app couldn't even launch — discovered only at smoke.** Packaging/run model was never configured (`WindowsPackageType` unset → REGDB_E_CLASSNOTREG), and even unpackaged it needed a self-contained build. A runtime-bearing feature went through plan → implement → first review without anyone confirming the app starts.
- **WinUI adapter layer is not headless-testable**, so automated suites structurally cannot prove the runtime behavior; this was under-acknowledged in the original plan and only made explicit during rework.

## Improvement Actions

1. Owner: Implementer | Phase: implementation | Type: process | Expected effect: for runtime-bearing (GUI/UI) tasks, do not mark "done" on stubbed-test-green alone — require at least a minimal launch/smoke or an explicit "runtime-pending (manual)" status, so hollow implementations cannot pass as complete.
2. Owner: Planner | Phase: next planning | Type: process | Expected effect: add an early "does it launch?" spike for GUI features (packaging/run model configured in the first slice) so packaging/runtime gaps surface before review, not at final smoke.
3. Owner: Reviewer | Phase: review | Type: process | Expected effect: explicitly label adapter/runtime code in the plan as "manual-smoke-verified" and treat its automated coverage as necessary-but-insufficient, making the headless-test boundary a planned, visible fact.

## Calibration Suggestion

- Suggested capacity adjustment: keep baseline capacity at 20 SP, but reserve explicit rework + runtime-verification budget (~2-3 SP) for GUI features rather than the generic 1.0 rework buffer.
- Rationale: the 1.0 rework buffer was exceeded by a six-task rework plus a packaging/runtime fix; runtime-bearing UI work carries verification cost that headless automation does not absorb.

## Notes

- This artifact was scaffolded from plan.md, state.md, drift-log.md, and review.md and then populated with the completed-iteration evidence.
- Signal for next iteration: revisit MSIX packaging for distribution (currently deferred; v1 runs unpackaged self-contained), and consider a packaged WinUI UI-smoke harness if GUI iterations continue.
