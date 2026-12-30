# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Loop 2 Verified (`10/10 EditMode tests PASS`, `0 Console errors`)
- **Fixed `BUG-005` (`UnitStats.cs`):** Tách `_slowFactor` và `_boostFactor` với `RecalculateSpeedMultiplier()`, `CureDebuffs()` chỉ xóa slow mà không phá speed boost; thêm unit test `UnitStats_SlowAndSpeedBoost_DoNotClobberEachOther`.
- **Fixed `BUG-006` (`BattleHUD.cs`):** `GoToNextCampaignStage(int nextStageId)` dùng `CampaignPanelController.GetStageEnergyCost(nextStageId)` (`1` Thường / `5` Siêu Khó) và kiểm tra kết quả `PlayerEconomy.TrySpendStamina(energyCost)` trước khi chuyển cảnh; thêm unit test `CampaignPanel_GetStageEnergyCost_MatchesMapTxt`.
- **Verified:** Chạy `run_tests` (EditMode) qua `unityMCP`: **10/10 PASS (0.85s), 0 failed, 0 skipped, 0 Console errors**.

## [2026-12-30] — Baseline trước Continuous 3-Worker Orchestration
- **Git Checkpoint `ac4051b` & `f2113ca`** trên nhánh `main` (`https://github.com/Thanh-xyz/BoombaUnity.git`).
- **`AUDIT_FIX_01..03`, `BUILD_FIX_01`, `PVE_DATA_01`, `TEST_SUITE_01`**: đều `DONE` (`0 errors`, Build Linux64 `Succeeded`).
