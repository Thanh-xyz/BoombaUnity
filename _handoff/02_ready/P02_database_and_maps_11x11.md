# P02 — Giải mã `pack/database/map/` & Nâng cấp `GridManager` tải Map thật (13×13 / 11×11 trong)

## 1. Phạm vi (5–15 phút, gọn sạch trên Unity `6000.0.85f2` URP 2D)
Nâng cấp `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs` (hiện đang sinh ngẫu nhiên cỏ) để **tải bản đồ thật từ 267 file JSON gốc** trong `Assets/BoomBaAssets/Database/map/map_*.json`, hiển thị đúng theme (`Grass`, `Ice`, `Desert`, `Candy`, `Volcano`, `Boat`), đúng vị trí tường cứng/vật cản mềm/băng chuyền/nước/bụi cỏ/chông/hố, spawn Player/Bot đúng `player_pos[]`, và áp dụng màu nền camera theo đúng code gốc.

> **Spec đã kiểm chứng:** `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P02_map_grid_database_spec.md`

---

## 2. Đường dẫn ĐÃ KIỂM CHỨNG trên ổ cứng (TUYỆT ĐỐI KHÔNG BỊA)

### A. Dữ liệu Map JSON (đã có sẵn trong `BoomBa`)
- Thư mục: `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Database/map/` (267 file)
- Các file mẫu test đa theme đã xác minh:
  - Grass: `Assets/BoomBaAssets/Database/map/map_1.json` (`12573 B`, `row:13, col:13`, `player_pos: (5,7),(7,5),(11,1),(1,11)`)
  - Ice: `Assets/BoomBaAssets/Database/map/map_1011.json` (`11866 B`)
  - Desert: `Assets/BoomBaAssets/Database/map/map_1021.json` (`13138 B`)
  - Candy: `Assets/BoomBaAssets/Database/map/map_1031.json` (`12230 B`)
  - Volcano: `Assets/BoomBaAssets/Database/map/map_1041.json` (`12760 B`)
  - Boat: `Assets/BoomBaAssets/Database/map/map_1051.json` (`12622 B`)

### B. Nguồn ảnh Map Theme gốc (chỉ copy `.png`, **KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`**)
Thư mục gốc: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/`
- `grass/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `map1_atlat.png`
- `ice/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `map1_atlat.png`
- `desert/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `Samac_atlat.png`
- `candy/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `candy_atlas.png`
- `volcano/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `macma_atlat.png`
- `boat/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `thuyen_chien_atlat.png`
- `move/`: `move1.png` (sprite băng chuyền nếu dùng)

### C. File `.asset` Sprite & `.prefab` gốc (chỉ ĐỌC để lấy `m_Rect` pixel slicing chính xác, KHÔNG copy vào Unity 6)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/game/map/<theme>/Stone_<imgId>.prefab` & `Wood_<imgId>.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/<theme>/*.asset`
- Ví dụ rect đã xác minh:
  - `grass/Stone_1.prefab` → `map1_atlat_14.asset` (`rect: 327, 6, 55, 64`)
  - `grass/Wood_1.prefab` → `map1_atlat_0.asset` (`rect: 5, 78, 56, 59`)
  - `ice/Stone_1.prefab` → `map1_atlat_6.asset` (`rect: 417, 0, 63, 86`)
  - `ice/Wood_1.prefab` → `map1_atlat_5.asset` (`rect: 297, 0, 55, 63.92`)
  - `candy/Stone_1.prefab` → `candy_atlas_13.asset` (`rect: 118, 3, 55, 75.97`)
  - `candy/Wood_1.prefab` → `candy_atlas_2.asset` (`rect: 3, 81, 55, 66`)
  - `desert/Stone_1.prefab` → `Samac_atlat_7.asset` (`rect: 117, 3, 55, 62`)
  - `desert/Wood_1.prefab` → `Samac_atlat_10.asset` (`rect: 288.08, 3, 67.92, 74`)
  - `volcano/Stone_1.prefab` → `macma_stone_1.asset` (`rect: 3, 60, 55, 68` — texture thực tế nằm trong `macma_atlat.png`, KHÔNG có file `macma_stone.png`)
  - `volcano/Wood_1.prefab` → `macma_atlat_11.asset` (`rect: 523, 76, 56.92, 60`)

