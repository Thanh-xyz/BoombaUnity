# ORIG_01 — Căn Tâm Bom Chuẩn Toán Học, Đổi Map PvP Đa Dạng & Dọn Khung Hình `BattleHUD`

> **Loại gói:** Gói nhỏ #1 / 4 (chuỗi chuẩn hóa sát 100% game gốc sau ảnh chụp `Screenshot from 2026-12-29 17-38-06.png`).  
> **Mục tiêu:** Sửa dứt điểm **3 lỗi nhìn thấy ngay trong ảnh của user**:
> 1. **Bom vẫn lệch xuống dưới ô:** đã đo chính xác `Boom1.json` (`centerY = +1.1px`), offset `y = -0.32f` trước đây chính là nguyên nhân kéo bom tụt xuống dưới tâm ô! Đưa `localPosition` về **`(0f, 0f, 0f)`** (`localScale = 1.55f`).
> 2. **PvP chỉ vào đúng 1 map Băng:** `SearchArenaOverlay` không đổi map khi ghép trận Ranked/Arena — bổ sung chọn map ngẫu nhiên từ **10 chủ đề** qua `MapArchiveCatalog.GetRandomMapInTheme(...)` (giữ map user chọn nếu là phòng Luyện Tập).
> 3. **2 thanh nền xám dài đè lên mép bàn cờ `13×13`:** thu gọn `playerStatsSummaryText` (`160px`, nằm gọn lề trái dưới đồng hồ) và `botNameText` (`160px`, nằm gọn lề phải trên nút Chat/Pause) — **không chạm 1 pixel nào vào bàn cờ `13×13`!**  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/ORIG_01_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Chỉnh trực tiếp trên `Bomb.prefab`, `Bomb.cs`, `SearchArenaOverlay.cs`, `RoomTeamPanelController.cs` và `BattleScene.unity`.

---

## Phần A — 3 Sửa Lỗi Chuẩn Xác

### A1. Căn Tâm Bom Chuẩn Toán Học (`Bomb.cs` + `Bomb.prefab`)
**Số liệu đã xác minh trực tiếp từ `Assets/BoomBaAssets/Spine/bomb/1/Boom1.json`:**
- `Boom1.json`: `w = 50.85px, h = 60.49px`, attachment `Y ∈ [-63.9, +66.1]` → **`centerY = +1.1px` (tức gần như đã nằm đúng tâm `0,0`!)**
- `Boom10.json`: `attachment Y ∈ [-47.5, +47.5]` → **`centerY = 0.0px`**.
- Do đó offset **`y = -0.32f`** ở `PVP_FIX_02` đang kéo bom lệch xuống hẳn dưới đáy ô lưới!

