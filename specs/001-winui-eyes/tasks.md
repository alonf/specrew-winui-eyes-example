# Tasks: WinUI Eyes

**Input**: Design documents from `/specs/001-winui-eyes/`

**Prerequisites**: `plan.md`, `spec.md`, `research.md`, `data-model.md`, `quickstart.md`

**Contracts**: No `contracts/` directory is included for this desktop-local feature; do not add contract tasks unless a real external interface is introduced later.

**Tests**: xUnit core tests, MSTest WinUI integration checks, and manual desktop smoke validation are required by the plan/spec for this feature.

**Organization**: Tasks are grouped by user story so each slice can be implemented, verified, and reviewed with explicit FR/SC traceability.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Task can run in parallel with other tasks that touch different files and do not depend on incomplete work
- **[Story]**: Present only on user story tasks (`[US1]`, `[US2]`, `[US3]`)
- Every task below uses the required checklist format and includes exact file paths

## Path Conventions

- App shell: `src/WinUIEyes.App/**`
- Core logic: `src/WinUIEyes.Core/**`
- Core tests: `tests/WinUIEyes.Core.Tests/**`
- WinUI integration tests: `tests/WinUIEyes.App.IntegrationTests/**`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Scaffold the solution and verification projects before feature work starts.

- [X] T001 Create the solution and add all planned project references in WinUIEyes.sln
- [X] T002 [P] Configure WinUI, Windows App SDK, and core package references in src/WinUIEyes.App/WinUIEyes.App.csproj and src/WinUIEyes.Core/WinUIEyes.Core.csproj
- [X] T003 [P] Configure xUnit and MSTest package references in tests/WinUIEyes.Core.Tests/WinUIEyes.Core.Tests.csproj and tests/WinUIEyes.App.IntegrationTests/WinUIEyes.App.IntegrationTests.csproj
- [X] T004 [P] Add shared .NET 10 compiler and analyzer settings in Directory.Build.props

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Establish runtime models, service abstractions, and app composition that every story depends on.

**⚠️ CRITICAL**: Complete this phase before implementing any user story.

- [X] T005 [P] Create session and pointer runtime entities in src/WinUIEyes.Core/Models/EyesSession.cs and src/WinUIEyes.Core/Models/PointerSnapshot.cs
- [X] T006 [P] Create window, screen, and spawn request entities in src/WinUIEyes.Core/Models/EyesWindow.cs, src/WinUIEyes.Core/Models/DetectedScreen.cs, and src/WinUIEyes.Core/Models/SpawnRequest.cs
- [X] T007 [P] Define pointer, display, randomness, and window-host seams in src/WinUIEyes.Core/Services/IPointerTracker.cs, src/WinUIEyes.Core/Services/IDisplayAreaProvider.cs, src/WinUIEyes.Core/Services/IRandomSource.cs, and src/WinUIEyes.Core/Coordination/IEyesWindowHost.cs
- [X] T008 Implement the session registry and lifecycle coordination scaffold in src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs
- [X] T009 [P] Add Win32 pointer and WinUI display adapters in src/WinUIEyes.App/Interop/NativeMethods.cs, src/WinUIEyes.App/Interop/GetCursorPosPointerTracker.cs, and src/WinUIEyes.App/Interop/DisplayAreaProvider.cs
- [X] T010 Implement the app composition root and window factory registration in src/WinUIEyes.App/App.xaml.cs and src/WinUIEyes.App/Windows/EyesWindowFactory.cs

**Checkpoint**: Foundation ready; user-story implementation can begin.

---

## Phase 3: User Story 1 - Follow the pointer everywhere (Priority: P1) 🎯 MVP

**Goal**: Open with one real eyes window and keep its pupils tracking the desktop-wide pointer across screens.

**Independent Test**: Launch the app with one eyes window, move the mouse across screen edges and multiple monitors, and confirm the pupils reorient within the required latency while a fresh launch restores no previous session state.

### Tests for User Story 1

- [X] T011 [P] [US1] Add gaze-vector direction and edge-clamping unit tests in tests/WinUIEyes.Core.Tests/Geometry/GazeVectorCalculatorTests.cs
- [X] T012 [P] [US1] Add startup, fresh-session, and final-window-exit integration checks in tests/WinUIEyes.App.IntegrationTests/Startup/AppLaunchLifecycleTests.cs
- [X] T013 [P] [US1] Add pointer polling fan-out unit tests in tests/WinUIEyes.Core.Tests/Coordination/PointerTrackingCoordinatorTests.cs

### Implementation for User Story 1

- [X] T014 [P] [US1] Implement global-to-local gaze math and pupil-range clamping in src/WinUIEyes.Core/Geometry/GazeVectorCalculator.cs
- [X] T015 [US1] Implement pointer polling cadence and snapshot publishing in src/WinUIEyes.Core/Services/PointerPollingService.cs
- [X] T016 [US1] Implement pointer-driven presentation state in src/WinUIEyes.App/Views/EyesViewModel.cs
- [X] T017 [US1] Build the minimal eyes-only window UI and gaze bindings in src/WinUIEyes.App/Windows/EyesWindow.xaml and src/WinUIEyes.App/Windows/EyesWindow.xaml.cs
- [X] T018 [US1] Launch the initial eyes window and exit when the last window closes in src/WinUIEyes.App/App.xaml.cs and src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs

