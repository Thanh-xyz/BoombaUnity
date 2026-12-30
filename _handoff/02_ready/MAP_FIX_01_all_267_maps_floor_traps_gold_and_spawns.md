# MAP_FIX_01 — Sửa Toàn Bộ Lỗi Hiển Thị & Dữ Liệu Trên 267 Map Gốc (Sàn `obj_item`, Bẫy `Pit/nail/Move`, Theme `gold`, Spawn An Toàn & Lọc Map PvP)

> **Mục tiêu:** Sửa dứt điểm toàn bộ 5 lỗi hệ thống được phát hiện khi audit toàn bộ **267 file `map_*.json`** (bao gồm lỗi trực tiếp trên map Sa Mạc `map_2211.json` ở `Screenshot from 2026-12-29 17-49-38.png`).
>
> **Số file PNG mới cần copy:** **0** (mọi sprite gốc `Pit.png`, `nail.png`, `move1.png`, và 9 atlas `MapThemes/*` đã có sẵn trong `Assets/BoomBaAssets/`).
>
> **Phạm vi sửa đổi:** Đúng **5 file C#** + chạy menu item `BoomBa/Map/Slice Map Themes & Build Catalog` để cập nhật `MapThemeCatalog.asset`.

---

## Tóm Tắt 5 Lỗi Hệ Thống Đã Xác Minh

1. **Mất toàn bộ lớp sàn `obj_item` (32,758 ô trên 265/267 map):** `MapJsonData.obj_item` khai báo nhầm `MapBoxJson[]` (`int posX/posY`), không parse được tọa độ `float` (`0.55..6.05`, `-6.05..-0.55`), đồng thời `MapThemeAtlasSlicer.cs` chưa cắt 84 sprite `Background_*` và `GridManager.cs` chưa render lớp sàn.
2. **Hố `Pits` (`type=15`, 96 ô / 19 map) hiện thành ô vuông đen đặc:** `GridManager.cs` lấy nhầm `Stone_1` tô màu `#1E1A24` thay vì sprite gốc `Assets/BoomBaAssets/UI_Original/map/Pit.png` (`55×55`).
3. **Chông `Caltrops` (`type=9`, 114 ô / 20 map) & Băng chuyền (`type=16..19`, 297 ô / 14 map) sai sprite gốc:** `Caltrops` đang load `trap.png` qua `#if UNITY_EDITOR` và tô đỏ thay vì `nail.png` (`55×55`); băng chuyền đang import `Assets/BoomBaAssets/MapThemes/move/move1.png` (`275×165`, spritesheet 5×3 mũi tên hướng phải) dạng `Single` thay vì cắt 1 frame `55×55` (`Rect(0, 110, 55, 55)`). *(Lưu ý: `UI_Original/map/Move.png` là ô xám trơn không có mũi tên nên không dùng.)* Các PNG trong `UI_Original/map/` (`Pit.png`, `nail.png`) đang để `PPU=100` thay vì `55`.
4. **Lỗi xóa sạch atlas `gold1` & rỗng tile `gold`:** Trong `MapThemeAtlasSlicer.cs`, vòng lặp cho `"gold"` gọi `ExtractThemeRects("gold", ...)` trả về rỗng (vì `MetaBomb_Exported` không có thư mục `prefabs/game/map/gold`), rồi gọi `SliceMultipleAtlas(".../gold1/san_vang_atlat.png", emptyList, 55f)` làm **xóa trắng toàn bộ sprite của `gold1/san_vang_atlat.png` về 0 sprite**, khiến cả `gold1` lẫn `gold` mất hết Stone/Wood/Background.
5. **Lỗi Spawn & lọc Map PvP:** 4 map lỗi spawn (`map_999` & `map_9998` có `0` spawn; `map_2210` có `p1(3,9)`/`p3(9,3)` đặt đè lên `Pits`; `map_10001` có `p0(6,6)` đặt đè lên `ConveyorLeft`). Ngoài ra `MapArchiveCatalog.GetRandomMapInTheme` chưa loại trừ các map test/lỗi `{999, 9000, 9998, 9999, 10000, 10001}` và chưa ưu tiên map PvP sạch (`monsters == 0`, có `player_pos`).