### D. Code hiện tại trong `BoomBa` sẽ cập nhật
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs` (mở khóa đặt bom trên ô đi được & chặn tia nổ ở `Water`)
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs` (bổ sung đẩy băng chuyền + dùng spawn từ `GridManager`)
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scenes/BattleScene.unity`

---

## 3. Thông số & Logic gốc bắt buộc tuân thủ (từ APK Mono 2018)

1. **Schema `map_<id>.json` (`MapData.cs:7-29`, `Box.cs:4-15`):**
   - `mapId`, `lastId`, `background`, `row`, `col`, `time` (`<= 0` → `180f`), `box[]` (`id, posX, posY, type, imgId`), `obj_item[]`, `player_pos[]` (`x, y`), `monsters[]`, `items[]` (`id, posX, posY, itemId`).
   - **Cảnh báo đảo tên:** Trong JSON gốc `row = width (X)`, `col = height (Y)` (`MapData.cs:32-36`, `MapCreator.cs:296-297`). Kích thước mặc định `13×13` với viền `0` và `12` là `type=5, imgId=0` (ẩn hình vì viền đã vẽ trên `bgr.png`), vùng chơi bên trong là `1..11` (`11×11`).
2. **Hệ tọa độ:**
   - Gốc `(0,0)` gốc nằm góc trên-trái, Y tăng xuống dưới (`GameInput.cs:31-37`). Khi map sang Unity Y-up, dùng `unityY = (height - 1) - posY` để giữ hình bản đồ đúng chiều như trong game gốc!
   - Giữ `cellSize = 1f` trong `GridManager.cs` (tỷ lệ Unity 6 sạch), scale sprite theo bề rộng `55 px ≈ 1 unit` (`PPU = 55` cho atlas tile gốc để giữ nguyên chiều cao tường/cây 2.5D!).
3. **Bảng mã `box[].type` (`Square.cs:11-35`):**
   - `0` = `Empty`
   - `4` = `SoftObstacle` (`Wood_<imgId>`, phá được)
   - `5` = `HardWall` (`Stone_<imgId>`; nếu `imgId == 0` chỉ chặn collider + logic, **không gắn SpriteRenderer**)
   - `7` = `Water` (chặn đi bộ & chặn tia nổ Radar)
   - `8` = `Grass` (đi xuyên được, tia nổ đi qua)
   - `9` = `Caltrops` (đi xuyên được, tia nổ đi qua)
   - `15` = `Pits` (đi xuyên được, tia nổ đi qua)
   - `16` = `ConveyorLeft`, `17` = `ConveyorRight`, `18` = `ConveyorUp`, `19` = `ConveyorDown` (đi được, tự đẩy theo hướng với tốc độ ~`1.0 unit/s` tương ứng `speedConveyor=10 / 10f`, `Player.cs:54`, `BoomConfig.cs:45-48`)
4. **Màu nền Camera (`Util.cs:82-118`):**
   - `Grass` / `Desert`: `#C1AD73FF`
   - `Ice`: `#E0E9EDFF`
   - `Candy`: `#EEE794FF`
   - `Volcano`: `#F36400FF` *(bản gốc để alpha `00`, ép `FF` cho URP 2D camera)*
   - `Boat`: `#634725FF` *(tương tự ép `FF`)*
   - `Angcovat`: `#60755BFF`, `Sea`: `#5BCAFEFF`, `Gold`/`Gold1`: `#334E59FF`

---

## 4. Danh sách file cần tạo / cập nhật

1. **Copy ảnh sạch** từ `MetaBomb_Exported/.../images/map/{grass,ice,desert,candy,volcano,boat,move}/` → `Assets/BoomBaAssets/MapThemes/<theme>/` (chỉ `.png`).
2. **Tạo Editor tool** `Assets/_Project/Editor/MapThemeAtlasSlicer.cs`: đọc GUID + `m_Rect` từ các file `.prefab` và `.asset` gốc trong `MetaBomb_Exported` để tự cắt Multiple Sprite (`PPU = 55`, `Filter Mode = Bilinear`, `Compression = None`, `Generate Mip Maps = false`) và sinh asset `MapThemeCatalog` (`Assets/_Project/Data/MapThemeCatalog.asset`) ánh xạ `(theme, "Stone"|"Wood", imgId) -> Sprite` + `bgr/bgr_1/bgr_2` + màu camera.
3. **Tạo script runtime:**
   - `Assets/_Project/Scripts/Data/MapJsonData.cs` (class `[Serializable]` khớp 100% schema `map_*.json`).
   - `Assets/_Project/Scripts/Data/MapThemeCatalog.cs` (`ScriptableObject`).
   - `Assets/_Project/Scripts/Grid/MapJsonLoader.cs` (load `map_<id>.json` từ `Assets/BoomBaAssets/Database/map/` hoặc `TextAsset`).
