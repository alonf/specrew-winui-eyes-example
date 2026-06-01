# Manual Smoke Notes

Date: 2026-06-01

- Environment: CLI sandbox (no interactive desktop session available for live WinUI window interaction).
- Automated equivalents were executed for startup/session lifecycle, spawn sequencing, display sampling seams, and close-flow behavior.
- Manual desktop verification remains required on a Windows interactive session:
  - visual pupil tracking latency,
  - 20-click spawn observation,
  - multi-monitor fully visible placement sampling,
  - closing one window preserves siblings,
  - closing last window exits app.

Status: Blocked in this environment; ready for reviewer-run smoke pass.