**Checkpoint**: User Story 1 delivers the MVP and is independently testable.

---

## Phase 4: User Story 2 - Spawn more eyes by clicking (Priority: P2)

**Goal**: Let any active eyes window create exactly one additional real window per click while keeping existing windows active.

**Independent Test**: Start with one eyes window, click visible windows repeatedly, and confirm each click creates exactly one new eyes window while existing windows continue tracking and closing one window does not close its siblings.

### Tests for User Story 2

- [X] T019 [P] [US2] Add exactly-one-spawn sequencing unit tests in tests/WinUIEyes.Core.Tests/Coordination/SpawnRequestCoordinatorTests.cs
- [X] T020 [P] [US2] Add click-to-spawn and selective-close integration checks in tests/WinUIEyes.App.IntegrationTests/Windows/EyesWindowSpawnTests.cs

### Implementation for User Story 2

- [X] T021 [P] [US2] Extend active-window coordination for spawn origin tracking and sibling survivability in src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs
- [X] T022 [US2] Raise click-to-spawn commands from each eyes surface in src/WinUIEyes.App/Windows/EyesWindow.xaml and src/WinUIEyes.App/Windows/EyesWindow.xaml.cs
- [X] T023 [US2] Create child-window hosting and registration flow in src/WinUIEyes.App/Windows/EyesWindowFactory.cs and src/WinUIEyes.App/App.xaml.cs
- [X] T024 [US2] Preserve pointer tracking after spawns and single-window closes in src/WinUIEyes.App/Views/EyesViewModel.cs and src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs

**Checkpoint**: User Stories 1 and 2 now work together without breaking independent spawn semantics.

---

## Phase 5: User Story 3 - Scatter new windows across available screens (Priority: P3)

**Goal**: Place each spawned window at a random fully visible position within the currently detected display work areas.

**Independent Test**: Spawn windows across one or more monitors and confirm each new window appears fully visible on a detected screen at varying positions, including after display topology changes.

### Tests for User Story 3

- [X] T025 [P] [US3] Add multi-screen placement bounds and visibility unit tests in tests/WinUIEyes.Core.Tests/Services/WindowPlacementServiceTests.cs
- [X] T026 [P] [US3] Add display-area work-area sampling integration checks in tests/WinUIEyes.App.IntegrationTests/Interop/DisplayAreaProviderTests.cs

### Implementation for User Story 3

- [X] T027 [P] [US3] Implement deterministic random screen selection and visible-position resolution in src/WinUIEyes.Core/Services/WindowPlacementService.cs
- [X] T028 [US3] Refresh detected display work areas on each spawn in src/WinUIEyes.App/Interop/DisplayAreaProvider.cs and src/WinUIEyes.Core/Coordination/EyesSessionCoordinator.cs
- [X] T029 [US3] Apply resolved spawn coordinates through AppWindow positioning in src/WinUIEyes.App/Windows/EyesWindowFactory.cs
- [X] T030 [US3] Clamp edge-case and oversized placements to valid work-area bounds in src/WinUIEyes.Core/Services/WindowPlacementService.cs

**Checkpoint**: All planned user stories are implemented with fully visible multi-screen placement.

---

## Phase 6: Polish & Cross-Cutting Concerns

**Purpose**: Finalize verification, traceability, and manual evidence without expanding scope beyond v1.

- [X] T031 [P] Add a manual smoke checklist for desktop validation in tests/WinUIEyes.App.IntegrationTests/Manual/manual-smoke-checklist.md
- [X] T032 [P] Update verification commands and deferred-scope guardrails in specs/001-winui-eyes/quickstart.md
- [X] T033 Run solution build and xUnit validation from WinUIEyes.sln and tests/WinUIEyes.Core.Tests/WinUIEyes.Core.Tests.csproj
- [X] T034 Run MSTest windowing-seam validation from tests/WinUIEyes.App.IntegrationTests/WinUIEyes.App.IntegrationTests.csproj and reconcile failures in src/WinUIEyes.App/App.xaml.cs and src/WinUIEyes.App/Windows/EyesWindowFactory.cs
- [ ] T035 Execute the manual desktop smoke flow from specs/001-winui-eyes/quickstart.md and capture outcomes in specs/001-winui-eyes/manual-smoke-notes.md

---

## Dependencies & Execution Order

### Phase Dependencies

- **Phase 1 → Phase 2**: Setup must finish before foundational composition starts.
- **Phase 2 → Phase 3**: Foundational abstractions and adapters block all user-story work.
- **Phase 3 → Phase 4**: US2 builds on the working single-window/pointer-following MVP from US1.
- **Phase 4 → Phase 5**: US3 depends on the click-to-spawn flow from US2 so placement can be applied to real spawned windows.
- **Phase 6**: Starts after the desired user stories are complete.

### User Story Dependencies

