# Feature Specification: WinUI Eyes

**Feature Branch**: `001-winui-eyes`

**Created**: 2026-06-01

**Status**: Approved

**Input**: User description: "Build a Windows desktop app that behaves like Unix eyes for Windows. Every eyes window tracks the global mouse pointer. Clicking any eyes window creates one additional eyes window. New windows appear at random positions across all detected screens. v1 is session-only with no restore or persistence across launches. Keep v1 focused on tracking and spawning only."

## Clarifications

### Session 2026-06-01

- Q: What is the v1 window-closing behavior? → A: Closing one eyes window removes only that window; the app exits when the last window closes.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Follow the pointer everywhere (Priority: P1)

As a user, I can open an eyes window and see its pupils continuously orient toward the current mouse pointer location anywhere on the desktop so the app immediately delivers the playful "eyes follow you" effect.

**Why this priority**: Pointer tracking is the core value of the feature. Without it, the application does not behave like the requested desktop toy.

**Independent Test**: Launch the app with a single eyes window, move the mouse across different positions and screens, and confirm the pupils visibly reorient to follow the pointer without requiring user setup.

**Acceptance Scenarios**:

1. **Given** the app is running with one eyes window, **When** the user moves the mouse anywhere on the desktop, **Then** the pupils in that window update their gaze direction to point toward the current mouse location.
2. **Given** the mouse moves from one display to another in a multi-screen setup, **When** the pointer changes screens, **Then** every open eyes window continues tracking the pointer's current global position.

---

### User Story 2 - Spawn more eyes by clicking (Priority: P2)

As a user, I can click any existing eyes window to create one additional eyes window so I can quickly fill the desktop with more followers without using menus or settings.

**Why this priority**: Spawning additional windows is the second essential behavior explicitly requested for v1 and is required to make the experience playful and repeatable.

**Independent Test**: Start with one eyes window, click it repeatedly, and confirm each click adds exactly one new eyes window while existing windows remain active and continue tracking.

**Acceptance Scenarios**:

1. **Given** at least one eyes window is visible, **When** the user clicks any eyes window, **Then** exactly one new eyes window is created.
2. **Given** multiple eyes windows are already open, **When** the user clicks one of them, **Then** the clicked window stays open and tracking continues in both the existing and newly created windows.

---

### User Story 3 - Scatter new windows across available screens (Priority: P3)

As a user, I see each newly created eyes window appear in a random visible position across the detected screens so the windows feel playfully distributed rather than stacking in one place.

**Why this priority**: Random placement across screens completes the requested spawning behavior and keeps the v1 experience aligned with the intended desktop toy feel.

**Independent Test**: With one or more monitors attached, click an eyes window several times and verify each new window appears fully visible within one of the detected screens at varying positions.

**Acceptance Scenarios**:

1. **Given** one or more screens are detected, **When** a new eyes window is spawned, **Then** the app places it at a random visible position within the bounds of a detected screen.
2. **Given** multiple screens are detected, **When** the user spawns several windows, **Then** new windows may appear on any detected screen rather than being limited to the screen containing the clicked window.

---

### Edge Cases

- What happens when the mouse pointer is at or beyond the visible edge of a screen? The gaze should still orient toward the nearest corresponding direction without causing visual glitches.
- How does the system handle a display being connected, disconnected, or having its layout changed while the app is running? New windows should use the current set of detected screens and remain visible.
- What happens if rapid repeated clicks create many windows in quick succession? Each click should create only one additional window and should not interrupt tracking in existing windows.
- How does the system handle random placement that would otherwise place a window partially off-screen? The final placement should keep the full window visible on a detected screen.
- What happens when the user closes one eyes window while others remain open? Only the selected window should close, and the application should keep running until the last remaining eyes window is closed.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST open with at least one eyes window visible when the application starts.
- **FR-002**: Each open eyes window MUST continuously reflect the current global mouse pointer position by orienting its pupils toward the pointer.
- **FR-003**: Pointer tracking MUST use desktop-wide pointer position so tracking continues even when the pointer is outside the bounds of a given eyes window.
- **FR-004**: Users MUST be able to click any open eyes window to create exactly one additional eyes window.
- **FR-005**: The system MUST keep all previously opened eyes windows active after a new eyes window is created.
- **FR-006**: Each newly created eyes window MUST appear at a random visible position within the bounds of one of the currently detected screens.
- **FR-007**: The system MUST account for all currently detected screens when selecting the placement of a newly created eyes window.
- **FR-008**: v1 MUST be session-only, meaning eyes windows are not restored or persisted after the application closes.
- **FR-009**: v1 MUST limit user-facing behavior to eyes tracking and click-to-spawn interactions, excluding tray controls, settings, and other management surfaces.
- **FR-010**: Closing an eyes window MUST remove only that specific window while other eyes windows remain open and tracking.
- **FR-011**: The application MUST exit when the last remaining eyes window is closed.

### Key Entities *(include if feature involves data)*

- **Eyes Window**: A visible app window containing the eyes graphic, current gaze direction, and the ability to spawn one additional window when clicked.
- **Global Pointer Position**: The current mouse location in desktop coordinates used by every eyes window to determine gaze direction.
- **Detected Screen**: An available display surface with visible bounds that can be selected as the target area for random placement of new eyes windows.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In a manual desktop test, 100% of open eyes windows visibly react to pointer movement within 0.2 seconds of the pointer changing position.
- **SC-002**: In a 20-click spawning test, each click creates exactly one additional eyes window with no missed or duplicate spawns.
- **SC-003**: In a multi-screen setup, 100% of spawned windows appear fully visible on a detected screen during a 20-window sampling run.
- **SC-004**: After closing and reopening the application, the app starts a fresh session with no previously opened eyes windows restored.
- **SC-005**: In a manual close-flow test with three open eyes windows, closing one window leaves the other two running, and closing the final remaining window exits the application.

## Assumptions

- v1 is intended as a lightweight desktop toy experience rather than a background utility or configurable productivity tool.
- The app may run on single-screen or multi-screen desktop setups, and multi-screen support applies whenever additional screens are detected.
- Closing the last remaining eyes window ends the session completely; window count and placement are intentionally discarded between launches.
- The initial release does not need tray interactions, settings, saved preferences, or other controls beyond launching, tracking, and click-to-spawn behavior.
- **Implementation Platform**: The feature MUST be built for .NET 10 with C# 12 and the Windows App SDK (WinUI 3).