---

## Bước 1 — Sửa `Assets/_Project/Scripts/Data/MapJsonData.cs`

Thêm class `MapObjItemJson` dùng `float posX`, `float posY` và đổi kiểu field `obj_item` trong `MapJsonData`:

```csharp
[Serializable]
public class MapObjItemJson
{
    public float posX;
    public float posY;
    public int imgId;
}
```

Trong `MapJsonData`:
```csharp
public MapObjItemJson[] obj_item;
```
*(Thay thế dòng `public MapBoxJson[] obj_item;` hiện tại.)*

---

## Bước 2 — Sửa `Assets/_Project/Scripts/Data/MapThemeCatalog.cs`

Thêm 2 field `pitSprite` và `caltropsSprite` ngay cạnh `public Sprite conveyorSprite;`:

```csharp
public Sprite conveyorSprite;
public Sprite pitSprite;
public Sprite caltropsSprite;
```

Giữ nguyên `GetTile(string kind, int imgId)` (đã hỗ trợ mọi `kind`, bao gồm `"Stone"`, `"Wood"`, `"Background"`).

---

## Bước 3 — Sửa `Assets/_Project/Editor/MapThemeAtlasSlicer.cs`

Thực hiện chính xác 4 chỉnh sửa sau trong `MapThemeAtlasSlicer.cs`:

1. **Cắt thêm toàn bộ 84 sprite `Background_*`** trong `ExtractThemeRects`:
   - Đổi regex:
     ```csharp
     var nameRegex = new Regex(@"^(Stone|Wood)_(\d+)\.prefab$");
     ```
     thành:
     ```csharp
     var nameRegex = new Regex(@"^(Stone|Wood|Background)_(\d+)\.prefab$");
     ```
   - Phân bổ chuẩn gốc: `grass` (28), `ice` (15), `desert` (2), `candy` (2), `volcano` (18), `boat` (9), `sea` (2), `angcovat` (4), `gold1` (4).

2. **Sửa lỗi xóa trắng atlas `gold1` khi xử lý theme `gold`:**
   - Khi `theme == "gold"`:
     - Đọc danh sách prefab rects từ `"gold1"` thay vì `"gold"`:
       ```csharp
       string prefabTheme = string.Equals(theme, "gold", StringComparison.OrdinalIgnoreCase) ? "gold1" : theme;
       var parsedRects = ExtractThemeRects(prefabTheme, guidToAssetPath);
       ```
     - **KHÔNG** gọi `SliceMultipleAtlas` lần thứ hai cho `gold` (vì `gold1` đã cắt xong `gold1/san_vang_atlat.png` ở vòng trước):
       ```csharp
       if (!string.Equals(theme, "gold", StringComparison.OrdinalIgnoreCase))
       {
           SliceMultipleAtlas(atlasPath, parsedRects, TilePPU);
           totalSlices += parsedRects.Count;
       }
       ```
     - Sau đó vẫn nạp lại `AssetDatabase.LoadAllAssetsAtPath(atlasPath)` để `gold` dùng lại toàn bộ sub-assets `Stone_*`, `Wood_*`, `Background_*` của `gold1/san_vang_atlat.png`.

