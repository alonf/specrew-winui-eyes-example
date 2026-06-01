# Review: Iteration 001

**Schema**: v1
**Reviewed**: 2026-06-01T23:54:16.606+03:00
**Re-reviewed**: 2026-06-02
**Overall Verdict**: accepted
**Blocker Scope**: Cleared. All code-level gaps were resolved by the 2026-06-02 rework, and the T035 manual desktop smoke passed all five checks on a real Windows 11 desktop (2026-06-02).

## Re-Review Summary (2026-06-02)

The six tasks returned for rework (T009, T015, T016, T026, T028, T029) have been reworked and now carry automated evidence:

- **T015** — continuous polling added via an `IPollingClock` seam; `PointerPollingService.Start/Stop` drive `TryPollAndPublish` on a UI-thread `DispatcherTimerPollingClock` (~16 ms). Cadence proven by tick-driven publish tests.
- **T016** — `EyesViewModel` now computes gaze from each window's live `AppWindow` rectangle via `TrackWindow(Func<WindowBounds>)`, and unsubscribes on `Dispose`.
- **T009** — `DisplayAreaProvider` enumerates live displays through `DisplayArea.FindAll()` and maps via the pure `LiveDisplayScreenMapper` with validation + single-primary fallback.
- **T029** — `EyesWindowFactory.ApplyPlacement` applies resolved coordinates to the live `AppWindow.MoveAndResize`; `App` calls it for every hosted window before activation.
- **T026/T028** — integration tests now exercise the real sampling/mapping/placement pipeline (no stub) and prove placement honors the layout sampled for each spawn.

Automated re-run: `dotnet build WinUIEyes.sln` ✅ 0 warnings / 0 errors; Core xUnit ✅ 13/13; App MSTest ✅ 8/8; `validate-governance.ps1` ✅ PASS (iteration 001); mechanical checks ✅ no findings.

**Honesty note (carried from the first review):** automated green proves the seams and pure logic, not live WinUI runtime behavior. The live `DisplayArea.FindAll()` enumeration, `AppWindow` positioning, on-screen continuous tracking, and SC-001 latency are only provable on an interactive Windows desktop. They cannot run in this headless CLI host (the WinUI/MSIX PRI tooling does not load). Those success criteria therefore remain **code-complete, pending T035** rather than passed.

## Evidence Reviewed

- Spec, plan, tasks, state, drift, and quality artifacts under `specs/001-winui-eyes/`
- `dotnet build WinUIEyes.sln`
- `dotnet test tests\WinUIEyes.Core.Tests\WinUIEyes.Core.Tests.csproj` (13/13)
- `dotnet test tests\WinUIEyes.App.IntegrationTests\WinUIEyes.App.IntegrationTests.csproj` (8/8)
- Reworked runtime wiring in `src\WinUIEyes.App\App.xaml.cs`, `src\WinUIEyes.App\Views\EyesViewModel.cs`, `src\WinUIEyes.App\Interop\DisplayAreaProvider.cs`, `src\WinUIEyes.App\Interop\DispatcherTimerPollingClock.cs`, `src\WinUIEyes.App\Windows\EyesWindow.xaml.cs`, `src\WinUIEyes.App\Windows\EyesWindowFactory.cs`
- New/changed Core: `src\WinUIEyes.Core\Services\PointerPollingService.cs`, `src\WinUIEyes.Core\Services\IPollingClock.cs`, `src\WinUIEyes.Core\Services\LiveDisplayScreenMapper.cs`, `src\WinUIEyes.Core\Models\WindowBounds.cs`

## Evidence Classification

| Lens | Status | Evidence |
| --- | --- | --- |
| Implemented | pass (code) | Continuous polling, per-window gaze geometry, live display enumeration, and live-window placement are now implemented; runtime confirmation is T035. |
| Enforced | pass (code) | Session-only/no-management-UI scope respected; live screen detection and spawn-coordinate application now wired into the runtime path. |
| Observable | pass | Build/tests/governance/mechanical all green, and the T035 manual desktop smoke passed all five checks, confirming SC-001..SC-005 at runtime. |
| Documented | pass | Spec, quickstart, manual smoke checklist, drift log, quality evidence, and reviewer closeout artifacts are present, updated, and traceable. |

