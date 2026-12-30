# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Baseline trước Continuous 3-Worker Orchestration
- **Git Checkpoint `ac4051b`** trên nhánh `main` (`https://github.com/Thanh-xyz/BoombaUnity.git`).
- **`AUDIT_FIX_01` (DONE):** Cộng ATK Bom vào `UnitStats`, mở clamp `SelectedBombId 1..69`, ngòi nổ `3.0s`, bỏ `1.25x` Superman, import đủ 69/69 Spine Bom (`Boom53/54`), chuẩn hóa Audio wiring 43/43 `.ogg`.
- **`AUDIT_FIX_02` (DONE):** Ánh xạ chuẩn `itemId` APK cho `map_*.json`, tạo đủ 11 `PowerUpData`, đồng hồ đếm ngược + mua `+1` lượt Boss Thế Giới, chuẩn hóa `PopupEndGame` theo chế độ.
- **`AUDIT_FIX_03` (DONE):** Sửa nhận diện Boss thật ở `MonsterSpawner.cs:132`, 100% Loading Screen, chặn gắn battle item khi `qty <= 0`, chặn số âm `TrySpendGold/Gem`.
- **`BUILD_FIX_01` (DONE):** Tạo `BoomBaAssetPaths`, chuyển 20/20 loader sang `StreamingAssets`, vá `PetFood`/`Craft` audio clips, Build thật `StandaloneLinux64` `Succeeded`.
- **`PVE_DATA_01` (DONE):** Nối `m.hp`, `m.atk`, `energy`, `times_atk` từ `map.txt` vào `MonsterSpawner` & `CampaignPanelController`.
- **`TEST_SUITE_01` (DONE):** Tạo `BoomBaRegressionTests.cs`, chạy Unity Test Runner đạt **8/8 PASS** (`0 errors`).