3. **Gán đúng 3 sprite địa hình đặc biệt ở `PPU = 55f`:**
   Thay khối `// Configure conveyor sprite` bằng:
   ```csharp
   const string movePath = "Assets/BoomBaAssets/MapThemes/move/move1.png";
   const string pitPath = "Assets/BoomBaAssets/UI_Original/map/Pit.png";
   const string caltropsPath = "Assets/BoomBaAssets/UI_Original/map/nail.png";

   // move1.png is a 275x165 spritesheet (5x3 grid of 55x55 right-pointing chevron tiles)
   // Slice top-left frame 0 so GetConveyorAngle(ConveyorRight == 0f) matches chevron direction
   var moveRects = new List<ParsedRect>
   {
       new ParsedRect { kind = "Move", imgId = 0, rect = new Rect(0f, 110f, 55f, 55f) }
   };
   SliceMultipleAtlas(movePath, moveRects, TilePPU);
   Sprite conveyorFrame0 = null;
   foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(movePath))
   {
       if (obj is Sprite sp && sp.name == "Move_0")
       {
           conveyorFrame0 = sp;
           break;
       }
   }

   ConfigureSingleSprite(pitPath, TilePPU);
   ConfigureSingleSprite(caltropsPath, TilePPU);

   catalog.conveyorSprite = conveyorFrame0;
   catalog.pitSprite = AssetDatabase.LoadAssetAtPath<Sprite>(pitPath);
   catalog.caltropsSprite = AssetDatabase.LoadAssetAtPath<Sprite>(caltropsPath);
   ```

4. **Giữ nguyên `cam.orthographicSize` hiện có của `BattleScene.unity`:**
   - Trong `ConfigureBattleScene(MapThemeCatalog catalog)`, **xóa** dòng `cam.orthographicSize = 6.55f;` (giữ nguyên `6.15f` từ `HOTFIX_02` và cập nhật log tương ứng).

---

## Bước 4 — Sửa `Assets/_Project/Scripts/Grid/GridManager.cs`

Thực hiện chính xác 5 chỉnh sửa trong `LoadMapById`:

1. **Render lớp sàn `data.obj_item` ngay sau `SpawnThemeBackdrop(theme)` và trước vòng lặp `data.box`:**
   ```csharp
   if (data.obj_item != null && theme != null)
   {
       for (int i = 0; i < data.obj_item.Length; i++)
       {
           MapObjItemJson o = data.obj_item[i];
           if (o == null) continue;
           int gx = Mathf.RoundToInt(o.posX / 0.55f);
           int gy = (height - 1) - Mathf.RoundToInt(-o.posY / 0.55f);
           if (gx < 0 || gx >= width || gy < 0 || gy >= height) continue;
           Sprite floorSp = theme.GetTile("Background", o.imgId);
           if (floorSp != null)
           {
               CreateTileObject(
                   $"Floor_{o.imgId}_{gx}_{gy}", floorSp, GridToWorld(new Vector2Int(gx, gy)),
                   "Ground", -5, _groundContainer, addCollider: false, addYSort: false);
           }
       }
   }
   ```

2. **Sửa `CellType.Pits` (`type=15`):**
   - Dùng `pitSprite` thật (`Pit.png`), `Color.white`, `localScale = Vector3.one`:
   ```csharp
   else if (cellType == CellType.Pits)
   {
       Sprite pSp = (themeCatalog != null && themeCatalog.pitSprite != null)
           ? themeCatalog.pitSprite
           : (pitSprite != null ? pitSprite : GetOrCreateFallbackSquareSprite());
       var pitGo = CreateTileObject(
           $"Pits_{x}_{y}", pSp, worldPos, "Ground", 2, _groundContainer,
           addCollider: false, addYSort: false);
       pitGo.transform.localScale = Vector3.one;
       var sr = pitGo.GetComponent<SpriteRenderer>();
       if (sr != null) sr.color = Color.white;
   }
   ```

3. **Sửa `CellType.Caltrops` (`type=9`):**
   - Dùng `caltropsSprite` thật (`nail.png`), `Color.white`, `localScale = Vector3.one`, bỏ `#if UNITY_EDITOR` load `trap.png` và bỏ tint đỏ:
   ```csharp
   else if (cellType == CellType.Caltrops)
   {
       Sprite cSp = (themeCatalog != null && themeCatalog.caltropsSprite != null)
           ? themeCatalog.caltropsSprite
           : (caltropsSprite != null ? caltropsSprite : GetOrCreateFallbackSquareSprite());
       var caltGo = CreateTileObject(
           $"Caltrops_{x}_{y}", cSp, worldPos, "Ground", 3, _groundContainer,
           addCollider: false, addYSort: false);
       caltGo.transform.localScale = Vector3.one;
       var sr = caltGo.GetComponent<SpriteRenderer>();
       if (sr != null) sr.color = Color.white;
   }
   ```

