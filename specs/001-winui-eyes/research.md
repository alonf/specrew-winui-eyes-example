# Research: WinUI Eyes

## Decision 1: Use WinUI 3 on .NET 10 with the Windows App SDK

- **Decision**: Implement the slice as a packaged Windows desktop app using C#/.NET 10, WinUI 3, and the Windows App SDK stable 2.x line.
- **Rationale**: The feature is explicitly Windows-desktop scoped, needs native multi-window behavior, and benefits from the current Microsoft-recommended Windows UI stack. .NET 10 aligns with the approved implementation constraint while WinUI 3 supplies modern XAML UI and `AppWindow`/`DisplayArea` integration.
- **Alternatives considered**:
  - **WPF**: workable, but not the preferred greenfield Microsoft UI direction.
  - **WinForms**: faster for prototypes but a weaker fit for the intended visual experience.
  - **.NET MAUI / cross-platform UI**: unnecessary scope and abstraction for a Windows-only toy.

## Decision 2: Model each eyes instance as a WinUI `Window` backed by `AppWindow`

- **Decision**: Represent every visible eyes instance as its own WinUI `Window`, and use the associated `AppWindow` for positioning and chrome configuration.
- **Rationale**: The spec is inherently multi-window. This model keeps lifecycle ownership clear, lets each eyes instance close independently, and uses the native Windows desktop windowing stack instead of simulating windows inside a single surface.
- **Alternatives considered**:
  - **Single window with many floating controls**: does not satisfy the requirement that each eyes instance is an actual independently closable window.
  - **Direct `AppWindow.Create` usage without WinUI windows**: not appropriate because the slice needs XAML content hosting.

## Decision 3: Use `GetCursorPos` polling for desktop-wide pointer tracking

- **Decision**: Wrap Win32 `GetCursorPos` behind a small abstraction and poll it from the UI thread on a modest `DispatcherTimer` cadence.
- **Rationale**: The app must track the cursor even when it is outside any app window. `GetCursorPos` gives screen coordinates without requiring a global low-level hook, which keeps the toy simple, low-risk, and easy to test.
- **Alternatives considered**:
  - **Low-level mouse hooks (`WH_MOUSE_LL`)**: event-driven, but more fragile and unnecessary for a lightweight desktop toy.
  - **Per-window pointer events**: insufficient because they stop reporting when the pointer leaves a given window.

## Decision 4: Use `DisplayArea.FindAll()` and screen work areas for spawn placement

- **Decision**: Enumerate detected displays through `DisplayArea.FindAll()`, choose one at random, and place the new window within that display's `WorkArea`.
- **Rationale**: This directly matches the "all detected screens" requirement and keeps placements fully visible without inventing monitor math from scratch.
- **Alternatives considered**:
  - **Manual Win32 monitor enumeration**: possible, but heavier than needed when Windows App SDK already exposes display areas.
  - **Always spawn relative to the clicked window**: contradicts the requirement that new windows may appear on any detected screen.

## Decision 5: Keep math, placement, and coordination in a pure .NET core library

- **Decision**: Split the future solution into a thin WinUI app shell and a `WinUIEyes.Core` library for gaze math, pointer abstractions, display placement, and session/window coordination.
- **Rationale**: This is the cleanest way to satisfy the required maintainability, verification-confidence, and test-integrity quality dimensions. It also prevents WinUI code-behind from becoming a dumping ground for logic.
- **Alternatives considered**:
  - **All logic in WinUI code-behind**: quick initially, but weak for tests and later maintenance.
  - **Single project with ad hoc helper classes**: workable, but more likely to blur UI and logic boundaries.

## Decision 6: Use a mixed verification strategy

- **Decision**: Plan for xUnit unit tests over pure logic, MSTest WinUI integration checks for windowing seams, and concise manual smoke verification for visible multi-window behavior.
- **Rationale**: The slice has both testable pure logic and UI behaviors that are still best proven with real desktop interaction. This mix gives strong evidence without pretending that full end-to-end UI automation is cheap or reliable for this scenario.
- **Alternatives considered**:
  - **Manual-only testing**: too weak for the required quality gates.
  - **Full UI automation first**: too expensive and brittle for a small greenfield desktop toy.

## Decision 7: Do not create a `contracts/` directory for v1

- **Decision**: Omit `contracts/` for this planning step.
- **Rationale**: The slice does not expose an external API, CLI, protocol, or reusable schema surface. Creating a fake contract would add noise rather than review value.
- **Alternatives considered**:
  - **Placeholder desktop contract document**: rejected as artificial and non-actionable.

## Resolved Technical Unknowns

| Unknown | Resolution |
| --- | --- |
| Recommended Windows stack | WinUI 3 + Windows App SDK on .NET 10 |
| Multi-window mechanism | WinUI `Window` per eyes instance, positioned through `AppWindow` |
| Global pointer source | `GetCursorPos` polling behind an abstraction |
| Multi-monitor placement | `DisplayArea.FindAll()` + `WorkArea` |
| Test strategy | Core unit tests + WinUI integration tests + manual smoke checks |
| Contract need | No external contract for this slice |

## Assumptions Carried into Planning

- The feature remains a playful desktop toy, not a background service or productivity utility.
- Visibility within a screen is required; spawn de-confliction between sibling windows is not.
- The app will tolerate display layout changes by using the currently detected screens for future spawns rather than relocating already-open windows.
