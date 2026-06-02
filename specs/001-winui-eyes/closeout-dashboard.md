# Velocity Dashboard Snapshot

**Schema**: v1
**Capture Kind**: feature-closeout
**Captured At**: 2026-06-02T00:03:59Z
**Render Mode**: full
**Rendering Mode**: monochrome
**Color Mode**: monochrome
**Historical Notice**: Historical snapshot captured during feature closeout. Re-running the dashboard later produces a new live view and must not overwrite this file.

## Dashboard

```text
Boundary enforcement: enabled
Last authorized boundary: feature-closeout
Pending next boundary: (none)
Last enforcement timestamp: 06/02/2026 00:03:56
Total enforcement events: 10

SPECREW VELOCITY DASHBOARD
------------------------------------------------------------------------
Today: 2026-06-02 | Captured: 2026-06-02T00:03:59Z
Repo: 30beta6 | Branch: 001-winui-eyes
Rendering: monochrome-safe fallback
Summary: > F-001 WinUI Eyes (Implementation Complete) | Velocity 9.75 SP/day (1 closed iterations, low)

ACTIVE WORK
Feature: > F-001 | WinUI Eyes | status Implementation Complete
No active iteration is recorded for the current feature.
Multi-developer: 2 git authors | 0 machines | mode single

VELOCITY
Headline: 9.75 SP/day | confidence low
Sample basis: Based on 1 closed iteration(s), 19.5 SP across 2 calendar day(s) (avg 2 day(s)).
Trend: Need at least two closed iterations before the velocity trend can show a stable direction.

RECENT SHIPPED
[x] F-001 · iter-001 ############################  19.5 SP  1 iter 2026-06-02 WinUI Eyes

RECENT ITERATIONS (PLAN VS REALITY)
Iter                  Planned Actual Delta Days
feature-001.iter-001    19.5   19.5     0    2

FULL HISTORY
feature-001.iter-001  19.5 SP ################

ROADMAP
[ ] [................]    0% 0/0 SP       planning     Phase 1: Initial Delivery
                                                     First slice of work in this project. Replace this stub with your real phase p...

PROJECTION
Active feature remaining: 0 SP | ETA: implementation complete | confidence low
Current phase remaining: n/a | ETA: TBD | confidence low
Roadmap remaining: 0 SP | ETA: in-progress | confidence low

WARNINGS
WARN: Monochrome-safe fallback forced by --no-color / NO_COLOR.
WARN: Velocity uses only 1 closed iteration(s); confidence remains low until 4+ iterations are available.
WARN: Multi-developer activity detected: 2 unique git authors; 3 close-together shared-state writes
WARN: Multiple developers detected (2 unique git authors, 3 close-together shared-state writes). Consider enabling multi-session mode: `specrew config set session_mode multi`
WARN: Feature '001-winui-eyes' has no active iteration artifact; showing feature-level context only.

FOOTER
i Monochrome-safe fallback is active. Re-run without --ASCII / --no-color in a UTF-8 + ANSI-capable terminal to see the richer view.
```
