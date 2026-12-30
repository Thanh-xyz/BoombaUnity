# Báo cáo hoàn thành BATTLE_LOGIC_01 — Đổi Map Mọi Lối Vào & Chuẩn Hóa 3 Cơ Chế Gốc (`BURNING`, `AUTO_BOOMB`, `RADAR`)

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **5/5 PASS**

---

## 1. Các thay đổi đã thực hiện

### Phần 1 — Sửa triệt để lỗi chỉ vào 1 map
- **[GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs):** Thêm cờ session `public static bool UserManuallyPickedMap = false;`.
- **[RoomTeamPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/RoomTeamPanelController.cs) & [MapSelectPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/MapSelectPanelController.cs):** Đặt `UserManuallyPickedMap = true` khi người chơi chủ động chọn/đổi map; fallback trong `OnClickStart()` random map nếu người chơi chưa chọn thủ công.
- **[SearchArenaOverlay.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SearchArenaOverlay.cs):** Random map qua 10 theme trong **cả Luyện tập lẫn Xếp hạng / Đấu trường** trừ khi người chơi vừa chọn map thủ công.
- **[LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):** Trong `EnterBattle()`, random map cho các trận tự do nếu `!UserManuallyPickedMap` và luôn reset `UserManuallyPickedMap = false` để trận sau tự đổi map mới.
- **[GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs):** Trong `RestartMatch()`, tự động random map mới cho các trận tự do; trong `SpawnExtraBot`, bật `enableRescueState = (teamId == 0 || GameSessionConfig.SelectedMode == 2)`.

### Phần 2 — Chuẩn hóa `BURNING` (`CHÁY XÉM`)
- **[BattleConsumableController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Battle/BattleConsumableController.cs):** Thêm `HasSelfRescueCharge()`.
- **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs):** Cho phép người chơi 1v1 / PvE solo có mang Bình cứu hỏa (`#18`) vào trạng thái `BURNING` khi nhận sát thương trí mạng để tự cứu bằng `[Q]`/`[E]`, và bot trong 2v2 có đồng đội sống cũng vào `BURNING`.

### Phần 3 — Chuẩn hóa `AUTO_BOOMB` (`PlayerStatus.AUTO_BOOMB = 8`)
- **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs):** Thêm `IsAutoBomb`, `_autoBombTimer`, `ApplyAutoBomb(duration)`, tick tắt & khôi phục tint trong `Update()`, xóa sạch trong `CureDebuffs()`, `TakeDamage()` (khi chết), và `ExecuteFromBurning()`.
- **[PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs) & [BotController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs):** Khi `IsAutoBomb == true`, tự động đặt bom định kỳ mỗi `0.55s`.
- **[HeroSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/HeroSkillController.cs) & [BattleConsumableController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Battle/BattleConsumableController.cs):** `MermaidHypnosisZone` và `MermaidConsumeTrap` (`#38`) random 50/50 giữa `ApplyChaotic(5f)` và `ApplyAutoBomb(5f)`.

### Phần 4 — Chuẩn hóa `RADAR` (`PlayerStatus.RADAR = 17`)
- **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs):** `ApplyRadarMaxRange(duration)` không còn ghi đè `BombRange = MaxRangeCap`, chỉ bật `HasRadar` + timer (và xóa field `_savedRangeBeforeRadar`).
- **[Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs):** Thêm `Range` property và hiển thị vùng tia nổ Radar `_radarTiles` (`Ground`, `sortingOrder=6`, đỏ cam mờ `Color(1, 0.25, 0.15, 0.35)`) khi người chơi bật `HasRadar`, tự dọn sạch khi nổ, hóa giải, hết Radar hoặc `OnDestroy`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Đổi map mọi lối vào & giữ map chọn thủ công** | **PASS** | 5 lần random ra 5 map khác nhau `[2200, 2209, 3001, 2707, 2303]`; `UserManuallyPickedMap=true` giữ đúng `2211` rồi tự reset về `false`; `RestartMatch()` đổi `2211 → 2506`. |
| 2 | **`BURNING` 1v1 solo tự cứu với `#18`** | **PASS** | `aliveAllies=0`, `hasSelfRescue=True`, nhận sát thương trí mạng vào `IsBurning=True`; dùng `[Q]` cứu thành công (`hp: 48/120`, `IsBurning=False`). |
| 3 | **`AUTO_BOOMB` & `#47 Thuốc giải`** | **PASS** | `ApplyAutoBomb(5f)` tự đặt bom (`bombs: 0 → 1`); `CureDebuffs()` xóa `IsAutoBomb=False`. |
| 4 | **`RADAR` chuẩn gốc & tia nổ chữ thập** | **PASS** | `HasRadar=True`, `BombRange` giữ nguyên `== 2`; xuất hiện `5` ô `_radarTiles` ở layer `"Ground"`, `sortingOrder=6`. |
| 5 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [BATTLELOGIC01_radar_cross_preview.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/BATTLELOGIC01_radar_cross_preview.png) (sao lưu tại [_handoff/03_done/screenshots/BATTLELOGIC01_radar_cross_preview.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLELOGIC01_radar_cross_preview.png))
- [BATTLELOGIC01_burning_1v1_self_rescue.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/BATTLELOGIC01_burning_1v1_self_rescue.png) (sao lưu tại [_handoff/03_done/screenshots/BATTLELOGIC01_burning_1v1_self_rescue.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLELOGIC01_burning_1v1_self_rescue.png))
