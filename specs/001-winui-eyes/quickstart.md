# Quickstart: WinUI Eyes

## Purpose

This quickstart describes the intended development and verification flow for the WinUI Eyes slice once the implementation projects are scaffolded.

## Prerequisites

- Windows 10 version 1809+ or Windows 11
- .NET 10 SDK
- Visual Studio 2022/2026 with Windows App SDK / WinUI desktop tooling
- A desktop session with at least one active display (use two displays when validating multi-monitor behavior)

## Planned Solution Layout

```text
src/WinUIEyes.App/
src/WinUIEyes.Core/
tests/WinUIEyes.Core.Tests/
tests/WinUIEyes.App.IntegrationTests/
```

## Planned Development Flow

1. Restore dependencies.
   ```powershell
   dotnet restore
   ```
2. Build the solution with analyzers enabled.
   ```powershell
   dotnet build WinUIEyes.sln
   ```
3. Run the unit test suite for core logic.
   ```powershell
   dotnet test tests/WinUIEyes.Core.Tests/WinUIEyes.Core.Tests.csproj
   ```
4. Run the WinUI integration tests.
   ```powershell
   dotnet test tests/WinUIEyes.App.IntegrationTests/WinUIEyes.App.IntegrationTests.csproj
   ```
5. Launch the desktop app from `src/WinUIEyes.App`. The app is unpackaged (`WindowsPackageType=None`); run it **self-contained** so it carries the Windows App SDK runtime (this is the verified launch recipe used for the T035 smoke):
   ```powershell
   dotnet run --project src\WinUIEyes.App -c Debug -p:Platform=x64 -r win-x64 -p:SelfContained=true -p:WindowsAppSDKSelfContained=true
   ```
   A framework-dependent launch (without the self-contained flags) requires a matching Windows App Runtime 1.7 to resolve at startup and can fail on machines where the unpackaged bootstrap cannot find it.

## Manual Verification Checklist

### Startup

1. Launch the app.
2. Confirm one eyes window appears immediately.
3. Confirm no prior session windows are restored.

### Pointer Tracking

1. Move the mouse across the active display.
2. Move the mouse to a second display if available.
3. Confirm every open eyes window visibly reorients toward the current pointer position.

### Click-to-Spawn

1. Click an existing eyes window once.
2. Confirm exactly one new eyes window appears.
3. Repeat until at least 20 windows have been spawned over the session.
4. Confirm existing windows continue tracking after each spawn.

### Placement

1. Observe the screen and position chosen for each spawned window.
2. Confirm each new window is fully visible within a detected display's usable area.
3. In a multi-monitor setup, confirm spawned windows can appear on any detected screen.

### Close Flow

1. Close one eyes window while others remain open.
2. Confirm only the selected window closes.
3. Close the final remaining window.
4. Confirm the application exits completely.

## Evidence to Capture During Implementation/Review

- Unit-test results for gaze math, placement bounds, and spawn counting
- Integration-test results for window registry and close-flow behavior
- Manual notes or screenshots showing pointer tracking, multi-screen spawning, and final-window exit behavior

## Out of Scope for v1

- Window/session persistence across launches
- Tray icon, settings, or management UI
- Artificial API/CLI contracts
- Any behavior that closes sibling windows when one window is closed
