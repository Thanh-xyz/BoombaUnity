# LOOP14 W13 — Regression tests

Added EditMode NUnit tests #15–#18 to `BoomBaRegressionTests.cs`:

- Validate accepted and rejected battle consumable IDs.
- Verify a PvP draw preserves trophy, loss count, and win streak.
- Verify pet evolution depends on five stars rather than level 30.
- Verify invalid lucky-box and crafting parameters are rejected.

PlayerPrefs touched by the new tests are restored to their prior state (or deleted when previously absent) in `finally` blocks. Tests were not run because this task was performed offline without Unity Editor access.
