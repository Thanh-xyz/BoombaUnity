# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Loop 5 Verified (`12/12 EditMode tests PASS`, `0 Errors`, `0 Compiler Warnings`)
- **Fixed `BUG-011` (`P0` — `MonsterController.cs`):** Thêm `contactDamageCooldown = 1.0f`, chặn lỗi quái gây sát thương/execute mỗi frame ở 60 FPS khi trùng ô Player.
- **Fixed `BUG-012` (`P1` — `GameManager.cs`):** Thêm `ComputeMaterialPoisonDamage(maxHp, level)` theo đúng 5 mức `% MaxHp` (`2%/4%/7%/10%/14%` mỗi 4s = `10%/20%/35%/50%/70%` mỗi 20s) áp dụng lên toàn đội 0 còn sống; thêm Unit Test #12 `GameManager_MaterialPoisonDamage_ScalesWithLevelAndMaxHp`.
- **Fixed `BUG-013` (`P2` — `P18AuthenticArtBuilder.cs`, `UI13ExplorationRoomBossBuilder.cs`):** Xử lý sạch 3 warning `CS0618` duy nhất → toàn dự án đạt **0 Compiler Errors & 0 Compiler Warnings**.
- **Verified:** Unity Test Runner EditMode **12/12 PASS (0.81s)**, 0 failed, 0 skipped.

## [2026-12-30] — Loop 4 Verified (`9e5db98`)
- Fixed `BUG-008/009/010` (Online Reward cooldown 300s, Shop Bom/Gadget guards); **11/11 EditMode tests PASS**.

## [2026-12-30] — Loop 3 Verified (`708810b`)
- Fixed `BUG-007` (`BattleScene.unity` `caltropsSprite`/`pitSprite`), QA 11/11 Pet & 11/11 Item PASS.

## [2026-12-30] — Loop 2 Verified (`d375fda`)
- Fixed `BUG-005` (`UnitStats` slow/boost) & `BUG-006` (`BattleHUD` stamina); **10/10 EditMode tests PASS**.

## [2026-12-30] — Baseline (`ac4051b`, `f2113ca`)
- Hoàn thành `AUDIT_FIX_01..03`, `BUILD_FIX_01` (Build Linux64 `Succeeded`), `PVE_DATA_01`, `TEST_SUITE_01`.
