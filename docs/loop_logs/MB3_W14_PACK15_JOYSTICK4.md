# PACK_15 (M1-02) — Joystick modes

- `SettingsPopupController`: default JoyStick3 to mode 1; clamp displayed mode to 0–3; cycle across all four modes and persist selection/highlight.
- `VirtualJoystick`: loads and refreshes selected mode, preserves the default background position, supports left-half dynamic placement for mode 1, cardinal D-Pad output for mode 0, and fixed-base modes 2/3 with a slightly smaller mode-3 deadzone.
- Validation: source reviewed and diff checked offline; Unity compilation was not run.