4. **Sửa `CellType.Water` (`type=7`):**
   - Nếu `data.obj_item != null && data.obj_item.Length > 0` (đã có artwork nước từ lớp sàn `obj_item` bên dưới): dùng `CreateColliderOnly($"Water_{x}_{y}", worldPos, _obstacleContainer)` đúng chuẩn gốc `GameScene.cs`.
   - Nếu không có `obj_item` (ví dụ `map_3000.json`): vẽ ô nước trong mờ `new Color(0.12f, 0.50f, 0.85f, 0.45f)` kèm collider.
   ```csharp
   else if (cellType == CellType.Water)
   {
       bool hasFloorArt = data.obj_item != null && data.obj_item.Length > 0;
       if (hasFloorArt)
       {
           _obstacleObjects[x, y] = CreateColliderOnly($"Water_{x}_{y}", worldPos, _obstacleContainer);
       }
       else
       {
           var waterGo = CreateTileObject(
               $"Water_{x}_{y}", GetOrCreateFallbackSquareSprite(), worldPos, "Ground", 1, _groundContainer,
               addCollider: true, addYSort: false);
           var sr = waterGo.GetComponent<SpriteRenderer>();
           if (sr != null) sr.color = new Color(0.12f, 0.50f, 0.85f, 0.45f);
           _obstacleObjects[x, y] = waterGo;
       }
   }
   ```

5. **Kiểm tra & sửa Spawn an toàn (Safe Spawn Validation):**
   - Thêm helper `FindNearestSafeSpawnCell(Vector2Int start, HashSet<Vector2Int> used)` duyệt BFS trong vùng `[1..width-2, 1..height-2]` để tìm ô gần nhất có `_cells[x, y] == CellType.Empty` và `!used.Contains(cell)` (fallback trả về `start` nếu không tìm thấy).
   - Khi parse `data.player_pos`, đưa mỗi ô `(sx, sy)` qua `FindNearestSafeSpawnCell` và đánh dấu vào `used` trước khi thêm vào `_spawnCells`.
   - Sau vòng lặp, nếu `_spawnCells.Count < 2` (khắc phục `map_999`, `map_9998`), bù các góc dự phòng `(1, 1)`, `(width - 2, height - 2)`, `(1, height - 2)`, `(width - 2, 1)` qua `FindNearestSafeSpawnCell` cho tới khi đủ tối thiểu `2` spawn hợp lệ.

---

## Bước 5 — Sửa `Assets/_Project/Scripts/Data/MapArchiveCatalog.cs`

1. Thêm `public bool isPvpEligible;` vào `MapArchiveEntry`.
2. Thêm tập map test/lỗi bị loại trừ và 2 regex:
   ```csharp
   private static readonly HashSet<int> ExcludedTestMapIds = new HashSet<int> { 999, 9000, 9998, 9999, 10000, 10001 };
   private static readonly Regex RxMonsters = new Regex(@"""monsters""\s*:\s*\[\s*\{", RegexOptions.Compiled);
   private static readonly Regex RxPlayerPos = new Regex(@"""player_pos""\s*:\s*\[\s*\{", RegexOptions.Compiled);
   ```
3. Trong `EnsureLoaded()`:
   - Tính `bool isExcluded = ExcludedTestMapIds.Contains(mapId);`
   - Tính `bool isPvpEligible = !isExcluded && !RxMonsters.IsMatch(raw) && RxPlayerPos.IsMatch(raw);`
   - Gán `isPvpEligible = isPvpEligible` trên `MapArchiveEntry`.
   - Vẫn lưu `_byId[mapId] = entry;` và `_allMaps.Add(entry);`, nhưng **chỉ** thêm vào `_byTheme[theme]` khi `!isExcluded`.
