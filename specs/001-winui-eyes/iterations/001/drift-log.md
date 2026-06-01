# Drift Log: Iteration 001

**Schema**: v1

## Summary

**Total drift events**: 4
**Resolution rate**: 0% (0/4 resolved)
**Specification drift**: Active review blockers detected during batch drift review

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

### DR-004

- **Detected At**: 2026-06-01T23:54:16.606+03:00
- **Task Ref**: T035
- **Requirement Ref**: SC-001, SC-002, SC-003, SC-004, SC-005
- **Type**: incomplete
- **Severity**: moderate
- **Description**: Required manual desktop smoke evidence is still missing because the review environment is non-interactive. Runtime success criteria remain unverified.
- **Requirement Citation**: SC-001 through SC-005 require visible runtime confirmation for pointer latency, spawn counting, multi-screen visibility, fresh-session startup, and close-flow behavior.
- **Resolution Path**: human-decision
- **Resolution Detail**: After rework, run the quickstart smoke flow on an interactive Windows desktop and replace the blocked placeholder in `manual-smoke-notes.md` with actual results before review resumes.

## Notes

- This zero-drift placeholder log was replaced during batch review because concrete requirement drift was found.
- No further task handoff is valid until the recorded blockers are addressed or explicitly deferred with approval.
