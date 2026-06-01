# Implementation Plan: WinUI Eyes

**Branch**: `001-winui-eyes` | **Date**: 2026-06-01 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-winui-eyes/spec.md`

## Summary

Build a Windows desktop toy as a packaged WinUI 3 / Windows App SDK application on .NET 10. The app opens with one eyes window, tracks the desktop-wide cursor for every open window, spawns exactly one additional window per click, and places new windows at random fully visible positions across currently detected displays. The implementation stays session-only, intentionally omits persistence and management UI, and keeps view-independent math and placement logic in a testable core library.

## Technical Context

**Language/Version**: C# 12 on .NET 10

**Primary Dependencies**: WinUI 3 (`Microsoft.UI.Xaml`), Windows App SDK 2.x stable line (`Microsoft.UI.Windowing`, `DisplayArea`, `AppWindow`), Win32 `GetCursorPos` interop via CsWin32 or targeted P/Invoke, .NET built-in analyzers

**Storage**: N/A (session-only runtime state; no persistence by design)

**Testing**: xUnit for pure core logic, MSTest WinUI test app for windowing/integration seams, manual desktop smoke verification for rendered multi-window behavior

**Target Platform**: Windows 10 version 1809+ and Windows 11 desktop, packaged WinUI 3 app

**Project Type**: Desktop app

**Performance Goals**: Cursor-to-gaze updates observed within 50 ms under normal desktop load, click-to-spawn stays perceptibly immediate, and the app remains responsive during the 20-window manual sampling described by the spec

**Constraints**: Desktop-wide pointer tracking must work outside any app window, each click creates exactly one new window, spawned windows must remain fully visible inside a detected screen work area, v1 excludes tray/settings/persistence, and UI-thread work must stay lightweight because all WinUI windows share the same dispatcher thread

**Scale/Scope**: Single-user desktop toy; initial launch starts with one window; validation scope covers at least 20 spawned windows across single- and multi-monitor setups

**Notable Assumptions**:

- Windows desktop implementation is acceptable and aligned with the feature name plus clarified scope.
- Random placement guarantees full visibility on a detected screen, not collision avoidance between sibling eyes windows.
- Re-sampling detected displays on each spawn is sufficient for v1; already-open windows remain where they are unless the user closes them.
- v1 run model (decided 2026-06-02 during the T035 smoke): the app runs **unpackaged** (`WindowsPackageType=None`) and is launched **self-contained** (bundling the Windows App SDK runtime) for a dependency-free run; a framework-dependent unpackaged launch failed to resolve the runtime on the test machine. MSIX packaging remains a deferred future option, not a v1 release blocker. See `.squad/decisions.md`.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Phase 0 Check

- **Lifecycle authorization**: PASS — `clarify -> plan` approval is already recorded in `.specrew/start-context.json`.
- **Specification readiness**: PASS — `spec.md` is clarified, bounded, and accompanied by a passing requirements checklist.
- **Project constitution**: PASS WITH NOTE — `.specify/memory/constitution.md` is still the stock template, so there are no additional project-specific constitutional constraints to enforce beyond the active Specrew lifecycle rules and the explicit planning inputs supplied for this feature.
- **Quality-profile readiness**: PASS — planning explicitly carries `quality-profile.custom-composition.v1` in `bounded-custom-composition` mode with the required lenses, risk dimensions, Phase 1 gates, and Phase 2 deferrals.

### Post-Phase 1 Re-Check

- **Scope discipline**: PASS — design remains limited to tracking, click-to-spawn, random placement, and close behavior; no persistence or management surfaces were added.
- **Maintainability/testability**: PASS — core math, placement, and coordination logic are separated from WinUI views and can be tested without rendering XAML.
- **Interface discipline**: PASS — no fake public/network/CLI contract was introduced for a purely desktop-local feature slice.

## Phase 1 Quality Planning

**Phase Scope**: `phase-1-first-slice`
**Inferred Quality Profile**: `quality-profile.custom-composition.v1`
**Resolution Mode**: `bounded-custom-composition`
**Selected preset ref or explicit custom composition**: Explicit bounded custom composition using `security-baseline@v1.0.0`, `robustness-baseline@v1.0.0`, `test-integrity@v1.0.0`
**Bounded custom composition**: This repository is still greenfield, so the quality plan uses explicit Windows desktop assumptions and reviewable evidence instead of pretending a stronger stack-specific preset already exists.

### Stack Surfaces in Scope

| Stack Surface | Recognized Stack | Planned Paths | Why It Is In Scope |
| --- | --- | --- | --- |
| `desktop-ui-surface` | `winui3-desktop` | `src/WinUIEyes.App/**` | Hosts WinUI windows, pointer polling loop wiring, click handling, and display-aware window placement |
| `core-logic-surface` | `.net-core-library` | `src/WinUIEyes.Core/**` | Holds gaze math, pointer abstractions, placement policy, and window/session coordination |
| `verification-surface` | `.net-test-projects` | `tests/**` | Carries unit, integration, and manual evidence scaffolding for the feature |

### Risk Dimensions

| Risk Dimension | Status | Rationale |
| --- | --- | --- |
| `code-quality` | `required` | Greenfield desktop code must stay small, reviewable, and analyzer-friendly. |
| `design-quality-and-separation-of-concerns` | `required` | WinUI rendering should not absorb math, placement, or session orchestration logic. |
| `verification-confidence` | `required` | Pointer tracking and spawn semantics need evidence beyond "it builds". |
| `maintainability` | `required` | Window lifecycle and monitor handling should remain understandable for later iterations. |
| `security` | `required` | Even a toy app touches OS APIs and global cursor state, so boundary use must stay explicit and least-privilege. |
| `robustness` | `required` | Screen changes, off-edge cursor positions, and rapid clicking must degrade predictably. |
| `concurrency-correctness` | `not-applicable` | All planned behavior stays on a single WinUI dispatcher thread with no concurrent shared-state workflow. |
| `resiliency` | `not-applicable` | v1 has no network/service dependency or reconnect path. |
| `retry-idempotency-and-recovery` | `not-applicable` | Click spawning and pointer polling do not introduce a retry/recovery protocol in this slice. |

### Quality Tool Bundle

| Area | Selection |
| --- | --- |
| Bundle ID | `phase1-custom-quality-bundle` |
| Mechanical Checks | `dead-field`, `anti-pattern`, `test-integrity` |
| Ecosystem Tools | .NET analyzers enabled as errors for the solution, `dotnet build`, `dotnet test` for core projects, VSTest/Visual Studio test execution for packaged WinUI integration tests |
| Manual Evidence | Phase 1 plan review, `specs/<feature>/iterations/<NNN>/quality/quality-evidence.md`, and desktop smoke steps from `quickstart.md` |

### Required Phase 1 Quality Gates

| Required Quality Gate | Category | Evidence Source | Planning Notes |
| --- | --- | --- | --- |
| `dead-field` | `mechanical` | `specs/<feature>/iterations/<NNN>/quality/mechanical-findings.json` | Watch for unused view state, abandoned placement fields, and decorative DTOs. |
| `anti-pattern` | `mechanical` | `specs/<feature>/iterations/<NNN>/quality/mechanical-findings.json` | Reject code-behind accumulation, hidden singleton state, and monitor math duplicated across views. |
| `test-integrity` | `mechanical` | `specs/<feature>/iterations/<NNN>/quality/mechanical-findings.json` | Require assertion-driven tests for gaze math, spawn counting, and close-flow behavior. |
| `stack-tooling-evidence` | `tooling` | `specs/<feature>/iterations/<NNN>/quality/quality-evidence.md` | Record the chosen build, analyzer, and test commands once the solution is scaffolded. |
| `quality-lens-review` | `manual-evidence` | `specs/<feature>/iterations/<NNN>/quality/quality-evidence.md` | Review security, robustness, and test-integrity lens expectations against the concrete implementation. |

### Not-Applicable Dimensions and Rationale

| Dimension | Rationale | Omitted Gates |
| --- | --- | --- |
| `concurrency-correctness` | The design deliberately avoids background workers, cross-thread UI mutation, and shared mutable state across multiple dispatchers. | `concurrency-correctness-review` |
| `resiliency` | The app has no external service, transport, or reconnect scenario. Robustness is still reviewed for local failure semantics. | `resiliency-semantics-review` |
| `retry-idempotency-and-recovery` | A pointer-following desktop toy does not expose retryable workflows or persisted recovery semantics in v1. | `retry-idempotency-review` |

### Explicit Phase 2 Deferrals

- Strongest-class routing evidence remains explicit but deferred until the routed execution path exists.
- Dedicated bug-hunter execution remains explicit but deferred to a later quality slice.
- Drift automation remains explicit but deferred to later implementation/review work.

**Note**: `quality/hardening-gate.md`, `quality/quality-evidence.md`, and `quality/mechanical-findings.json` are now produced as part of the before-implement readiness repair and are located in `iterations/001/quality/`.

## Research Summary

- **Stack choice**: Use WinUI 3 with Windows App SDK for a new Windows-native desktop app.
- **Windowing model**: Create one WinUI `Window` per eyes instance and use the paired `AppWindow` for size/position control.
- **Pointer tracking**: Use a lightweight polling source around Win32 `GetCursorPos`, then fan out updates through a session coordinator instead of installing global hooks.
- **Multi-monitor placement**: Use `DisplayArea.FindAll()` and `DisplayArea.WorkArea` to choose a random fully visible position.
- **Verification**: Keep gaze math and placement in pure .NET classes, then layer WinUI integration tests and manual desktop checks on top.
- **Contracts decision**: No external interface contract is appropriate for this slice; the feature is desktop-local behavior only.

See [research.md](./research.md) for rationale and alternatives.

## Phase 1 Design

### Planned Runtime Architecture

1. **App Host (`WinUIEyes.App`)**
   - Starts the first eyes window on launch.
   - Owns the session-level service container and window registry.
   - Exits when the last active eyes window closes.

2. **Window Session Coordinator (`WinUIEyes.Core`)**
   - Tracks active windows and their lifecycle.
   - Handles "spawn exactly one window" requests from any existing window.
   - Publishes pointer snapshots to each registered window view-model/presenter.

3. **Pointer Tracking Service (`WinUIEyes.Core` + thin app adapter)**
   - Wraps `GetCursorPos`.
   - Polls on a `DispatcherTimer` at a modest cadence (for example 16-33 ms).
   - Exposes testable snapshots instead of coupling logic to WinUI events.

4. **Display Placement Service (`WinUIEyes.Core`)**
   - Receives current detected display work areas from a WinUI/Windowing adapter.
   - Chooses a random visible position for a given window size.
   - Keeps placement deterministic under a supplied RNG in tests.

5. **Eyes View / Presenter**
   - Converts desktop coordinates into window-local gaze vectors.
   - Draws the pupils from derived state.
   - Raises spawn and close signals without containing business logic.

### Data Model Output

The runtime data entities and state transitions for the slice are documented in [data-model.md](./data-model.md).

### Interface Contracts

No external interface contract is planned for this feature. The slice exposes no public HTTP/API/CLI/schema surface and does not need an artificial contract folder just to satisfy the template. This decision is intentional and should remain in place unless a later slice introduces a real external interface.

### Verification Strategy

| Scope | Planned Evidence |
| --- | --- |
| `FR-001`, `FR-008`, `FR-011`, `SC-004`, `SC-005` | Startup/close-flow integration checks plus manual session-reset verification |
| `FR-002`, `FR-003`, `SC-001` | Unit tests for gaze-vector math and manual desktop verification of visible tracking latency |
| `FR-004`, `FR-005`, `SC-002` | Integration tests for click-to-spawn counting and active-window registry behavior |
| `FR-006`, `FR-007`, `SC-003` | Unit tests for placement bounds plus manual multi-monitor sampling |
| Edge cases | Unit coverage for off-edge cursor direction, display re-sampling decisions, and rapid-click spawn counting |

## Project Structure

### Documentation (this feature)

```text
specs/001-winui-eyes/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── tasks.md
└── iterations/
    └── 001/
        ├── plan.md
        ├── state.md
        ├── drift-log.md
        └── quality/
            ├── quality-evidence.md
            ├── hardening-gate.md
            └── mechanical-findings.json
```

`contracts/` is intentionally omitted because no external interface contract is appropriate for this desktop-local slice.

### Source Code (repository root)

```text
src/
├── WinUIEyes.App/
│   ├── App.xaml
│   ├── MainWindow.xaml
│   ├── Windows/
│   ├── Views/
│   └── Interop/
└── WinUIEyes.Core/
    ├── Models/
    ├── Services/
    ├── Geometry/
    └── Coordination/

tests/
├── WinUIEyes.Core.Tests/
└── WinUIEyes.App.IntegrationTests/
```

**Structure Decision**: Use a two-project desktop structure: a thin WinUI app shell in `src/WinUIEyes.App` and a testable domain/core library in `src/WinUIEyes.Core`, with separate unit and integration test projects under `tests/`.

## Complexity Tracking

No constitution violations or complexity exceptions are currently justified.