4. Thêm hàm `GetRandomPvpMapInTheme(string theme)`:
   - Lọc các entry trong `_byTheme[theme]` có `isPvpEligible == true` → random nếu có.
   - Nếu theme không có map `isPvpEligible` (ví dụ `sea` hiện chỉ có map PvE): random từ các entry không nằm trong `ExcludedTestMapIds` của theme đó.
   - Fallback cuối cùng trả về `1` (không bao giờ trả `{999, 9000, 9998, 9999, 10000, 10001}`).
5. Đổi `GetRandomMapInTheme(string theme)` gọi lại `return GetRandomPvpMapInTheme(theme);`.

---

## Bước 6 — Thực Thi Editor Builder & Save Assets

Trên Unity MCP:
1. Chạy `execute_menu_item`: `BoomBa/Map/Slice Map Themes & Build Catalog`.
2. Xác nhận `Assets/_Project/Data/MapThemeCatalog.asset` và `Assets/_Project/Scenes/BattleScene.unity` đã được lưu sạch (`AssetDatabase.SaveAssets`).

---

## Bước 7 — Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — `MapThemeCatalog` đầy đủ 10/10 theme:** Kiểm tra tất cả 10 theme (`grass, ice, desert, candy, volcano, boat, sea, angcovat, gold1, gold`) đều có `Stone > 0`, `Wood > 0`, `Background > 0`; `pitSprite` (`Pit.png`), `caltropsSprite` (`nail.png`), `conveyorSprite` (`move1.png` → `Move_0`, `55×55`) đều khác `null` và có `pixelsPerUnit == 55`.
2. **Test 2 — `map_2211` (Desert, map trong ảnh lỗi):** `LoadMapById(2211)` tạo đúng `121` GameObject `Floor_*`, `4` ô `Pits_*` dùng `Pit.png` (`Color.white`, `scale=1`), `6` ô `Caltrops_*` dùng `nail.png` (`Color.white`, `scale=1`), không còn bất kỳ ô vuông đen đặc `#1E1A24` nào.
3. **Test 3 — Safe Spawn (`map_2210`, `map_999`, `map_9998`):** `LoadMapById` trả về `>= 2` spawn cells và mọi spawn cell đều có `GetCellType(cell) == CellType.Empty` (không nằm trên `Pits`, `Caltrops`, `Conveyor`, `Water` hay tường).
4. **Test 4 — Theme `gold` / `gold1` (`map_2700` & `map_3000`):** Xác nhận `catalog.GetTheme("gold")` có `Stone > 0`, `Wood > 0`, `Background > 0` lấy từ `gold1/san_vang_atlat.png`; `LoadMapById(2700)` (`gold1`) tạo đầy đủ `121` `Floor_*` + `Stone_*` + `Wood_*` (không `null` / mất atlas); và `LoadMapById(3000)` (`gold`, toàn bộ `type=5` có `imgId=0` và `obj_item=[]`) hiển thị đúng nền `bgr.png` + ô `Water` trong mờ.
5. **Test 5 — `MapArchiveCatalog.GetRandomMapInTheme` (10 theme × 5 lần = 50 lần):** Không bao giờ trả về ID trong `{999, 9000, 9998, 9999, 10000, 10001}` và các theme có map PvP sạch đều trả map `isPvpEligible == true`.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: `map_2211` (Sa Mạc có sàn cát họa tiết, hố lưới kim loại `Pit.png`, chông `nail.png`).
   - Ảnh 2: `map_2700` (`Gold1`, dùng chung atlas `san_vang_atlat.png` với `gold`, có đầy đủ `Floor_*`, `Stone_*`, `Wood_*`).
7. **Unity Console = 0 errors**, ghi báo cáo chi tiết vào `_handoff/03_done/MAP_FIX_01_report.md` và cập nhật `00_BOARD.md`.
