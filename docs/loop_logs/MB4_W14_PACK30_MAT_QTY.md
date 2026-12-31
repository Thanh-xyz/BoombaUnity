# PACK_30 (M6-06) — Material quantity defaults

- Added `CraftPanelController.AddMatQty(tier, delta)`, which reads through `GetMatQty` so tier 1 retains its default quantity of 9 when no preference exists.
- Addition uses a `long` intermediate and clamps to the `int` range before persisting through `SetMatQty`.
- Material activity victory rewards now call `AddMatQty(tier, 3)` instead of reading an absent preference with a zero default.
