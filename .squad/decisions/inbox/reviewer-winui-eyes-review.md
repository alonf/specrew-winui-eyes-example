# Reviewer decision: WinUI Eyes review block

**Recorded At**: 2026-06-01T23:54:16.606+03:00
**Feature Ref**: `001-winui-eyes`
**Iteration Ref**: `specs/001-winui-eyes/iterations/001`
**Decision Type**: review-block

## Decision

- Review verdict is **blocked**.
- Automated build and test lanes are green, but acceptance cannot proceed.

## Evidence

- `src\WinUIEyes.App\App.xaml.cs` polls pointer state only on launch/spawn.
- `src\WinUIEyes.App\Views\EyesViewModel.cs` uses hardcoded window geometry for gaze math.
- `src\WinUIEyes.App\Interop\DisplayAreaProvider.cs` returns synthetic single-screen data.
- `src\WinUIEyes.App\App.xaml.cs` never applies computed spawn coordinates to the live window.
- `specs\001-winui-eyes\manual-smoke-notes.md` still records a blocked interactive smoke run.

## Required Next Action

1. Return to implementation for the recorded runtime gaps.
2. Re-run automated validation.
3. Run interactive Windows manual smoke.
4. Reopen review only after evidence is updated.
