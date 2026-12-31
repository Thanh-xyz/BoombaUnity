# PACK_13 (M1-03) — Zombie action guards

- Confirmed `UnitStats.isZombie` is the explicit infection flag; `UnitStats.BecomeZombie` sets it and assigns `teamId = 1`.
- Added early rejection for zombie owners in `BombManager.TryPlaceBombInternal`, covering both regular and bonus bomb placement before active-bomb accounting or placement.
- Added early rejection in `PetSkillController.TryActivateSkill` before skill effects or cooldown changes.
- Guard recognizes `isZombie` in all modes and non-zero teams while `GameSessionConfig.SelectedMode == 3`.
- Validation: source-level review completed. Unity compilation was not run (offline; Unity MCP prohibited).
