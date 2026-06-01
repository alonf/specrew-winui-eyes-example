# Code Map: Iteration 001

**Schema**: v1
**Reviewed**: 2026-06-01T23:54:16.606+03:00
**Baseline Ref**: 1a48fc86969738f423cfec73643fe871ad74a30f
**Test-to-Code Ratio**: 12:26

## Files Touched

| Path | Review Focus | Owning Task ID(s) | Review Signal |
| ---- | ------------ | ----------------- | ------------- |
| `src\WinUIEyes.App\App.xaml.cs` | App launch/spawn runtime wiring | T010, T018, T023, T029 | Blocking gap: no recurring pointer polling and no live window repositioning. |
| `src\WinUIEyes.App\Views\EyesViewModel.cs` | Pointer-to-gaze presentation logic | T016, T024 | Blocking gap: hardcoded window origin/size breaks per-window gaze. |
| `src\WinUIEyes.App\Interop\DisplayAreaProvider.cs` | Live display detection | T009, T026, T028 | Blocking gap: synthetic single-screen provider. |
| `src\WinUIEyes.App\Windows\EyesWindowFactory.cs` | Spawn model creation | T010, T023, T029 | Placement is computed into the model but not applied to the live window. |
| `src\WinUIEyes.Core\Services\PointerPollingService.cs` | Pointer polling service | T015 | One-shot publish exists; no cadence mechanism exists. |
| `tests\WinUIEyes.App.IntegrationTests\Interop\DisplayAreaProviderTests.cs` | Display integration evidence | T026 | Uses a stub provider; does not exercise the production adapter. |
| `tests\WinUIEyes.App.IntegrationTests\Startup\AppLaunchLifecycleTests.cs` | Startup/exit verification | T012 | Passes for coordinator lifecycle coverage. |
| `tests\WinUIEyes.App.IntegrationTests\Windows\EyesWindowSpawnTests.cs` | Spawn/selective-close verification | T020 | Passes for coordinator workflow coverage. |

## Public-API Delta

### Added

- none beyond the planned app/core/test project surfaces

### Removed

- none

## Module Hotspots

- Review hotspot: `src\WinUIEyes.App\App.xaml.cs`
- Review hotspot: `src\WinUIEyes.App\Views\EyesViewModel.cs`
- Review hotspot: `src\WinUIEyes.App\Interop\DisplayAreaProvider.cs`

## Notes

- The review focused on runtime behavior tied directly to FR-002, FR-003, FR-006, and FR-007.
- Supporting governance/documentation churn is intentionally omitted from the hotspot summary because it does not change acceptance behavior.
