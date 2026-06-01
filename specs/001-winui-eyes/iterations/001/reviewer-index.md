# Reviewer Index: Iteration 001

**Schema**: v1
**Reviewed**: 2026-06-01T23:54:16.606+03:00
**Overall Verdict**: blocked

## Summary

- Feature: `001-winui-eyes`
- Iteration: `001`
- Tree under review: `f92fe66633c4ff6c0a2c13453a0ff689b6cce489`
- Task verdicts: `28 pass / 6 needs-work / 1 blocked`
- Core blockers: continuous polling missing, hardcoded gaze geometry, synthetic screen detection, spawn coordinates not applied, manual smoke blocked
- Automated evidence: build + both existing test lanes rerun successfully
- Drift log: `4` active events in `drift-log.md`

## Read Order

1. [review.md](review.md)
2. [coverage-evidence.md](coverage-evidence.md)
3. [code-map.md](code-map.md)
4. [dependency-report.md](dependency-report.md)
5. [review-diagrams.md](review-diagrams.md)
6. [dashboard.md](dashboard.md)
7. [..\..\current-architecture.md](..\..\current-architecture.md)

## Artifact Links

- [review.md](review.md)
- [coverage-evidence.md](coverage-evidence.md)
- [code-map.md](code-map.md)
- [dependency-report.md](dependency-report.md)
- [review-diagrams.md](review-diagrams.md)
- [dashboard.md](dashboard.md)
- [..\..\current-architecture.md](..\..\current-architecture.md)
- [.squad\decisions.md](.squad\decisions.md)

## Triage Hints

- Fix `T015` before attempting manual smoke; live tracking is currently non-continuous.
- Fix `T016` before attempting manual smoke; gaze math is using synthetic geometry.
- Fix `T009`, `T026`, `T028`, and `T029` before attempting manual smoke; multi-screen placement is not wired to live windows.
- Keep review blocked until `manual-smoke-notes.md` contains real interactive Windows evidence.

## Replay Digest

SPECREW_REVIEW schema=v1 iter=001 feature=001-winui-eyes verdict=blocked tasks=28/35 blockers=T009,T015,T016,T026,T028,T029,T035 drift=4 index=specs\001-winui-eyes\iterations\001\reviewer-index.md
