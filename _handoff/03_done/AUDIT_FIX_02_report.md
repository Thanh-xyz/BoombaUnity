# Báo Cáo Thực Thi `AUDIT_FIX_02`

**Gói:** `AUDIT_FIX_02` — Ánh xạ `itemId` Map chuẩn APK, Đồng hồ & Mua lượt Boss Thế Giới thật, và Chuẩn hóa `PopupEndGame` theo chế độ  
**Ngày:** 2026-12-30  
**Trạng thái:** `DONE` (3/3 nhóm test PASS, Unity Console = **0 errors**)

---

## 1. Các thay đổi đã thực hiện

### 1.1 Ánh xạ đúng `itemId` gốc APK cho `data.items[]` & Đủ 11 `PowerUpData`
- **[GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs):**
  - Thêm `ResolvePowerUpByOriginalId(int itemId)` ánh xạ chính xác theo `Item.cs` APK (`1=ExtraBomb`, `2=ExtraFire`, `3=ExtraSpeed`, `4=Shield`, `5=Gloves`, `7=MaxPower`, `8=MaxSpeed`, `9=PushBomb`, `13=Superman`, `42=MaxBomb`, mặc định `Heal`/fallback `ExtraBomb`).
  - Thay modulo cũ ở L334 bằng `ResolvePowerUpByOriginalId(it.itemId)`.
- **[AuditFix2Builder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/AuditFix2Builder.cs):**
  - Menu `BoomBa/Audit/Apply Audit Fix 02`: tạo đủ 3 asset còn thiếu (`PowerUp_PushBomb.asset`, `PowerUp_Gloves.asset`, `PowerUp_Superman.asset`) gắn đúng sub-sprite từ `Assets/BoomBaAssets/Items/img01.png` (`Item_9_PushBomb`, `Item_5_Gloves`, `Item_13_Superman`) và gán toàn bộ **11 `PowerUpData`** vào `GridManager.powerUpTable` trong `BattleScene.unity`.

### 1.2 Đồng hồ đếm ngược thật & Mua thêm lượt thật (`-20 Gem`) cho `PopupWorldBoss`
- **[WorldBossManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/WorldBossManager.cs):**
  - Thêm `public const int BuyAttemptGemCost = 20;` và `AddAttempts(int amount)`.
- **[WorldBossPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/WorldBossPanelController.cs):**
  - Bỏ chuỗi cứng `"00:59:58"`, chạy đếm ngược từng giây theo thời gian thực (`Time.unscaledDeltaTime`, tự cuốn vòng `3600s`) trong `Update()`.
  - Sửa `addAttemptButton` gọi `OnBuyAttempt()`: trừ `20 Gem` qua `PlayerEconomy.TrySpendGem`, tăng `WorldBossManager.AddAttempts(1)`, làm mới HUD & hiện thông báo kết quả rõ ràng.

### 1.3 Chuẩn hóa `PopupEndGame` theo chế độ trận đấu
- **[BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs):**
  - Phân loại rõ `isWorldBoss`, `isHunting`, `isMaterial`, `isWarClan`, `isCampaignStage` (`showStars = isCampaignStage`).
  - Ẩn hoàn toàn cụm 3 sao (`starIcons[i].gameObject.SetActive(showStars)`) ở các trận PvP / Arena / Boss Thế Giới / Đi Săn / Tinh Thạch; chỉ hiện 3 sao ở PvE Campaign.
  - Khi `Draw`: ẩn `endGameTitleImage` nếu có `drawVfx` (không dùng nhầm `loseTitleSprite` chữ THUA).
  - Cập nhật `endGameSubtitleText` chuẩn từng chế độ (Boss Thế Giới hiển thị `DMG`, PvP thắng chỉ hiện `CHIẾN THẮNG!` không gắn `({stars} SAO)`, Hòa hiện `HÒA TRẬN!`).

---

## 2. Kết quả kiểm thử Play Mode

| Test | Kết quả | Chi tiết |
|---|---|---|
| **Test 1 — `map_1.json` `items[]`** | **PASS** | `table=11`, `totalPickups=8`: `MaxPower=4` (`itemId=7`), `MaxSpeed=4` (`itemId=8`), `ExtraSpeed=0`, `Heal=0` |
| **Test 2 — `PopupWorldBoss` Timer & Mua lượt** | **PASS** | Đồng hồ đếm thực `00:31:45 → 00:31:35 → 00:31:33`; bấm mua trừ `500 → 480 Gem` (`-20 Gem`) & tăng `Lượt: 3 → 4` |
| **Test 3 — `PopupEndGame` PvE vs Draw vs PvP** | **PASS** | PvE Campaign Win: `stars=True, next=True, sao=True`; Draw: `starsOff=True, notLose=True, txt=True`; PvP Win: `starsOff=True, noSao=True, nextOff=True` |
| **Unity Console Errors** | **PASS** | **0 errors** |

---

## 3. Ảnh xác minh

- `PopupWorldBoss` (đồng hồ đếm ngược thật `00:31:33`, `Lượt: 4/3`, Gem `480`, thông báo mua `-20 Gem`): [AUDIT_FIX_02_worldboss_timer.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/AUDIT_FIX_02_worldboss_timer.png)
- `PopupEndGame` PvP Win (ẩn 3 sao, tiêu đề `CHIẾN THẮNG!` không có `SAO`, nền sau hiển thị đúng item `MAX` & giày tốc trên `map_1`): [AUDIT_FIX_02_endgame_pvp_nostars.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/AUDIT_FIX_02_endgame_pvp_nostars.png)
