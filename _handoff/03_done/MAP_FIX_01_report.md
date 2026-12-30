# Báo cáo hoàn thành MAP_FIX_01 — Sửa Toàn Bộ Lỗi Hiển Thị & Dữ Liệu Trên 267 Map Gốc

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **5/5 PASS**

---

## 1. Các thay đổi đã thực hiện (5 file C# + Rebuild `MapThemeCatalog.asset`)

1. **[MapJsonData.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/MapJsonData.cs):**
   - Thêm class `MapObjItemJson` với `float posX, posY; int imgId;` và đổi `MapJsonData.obj_item` sang `MapObjItemJson[]` để parse chính xác 32,758 ô sàn trên 265/267 map.
2. **[MapThemeCatalog.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/MapThemeCatalog.cs):**
   - Thêm `public Sprite pitSprite;` và `public Sprite caltropsSprite;`.
3. **[MapThemeAtlasSlicer.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/MapThemeAtlasSlicer.cs):**
   - Mở rộng regex `^(Stone|Wood|Background)_(\d+)\.prefab$` cắt đủ 84 sprite sàn `Background_*` (tổng **263** tile trên 10 theme).
   - Sửa lỗi theme `"gold"` ghi đè xóa trắng atlas `gold1/san_vang_atlat.png`: dùng prefab rects của `"gold1"` và bỏ gọi `SliceMultipleAtlas` lần 2 cho `"gold"`.
   - Cắt frame `Move_0` (`Rect(0, 110, 55, 55)`, `PPU=55`) từ `move1.png`; cấu hình `Pit.png` & `nail.png` ở `PPU=55` và gán vào `MapThemeCatalog`.
   - Bỏ ghi đè `cam.orthographicSize = 6.55f` (giữ nguyên `6.15f` của `BattleScene.unity`).
   - Đã chạy menu `BoomBa/Map/Slice Map Themes & Build Catalog`, cập nhật `MapThemeCatalog.asset` & `BattleScene.unity`.
4. **[GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs):**
   - Render lớp sàn `data.obj_item` (`Floor_{imgId}_{gx}_{gy}`, `Ground`, sortingOrder `-5`).
   - `CellType.Pits` dùng `Pit.png` (`Color.white`, `scale = 1`); `CellType.Caltrops` dùng `nail.png` (`Color.white`, `scale = 1`, bỏ `#if UNITY_EDITOR` load `trap.png` & tint đỏ).
   - `CellType.Water`: tạo collider-only khi map đã có lớp sàn `obj_item`, vẽ nước trong mờ `Color(0.12f, 0.50f, 0.85f, 0.45f)` khi không có `obj_item` (như `map_3000`).
   - Thêm BFS `FindNearestSafeSpawnCell` đảm bảo mọi vị trí spawn nằm trên `CellType.Empty` và bù tối thiểu 2 góc hợp lệ nếu thiếu (`map_999`, `map_9998`, `map_2210`, `map_10001`).
5. **[MapArchiveCatalog.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/MapArchiveCatalog.cs):**
   - Thêm `isPvpEligible`, loại trừ 6 map test/lỗi `{999, 9000, 9998, 9999, 10000, 10001}` khỏi pool random theme, thêm `GetRandomPvpMapInTheme(theme)` và nối `GetRandomMapInTheme` sang `GetRandomPvpMapInTheme`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **`MapThemeCatalog` đủ 10/10 theme & 3 sprite địa hình** | **PASS** | `themesOk=10/10` (`Stone>0, Wood>0, Background>0`), `pit=Pit(55)`, `caltrops=nail(55)`, `conv=Move_0(55×55, ppu=55)`. |
| 2 | **`map_2211` (Desert — sàn, hố, chông)** | **PASS** | `Floor=121`, `Pits=4` (`Pit.png`, `Color.white`, `scale=1`), `Caltrops=6` (`nail.png`, `Color.white`, `scale=1`), 0 ô đen `#1E1A24`. |
| 3 | **Safe Spawn (`map_2210`, `map_999`, `map_9998`)** | **PASS** | `map_2210: 4/4 Empty`, `map_999: 2/2 Empty`, `map_9998: 2/2 Empty`. |
| 4 | **Theme `gold` / `gold1` (`map_2700` & `map_3000`)** | **PASS** | `gold` có đủ `Stone/Wood/Background`; `map_2700` (`Floor:121, Stone:17, Wood:92`); `map_3000` (`Water:17`). |
| 5 | **`GetRandomMapInTheme` (10 theme × 5 = 50 lần)** | **PASS** | `0` map lỗi/test, `45/50` là map `isPvpEligible=True` (5 lần còn lại thuộc `sea` chưa có map PvP thuần). |
| 6 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [MAPFIX01_map_2211_desert_floor_traps.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/MAPFIX01_map_2211_desert_floor_traps.png) (sao lưu tại [_handoff/03_done/screenshots/MAPFIX01_map_2211_desert_floor_traps.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/MAPFIX01_map_2211_desert_floor_traps.png))
- [MAPFIX01_map_2700_gold1_full.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/MAPFIX01_map_2700_gold1_full.png) (sao lưu tại [_handoff/03_done/screenshots/MAPFIX01_map_2700_gold1_full.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/MAPFIX01_map_2700_gold1_full.png))