## Task Verdicts

| Task | Requirement | Verdict | Notes |
| ---- | ----------- | ------- | ----- |
| T001 | FR-001, FR-002, FR-004, FR-006, SC-001, SC-002, SC-003 | pass | Solution scaffold and project graph exist as planned. |
| T002 | FR-001, FR-002, FR-003, FR-004, FR-006 | pass | WinUI/core package references align to the planned stack. |
| T003 | FR-001, FR-002, FR-004, FR-006, SC-001, SC-002, SC-003, SC-005 | pass | Test projects and packages are present. |
| T004 | FR-009, SC-001, SC-002, SC-003, SC-005 | pass | Shared .NET 10 compiler/analyzer settings are configured. |
| T005 | FR-001, FR-002, FR-003, FR-008, FR-011 | pass | Session and pointer entities are present and traceable. |
| T006 | FR-004, FR-005, FR-006, FR-007, FR-010 | pass | Window, screen, and spawn entities exist with the required fields. |
| T007 | FR-002, FR-003, FR-004, FR-006, FR-007 | pass | Service seams are defined; runtime wiring now complete. |
| T008 | FR-001, FR-004, FR-005, FR-010, FR-011 | pass | Coordinator lifecycle scaffold supports register, spawn request, and selective close flows. |
| T009 | FR-002, FR-003, FR-006, FR-007 | pass (code) | `DisplayAreaProvider` now enumerates live displays via `DisplayArea.FindAll()` and maps through `LiveDisplayScreenMapper` with a primary fallback. Live enumeration confirmed by T035. |
| T010 | FR-001, FR-004, FR-005, FR-011 | pass | App composition root and factory wiring exist; downstream runtime behavior now wired. |
| T011 | FR-002, FR-003, SC-001 | pass | Core gaze-vector tests cover calculator direction/clamping behavior. |
| T012 | FR-001, FR-008, FR-011, SC-004, SC-005 | pass | Lifecycle tests cover fresh-session and last-window exit behavior. |
| T013 | FR-002, FR-003, SC-001 | pass | Pointer fan-out unit tests plus new continuous-cadence and stop tests. |
| T014 | FR-002, FR-003, SC-001 | pass | Core gaze math implementation matches its unit coverage. |
| T015 | FR-002, FR-003, SC-001 | pass (code) | Continuous polling implemented via `IPollingClock` + `Start/Stop`; cadence proven by tick-driven publish tests. On-screen latency is T035. |
| T016 | FR-002, FR-003, SC-001 | pass (code) | `EyesViewModel` uses each window's live `AppWindow` rectangle and disposes its subscription on close. Live rendering is T035. |
| T017 | FR-002, FR-003, FR-009, SC-001 | pass | Minimal eyes-only UI and bindings are present. |
| T018 | FR-001, FR-008, FR-011, SC-004, SC-005 | pass | Initial launch and last-window exit behavior are wired. |
| T019 | FR-004, FR-005, SC-002 | pass | Exactly-one-spawn sequencing tests exist. |
| T020 | FR-004, FR-005, FR-010, SC-002, SC-005 | pass | Selective-close and spawn workflow tests cover coordinator behavior. |
| T021 | FR-004, FR-005, FR-010, SC-002, SC-005 | pass | Active-window coordination preserves siblings and spawn origin data. |
| T022 | FR-004, FR-005, FR-009, SC-002 | pass | Click-to-spawn command wiring is present on the eyes surface. |
| T023 | FR-004, FR-005, SC-002 | pass | Child-window creation and registration flow exists. |
| T024 | FR-005, FR-010, SC-002, SC-005 | pass | Close-flow coordination preserves surviving windows; per-window VM now disposes cleanly. |
| T025 | FR-006, FR-007, SC-003 | pass | Placement bounds tests cover the core placement service. |
| T026 | FR-006, FR-007, SC-003 | pass (code) | Integration tests now exercise the real `LiveDisplayScreenMapper` sampling/validation/fallback pipeline, not a stub. |
| T027 | FR-006, FR-007, SC-003 | pass | Placement service resolves visible positions within provided work areas. |
| T028 | FR-006, FR-007, SC-003 | pass (code) | Spawn flow re-queries the provider each spawn, and the provider now yields real (or validated-fallback) screens; refresh-per-layout proven by integration test. |
| T029 | FR-006, FR-007, SC-003 | pass (code) | Resolved coordinates are applied to the live window via `EyesWindowFactory.ApplyPlacement` → `AppWindow.MoveAndResize`. Visible placement is confirmed by T035. |
| T030 | FR-006, FR-007, SC-003 | pass | Oversized/off-edge placement clamping exists in the core service. |
| T031 | SC-001, SC-002, SC-003, SC-004, SC-005 | pass | Manual smoke checklist exists and matches the required runtime checks. |
| T032 | FR-009, SC-004, SC-005 | pass | Quickstart documents verification flow and deferred scope correctly. |
| T033 | FR-001..FR-007, SC-001, SC-002, SC-003 | pass | Reviewer reran solution build and core tests successfully (13/13). |
| T034 | FR-001, FR-004, FR-005, FR-010, FR-011, SC-002, SC-005 | pass | Reviewer reran MSTest integration checks successfully (8/8). |
| T035 | FR-001, FR-002, FR-004, FR-006, FR-008, FR-010, FR-011, SC-001..SC-005 | pass | Manual desktop smoke executed on Windows 11 (self-contained x64 run); all five checks PASS. See manual-smoke-notes.md. |

