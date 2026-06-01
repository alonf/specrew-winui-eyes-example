# Manual Smoke Notes (T035)

**Status**: PASS — executed on an interactive Windows desktop on 2026-06-02 by Alon (operator).

All five runtime checks passed. This is the runtime success-criteria evidence (SC-001..SC-005) that the headless CLI host cannot produce.

## How it was run

Self-contained unpackaged launch (bundles the Windows App SDK runtime, so no machine-installed runtime dependency):

```powershell
dotnet run --project src\WinUIEyes.App -c Debug -p:Platform=x64 -r win-x64 -p:SelfContained=true -p:WindowsAppSDKSelfContained=true
```

Note: a framework-dependent unpackaged launch (`WindowsPackageType=None` only) failed on this machine with "Required components of Windows App Runtime are missing (>= 7000.498.2246.0)" despite matching 1.7 packages being present, so the self-contained run was used. See the packaging decision in `.squad/decisions.md`.

## Results

| # | Check (spec ref) | Expected | Result | Notes |
| - | --- | --- | --- | --- |
| 1 | Startup (FR-001, FR-008, SC-004) | Exactly one eyes window appears immediately; no prior-session windows restored. | PASS | One window on launch; fresh session. |
| 2 | Pointer tracking (FR-002, FR-003, SC-001) | Pupils in every open window reorient toward the pointer within ~0.2 s as the mouse moves, including across displays and at screen edges. | PASS | Pupils track the cursor live. |
| 3 | Click-to-spawn (FR-004, FR-005, SC-002) | Each click creates exactly one new window; existing windows stay open and keep tracking. | PASS | One window per click; siblings keep tracking. |
| 4 | Placement (FR-006, FR-007, SC-003) | Each spawned window appears fully visible within a detected screen's work area; in multi-monitor, windows can land on any detected screen. | PASS | New windows land fully visible. |
| 5 | Close flow (FR-010, FR-011, SC-005) | Closing one window of several leaves the rest running; closing the last window exits the app. | PASS | Selective close preserved siblings; last-window close exited cleanly (process exit code 0). |

## Environment

- Date: 2026-06-02
- Operator: Alon
- OS: Windows 11 Enterprise
- Run mode: self-contained unpackaged, x64 / win-x64
- Build/commit: f6280f6 (branch 001-winui-eyes) + WindowsPackageType=None

## Overall

- **T035 Verdict**: PASS (all five checks)