4. **Cập nhật script hiện có:**
   - `GridManager.cs`: mở rộng `CellType` thêm `Water`, `Grass`, `Caltrops`, `Pits`, `ConveyorLeft/Right/Up/Down`; cập nhật `IsWalkable()` (dòng `260`) và `ComputeBlastCells()` để nhận đúng ô đi được (`Empty`, `Grass`, `Caltrops`, `Pits`, `Conveyor*`) và để `Water` chặn cả đi bộ lẫn tia nổ; thêm chế độ `useJsonMap = true`, `mapId = 1`, `LoadMapById(int id)` hỗ trợ fallback về procedural nếu thiếu file. Đọc `row`/`col` (lưu ý `width = data.row`, `height = data.col`), spawn `bgr/bgr_1/bgr_2`, bỏ visual khi `imgId == 0`, trả `GetSpawnCells()` từ `player_pos[]`, và hỗ trợ `GetConveyorDirection(Vector2Int cell)`.
   - `BombManager.cs`:
     - Trong `TryPlaceBomb` (dòng `48`): thay `grid.GetCellType(cell) != CellType.Empty` bằng kiểm tra `!grid.IsWalkable(cell, ignoreBombs: true)` để cho phép đặt bom trên `Empty`, `Grass`, `Caltrops`, `Pits`, `Conveyor*`.
     - Trong `SpawnCrossExplosion` (dòng `95`): dừng nhánh tia nổ khi gặp `CellType.HardWall` **hoặc `CellType.Water`**.
   - `PlayerController.cs`: thay hardcode `new Vector2Int(1, 1)` (dòng `70`) bằng `GridManager.Instance.GetSpawnCell(0)` và cộng vector đẩy băng chuyền trong `FixedUpdate`.
   - `BattleScene.unity`: cấu hình `GridManager` dùng `mapId = 1` + `MapThemeCatalog` + căn chỉnh Camera Orthographic vừa trọn sân `13×13` (gồm lề `bgr_1`/`bgr_2`).

> **Lưu ý Unity 6 URP 2D & Phạm vi:** Chỉ dùng material mặc định của `SpriteRenderer` (`Sprite-Unlit-Default` / `Sprites/Default`), kiểm tra không bị màu hồng (pink shader). `PlayerController.cs` đang dùng `Input.GetAxisRaw` (dòng `105-106`) — giữ nguyên để không phá input hiện tại. Ưu tiên slicer hoàn chỉnh cho **3 theme test chính** (`grass`, `ice`, `candy` — tái sử dụng logic cho `desert`, `volcano`, `boat`), map `volcano/macma_stone_1.asset` trỏ về `macma_atlat.png`.

---

## 5. Tiêu chí nghiệm thu (Acceptance Criteria)
1. `Unity Console = 0 errors` sau `refresh_unity`.
2. Play Mode mở `map_1` (Grass) hiển thị đúng nền `bgr.png`, tường đá/bụi gỗ thật từ `map1_atlat.png`, Player spawn đúng theo `player_pos[0]` (không bị kẹt trong tường).
3. Đổi `mapId` sang `1011` (Ice) và `1031` (Candy) tải đúng theme, đúng màu nền camera, đúng bố cục ô từ JSON.
4. Viền `type=5, imgId=0` chặn di chuyển nhưng không hiện sprite thừa; `Water (7)` chặn đi bộ và chặn tia nổ; `Conveyor (16..19)` đẩy nhân vật đúng hướng (nếu map test có băng chuyền).
5. Không có file `.meta`, `.prefab`, `.mat`, hoặc `.cs` cũ nào bị copy từ `MetaBomb_Exported` vào `Assets/`.

---

## 6. Bàn giao bắt buộc
- Lưu báo cáo ngắn gọn vào `/home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/P02_report.md` (liệt kê file đã tạo/sửa, danh sách `mapId` đã test trong Play Mode, xác nhận `Console = 0 errors`).
- Cập nhật dòng `P02` thành `DONE` trong `/home/thanh/Documents/1.Projects/BoomBa/_handoff/00_BOARD.md`.
- Nếu gặp lỗi chặn, ghi vào `/home/thanh/Documents/1.Projects/BoomBa/_handoff/04_feedback/P02_blocker.md` và đặt trạng thái `BLOCKED`.
