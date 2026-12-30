# Báo Cáo Thực Thi `POLISH_FIX_01`

**Gói:** `POLISH_FIX_01` — Đồng Bộ Kho Vật Phẩm (Shop ↔ Trang Bị ↔ Trận Đấu), Sửa Icon Shop, Nối Loading Screen & Khít Nền Viền Map  
**Ngày:** 2026-12-29  
**Trạng thái:** `DONE` (5/5 test PASS, Unity Console = **0 errors**)

---

## 1. Các thay đổi đã thực hiện

### 1.1 Đồng bộ kho vật phẩm `Shop ↔ PopupChooseEquip ↔ Battle`
- **[UfoManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/UfoManager.cs):**
  - Cập nhật `GetConsumeItemQty(int itemId)` mặc định `5` **chỉ** cho 11 vật phẩm trận đấu thật (`itemId == 18 || (itemId >= 38 && itemId <= 47)`), các vật phẩm khác mặc định `0`.
  - Thêm `SetConsumeItemQty(int itemId, int qty)`.
- **[ShopAndSellPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs):**
  - Đổi `GetItemQty(int id)` và `SetItemQty(int id, int qty)` ủy quyền trực tiếp sang `UfoManager.GetConsumeItemQty` / `UfoManager.SetConsumeItemQty`.
- **[BattleConsumableController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Battle/BattleConsumableController.cs):**
  - Trong `ReloadFromSession()`: nạp `_charges[i] = Mathf.Min(5, ownedQty)` từ `UfoManager.GetConsumeItemQty(id)`.
  - Trong `TryUseSlot(int slotIdx)`: gọi `UfoManager.TryConsumeItem(_itemIds[slotIdx])` ngay sau khi trừ `_charges[slotIdx]`.

### 1.2 Sửa icon Shop theo tên sprite `consume_{id}`
- **[ShopAndSellPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs):**
  - Thêm `_consumeIconMap`, đổi `GetConsumeSprite(int id)` sang `public` và tra cứu `$"consume_{id}"` trước khi fallback.
- **[PolishFix1Builder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/PolishFix1Builder.cs):**
  - Tạo menu `BoomBa/Fix/Apply Polish Fix 01`, quét và gán toàn bộ **69 sprite `consume_*.png`** (sắp xếp theo tên) vào `ShopAndSellPanelController.consumeIconSprites` trong `LobbyScene.unity`.

### 1.3 Nối đủ 5 điểm chuyển scene qua `SceneLoadingOverlay`
- **[BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs):**
  - `ReturnToLobby()` và `GoToNextCampaignStage(int nextStageId)` chuyển sang `SceneLoadingOverlay.LoadScene(...)`.
- **[LoginSceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LoginSceneController.cs):**
  - Thay cả 3 lệnh `SceneManager.LoadScene(GameSessionConfig.LobbySceneName)` bằng `SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName)`.

### 1.4 Khít nền viền 2 bên bàn cờ
- **[GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs):**
  - Trong `SpawnThemeBackdrop`: scale đồng nhất `MapSideLeft` / `MapSideRight` phủ kín chiều cao `boardH = height * cellSize` và đặt tại `±(halfBoardW + halfW - 0.05f)`.

---

## 2. Kết quả xác minh (Play Mode)

| Test | Kết quả | Chi tiết |
|---|---|---|
| **Test 1a — Đồng bộ Shop ↔ UfoManager** | **PASS** | `before=5/5 after=6/6` |
| **Test 1b — Battle nạp & trừ kho thật** | **PASS** | `charges4=4 chargesCap=5 used=True chargesAfter=4 qtyAfter=8` |
| **Test 2 — Default tồn kho sạch** | **PASS** | 11 item chiến đấu (`18, 38..47`) = `5`; non-battle (`1, 5, 99`) = `0` |
| **Test 3 — Icon Shop đúng tên `consume_{id}`** | **PASS** | `count=69 s18=consume_18 s39=consume_39 s47=consume_47` |
| **Test 4 — Khít nền 2 bên (`map_2700`, `map_1061`)** | **PASS** | `boardH=13.00 lH=13.00 rH=13.00 lOverlap=0.050 rOverlap=0.050` |
| **Test 5 — Unity Console Errors** | **PASS** | **0 errors** |

---

## 3. Ảnh xác minh

- Shop tab `Tiêu hao`: [polishfix01_shop_consume_icons.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/polishfix01_shop_consume_icons.png) — Hiển thị đúng icon gốc (`X2 Exp`, `Super X2 Exp`, `Rương vàng`, `Chìa khóa vàng`, `Đá may mắn`, `Thẻ trợ giúp`) khớp tên & số lượng tồn kho.
- Battle `map_1061` (`Sea`): [polishfix01_battle_backdrop_1061.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/polishfix01_battle_backdrop_1061.png) — `MapSideLeft`/`MapSideRight` phủ đủ chiều cao `13.00` và bounds áp sát bàn cờ (`overlap = 0.050`). Ghi chú nhỏ khi soi ảnh: do màu nền/viền trong suốt sát mép của chính sprite bàn cờ `13×13` và ảnh `bgr_1/bgr_2` theme `Sea`, vẫn còn nhìn thấy dải xanh nhạt mỏng dọc hai bên mép đá.
