# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Loop 9 Verified (**Offline Gold Master — 14/14 Tests PASS, 0 Errors/Warnings, 0 P0/P1**)
- **Fixed `BUG-020` (`ArenaPanelController.cs`, `ArenaTournamentManager.cs`):** Tách tab hiển thị Knockout khỏi trạng thái giải đấu (`TournamentStage`), chặn tua lùi stage, thêm bitmask chống nhận lặp thưởng Knockout theo mùa; thêm Unit Test #14 `ArenaTournament_PreventsDuplicateKnockoutRewardFarm`.
- **Verified (`T-902` & `T-903`):** Review 7 file Loop 8 không có null-ref; `OFFLINE_CORE_QA: CLEAN (0 P0/P1)` trên `SocialManager`, `RankSystem`, `GadgetManager`, `CosmeticBonusManager`; Unity Test Runner **14/14 PASS (0.80s)**, **0 Compiler Errors & 0 Compiler Warnings**.

## [2026-12-30] — Loop 8 Verified (`6537b32`)
- Fixed `BUG-015..019` (`Bomb` throw/radar, `BotController` escape BFS, `FireTrailPatch` cleanup/dedupe, `PetFollower` reset/jump cancel, Audio SFX callers); **13/13 EditMode tests PASS**.

## [2026-12-30] — Loop 1–6 (`7d14a4a`, `c2290fc`, `9e5db98`, `708810b`, `d375fda`)
- Đóng `BUG-003..014`, **13/13 EditMode tests PASS**, 294/294 DB SHA-256 synced, Build Linux64 `Succeeded`.
