# Báo cáo hoàn thành MAP_FIX_02 — Sửa Y-Sort 2.5D, Khóa Biên 48 Ô, `items[]` Đặt Sẵn & Tool Audit 267 Map JSON

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **5/5 PASS**

---

## 1. Các thay đổi đã thực hiện (2 file runtime C# + 1 Editor Tool)

1. **[GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs):**
   - **Đồng bộ Sorting Layer `"Characters"` cho chiều sâu 2.5D:** Đưa `Stone`, `Wood`, `Grass` (từ `"Obstacles"`) và `SuddenDeathBlock` (từ `"Entities"` không tồn tại) về chung Sorting Layer `"Characters"` để `YSortRenderer` sắp xếp trước/sau chuẩn theo trục `Y`.
   - **Tự khóa đủ 48 ô tường viền chu vi (`EnsurePerimeterWall`):** Khắc phục triệt để 5 map thiếu tường viền (`map_999`, `map_2012`, `map_3001`, `map_9000`, `map_9998`).
   - **Spawn vật phẩm đặt sẵn `data.items[]`:** Spawn đủ `8` vật phẩm trên `map_1` và `4` vật phẩm trên `map_2`, thêm vào `_activePickups`.
2. **[Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs):**
   - Đưa cả nhánh Spine lẫn nhánh fallback `SpriteRenderer` về Sorting Layer `"Characters"` kèm `ySort.orderOffset = -10` để bom khuất tự nhiên phía sau tường đá phía Nam và nổi phía trước tường đá phía Bắc.
3. **[MapJsonAuditorWindow.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/MapJsonAuditorWindow.cs):**
   - Tạo Editor Window `BoomBa/Map/Audit All 267 Maps (Window)` (4 tab lọc, thống kê tổng quan, đề xuất sửa, nút `Test trong BattleScene` & `Xuất báo cáo .md`).
   - Tạo menu `BoomBa/Map/Export 267-Map Audit Report` kiểm tra 7 tiêu chí trên cả 267 `map_*.json` và xuất báo cáo ra [_handoff/MAP_AUDIT_REPORT.md](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/MAP_AUDIT_REPORT.md) (**267 map: 259 sạch, 8 cảnh báo/lỗi đã tự vá runtime, 108 PvP hợp lệ**).

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Y-Sort 2.5D (`map_1061` Sea)** | **PASS** | `mismatch=0`, `Stone_6_1_10` `obsOrder=-400`, North `=-495` (`< -400`), South `=-295` (`> -400`), `Bomb=(Characters, off=-10)`. |
| 2 | **Khóa biên 48 ô (`map_2012`, `map_3001`)** | **PASS** | `map_2012: 48/48`, `map_3001: 48/48` ô chu vi đều là `HardWall`/`Water` có `BoxCollider2D`. |
| 3 | **Pre-spawned `items[]` (`map_1`, `map_2`)** | **PASS** | `map_1: 8/8`, `map_2: 4/4` `PowerUpPickup`. |
| 4 | **`MapJsonAuditorWindow` Export** | **PASS** | Đã xuất [_handoff/MAP_AUDIT_REPORT.md](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/MAP_AUDIT_REPORT.md) đủ 267 map (`clean=259, issues=8, pvp=108`), 0 exception. |
| 5 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [MAPFIX02_sea_1061_ysort_depth.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/MAPFIX02_sea_1061_ysort_depth.png) (sao lưu tại [_handoff/03_done/screenshots/MAPFIX02_sea_1061_ysort_depth.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/MAPFIX02_sea_1061_ysort_depth.png))
- [MAPFIX02_map1_prespawned_items.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/MAPFIX02_map1_prespawned_items.png) (sao lưu tại [_handoff/03_done/screenshots/MAPFIX02_map1_prespawned_items.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/MAPFIX02_map1_prespawned_items.png))
