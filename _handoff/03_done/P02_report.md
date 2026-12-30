# Báo cáo hoàn thành P02 — Giải mã `pack/database/map/` & `GridManager` tải Map thật 13×13 (11×11 trong)

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D)
- **Trạng thái Unity Console:** **0 errors**

## 1. File đã tạo & cập nhật
### Asset copy sạch (chỉ `.png`, không copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)
- `Assets/BoomBaAssets/MapThemes/{grass,ice,desert,candy,volcano,boat,move}/*.png` (25 file PNG gốc).

### Script & Asset mới tạo
- `Assets/_Project/Scripts/Data/MapJsonData.cs` — Schema `[Serializable]` khớp `map_*.json`.
- `Assets/_Project/Scripts/Data/MapThemeCatalog.cs` — `ScriptableObject` ánh xạ `(theme, Stone/Wood, imgId) -> Sprite`, `bgr/bgr_1/bgr_2`, `conveyorSprite`, và bảng màu nền Camera gốc (`Util.cs:82-118`, ép alpha `FF` cho URP 2D).
- `Assets/_Project/Scripts/Grid/MapJsonLoader.cs` — Tải `map_<id>.json` từ `Assets/BoomBaAssets/Database/map/` (strip UTF-8 BOM).
- `Assets/_Project/Editor/MapThemeAtlasSlicer.cs` (`BoomBa/Map/Slice Map Themes & Build Catalog`) — Tự động đọc `m_Rect` từ `MetaBomb_Exported`, cắt Multiple Sprite (`PPU = 55`, `Bilinear`, `Uncompressed`, `mipmapEnabled = false`) cho cả 6 theme (`grass`: 24, `ice`: 13, `desert`: 15, `candy`: 17, `volcano`: 19, `boat`: 19 — tổng **107 tiles**) và sinh `Assets/_Project/Data/MapThemeCatalog.asset`.

### Script & Scene đã cập nhật
- `Assets/_Project/Scripts/Grid/GridManager.cs`:
  - Mở rộng `CellType`: `Water`, `Grass`, `Caltrops`, `Pits`, `ConveyorLeft/Right/Up/Down`.
  - Chế độ `useJsonMap = true`, `LoadMapById(int id)`, đảo `row = width (X)`, `col = height (Y)`, lật trục `unityY = (height - 1) - posY`.
  - Viền `type=5, imgId=0` chỉ gắn `BoxCollider2D`, không tạo `SpriteRenderer` thừa.
  - `IsWalkable()` & `BlocksExplosion()`: cho đi/đặt bom trên `Empty`, `Grass`, `Caltrops`, `Pits`, `Conveyor*`; `Water (7)` chặn cả đi bộ lẫn tia nổ.
  - Cung cấp `GetSpawnCell(int)` từ `player_pos[]` và `GetConveyorDirection(Vector2Int)`.
- `Assets/_Project/Scripts/Bomb/BombManager.cs`: cho phép đặt bom trên mọi ô `IsWalkable`, dừng nhánh tia nổ khi gặp `HardWall` hoặc `Water`.
- `Assets/_Project/Scripts/Player/PlayerController.cs`: dùng `GridManager.Instance.GetSpawnCell(0)` và cộng vector đẩy băng chuyền `1.0 unit/s` trong `FixedUpdate`.
- `Assets/_Project/Scripts/AI/BotController.cs`: dùng `GridManager.Instance.GetSpawnCell(1)`.
- `Assets/_Project/Scenes/BattleScene.unity`: cấu hình `GridManager` (`useJsonMap = true`, `mapId = 1`, `MapThemeCatalog`) và `Main Camera` (`orthographicSize = 6.55`).

## 2. Kết quả kiểm thử Play Mode
- **`map_1` (Grass):** `13×13`, màu nền `#C1AD73FF`, `spawn0 = (5, 5)` hợp lệ (`walkable = True`, Player không kẹt tường), `BorderWall_0_0` có `BoxCollider2D` và `hasSR = False`. Ảnh chụp xác nhận: `Assets/Screenshots/p02_map1_grass.png` (không hồng shader, bố cục đúng gốc).
- **`map_1011` (Ice):** `bg = Ice`, màu nền `#E0E9EDFF`, `waterCells = 4`, xác nhận `blocksWalk = True` và `blocksBlast = True`.
- **`map_1031` (Candy):** `bg = Candy`, màu nền `#EEE794FF`, `spawn0 = (3, 9)` (`walkable = True`).
- **Unity Console:** `0 errors`.
