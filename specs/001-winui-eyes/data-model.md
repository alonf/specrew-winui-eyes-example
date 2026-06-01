# Data Model: WinUI Eyes

## Overview

The slice is session-only, so the data model is runtime state rather than persisted storage. Each entity below exists only while the app is running.

## Entities

### 1. Eyes Session

| Field | Type | Description | Validation |
| --- | --- | --- | --- |
| `SessionId` | GUID/string | In-memory identifier for the running app session | Generated on launch; never persisted |
| `ActiveWindowCount` | integer | Number of currently open eyes windows | Must equal the number of registered non-closed windows |
| `LastPointerSnapshot` | `PointerSnapshot?` | Most recent global cursor position delivered to the session | Nullable until the first successful pointer read |
| `IsRunning` | boolean | Whether at least one eyes window remains open | `false` only after the last window closes |

**Relationships**:
- One `Eyes Session` has many `Eyes Window` instances.
- One `Eyes Session` may reference zero or one most-recent `PointerSnapshot`.

### 2. Eyes Window

| Field | Type | Description | Validation |
| --- | --- | --- | --- |
| `WindowId` | string/window handle surrogate | Unique identifier for a visible eyes window | Must be unique within the session |
| `State` | enum | `Created`, `Active`, `Closing`, `Closed` | Only valid lifecycle transitions allowed |
| `ScreenPosition` | point | Top-left desktop coordinate in virtual-screen space | Must keep the full window inside the chosen display work area |
| `WindowSize` | size | Current window dimensions | Must stay positive and match the visual shell size |
| `CurrentGazeVector` | vector | Normalized direction toward the latest pointer position | Must remain clamped to the drawable pupil range |
| `SpawnOrigin` | enum | `InitialLaunch` or `WindowClick` | Required for traceability/debugging of window creation |
| `SpawnedByWindowId` | string? | Parent window that created this window | Null for the initial window; populated for click-spawned windows |

**Relationships**:
- Many `Eyes Window` rows belong to one `Eyes Session`.
- One `Eyes Window` may reference a parent `Eyes Window` through `SpawnedByWindowId`.

### 3. Pointer Snapshot

| Field | Type | Description | Validation |
| --- | --- | --- | --- |
| `DesktopX` | integer | Cursor X coordinate in virtual-screen space | May be negative on multi-monitor layouts |
| `DesktopY` | integer | Cursor Y coordinate in virtual-screen space | May be negative on multi-monitor layouts |
| `CapturedAtUtc` | timestamp | Time the pointer position was sampled | Monotonic for successive snapshots |
| `Source` | enum | `GetCursorPos` | v1 fixed value; allows future extension without changing consumers |

**Relationships**:
- One `Pointer Snapshot` can be fanned out to many `Eyes Window` instances.

### 4. Detected Screen

| Field | Type | Description | Validation |
| --- | --- | --- | --- |
| `DisplayId` | string | Identifier from the windowing/display API | Must be unique among currently detected screens |
| `WorkAreaX` | integer | Left edge of the usable work area | Virtual-screen coordinate |
| `WorkAreaY` | integer | Top edge of the usable work area | Virtual-screen coordinate |
| `WorkAreaWidth` | integer | Usable width for window placement | Must be greater than or equal to the eyes window width |
| `WorkAreaHeight` | integer | Usable height for window placement | Must be greater than or equal to the eyes window height |
| `IsPrimary` | boolean | Whether this is the primary display | Informational only for v1 |

**Relationships**:
- One `Detected Screen` may be selected for many spawned `Eyes Window` instances over a session.

### 5. Spawn Request

| Field | Type | Description | Validation |
| --- | --- | --- | --- |
| `RequestedByWindowId` | string | Window that was clicked | Must reference an active window |
| `RequestedAtUtc` | timestamp | Time of click handling | Required for deterministic sequencing in tests |
| `TargetScreen` | `Detected Screen` | Screen chosen for placement | Must come from the current detected-screen set |
| `ResolvedPosition` | point | Final spawn position within the chosen screen | Must keep the entire child window visible |

## State Transitions

### Eyes Window Lifecycle

```text
Created -> Active -> Closing -> Closed
```

Rules:
- The initial app launch creates exactly one window in `Created`, then activates it.
- Clicking any `Active` window emits exactly one `Spawn Request` and creates one new child window.
- Closing one window affects only that window unless it was the last `Active` window.

### Session Lifecycle

```text
Starting -> Running -> ShuttingDown -> Ended
```

Rules:
- `Starting` becomes `Running` once the first window is visible.
- The session enters `ShuttingDown` when the last active window closes.
- No session state survives into a subsequent launch.

## Derived Rules

- `ActiveWindowCount` must always equal the count of windows whose `State = Active`.
- A spawned window must never be placed partially outside the selected `Detected Screen.WorkArea`.
- `CurrentGazeVector` is derived from `PointerSnapshot` plus the window's local origin; it is not user-editable state.
- If screen topology changes mid-session, only future spawn requests must reflect the new screen set.
