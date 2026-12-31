# MB7 W13 — PACK_29 (M6-05) Sweep tickets / Bomb 15

- `PlayerEconomy.SweepTickets` now reads and writes `BoomBa_ConsumeQty_15` as the single source of truth.
- One-time migration copies `BoomBa_SweepTickets` when the item-15 key is absent; if neither key exists, initializes item 15 to 25.
- Sweep spending rejects insufficient balances and leaves the quantity nonnegative; grants saturate at `int.MaxValue`.
- `CampaignPanelController.RefreshView()` hides the x10 sweep button for stages with a positive daily attempt cap below 10, including Super stages capped at 3.
- Verification: source changes reviewed. Offline C# build could not run because `dotnet` is not installed in this environment.
