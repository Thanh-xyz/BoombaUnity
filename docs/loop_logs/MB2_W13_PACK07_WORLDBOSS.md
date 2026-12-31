# PACK_07 — World Boss Restart & Reward Sync

- Added `TryConsumeAttempt()` and `ResetCurrentMatchDamage()` to `WorldBossManager`.
- World Boss restart now consumes an attempt before reloading; with no attempts it returns `false`, and with an attempt it clears current-match damage.
- World Boss settlement now copies both mailed reward values into `LastRewardGold` and `LastRewardGem`. Gold remains mail-only and is not added to the wallet again.
- Validation: reviewed both modified C# files and confirmed the existing reward method returns both values through `out` parameters. Unity compilation was not run (offline/no Unity MCP).
