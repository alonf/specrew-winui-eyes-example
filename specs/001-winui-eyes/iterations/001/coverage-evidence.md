# Coverage Evidence: Iteration 001

**Schema**: v1
**Reviewed**: 2026-06-01T23:54:16.606+03:00
**Overall Verdict**: blocked

## Test Strategy

- Reviewer reran the existing automated build and test lanes only; no new tooling was introduced.
- Manual smoke evidence remains required for rendered behavior and is still blocked in this environment.

## Tests Run

| Command | Result | Pass Count | Fail Count | Duration | Exit Code | Notes |
| ------- | ------ | ---------- | ---------- | -------- | --------- | ----- |
| `dotnet build WinUIEyes.sln` | passed | n/a | 0 | 5.6s | 0 | Solution build succeeded. |
| `dotnet test tests\WinUIEyes.Core.Tests\WinUIEyes.Core.Tests.csproj --no-build` | passed | 5 | 0 | 2.6s | 0 | Core unit suite passed. |
| `dotnet test tests\WinUIEyes.App.IntegrationTests\WinUIEyes.App.IntegrationTests.csproj --no-build` | passed | 5 | 0 | 2.2s | 0 | Integration suite passed, but does not cover live display enumeration or continuous polling. |

## Coverage Estimate

- Kind: qualitative
- Label: automated-rerun-plus-code-review
- Tool: dotnet build / dotnet test / manual code review

## Coverage-to-Requirements

| Requirement | Test Files / Commands |
| ----------- | --------------------- |
| FR-001, FR-008, FR-011, SC-004, SC-005 | `AppLaunchLifecycleTests.cs`; build/test rerun |
| FR-004, FR-005, FR-010, SC-002, SC-005 | `EyesWindowSpawnTests.cs`, `SpawnRequestCoordinatorTests.cs`; build/test rerun |
| FR-002, FR-003, SC-001 | `GazeVectorCalculatorTests.cs`, `PointerTrackingCoordinatorTests.cs`; code review found runtime gaps in polling cadence and window-local geometry |
| FR-006, FR-007, SC-003 | `WindowPlacementServiceTests.cs`; code review found runtime gaps in live display detection and window positioning |
| SC-001, SC-002, SC-003, SC-004, SC-005 | `manual-smoke-checklist.md`; still blocked pending interactive Windows review session |

## Notes

- Automated evidence is positive but not sufficient to overturn missing runtime wiring.
- Review remains blocked until the code gaps are repaired and the manual smoke flow is completed.
