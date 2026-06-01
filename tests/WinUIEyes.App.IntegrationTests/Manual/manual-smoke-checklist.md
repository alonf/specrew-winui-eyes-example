# WinUI Eyes Manual Smoke Checklist

- [ ] Launch app and verify exactly one window appears.
- [ ] Move pointer across screen edges and verify all open windows track within ~0.2s.
- [ ] Click one window 20 times and verify exactly 20 additional windows appear (one-per-click).
- [ ] In multi-monitor setup, verify spawned windows appear on any detected screen.
- [ ] Verify every spawned window remains fully visible.
- [ ] Close one window while multiple remain and verify siblings keep tracking.
- [ ] Close last window and verify app exits.
- [ ] Relaunch app and verify no previous session windows are restored.
