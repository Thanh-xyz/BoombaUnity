# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Loop 4 Verified (`11/11 EditMode tests PASS`, `0 Console errors`)
- **Fixed `BUG-008` (`LobbySceneController.cs`):** Thêm cooldown `300s` (`BoomBa_OnlineRewardNextUtc`) cho `ClaimOnlineReward()`, thêm `CanClaimOnlineReward()` & `GetOnlineRewardCooldownSeconds()`, sửa `UnityEngine.Random.value` tránh trùng `System.Random`.
- **Fixed `BUG-009` & `BUG-010` (`ShopAndSellPanelController.cs`):** Chặn mua trùng Bom đã sở hữu, ép `qty = 1` cho Hero/Pet/Bom/Gadget, kiểm tra còn ô trống trong 6 ô Phụ kiện trước khi trừ Gold.
- **Tests:** Thêm Unit Test #11 `LobbyOnlineReward_EnforcesCooldownAfterClaim` → chạy Unity Test Runner đạt **11/11 PASS (0.81s), 0 errors**.

## [2026-12-30] — Loop 3 Verified (`708810b`)
- **Fixed `BUG-007` (`BattleScene.unity`):** Gán trực tiếp `caltropsSprite` (`nail.png`) & `pitSprite` (`Pit.png`) trên `GridManager`, xác nhận `MonsterSpawner.monsterSkeletons.Length == 28`, 0 Console errors.
- **QA (`T-303`):** Xác nhận 11/11 Pet Skills & 11/11 Battle Items PASS so với DB gốc.

## [2026-12-30] — Loop 2 Verified (`d375fda`)
- **Fixed `BUG-005` (`UnitStats.cs`) & `BUG-006` (`BattleHUD.cs`):** Tách `_slowFactor`/`_boostFactor` và kiểm tra stamina + `GetStageEnergyCost` khi sang ải tiếp theo; **10/10 EditMode tests PASS**.

## [2026-12-30] — Baseline (`ac4051b`, `f2113ca`)
- Hoàn thành `AUDIT_FIX_01..03`, `BUILD_FIX_01` (Build Linux64 `Succeeded`), `PVE_DATA_01`, `TEST_SUITE_01`.
