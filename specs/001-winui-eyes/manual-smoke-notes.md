# Manual Smoke Notes (T035)

**Status**: PENDING — ready to run on an interactive Windows desktop after the 2026-06-02 rework.

Code-level blockers (DR-001/DR-002/DR-003) are resolved; automated evidence is green (build 0/0, Core 13/13, MSTest 8/8, governance PASS, mechanical clean). This run captures the runtime success-criteria evidence that a headless CLI host cannot produce.

## How to run

- **Visual Studio (recommended):** open `WinUIEyes.sln`, set `WinUIEyes.App` as startup, choose platform `x64` (or `x86`/`ARM64` to match your machine), press F5.
- **CLI alternative:** `dotnet run --project src\WinUIEyes.App -p:Platform=x64` (unpackaged WinUI needs the Windows App SDK runtime present; if it does not launch this way, use Visual Studio).
- For multi-monitor checks, attach a second display before spawning windows.

## Results

Fill `Result` with PASS / FAIL and add notes or a screenshot reference per group.

| # | Check (spec ref) | Expected | Result | Notes |
| - | --- | --- | --- | --- |
| 1 | Startup (FR-001, FR-008, SC-004) | Exactly one eyes window appears immediately; no prior-session windows restored. | | |
| 2 | Pointer tracking (FR-002, FR-003, SC-001) | Pupils in every open window reorient toward the pointer within ~0.2 s as the mouse moves, including across displays and at screen edges. | | |
| 3 | Click-to-spawn (FR-004, FR-005, SC-002) | Each click creates exactly one new window; existing windows stay open and keep tracking. Verify across ~20 spawns. | | |
| 4 | Placement (FR-006, FR-007, SC-003) | Each spawned window appears fully visible within a detected screen's work area; in multi-monitor, windows can land on any detected screen. Verify across ~20 windows. | | |
| 5 | Close flow (FR-010, FR-011, SC-005) | Closing one window of several leaves the rest running; closing the last window exits the app. | | |

## Environment

- Date:
- Windows version:
- Display setup (count / resolutions):
- Build/commit: f6280f6 (branch 001-winui-eyes)

## Overall

- **T035 Verdict**: PENDING
