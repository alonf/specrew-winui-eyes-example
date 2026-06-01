# Drift Log: Iteration 001

**Schema**: v1

## Summary

**Total drift events**: 4
**Resolution rate**: 100% (4/4 resolved)
**Specification drift**: All review blockers resolved — three code-level drifts via the 2026-06-02 rework, and the runtime-evidence blocker (T035 manual smoke) via a passing desktop run on 2026-06-02.

## Events

### DR-001

- **Detected At**: 2026-06-01T23:54:16.606+03:00
- **Task Ref**: T015
- **Requirement Ref**: FR-002, FR-003, SC-001
- **Type**: incomplete
- **Severity**: critical
- **Description**: Continuous desktop-wide pointer tracking was not delivered. `PointerPollingService` only exposes a one-shot `TryPollAndPublish()` method, and `App.xaml.cs` invokes it only during initial launch and spawn handling.
- **Requirement Citation**: FR-002 requires each open eyes window to continuously reflect the current global mouse pointer position, and FR-003 requires that tracking continue outside the eyes window bounds.
- **Resolution Path**: human-decision
- **Resolution Detail**: Route back to implementation to add recurring pointer polling and rerun automated plus manual tracking evidence before review restarts.
- **Status**: resolved
- **Resolved At**: 2026-06-02
- **Resolution Evidence**: Added `IPollingClock` seam; `PointerPollingService.Start(interval)/Stop()` now drive `TryPollAndPublish` continuously. `App` wires a UI-thread `DispatcherTimerPollingClock` at ~16 ms and starts the loop on launch. Cadence proven by `PointerTrackingCoordinatorTests` (tick-driven publish count). On-screen latency confirmation remains part of T035.

### DR-002

- **Detected At**: 2026-06-01T23:54:16.606+03:00
- **Task Ref**: T016
- **Requirement Ref**: FR-002, FR-003
- **Type**: incomplete
- **Severity**: moderate
- **Description**: `EyesViewModel` calculates gaze using hardcoded window origin `(0,0)` and hardcoded size `160x100`, so each window does not orient from its real desktop position and size.
- **Requirement Citation**: FR-002 requires each open eyes window to orient its pupils toward the pointer, and FR-003 requires desktop-wide pointer tracking for each window.
- **Resolution Path**: human-decision
- **Resolution Detail**: Route back to implementation to supply actual window coordinates/size into gaze computation and prove the behavior with updated tests plus reviewer smoke.
- **Status**: resolved
- **Resolved At**: 2026-06-02
- **Resolution Evidence**: `EyesViewModel.TrackWindow(Func<WindowBounds>)` now sources each window's live `AppWindow` position/size (via `EyesWindow.GetCurrentBounds`) and feeds the real rectangle to `GazeVectorCalculator`. The view-model also unsubscribes from `PointerPublished` on `Dispose` so closed windows stop tracking. Per-window gaze math is unit-covered (`GazeVectorCalculatorTests`); live rendering remains part of T035.

### DR-003

- **Detected At**: 2026-06-01T23:54:16.606+03:00
- **Task Ref**: T029
- **Requirement Ref**: FR-006, FR-007, SC-003
- **Type**: incomplete
- **Severity**: critical
- **Description**: Real multi-screen placement is not delivered. `DisplayAreaProvider` returns a synthetic single-screen list, and computed spawn coordinates are never applied to the live WinUI window.
- **Requirement Citation**: FR-006 requires each spawned window to appear at a random visible position on a detected screen, and FR-007 requires all currently detected screens to be considered.
- **Resolution Path**: human-decision
- **Resolution Detail**: Route back to implementation to enumerate live displays, apply the resolved coordinates to the runtime window, rerun tests, and repeat multi-screen smoke validation.
- **Status**: resolved
- **Resolved At**: 2026-06-02
- **Resolution Evidence**: `DisplayAreaProvider` now samples live displays via `DisplayArea.FindAll()` and maps them through the pure `LiveDisplayScreenMapper` (validate/drop-invalid/primary-fallback), and `EyesWindowFactory.ApplyPlacement` applies the resolved coordinates to the live `AppWindow.MoveAndResize`. Mapping, fallback, and sampling→placement are unit/integration covered (`LiveDisplayScreenMapperTests`, `DisplaySamplingPlacementTests`, `DisplayAreaProviderTests`, `SpawnPlacementTests`). The live `FindAll()`/`AppWindow` calls cannot run in a headless host and are confirmed by T035.

### DR-004

- **Detected At**: 2026-06-01T23:54:16.606+03:00
- **Task Ref**: T035
- **Requirement Ref**: SC-001, SC-002, SC-003, SC-004, SC-005
- **Type**: incomplete
- **Severity**: moderate
- **Description**: Required manual desktop smoke evidence is still missing because the review environment is non-interactive. Runtime success criteria remain unverified.
- **Requirement Citation**: SC-001 through SC-005 require visible runtime confirmation for pointer latency, spawn counting, multi-screen visibility, fresh-session startup, and close-flow behavior.
- **Resolution Path**: human-decision
- **Resolution Detail**: Run the quickstart smoke flow on an interactive Windows desktop and replace the blocked placeholder in `manual-smoke-notes.md` with actual results before review resumes. The code-level blockers (DR-001/DR-002/DR-003) are now resolved, so the smoke run is unblocked from a code standpoint.
- **Status**: resolved
- **Resolved At**: 2026-06-02
- **Resolution Evidence**: Manual desktop smoke executed on Windows 11 (self-contained unpackaged x64 run); all five checks PASS (startup, live pointer tracking, click-to-spawn, fully-visible placement, selective/last-window close). Recorded in `specs/001-winui-eyes/manual-smoke-notes.md`. Surfaced a packaging gap (unpackaged framework-dependent launch failed → ran self-contained), recorded as a decision in `.squad/decisions.md`.

## Notes

- Batch review found concrete requirement drift (DR-001..DR-004) at the first review.
- Rework on 2026-06-02 resolved the three code-level drifts (DR-001/DR-002/DR-003) with automated evidence.
- DR-004 resolved 2026-06-02 by a passing manual desktop smoke (all five checks). All drift is now resolved; the iteration is review-accepted and ready for retro.
