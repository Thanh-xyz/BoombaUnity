# BATTLE_02 — Khai Thác Trọn Bộ 267 Bản Đồ Gốc & Cơ Chế Địa Hình Đặc Biệt

> **Loại gói:** Battle & Map Vertical Slice #2 (**Logic + Visual Địa Hình + Bộ Duyệt 267 Map + Play Mode Test chung 1 gói**).  
> **Mục tiêu:** Mở khóa toàn bộ **267 bản đồ gốc `map_*.json`** (10 chủ đề) trong `Assets/BoomBaAssets/Database/map/`, **hiển thị trực quan toàn bộ bẫy/địa hình đặc biệt** (`Grass type=8`, `Caltrops type=9`, `Pits type=15`, `Conveyor type=16..19`), cho **băng chuyền đẩy cả bom**, và thêm **ma sát trượt nhẹ trên bản đồ Băng (`ice`)**.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/BATTLE_02_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

- Kho **267 bản đồ `13×13`** đã có sẵn trong `Assets/BoomBaAssets/Database/map/`:
  - `grass` (**40 map**), `candy` (**38 map**), `volcano` (**38 map**), `desert` (**37 map**), `ice` (**34 map**), `boat` (**31 map**), `sea` (**21 map**), `angcovat` (**18 map**), `gold1` (**8 map**), `gold` (**2 map**).
  - Các map có địa hình đặc biệt đã xác minh:
    - `map_10001.json` (có đủ `Caltrops type=9`, `Pits type=15`, `Conveyor type=16..19`).
    - `map_9000.json` (có `Grass type=8`).
    - `map_1002.json` (có `Water type=7`).
- Sprite địa hình sẵn có:
  - `Assets/BoomBaAssets/UI_Original/map/trap.png` (dùng cho `Caltrops` / chông).
  - `GridManager.softBushSprite1` (tô xanh `#6CE366` bán trong suốt cho `Grass`).
  - `GridManager.hardWallSprite` hoặc `mask_round.png` (tô tối `#1E1A24` cho `Pits` / hố sâu).

---

## Phần A — Danh Mục 267 Bản Đồ Gốc (`Assets/_Project/Scripts/Data/MapArchiveCatalog.cs`)

Tạo mới **`MapArchiveCatalog.cs`** (static helper, tự load 1 lần từ `Assets/BoomBaAssets/Database/map/`):
- Struct/Class `MapArchiveEntry { public int mapId; public string theme; public bool hasSpecialTerrain; }`.
- 10 Theme chuẩn (theo thứ tự cố định):
  `grass`, `ice`, `desert`, `candy`, `volcano`, `boat`, `sea`, `angcovat`, `gold1`, `gold`.
- `EnsureLoaded()` quét toàn bộ file `map_*.json` trong `Path.Combine(Application.dataPath, "BoomBaAssets", "Database", "map")`, đọc nhanh `background` (dùng regex hoặc `JsonUtility` nhẹ) và phát hiện `hasSpecialTerrain` khi chứa `"type":8` / `"type":9` / `"type":15` / `"type":16..19` (kể cả có khoảng trắng).
- API public:
  - `public static int TotalMapCount { get; }` (phải bằng **`267`**)
  - `public static IReadOnlyList<string> ThemeOrder` (10 theme)
  - `public static string GetThemeDisplayName(string theme)` (VD: `"Rừng Cỏ"`, `"Băng Giá"`, `"Sa Mạc"`, `"Xứ Kẹo"`, `"Núi Lửa"`, `"Chiến Thuyền"`, `"Đại Dương"`, `"Đền Cổ"`, `"Sân Vàng 1"`, `"Kho Báu"`)
  - `public static IReadOnlyList<MapArchiveEntry> GetMapsByTheme(string theme)`
  - `public static MapArchiveEntry GetEntryById(int mapId)`
  - `public static int GetRandomMapInTheme(string theme)`
  - `public static IReadOnlyList<MapArchiveEntry> GetSpecialTerrainMaps()`

---

## Phần B — Trực Quan Hóa & Cơ Chế Địa Hình Đặc Biệt

