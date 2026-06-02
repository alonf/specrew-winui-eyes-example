# WinUI Eyes — a Specrew example project

A tiny Windows desktop toy ("Unix `xeyes` for Windows"): a window of googly eyes whose pupils
follow your mouse pointer anywhere on the desktop. Click any eyes window to spawn another, and new
windows scatter to random, fully-visible spots across your monitors. Close the last window and the
app exits. That's the whole feature — deliberately small.

**The point of this repository is not the toy.** It is a worked example of building that toy with
**[Specrew](https://github.com/alonf/specrew)** — a governed, spec-driven agentic SDLC where AI
agents do the work between decision boundaries and a human approves at each gate. Every lifecycle
artifact Specrew produced is committed here so you can read the spec, the plan, the tasks, the
review, and the retrospective alongside the code they governed.

## What is Specrew?

> Governed agentic SDLC. Agents type — you decide.

Specrew is a methodology layer over **[GitHub Spec Kit](https://github.com/github/spec-kit)** that
keeps a human in the loop at every decision boundary (specify → clarify → plan → tasks →
before-implement → implement → review → retro → closeout) while letting AI agents execute the work
in between. It runs on PowerShell 7+ across Windows/macOS/Linux and works with GitHub Copilot,
Claude Code, Cursor, OpenAI Codex CLI, and Google Antigravity.

- **Specrew:** https://github.com/alonf/specrew
- **GitHub Spec Kit (the foundation Specrew builds on):** https://github.com/github/spec-kit

This example was driven with [Claude Code](https://claude.com/claude-code) as the Specrew host.

## What's in here

```text
src/WinUIEyes.Core/        # view-independent logic: gaze math, placement, display mapping, session coordination
src/WinUIEyes.App/         # thin WinUI 3 adapter layer: windows, view-models, Win32/AppWindow interop
tests/WinUIEyes.Core.Tests/        # xUnit unit tests for the Core logic
tests/WinUIEyes.App.IntegrationTests/  # MSTest integration tests
specs/001-winui-eyes/      # ← the Specrew lifecycle artifacts (the interesting part)
```

The governed artifacts worth browsing:

- [`specs/001-winui-eyes/spec.md`](specs/001-winui-eyes/spec.md) — requirements (FR-001…FR-011) and success criteria (SC-001…SC-005)
- [`specs/001-winui-eyes/plan.md`](specs/001-winui-eyes/plan.md) — architecture and quality plan
- [`specs/001-winui-eyes/tasks.md`](specs/001-winui-eyes/tasks.md) — task breakdown traced to requirements
- [`specs/001-winui-eyes/iterations/001/`](specs/001-winui-eyes/iterations/001/) — the iteration record:
  [`review.md`](specs/001-winui-eyes/iterations/001/review.md), [`retro.md`](specs/001-winui-eyes/iterations/001/retro.md),
  [`drift-log.md`](specs/001-winui-eyes/iterations/001/drift-log.md), and the velocity dashboard
- [`specs/001-winui-eyes/manual-smoke-notes.md`](specs/001-winui-eyes/manual-smoke-notes.md) — the manual desktop smoke evidence
- `.specrew/`, `.squad/`, `.specify/` — Specrew's governance state, decision ledger, and Spec Kit scaffolding

## What the lifecycle actually caught

This example is honest about a real failure the governance prevented from shipping: the first
implementation **compiled and passed its (stubbed) tests but did not work at runtime** — no
continuous pointer polling, gaze computed from hardcoded window geometry, a synthetic single-screen
display provider, and spawn coordinates never applied to the live window. Specrew's review **blocked**
the iteration, the gaps were reworked, and the iteration only closed after a **manual desktop smoke
(T035) passed all five checks** on a real machine. The reasoning is recorded in
[`review.md`](specs/001-winui-eyes/iterations/001/review.md) and [`retro.md`](specs/001-winui-eyes/iterations/001/retro.md).

## Run it

**Prerequisites:** Windows 10 1809+ or Windows 11, the .NET 10 SDK, and the Windows App SDK / WinUI
desktop workload.

```powershell
dotnet build WinUIEyes.sln
dotnet test tests/WinUIEyes.Core.Tests/WinUIEyes.Core.Tests.csproj
dotnet test tests/WinUIEyes.App.IntegrationTests/WinUIEyes.App.IntegrationTests.csproj

# Launch (unpackaged, self-contained so it carries the Windows App SDK runtime):
dotnet run --project src\WinUIEyes.App -c Debug -p:Platform=x64 -r win-x64 -p:SelfContained=true -p:WindowsAppSDKSelfContained=true
```

v1 runs **unpackaged + self-contained**; MSIX packaging is intentionally deferred. See
[`specs/001-winui-eyes/quickstart.md`](specs/001-winui-eyes/quickstart.md) for the full manual
verification checklist.

## Tech

WinUI 3 (Windows App SDK 1.7) · .NET 10 · C# 12 · xUnit + MSTest. The design keeps all
view-independent logic in `WinUIEyes.Core` so it stays unit-testable, with `WinUIEyes.App` as a thin
WinUI adapter (the part that can only be verified by the manual desktop smoke).

---

Built with [Specrew](https://github.com/alonf/specrew) on top of
[GitHub Spec Kit](https://github.com/github/spec-kit), driven by
[Claude Code](https://claude.com/claude-code).
