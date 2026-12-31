# PACK_14 (M1-01) — Map-driven match duration

- Added `GridManager.CurrentMapTime` to retain the JSON `map.time` value; procedural fallback resets it to zero.
- Added `GameManager.ResolveMatchDuration` with priority: positive map time, World Boss 60s, Zombie 120s, otherwise 180s.
- Resolve the timer in `GameManager.Start()` after the grid loads, updating `matchDurationSeconds`, `TotalDuration` (star denominator), and `TimeRemaining` together.
- Validation: source reviewed offline. Unity compilation was not run (Unity MCP prohibited/unavailable in this task context).
