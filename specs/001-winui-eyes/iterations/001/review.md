# Review: Iteration 001

**Schema**: v1
**Reviewed**: 2026-06-01T23:54:16.606+03:00
**Overall Verdict**: blocked

## Evidence Reviewed

- Spec, plan, tasks, state, drift, and quality artifacts under `specs/001-winui-eyes/`
- `dotnet build WinUIEyes.sln`
- `dotnet test tests\WinUIEyes.Core.Tests\WinUIEyes.Core.Tests.csproj --no-build`
- `dotnet test tests\WinUIEyes.App.IntegrationTests\WinUIEyes.App.IntegrationTests.csproj --no-build`
- Runtime wiring in `src\WinUIEyes.App\App.xaml.cs`, `src\WinUIEyes.App\Views\EyesViewModel.cs`, `src\WinUIEyes.App\Interop\DisplayAreaProvider.cs`, `src\WinUIEyes.App\Windows\EyesWindowFactory.cs`, and `src\WinUIEyes.Core\Services\PointerPollingService.cs`

## Evidence Classification

| Lens | Status | Evidence |
| --- | --- | --- |
| Implemented | partial | Session coordination, click-to-spawn, close-flow, and core placement math exist, but continuous pointer polling and real multi-display placement are incomplete at runtime. |
| Enforced | partial | Session-only scope and no-management-UI scope are respected, but the runtime does not enforce live screen detection or application of computed spawn coordinates. |
| Observable | blocked | Automated build/tests pass, but interactive smoke is still blocked and code review found runtime gaps that would prevent SC-001 and SC-003 from passing even with a desktop session. |
| Documented | pass | Spec, quickstart, manual smoke checklist, hardening gate, and reviewer closeout artifacts are present and traceable. |

## Task Verdicts

| Task | Requirement | Verdict | Notes |
| ---- | ----------- | ------- | ----- |
| T001 | FR-001, FR-002, FR-004, FR-006, SC-001, SC-002, SC-003 | pass | Solution scaffold and project graph exist as planned. |
| T002 | FR-001, FR-002, FR-003, FR-004, FR-006 | pass | WinUI/core package references align to the planned stack. |
| T003 | FR-001, FR-002, FR-004, FR-006, SC-001, SC-002, SC-003, SC-005 | pass | Test projects and packages are present. |
| T004 | FR-009, SC-001, SC-002, SC-003, SC-005 | pass | Shared .NET 10 compiler/analyzer settings are configured. |
| T005 | FR-001, FR-002, FR-003, FR-008, FR-011 | pass | Session and pointer entities are present and traceable. |
| T006 | FR-004, FR-005, FR-006, FR-007, FR-010 | pass | Window, screen, and spawn entities exist with the required fields. |
| T007 | FR-002, FR-003, FR-004, FR-006, FR-007 | pass | Service seams are defined, though later runtime wiring leaves some behavior incomplete. |
| T008 | FR-001, FR-004, FR-005, FR-010, FR-011 | pass | Coordinator lifecycle scaffold supports register, spawn request, and selective close flows. |
| T009 | FR-002, FR-003, FR-006, FR-007 | needs-work | `DisplayAreaProvider` returns a synthetic single `1920x1080` screen instead of enumerating live detected displays, so the display adapter half of this task is incomplete. |
| T010 | FR-001, FR-004, FR-005, FR-011 | pass | App composition root and factory wiring exist; remaining blockers are in downstream runtime behavior. |
| T011 | FR-002, FR-003, SC-001 | pass | Core gaze-vector tests cover calculator direction/clamping behavior. |
| T012 | FR-001, FR-008, FR-011, SC-004, SC-005 | pass | Lifecycle tests cover fresh-session and last-window exit behavior at coordinator scope. |
| T013 | FR-002, FR-003, SC-001 | pass | Pointer fan-out unit tests exist for coordinator publish behavior. |
| T014 | FR-002, FR-003, SC-001 | pass | Core gaze math implementation matches its unit coverage. |
| T015 | FR-002, FR-003, SC-001 | needs-work | `PointerPollingService` exposes only a single `TryPollAndPublish()` call and `App.xaml.cs` invokes it only at launch/spawn, so continuous polling cadence was not implemented. |
| T016 | FR-002, FR-003, SC-001 | needs-work | `EyesViewModel` hardcodes window top-left `(0,0)` and size `160x100`, so gaze does not use each real window's desktop position/size. |
| T017 | FR-002, FR-003, FR-009, SC-001 | pass | Minimal eyes-only UI and bindings are present; runtime tracking defects are upstream in polling/view-model wiring. |
| T018 | FR-001, FR-008, FR-011, SC-004, SC-005 | pass | Initial launch and last-window exit behavior are wired. |
| T019 | FR-004, FR-005, SC-002 | pass | Exactly-one-spawn sequencing tests exist. |
| T020 | FR-004, FR-005, FR-010, SC-002, SC-005 | pass | Selective-close and spawn workflow tests cover coordinator behavior. |
| T021 | FR-004, FR-005, FR-010, SC-002, SC-005 | pass | Active-window coordination preserves siblings and spawn origin data. |
| T022 | FR-004, FR-005, FR-009, SC-002 | pass | Click-to-spawn command wiring is present on the eyes surface. |
| T023 | FR-004, FR-005, SC-002 | pass | Child-window creation and registration flow exists. |
| T024 | FR-005, FR-010, SC-002, SC-005 | pass | Close-flow coordination preserves surviving windows; separate tracking defects remain in T015/T016. |
| T025 | FR-006, FR-007, SC-003 | pass | Placement bounds tests cover the core placement service. |
| T026 | FR-006, FR-007, SC-003 | needs-work | The integration test exercises a stub provider, not the real `DisplayAreaProvider`, so it does not prove live screen work-area sampling. |
| T027 | FR-006, FR-007, SC-003 | pass | Placement service resolves visible positions within provided work areas. |
| T028 | FR-006, FR-007, SC-003 | needs-work | Spawn flow re-queries the provider, but the provider itself is still synthetic single-screen data. |
| T029 | FR-006, FR-007, SC-003 | needs-work | Spawn coordinates are computed into `EyesWindowModel.Position` but never applied to the live WinUI window/AppWindow. |
| T030 | FR-006, FR-007, SC-003 | pass | Oversized/off-edge placement clamping exists in the core service. |
| T031 | SC-001, SC-002, SC-003, SC-004, SC-005 | pass | Manual smoke checklist exists and matches the required runtime checks. |
| T032 | FR-009, SC-004, SC-005 | pass | Quickstart documents verification flow and deferred scope correctly. |
| T033 | FR-001, FR-002, FR-003, FR-004, FR-005, FR-006, FR-007, SC-001, SC-002, SC-003 | pass | Reviewer reran solution build and core tests successfully; this lane is green but insufficient to prove live runtime behavior. |
| T034 | FR-001, FR-004, FR-005, FR-010, FR-011, SC-002, SC-005 | pass | Reviewer reran MSTest integration checks successfully; coverage still misses real display detection and continuous polling. |
| T035 | FR-001, FR-002, FR-004, FR-006, FR-008, FR-010, FR-011, SC-001, SC-002, SC-003, SC-004, SC-005 | blocked | Interactive desktop smoke is unavailable in this CLI environment and must not run until the T015/T016/T029/T009 gaps are repaired. |