- **US1 (P1)**: No dependency on later stories; this is the MVP slice.
- **US2 (P2)**: Depends on US1 window lifecycle and pointer-following behavior already working.
- **US3 (P3)**: Depends on US2 spawn flow; placement logic can be developed earlier but cannot be fully verified until US2 is present.

### Within Each User Story

- Write test tasks first and confirm they fail before implementation.
- Finish pure core logic before wiring WinUI seams.
- Complete story verification before moving to the next priority.

### Parallel Opportunities

- **Setup**: T002-T004 can run in parallel after T001.
- **Foundational**: T005-T007 and T009 can run in parallel before T008/T010 integration.
- **US1**: T011-T013 can run in parallel; T014 can proceed while T012/T013 are being completed.
- **US2**: T019 and T020 can run in parallel; T021 and T022 can run in parallel before T023/T024.
- **US3**: T025 and T026 can run in parallel; T027 can proceed in parallel with T026 before T028-T030 integration.
- **Polish**: T031 and T032 can run in parallel before T033-T035.

---

## Parallel Example: User Story 1

```text
Task T011: Add gaze-vector direction and edge-clamping unit tests in tests/WinUIEyes.Core.Tests/Geometry/GazeVectorCalculatorTests.cs
Task T012: Add startup, fresh-session, and final-window-exit integration checks in tests/WinUIEyes.App.IntegrationTests/Startup/AppLaunchLifecycleTests.cs
Task T013: Add pointer polling fan-out unit tests in tests/WinUIEyes.Core.Tests/Coordination/PointerTrackingCoordinatorTests.cs
```

## Parallel Example: User Story 2

```text
Task T019: Add exactly-one-spawn sequencing unit tests in tests/WinUIEyes.Core.Tests/Coordination/SpawnRequestCoordinatorTests.cs
Task T020: Add click-to-spawn and selective-close integration checks in tests/WinUIEyes.App.IntegrationTests/Windows/EyesWindowSpawnTests.cs
Task T022: Raise click-to-spawn commands from each eyes surface in src/WinUIEyes.App/Windows/EyesWindow.xaml and src/WinUIEyes.App/Windows/EyesWindow.xaml.cs
```

## Parallel Example: User Story 3

```text
Task T025: Add multi-screen placement bounds and visibility unit tests in tests/WinUIEyes.Core.Tests/Services/WindowPlacementServiceTests.cs
Task T026: Add display-area work-area sampling integration checks in tests/WinUIEyes.App.IntegrationTests/Interop/DisplayAreaProviderTests.cs
Task T027: Implement deterministic random screen selection and visible-position resolution in src/WinUIEyes.Core/Services/WindowPlacementService.cs
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup.
2. Complete Phase 2: Foundational.
3. Complete Phase 3: US1.
4. Run T012, T033, and T035 evidence for the single-window pointer-following slice.
5. Stop and validate before adding spawn behavior.

### Incremental Delivery

1. Deliver **US1** as the first shippable slice: startup, pointer tracking, session-only behavior.
2. Add **US2** next: click-to-spawn, sibling survival, selective close.
3. Add **US3** last: random multi-screen placement with full-visibility guarantees.
4. Finish with Phase 6 verification and documentation updates only; keep deferred items deferred.

### Traceability-Oriented Notes

- **T001-T004 (setup scaffolding)**: Enable **FR-001-FR-011** and **SC-001-SC-005** by creating the solution, package references, and test harnesses required to implement and verify every planned story slice.
- **T005-T010 (foundational seams)**: Directly support **FR-001-FR-007**, **FR-010**, **FR-011**, and **SC-001-SC-005** by defining the runtime entities, coordination seams, pointer/display adapters, and composition root shared by all stories.
- **FR-001, FR-008, FR-011, SC-004**: Covered by T012 and T018, then validated again by T035.
- **FR-002, FR-003, SC-001**: Covered by T011, T013, T014, T015, T016, and T017, then smoke-checked by T035.
- **FR-004, FR-005, SC-002**: Covered by T019-T024, then smoke-checked by T035.
- **FR-006, FR-007, SC-003**: Covered by T025-T030, then smoke-checked by T035.
- **FR-009**: Enforced by T017 and T032; do not add tray UI, settings, persistence, or other management surfaces.
- **FR-010, SC-005**: Covered by T020, T021, T024, and T035.
- **T031 (manual smoke checklist)**: Supports **SC-001-SC-005** by defining the manual reviewer evidence path for startup, tracking, spawn, placement, and close-flow validation.
- **T033-T034 (automated validation runs)**: Provide executable proof for **FR-001-FR-007**, **FR-010**, **FR-011**, and **SC-001-SC-003**, **SC-005** before manual smoke completion.
- Deferred items remain deferred: persistence, tray UI, settings, hardening-gate sign-off, strongest-class routing evidence, bug-hunter, and drift automation.
- `contracts/` remains intentionally absent; do not invent fake API or schema tasks for this feature.

---

## Notes

- All checklist items follow the required `- [ ] T### [P?] [US?] Description with exact file path` format.
- Story phases are ordered by priority and keep user-story labels only where required.
- Each story includes required unit, integration, and/or manual verification tasks aligned to the plan.