**Cách sửa:**
1. Trong [Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs#L48-L65) (`Initialize`):
   - Đặt `_spineAnim.transform.localPosition = Vector3.zero;` (chính xác `y = 0f`, **bỏ hoàn toàn `-0.32f`!**)
   - Đặt `_spineAnim.transform.localScale = new Vector3(1.55f, 1.55f, 1f);`
2. Trong `Assets/_Project/Prefabs/Bomb.prefab` (qua `Orig01BattleHudBuilder.cs`):
   - Đặt `SpineVisual` `localPosition = (0f, 0f, 0f)`, `localScale = (1.55f, 1.55f, 1f)`.
   - Đảm bảo `Bomb` root luôn đặt đúng `GridManager.Instance.GridToWorld(cell)`.

### A2. Đổi Map PvP Đa Dạng Theo 10 Theme (`SearchArenaOverlay.cs` + `RoomTeamPanelController.cs`)
**Nguyên nhân user chỉ vào đúng 1 map Băng:**
- `GameSessionConfig.SelectedMapId` đang lưu cứng `11` (`Ice`) trong `PlayerPrefs`, và `SearchArenaOverlay.SearchRoutine` không bao giờ xoay/random map khi vào trận Ranked PvP hoặc Đấu Trường.

**Cách sửa:**
Trong [SearchArenaOverlay.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SearchArenaOverlay.cs#L65-L95) (`SearchRoutine`):
- Nếu `!GameSessionConfig.IsPracticeMode` (tức trận **Đấu Xếp Hạng** hoặc **Đấu Trường**):
  ```csharp
  var themes = BoomBa.Data.MapArchiveCatalog.ThemeOrder;
  string pickTheme = themes[Random.Range(0, themes.Count)];
  int pickMapId = BoomBa.Data.MapArchiveCatalog.GetRandomMapInTheme(pickTheme);
  // Tránh lặp lại đúng map trận trước nếu có > 1 theme
  if (pickMapId == GameSessionConfig.SelectedMapId && themes.Count > 1)
  {
      string altTheme = themes[(System.Array.IndexOf(BoomBa.Data.MapArchiveCatalog.ThemeOrderArray, pickTheme) + 1) % themes.Count];
      pickMapId = BoomBa.Data.MapArchiveCatalog.GetRandomMapInTheme(altTheme);
  }
  GameSessionConfig.SelectedMapId = pickMapId;
  ```
- Nếu `GameSessionConfig.IsPracticeMode == true`: giữ nguyên `GameSessionConfig.SelectedMapId` do người chơi chủ động chọn trong Phòng Luyện Tập.
- Trong `RoomTeamPanelController.cs` (khi `RefreshView()` ở chế độ Ranked): hiển thị `mapNameText` có thể ghi `"Bản đồ: Ngẫu nhiên (10 chủ đề)"` hoặc cho phép user vẫn thấy map hiện tại.

### A3. Dọn Sạch 2 Thanh Xám Dài Đè Bàn Cờ `13×13` (`Orig01BattleHudBuilder.cs`)
*(Nhìn rõ trên ảnh `Screenshot from 2026-12-29 17-38-06.png`: thanh xám sau `"Bom: 5 | Lửa: 1 | Tốc: 4.9"` kéo dài đè góc trên trái bàn cờ, thanh xám sau `"BomberPro"` kéo dài đè góc trên phải bàn cờ!)*

Trong Editor Builder `Assets/_Project/Scripts/Editor/Orig01BattleHudBuilder.cs` (`[MenuItem("BoomBa/Vertical Slices/Build ORIG_01 Bomb Center Random Map & Clean HUD")]`, idempotent):
1. **Lề trái (`playerStatsSummaryText` + pill nền tối):**
   - Thu gọn chiều rộng còn **`168×26`** (`fontSize = 13`, nền `Color(0,0,0,0.48f)`), neo góc trên trái **bên trong lề trái** ngay dưới đồng hồ `02:45` — **không vươn tới khung bàn cờ!**
2. **Lề phải (`botNameText` + pill nền tối):**
   - Thu gọn chiều rộng còn **`156×26`** (`fontSize = 15`, nền `Color(0,0,0,0.48f)`), neo góc trên phải **bên trong lề phải** phía trên cụm nút `Chat / Pause` — **không vươn tới khung bàn cờ!**
3. **2 nút `[Q]` & `[E]`:** giữ gọn lề phải phía trên `X / Z / SPACE`, đảm bảo không đè viền bàn cờ.
4. Cập nhật `Assets/_Project/Prefabs/Bomb.prefab` (`localPosition = (0,0,0)`, `localScale = (1.55,1.55,1)`), lưu prefab và lưu `BattleScene.unity`.

---

## Phần B — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 4 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/ORIG_01_report.md`:
1. **Test 1 — Bom nằm đúng tâm ô (`y = 0`):** Đặt bom trong `BattleScene` → xác nhận `SpineVisual.localPosition == Vector3.zero` (`|y| < 0.01f`) và `localScale == (1.55, 1.55, 1)`.
2. **Test 2 — PvP không kẹt ở 1 map Băng:** Gọi chọn map PvP 5 lần liên tiếp khi `!IsPracticeMode` → xác nhận ra nhiều `mapId` khác nhau (không bị kẹt mãi ở `map_11`).
3. **Test 3 — HUD sạch không đè bàn cờ:** Xác nhận pill nền của `playerStatsSummaryText` (`width <= 180px`) và `botNameText` (`width <= 170px`) nằm hoàn toàn trong lề trái/phải, không giao nhau với vùng trung tâm bàn cờ.
4. **Test 4 — `Unity Console = 0 errors`.**

Chụp **2 ảnh xác minh**:
- `ORIG01_bomb_centered_hud_clean.png` (bom nằm đúng tâm ô, 2 lề trái/phải gọn đẹp không đè bàn cờ)
- `ORIG01_pvp_random_map_variety.png` (PvP vào 1 map khác map Băng)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 4/4 test PASS, 2 ảnh đã chụp, viết báo cáo `_handoff/03_done/ORIG_01_report.md`.