## Requirement Findings

- **FR-001, FR-004, FR-005, FR-008, FR-009, FR-010, FR-011**: Implemented with supporting automated evidence.
- **FR-002, FR-003, SC-001**: Blocked by missing continuous polling and hardcoded window geometry in `EyesViewModel`.
- **FR-006, FR-007, SC-003**: Blocked by synthetic screen detection and missing application of resolved spawn coordinates to live WinUI windows.
- **SC-002, SC-004, SC-005**: Automated evidence is positive, but final runtime confirmation remains part of the blocked manual smoke step.

## Gap Ledger

- FR-002 / FR-003 / SC-001: `src\WinUIEyes.App\App.xaml.cs` only calls `TryPollAndPublish()` on launch and spawn, so continuous desktop-wide tracking is not implemented.
- FR-002 / FR-003: `src\WinUIEyes.App\Views\EyesViewModel.cs` computes gaze from hardcoded `(0,0)` and `160x100` values instead of the real window position and size.
- FR-006 / FR-007 / SC-003: `src\WinUIEyes.App\Interop\DisplayAreaProvider.cs` returns a synthetic single-screen list rather than enumerating currently detected displays.
- FR-006 / FR-007 / SC-003: `src\WinUIEyes.App\Windows\EyesWindowFactory.cs` computes placement, but `src\WinUIEyes.App\App.xaml.cs` never applies those coordinates to the live window.
- SC-001 / SC-002 / SC-003 / SC-004 / SC-005: `T035` manual smoke remains blocked in the non-interactive CLI environment and must be rerun on an interactive Windows desktop after code rework.

## Next Valid Action

1. Return the iteration to implementation for T009, T015, T016, T026, T028, and T029 rework.
2. Re-run `dotnet build` plus both `dotnet test` commands.
3. Run the manual smoke flow from `specs\001-winui-eyes\quickstart.md` on an interactive Windows desktop and update `specs\001-winui-eyes\manual-smoke-notes.md`.
4. Re-run governance validation and reopen review; do not advance to retro or closeout.

## Notes

- Batch drift review was performed during this review phase and recorded in `drift-log.md`.
- Automated checks are green, but they do not override missing runtime behavior or missing manual evidence.