## Requirement Findings

- **FR-001, FR-004, FR-005, FR-008, FR-009, FR-010, FR-011**: Implemented with supporting automated evidence.
- **FR-002, FR-003, SC-001**: Implemented and confirmed — continuous polling + real per-window geometry; T035 verified live on-screen pointer tracking.
- **FR-006, FR-007, SC-003**: Implemented and confirmed — live screen enumeration + live-window placement; T035 verified fully-visible placement on a real desktop.
- **SC-002, SC-004, SC-005**: Confirmed by automated evidence and the T035 manual smoke (one-window-per-click, fresh session, selective + last-window close/exit).

## Gap Ledger

- FR-002 / FR-003 / SC-001 — **fixed-now**: continuous polling implemented (`PointerPollingService.Start` + `DispatcherTimerPollingClock`); App starts the loop on launch. Verified by automated tests and the T035 desktop smoke.
- FR-002 / FR-003 — **fixed-now**: `EyesViewModel` computes gaze from the live window rectangle (`TrackWindow` + `EyesWindow.GetCurrentBounds`). Verified by automated tests and the T035 desktop smoke.
- FR-006 / FR-007 / SC-003 — **fixed-now**: `DisplayAreaProvider` enumerates live displays (`DisplayArea.FindAll()` → `LiveDisplayScreenMapper`). Verified by automated tests and the T035 desktop smoke.
- FR-006 / FR-007 / SC-003 — **fixed-now**: resolved coordinates applied to the live window (`EyesWindowFactory.ApplyPlacement` → `AppWindow.MoveAndResize`). Verified by the T035 desktop smoke.
- SC-001 / SC-002 / SC-003 / SC-004 / SC-005 — **fixed-now**: `T035` manual smoke executed on a real Windows 11 desktop (2026-06-02); all five checks PASS, recorded in `manual-smoke-notes.md`.

## Packaging Note (not a spec gap)

- A framework-dependent unpackaged launch failed on the test machine despite matching Windows App Runtime 1.7 packages; the app was run self-contained, which launched cleanly (runtime delivery **fixed-now**). MSIX packaging is **deferred** as a future option. Decision recorded in `.squad/decisions.md` and reconciled in `plan.md`; carry to retro.

## Next Valid Action

1. Review-signoff: **accepted** — T035 passed and all drift is resolved. Proceed to the retro boundary (human-judgment gate).
2. Carry the packaging-model decision (unpackaged self-contained run vs deferred MSIX) into retro/closeout as a follow-up signal.
3. No code work remains for the v1 scope; the iteration may close after retro.

## Notes

- Re-review on 2026-06-02 verified the rework against automated build/test/governance/mechanical evidence; all code-level review blockers are closed.
- T035 manual desktop smoke passed all five checks on a real Windows 11 desktop (2026-06-02), supplying the runtime evidence the automated checks could not. Iteration review is accepted.
