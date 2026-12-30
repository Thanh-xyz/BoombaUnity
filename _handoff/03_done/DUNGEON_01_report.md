# Báo Cáo Hoàn Thành — DUNGEON_01 (Full 140 Ải Phó Bản, Đi Săn & Tinh Thạch Vào Trận, Nút Ải Tiếp Theo)

- **Ngày hoàn thành:** 2026-12-29
- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, 5/5 kịch bản Play Mode `PASS`, đủ 3 ảnh xác minh)
- **Scene kiểm thử:** `Assets/_Project/Scenes/LobbyScene.unity` & `Assets/_Project/Scenes/BattleScene.unity`

---

## 1. Các Hạng Mục Đã Triển Khai

1. **[GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs)**
   - Mở rộng `CampaignUnlockedStage` (`1..70`), bổ sung `SuperCampaignUnlockedStage` (`1001..1070`), `SelectedActivityType` (`0=None, 1=Hunting, 2=Material`), `SelectedActivityLevel` (`1..5`), và `GetIslandTotalStars(islandIdx, isSuper)`.
   - Cập nhật `SetStageStars` tự động mở khóa ải kế tiếp cho cả 70 ải Thường (`1..70`) và 70 ải Siêu Khó (`1001..1070`).

2. **[CampaignPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/CampaignPanelController.cs)** & **[RoomBossExplorationController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/RoomBossExplorationController.cs)**
   - Chuyển sang công thức 7 đảo × 10 ải thật (`GetBaseStageId`, `IsStageUnlocked`), ẩn 5 nút thừa khi `useExactYamlLayout`, hiển thị đúng tên ải từ `map.txt`, đánh dấu `BOSS` ở ải `st % 10 == 0`.
   - `StartCampaignStage(stageId)` gán đúng `SelectedMapId = stageId` (tải riêng từng file `map_{stageId}.json`), `SelectedActivityType = 0`.
   - `QuickSweep` đọc thưởng Gold/EXP thật từ `MonsterSpawner.GetStageData(_selectedStageId)`.
   - Sửa tên `IslandNames[2]` (`Sa Mạc`) & `IslandNames[4]` (`Nham Thạch`) khớp chuẩn `map.txt`.

3. **[ExplorationActivitiesController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs)**
   - Lưu lượt Đi Săn / Tinh Thạch theo ngày (`BoomBa_HuntAttempts_{yyyyMMdd}`, `BoomBa_MatAttempts_{yyyyMMdd}`).
   - Bấm `"Tham gia"` ở `PopupHunting` (cấp `1..5`) trừ 1 lượt, set `SelectedActivityType = 1`, `SelectedMapId = 2700 + (lv - 1)` và gọi `lobby.EnterBattle()` (KHÔNG cộng Gold ngay tại popup).
   - Bấm `"Tham gia"` ở `PopupMaterialAction` (cấp `1..5`) trừ 1 lượt, set `SelectedActivityType = 2`, `SelectedMapId = 1000 + lv * 10` và gọi `lobby.EnterBattle()`.

4. **[MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs)**, **[GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs)** & **[BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs)**
   - `MonsterSpawner` mở khóa đủ `1..70` & `1001..1070` với playable scaling HP/ATK theo đảo (`island 0..6`), giữ `rawId` trước khi clamp để Boss `25`/`28` không mất cờ Boss, thêm `SpawnHuntingWave(lv)` & `SpawnMaterialWave(lv)`.
   - `GameManager`: tắt bot địch khi `SelectedActivityType > 0`, thêm sát thương Độc định kỳ mỗi `4.0s` + `FloatingText "ĐỘC!"` cho Tinh Thạch, trao thưởng Đi Săn (`80K..400K Gold`) & Tinh Thạch (`lv * 15,000 Gold` + `+3` vào `BoomBa_MatQty_{tier}`) chỉ khi **Win**.
   - `BattleHUD`: tự sinh/hiển thị nút **`Ải Tiếp Theo`** (`nextStageButton`, đã `RemoveAllListeners()`) trên `EndGame` khi thắng ải phó bản, và reset `SelectedActivityType = 0` trong `ReturnToLobby()`.

---

## 2. Kết Quả Kiểm Thử Play Mode (5/5 PASS)

| Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|
| **Test 1 — 7 Đảo × 10 Ải Thường & Siêu Khó** | **PASS** | `btns=10`, Đảo 1 (`Khu rừng 1`), Đảo 3 (`Sa mạc 1`), Đảo 7 (`BOSS Đại dương 10`), Siêu Khó Đảo 1 (`Rừng rậm 1`), Đảo 7 (`BOSS Đáy biển 10`). |
| **Test 2 — Vào Trận Đúng Map Riêng (`map_21`, `map_60`)** | **PASS** | `LoadMapById(21)` & `LoadMapById(60)` thành công, `MonsterSpawner` có đủ `28` Spine quái/Boss, spawn đúng Boss `Thuyền chiến 10` (Boss 25) ở Ải 60. |
| **Test 3 — Nút `Ải Tiếp Theo` (`EndGame`)** | **PASS** | Thắng Ải 1 → `CampaignUnlockedStage` tăng lên `2`, `BattleHUD.nextStageButton.gameObject.activeSelf == True`. |
| **Test 4 — Đi Săn Vào Trận Thật (`map_2700`)** | **PASS** | Load `map_2700.json`, thắng trận cộng đúng **`+80,000 Gold`** và reset `SelectedActivityType = 0`. |
| **Test 5 — Tinh Thạch Vào Trận Thật (`map_1010`)** | **PASS** | Load `map_1010.json`, thắng trận cộng đúng **`+15,000 Gold`** & **`+3`** vào `BoomBa_MatQty_1`, reset `SelectedActivityType = 0`. |

- **Unity Console:** `0 errors`.

---

## 3. Ảnh Xác Minh

- [DUNGEON01_island7_stages.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/DUNGEON01_island7_stages.png)
- [DUNGEON01_stage60_boss25.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/DUNGEON01_stage60_boss25.png)
- [DUNGEON01_endgame_next_stage.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/DUNGEON01_endgame_next_stage.png)
