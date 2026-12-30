# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Loop 6 Verified (**Offline Milestone Clean — 13/13 Tests PASS, 0 Errors/Warnings**)
- **Fixed `BUG-014` (`P1` — `ClanManager.cs`):** Chặn `RecordWarClanBattle` ngay khi `!HasClan` trước mọi thao tác cộng điểm cổng/Gold/EXP; thêm Unit Test #13 `ClanManager_RecordWarClanBattle_BlockedWhenNoClan`.
- **Verified (`T-602` & `T-603`):** `294/294` file DB khớp SHA-256 100% giữa `Assets/BoomBaAssets/Database/` và `StreamingAssets`, 0 `Application.dataPath` leak ngoài `BoomBaAssetPaths.cs`, `OFFLINE_QA_STATUS: CLEAN (0 P0/P1)`, Unity Test Runner **13/13 PASS (0.82s)**, **0 Compiler Errors & 0 Compiler Warnings**.

## [2026-12-30] — Loop 5 Verified (`c2290fc`)
- Fixed `BUG-011` (`P0` monster contact cooldown 1.0s), `BUG-012` (`P1` material poison `% MaxHp`), `BUG-013` (0 compiler warnings); **12/12 EditMode tests PASS**.

## [2026-12-30] — Loop 4 Verified (`9e5db98`)
- Fixed `BUG-008/009/010` (Online Reward cooldown 300s, Shop Bom/Gadget guards); **11/11 EditMode tests PASS**.

## [2026-12-30] — Loop 3 Verified (`708810b`)
- Fixed `BUG-007` (`BattleScene.unity` `caltropsSprite`/`pitSprite`), QA 11/11 Pet & 11/11 Item PASS.

## [2026-12-30] — Loop 2 Verified (`d375fda`)
- Fixed `BUG-005` (`UnitStats` slow/boost) & `BUG-006` (`BattleHUD` stamina); **10/10 EditMode tests PASS**.

## [2026-12-30] — Baseline (`ac4051b`, `f2113ca`)
- Hoàn thành `AUDIT_FIX_01..03`, `BUILD_FIX_01` (Build Linux64 `Succeeded`), `PVE_DATA_01`, `TEST_SUITE_01`.
