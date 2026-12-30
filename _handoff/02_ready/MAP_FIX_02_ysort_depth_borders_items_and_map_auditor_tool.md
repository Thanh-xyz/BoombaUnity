# MAP_FIX_02 — Sửa Lỗi Nhân Vật Đứng Đè Lên Tường/Đá (`Screenshot 22-29-00.png`), Vá Biên Map & `items[]` + Tạo Tool Audit 267 Map JSON

> **Mục tiêu:**
> 1. Sửa dứt điểm lỗi chiều sâu 2.5D ở `Screenshot from 2026-12-29 22-29-00.png` (`Trâu Tre` đứng **đè lên trên** khối đá tím/san hô): đưa `Stone`, `Wood`, `Grass`, `Bomb`, `SuddenDeathBlock` về chung Sorting Layer `"Characters"` để `YSortRenderer` sắp xếp đúng trước/sau theo `Y` *(atlas `Stone`/`Wood` đã được `MapThemeAtlasSlicer.cs` căn pivot đáy sẵn nên không cần cắt lại!)*.
> 2. Tự động khóa đủ **48 ô tường viền chu vi** (sửa `map_2012`, `map_3001`, `map_999`, `map_9000`, `map_9998` bị thiếu tường viền) và spawn đúng **`data.items[]`** (sửa `map_1` 8 item & `map_2` 4 item).
> 3. Tạo **Unity Editor Tool kiểm tra 267 map JSON** (`Assets/_Project/Editor/MapJsonAuditorWindow.cs`) có giao diện lọc lỗi + xuất báo cáo `_handoff/MAP_AUDIT_REPORT.md`.
>
> **Số file PNG mới cần copy:** **0**. (Chỉ sửa **2 file runtime C#** + tạo **1 file Editor tool**.)

---

## Nguyên Nhân Gốc Đã Xác Minh

1. **Lỗi `Screenshot 22-29-00.png` (nhân vật đứng trên khối đá):**
   - Trong `ProjectSettings/TagManager.asset`, thứ tự Sorting Layer là: `Ground → Items → Obstacles → Bombs → Characters → VFX → UI`.
   - `Stone`/`Wood` đang nằm ở `"Obstacles"` còn Player/Bot/Monster/Pet nằm ở `"Characters"` → **mọi nhân vật đứng phía sau (phía Bắc) tường đá vẫn luôn vẽ đè lên trước tường đá!**
   - `SuddenDeathBlock` trong `GridManager.cs` đang dùng layer `"Entities"` **không tồn tại** trong `TagManager.asset`!
   - *(Ghi chú: `MapThemeAtlasSlicer.cs:286-297` đã căn sẵn custom bottom-base pivot `Clamp01(27.5 / rect.height)` cho các tile nên không cần sửa slicer hay cắt lại atlas.)*
2. **Lỗi dữ liệu quét toàn bộ 267 `map_*.json`:**
   - **5 map thiếu toàn bộ 48 tường viền chu vi:** `map_999`, `map_2012` (PvP grass!), `map_3001` (PvP gold!), `map_9000`, `map_9998`.
   - **2 map thiếu spawn (`0` spawn):** `map_999`, `map_9998`.
   - **2 map spawn đè chướng ngại/bẫy:** `map_2210` (`p1/p3` trên `Pits`), `map_10001` (`p0` trên `ConveyorLeft`).
   - **2 map không có sàn `obj_item`:** `map_3000`, `map_9998`.
   - **2 map có `items[]` đặt sẵn bị bỏ qua:** `map_1` (8 item), `map_2` (4 item).

---

## Bước 1 — Sửa `Assets/_Project/Scripts/Grid/GridManager.cs`

1. **Sửa Sorting Layer 2.5D (chung `"Characters"` với Player/Bot/Monster/Pet để `YSortRenderer` hoạt động đúng):**
   - Tại `HardWall` (`Stone_{b.imgId}_{x}_{y}`): đổi `"Obstacles"` → **`"Characters"`** (giữ `addYSort: true`).
   - Tại `SoftObstacle` (`Wood_{b.imgId}_{x}_{y}`): đổi `"Obstacles"` → **`"Characters"`** (giữ `addYSort: true`).
   - Tại `Grass` (`Grass_{x}_{y}`): đổi `"Obstacles"` → **`"Characters"`** (giữ `sortingOrder = 600` để nhân vật nấp trong bụi cỏ luôn chìm sau tán lá).
   - Tại `SuddenDeathBlock`: đổi `"Entities"` → **`"Characters"`**.

2. **Tự động khóa đủ 48 ô tường viền chu vi (ngay sau vòng lặp `data.box` trong `LoadMapById`):**
   ```csharp
   // MAP_FIX_02: Guarantee perimeter border colliders on all 48 edge cells
   for (int x = 0; x < width; x++)
   {
       EnsurePerimeterWall(x, 0);
       EnsurePerimeterWall(x, height - 1);
   }
   for (int y = 1; y < height - 1; y++)
   {
       EnsurePerimeterWall(0, y);
       EnsurePerimeterWall(width - 1, y);
   }
   ```
   Với helper:
   ```csharp
   private void EnsurePerimeterWall(int x, int y)
   {
       if (_cells[x, y] == CellType.HardWall || _cells[x, y] == CellType.Water) return;
       if (_obstacleObjects[x, y] != null)
       {
           if (Application.isPlaying) Destroy(_obstacleObjects[x, y]);
           else DestroyImmediate(_obstacleObjects[x, y]);
           _obstacleObjects[x, y] = null;
       }
       _cells[x, y] = CellType.HardWall;
       _obstacleObjects[x, y] = CreateColliderOnly(
           $"AutoBorderWall_{x}_{y}", GridToWorld(new Vector2Int(x, y)), _obstacleContainer);
   }
   ```

3. **Spawn các vật phẩm đặt sẵn `data.items[]` (sửa `map_1` & `map_2`):**
   ```csharp
   if (data.items != null && data.items.Length > 0 && powerUpPrefab != null && powerUpTable != null && powerUpTable.Length > 0)
   {
       for (int i = 0; i < data.items.Length; i++)
       {
           var it = data.items[i];
           if (it == null) continue;
           int ix = it.posX;
           int iy = (height - 1) - it.posY;
           if (ix < 0 || ix >= width || iy < 0 || iy >= height) continue;
           var pData = powerUpTable[Mathf.Abs(it.itemId - 1) % powerUpTable.Length];
           if (pData == null) continue;
           var cell = new Vector2Int(ix, iy);
           var pickup = Instantiate(powerUpPrefab, GridToWorld(cell), Quaternion.identity);
           pickup.Initialize(pData, cell);
           _activePickups.Add(pickup);
       }
   }
   ```

---

## Bước 2 — Sửa `Assets/_Project/Scripts/Bomb/Bomb.cs`

Đưa bom vào chung Sorting Layer `"Characters"` để bom nằm **sau** tường đá phía Nam và **trước** tường đá phía Bắc (tận dụng `YSortRenderer` đã gắn sẵn ở cả nhánh Spine lẫn nhánh fallback `SpriteRenderer`, **không** cần ghi đè `sortingOrder` thủ công trong `Update()`):
- Nhánh Spine (`Initialize`, dòng `63`): đổi `mr.sortingLayerName = "Bombs";` → **`mr.sortingLayerName = "Characters";`**.
- Nhánh `YSortRenderer` của Spine (dòng `71–74`): thêm **`ySort.orderOffset = -10;`**.
- Nhánh fallback `SpriteRenderer` (`Initialize`, dòng `81`): đổi `_sr.sortingLayerName = "Bombs";` → **`_sr.sortingLayerName = "Characters";`**.
- Nhánh `YSortRenderer` của fallback (dòng `83–85`): thêm **`ySort.orderOffset = -10;`**.

---

## Bước 3 — Tạo Tool Audit 267 Map JSON: `Assets/_Project/Editor/MapJsonAuditorWindow.cs`

Tạo Editor Window + Headless Export cho phép rà soát toàn bộ 267 `Assets/BoomBaAssets/Database/map/map_*.json` bất kỳ lúc nào:
1. Menu `BoomBa/Map/Audit All 267 Maps (Window)`:
   - Hiển thị thống kê tổng quan: tổng map, số map sạch, số map có cảnh báo/lỗi, số map PvP hợp lệ.
   - 4 tab lọc: `Tất cả`, `Chỉ map lỗi / cảnh báo`, `PvP sạch`, `Địa hình đặc biệt`.
   - Với mỗi map: hiện `mapId`, `theme`, số ô `obj_item`, số `spawn`, số `monsters`, danh sách tag lỗi & **đề xuất hướng sửa**.
   - Nút **Test trong BattleScene** (gán `GameSessionConfig.SelectedMapId` & `UserManuallyPickedMap = true` hoặc load trực tiếp vào `GridManager`) và nút **Xuất báo cáo `.md`**.
2. Menu `BoomBa/Map/Export 267-Map Audit Report`:
   - Chạy kiểm tra 7 tiêu chí trên cả 267 map đối chiếu với `Assets/_Project/Data/MapThemeCatalog.asset`:
     1. Thiếu tường viền chu vi (`x=0/12` hoặc `y=0/12` không phải `type 5/7`)
     2. Lỗi `player_pos` (`< 2`, OOB, hoặc đứng đè lên `type != 0`)
     3. Spawn bị cô lập (BFS bỏ qua `SoftObstacle`)
     4. Thiếu lớp sàn `obj_item`
     5. Thiếu sprite `(theme, kind, imgId)` trong `MapThemeCatalog.asset`
     6. Trùng tọa độ `box` hoặc `box.type` lạ ngoài `{0,4,5,7,8,9,15,16,17,18,19}`
     7. Có vật phẩm đặt sẵn `items[]`
   - Xuất báo cáo tiếng Việt ra `_handoff/MAP_AUDIT_REPORT.md` và in tổng kết ra Unity Console.

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — Y-Sort 2.5D (`map_1061` Sea):** Nhân vật/Bot ở phía Bắc (`y` lớn hơn) khối `Stone`/`Wood` có `sortingOrder` **nhỏ hơn** khối đó (nằm gọn phía sau); đứng phía Nam (`y` nhỏ hơn) có `sortingOrder` **lớn hơn** (nằm phía trước); cùng ở Sorting Layer `"Characters"`.
2. **Test 2 — Khóa biên 48 ô (`map_2012`, `map_3001`):** `LoadMapById(2012)` và `LoadMapById(3001)` đều có đủ `48/48` ô chu vi là `HardWall` hoặc `Water` có `BoxCollider2D`.
3. **Test 3 — Pre-spawned `items[]` (`map_1`, `map_2`):** `LoadMapById(1)` sinh đủ `8` `PowerUpPickup`, `LoadMapById(2)` sinh đủ `4` `PowerUpPickup`.
4. **Test 4 — `MapJsonAuditorWindow` Export:** Chạy menu `BoomBa/Map/Export 267-Map Audit Report` sinh file `_handoff/MAP_AUDIT_REPORT.md` đầy đủ 267 map, 0 exception.
5. **Test 5 — Unity Console = 0 errors**.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: `map_1061` (`Sea`) cho thấy `Trâu Tre`/Player đứng sau khối đá tím & san hô bị che khuất tự nhiên (hết lỗi đứng đè lên khối đá như `Screenshot 22-29-00.png`).
   - Ảnh 2: `map_2012` (`Grass`) hoặc `map_1` (`Grass` có sẵn vật phẩm `items[]`).
7. Ghi báo cáo vào `_handoff/03_done/MAP_FIX_02_report.md` và cập nhật `00_BOARD.md`.