### B1. Hiển thị rõ `Grass`, `Caltrops`, `Pits` trong `GridManager.cs`
Trong [GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs#L134-L188):
- Thêm field `public Sprite caltropsSprite;` và `public Sprite pitSprite;` (nếu chưa gán trong Inspector thì fallback dùng `softBushSprite1`/`hardWallSprite` tô màu, hoặc tải `Assets/BoomBaAssets/UI_Original/map/trap.png` **bên trong `#if UNITY_EDITOR`** qua `AssetDatabase.LoadAssetAtPath<Sprite>(...)` để không lỗi build Player).
- Trong vòng lặp `data.box`:
  - **`case CellType.Grass:` (`type=8`)**: spawn tile trên layer `"Obstacles"` (sortingOrder cao hơn nhân vật một chút hoặc alpha `0.78f` + màu `#6CE366`, **không collider**) để tạo bụi cỏ ẩn mình thật sự.
  - **`case CellType.Caltrops:` (`type=9`)**: spawn tile trên layer `"Ground"` (`sortingOrder = 3`, **không collider**) dùng `caltropsSprite` (`trap.png`), tô nhẹ màu thép đỏ để nhìn rõ chông gây sát thương.
  - **`case CellType.Pits:` (`type=15`)**: spawn tile trên layer `"Ground"` (`sortingOrder = 2`, **không collider**) tô tối `#1E1A24` (scale `0.90f`) để nhìn rõ hố bẫy giữ chân `0.8s`.

### B2. Băng Chuyền (`type=16..19`) Đẩy Cả Bom (`Bomb.cs`)
Trong [Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs#L100-L140):
- Thêm `private float _conveyorCooldown;`, `private float _currentSlideSpeed = SlideSpeed;`, và `private bool _isConveyorSlide;`.
- Trong `Update()`, khi `!_exploded && !_isSliding && !_isThrowing && GridManager.Instance != null`:
  - Đọc `Vector2 conv = GridManager.Instance.GetConveyorDirection(_cell);`.
  - Nếu `conv.sqrMagnitude > 0.1f`, giảm `_conveyorCooldown -= Time.deltaTime`; khi `<= 0f`, tính `Vector2Int pushDir = new Vector2Int(Mathf.RoundToInt(conv.x), Mathf.RoundToInt(conv.y))`.
  - Nếu ô `_cell + pushDir` walkable (`IsWalkable(nextCell, ignoreBombs: false)`) và không bị đơn vị/quái chắn (`!IsOccupiedByUnitOrMonster(grid, nextCell)`), đặt `_isSliding = true`, `_isConveyorSlide = true`, `_slideDir = pushDir`, `_currentSlideSpeed = 2.6f` và `_conveyorCooldown = 0.55f`.
- Trong khối `_isSliding` hiện có: dùng `_currentSlideSpeed` thay cho `const SlideSpeed`, và khi tới đích ô `nextCell`, nếu `_isConveyorSlide` thì gán `_isSliding = false; _isConveyorSlide = false;` (để băng chuyền **nhích đúng 1 ô ở tốc độ `2.6f`**, không phóng bom xuyên bản đồ ở `12f`). Hàm `PushInDirection` (đá bom) đặt lại `_currentSlideSpeed = SlideSpeed; _isConveyorSlide = false;`.

### B3. Ma Sát Trượt Nhẹ Trên Bản Đồ Băng (`PlayerController.cs`)
Trong [PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs#L255-L397) (`FixedUpdate`):
- Kiểm tra `bool isIceMap = grid != null && string.Equals(grid.CurrentBackground, "ice", System.StringComparison.OrdinalIgnoreCase);`.
- **Quan trọng — xử lý cả nhánh early-return ở L328–L333** (`if (_rawInput.sqrMagnitude < 0.001f)`):
  - Nếu `isIceMap`: **không** gán cứng `_rb.linearVelocity = conveyorVel;`, mà làm mượt bằng `Vector2.MoveTowards(_rb.linearVelocity, conveyorVel, 7.5f * Time.fixedDeltaTime)` (nhả phím sẽ trượt giảm tốc dần thay vì dừng khựng trong 1 physics step).
  - Nếu `!isIceMap`: giữ nguyên `_rb.linearVelocity = conveyorVel;`.
- Ở cuối `FixedUpdate` (khi có input): nếu `isIceMap`, gán `_rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, desiredVel + conveyorVel, 18f * Time.fixedDeltaTime)`; ngược lại giữ nguyên `_rb.linearVelocity = desiredVel + conveyorVel;`. (Không phá cơ chế bo góc `cornerSlideThreshold`.)

---

## Phần C — Bộ Duyệt 267 Map Trong Phòng Chờ (`RoomTeamPanelController.cs`)

Trong [RoomTeamPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/RoomTeamPanelController.cs):
- Nâng cấp hàm `CycleMap(int delta)` và hiển thị `mapNameText`:
  - Sử dụng `MapArchiveCatalog.GetMapsByTheme(...)` / `FeaturedMaps` để:
    - Bấm `< / >` duyệt nhanh danh sách map đại diện **10 Theme + các map đặc biệt (`map_10001`, `map_9000`)**.
    - Thêm hàm **`public void SelectRandomMapInTheme()`** (chọn ngẫu nhiên 1 trong 267 bản đồ thuộc theme đang chọn, cập nhật `GameSessionConfig.SelectedMapId` và hiển thị `"Map #{id} — {ThemeName}"` + tag `"[Đặc biệt]"` nếu `entry.hasSpecialTerrain`).
- *(Không bắt buộc sửa bố cục YAML hiện có của `RoomTeamPanel`; có thể thêm 1 nút nhỏ gọn `"Ngẫu nhiên"` ngay cạnh thanh bản đồ trong Editor Builder hoặc `BattlePolishBuilder` nếu muốn.)*

---

## Phần D — Kiểm Thử Tự Động Play Mode (`BattleScene.unity`) & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/BATTLE_02_report.md`:
1. **Test 1 — Chỉ Mục 267 Map (`MapArchiveCatalog`):** Gọi `MapArchiveCatalog.EnsureLoaded()` → xác nhận `TotalMapCount == 267`, `ThemeOrder.Count == 10`, `GetMapsByTheme("grass").Count == 40`, `GetMapsByTheme("ice").Count == 34`, và `GetSpecialTerrainMaps()` chứa `map_10001` & `map_9000`.
2. **Test 2 — Hiển Thị Địa Hình Đặc Biệt (`map_10001`):** Gọi `GridManager.Instance.LoadMapById(10001)` → xác nhận có các GameObject tile sinh ra cho `Caltrops` (`type=9`), `Pits` (`type=15`), và `Conveyor` (`type=16..19`) trong `GroundTiles` (không còn bẫy vô hình).
3. **Test 3 — Hiển Thị Bụi Cỏ (`map_9000`):** Gọi `GridManager.Instance.LoadMapById(9000)` → xác nhận có ít nhất 1 ô `CellType.Grass` kèm GameObject bụi cỏ bán trong suốt.
4. **Test 4 — Băng Chuyền Đẩy Bom:** Đặt 1 quả bom lên ô `ConveyorRight`/`ConveyorLeft`/`ConveyorUp`/`ConveyorDown` trên `map_10001` (ô kế tiếp trống) → chờ `~0.7s`, xác nhận `bomb.Cell` dịch chuyển đúng theo hướng băng chuyền và `GridManager.HasBombAt(newCell) == true`.
5. **Test 5 — Ma Sát Trượt Map Băng (`ice`):** Load `map_11` (`"background":"Ice"`), xác nhận `string.Equals(GridManager.Instance.CurrentBackground, "ice", System.StringComparison.OrdinalIgnoreCase)` là `true` và khi nhả phím di chuyển từ vận tốc cao, `_rb.linearVelocity` giảm dần mượt mà (không về `0` ngay trong 1 physics step).

Chụp **2 ảnh xác minh**:
- `BATTLE02_map_10001_terrains.png` (bản đồ `map_10001` thấy rõ băng chuyền, chông, hố)
- `BATTLE02_map_ice_theme.png` (bản đồ `ice` `map_11`)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 2 ảnh đã chụp, viết báo cáo `_handoff/03_done/BATTLE_02_report.md`.
