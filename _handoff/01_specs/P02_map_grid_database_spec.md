# P02 Spec — Database Bản đồ, Lưới 13×13 (11×11 bên trong), Tile Types & Theme Mapping

Trạng thái: **VERIFIED** (đối chiếu trực tiếp mã C# Mono 2018 và `MetaBomb_Exported` + `BoomBa/Assets/`).

---

## 1. Nguồn dữ liệu đã xác minh trên ổ cứng

- **267 file bản đồ JSON trong project BoomBa:**
  `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Database/map/map_*.json`
  - Phân bố 10 theme (`background`):
    - `Grass` (40 map, mẫu: `map_1.json`)
    - `Ice` (34 map, mẫu: `map_1011.json`)
    - `Desert` (37 map, mẫu: `map_1021.json`)
    - `Candy` (38 map, mẫu: `map_1031.json`)
    - `Volcano` (38 map, mẫu: `map_1041.json`)
    - `Boat` (31 map, mẫu: `map_1051.json`)
    - `Sea` (21 map, mẫu: `map_1061.json`)
    - `Angcovat` (18 map, mẫu: `map_2600.json`)
    - `Gold1` (8 map, mẫu: `map_2700.json`)
    - `Gold` (2 map, mẫu: `map_3000.json`)
- **Metadata Boss/Map:** `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Database/map.txt` (chứa `gate_boss[]`: `id`, `unlock_level`, `gold`, `exp`, `name`, `data_monster`, `drop_item` — **không chứa lưới tile**, tham chiếu `DatabaseMap.cs:4-7`, `GateBossModel.cs:4-41`).
- **Ảnh nền & atlas gốc trong `MetaBomb_Exported`:**
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/<theme>/`
  - `grass/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `map1_atlat.png`
  - `ice/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `map1_atlat.png`
  - `desert/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `Samac_atlat.png`
  - `candy/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `candy_atlas.png`
  - `volcano/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `macma_atlat.png`
  - `boat/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `thuyen_chien_atlat.png`
  - `sea/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `map_boss_tg3.png`
  - `angcovat/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `tinh_thach_atlat.png`
  - `gold1/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`, `san_vang_atlat.png`
  - `gold/`: `bgr.png`, `bgr_1.png`, `bgr_2.png`
  - `move/`: `move1.png`
- **Prefab gốc (chỉ dùng để tra mapping `imgId → sprite rect`, KHÔNG copy `.prefab`/`.meta`):**
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/game/map/<theme>/`
  - Ví dụ đã xác minh qua GUID → `images/map/<theme>/*.asset`:
    - `grass/Stone_1.prefab` → `map1_atlat_14.asset` (`rect=327,6,55x64`)
    - `grass/Stone_10.prefab` → `map1_atlat_45.asset` (`rect=324,217,67x167`)
    - `grass/Wood_1.prefab` → `map1_atlat_0.asset` (`rect=5,78,56x59`)
    - `grass/Wood_10.prefab` → `map1_atlat_17.asset` (`rect=529,6,68x64`)
    - `ice/Stone_1.prefab` → `map1_atlat_6.asset` (`rect=417,0,63x86`)
    - `ice/Wood_1.prefab` → `map1_atlat_5.asset` (`rect=297,0,55x63.923878`)
    - `desert/Stone_1.prefab` → `Samac_atlat_7.asset` (`rect=117,3,55x62`)
    - `desert/Wood_1.prefab` → `Samac_atlat_10.asset` (`rect=288.0761,3,67.92388x74`)
    - `candy/Stone_1.prefab` → `candy_atlas_13.asset` (`rect=118,3,55x75.97325`)
    - `candy/Wood_1.prefab` → `candy_atlas_2.asset` (`rect=3,81,55x66`)
    - `volcano/Stone_1.prefab` → `macma_stone_1.asset` (`rect=3,60,55x68`, texture nằm trong `macma_atlat.png` — KHÔNG có `macma_stone.png`)
    - `volcano/Wood_1.prefab` → `macma_atlat_11.asset` (`rect=523,76,56.923878x60`)
  - Tổng số prefab kiểm chứng: `grass` (12 Stone, 12 Wood), `ice` (10 Stone, 3 Wood), `desert` (8 Stone, 7 Wood), `candy` (9 Stone, 8 Wood), `volcano` (6 Stone, 13 Wood).

---

## 2. Cơ chế tải Map gốc (APK Mono 2018)

- `GGAssetManager.DATABASE = "database"` (`GGAssetManager.cs:6`), version mặc định `42` (`GGAssetManager.cs:54`).
- `Util.createTextAsset(path, assetName)` ưu tiên AssetBundle `"database"`, fallback `Resources.Load(path)` (`Util.cs:1049-1057`).
- `GameScene.initMap(int mapId)` đọc `"Pack/Database/Map/map_" + mapId` qua `JsonUtility.FromJson<MapData>(textAsset.text)` (`GameScene.cs:1224-1226`).
- `GameOfflineScene.Awake()` chọn ngẫu nhiên `Random.Range(61, 70)`, spawn player tại `mapData.player_pos[0]` và quái tại `mapData.monsters[0]` với `hp = 100f` (`GameOfflineScene.cs:357-369`).
- `GameTutorialScene.Awake()` gọi `initMap(10000)` (`GameTutorialScene.cs:370`).
- Không có `MapController.cs`; `IBoard.cs` / `EditorBoard.cs` / `AndroidBoard.cs` là wrapper Clipboard, không liên quan grid.

---

## 3. Schema chính xác của `map_<id>.json` (`MapData.cs`)

| Trường JSON | Kiểu | Ý nghĩa | Trích dẫn |
|---|---|---|---|
| `mapId` | `int` | ID bản đồ | `MapData.cs:7` |
| `lastId` | `int` | Bộ đếm `idServer` tiếp theo | `MapData.cs:9`, `MapCreator.cs:62-77, 141` |
| `background` | `string` | Tên theme (mặc định `"Grass"`) | `MapData.cs:11`, `GameScene.cs:96, 1227` |
| `row` | `int` | **Số ô theo trục X (ngang — số cột)** *(đảo tên trong code gốc!)* | `MapData.cs:23, 32-36`, `MapCreator.cs:140, 296` |
| `col` | `int` | **Số ô theo trục Y (dọc — số hàng)** *(đảo tên trong code gốc!)* | `MapData.cs:25, 32-36`, `MapCreator.cs:139, 297` |
| `time` | `int` | Thời lượng trận (giây); `<= 0` → `180f` (`120f` nếu zombie) | `MapData.cs:29`, `GameScene.cs:1229-1239` |
| `box[]` | `Box[]` | `{ id, posX, posY, type, imgId }` — ô tĩnh/chướng ngại/địa hình | `Box.cs:4-15` |
| `obj_item[]` | `ObjItem[]` | `{ posX, posY, imgId }` — prop nền **theo tọa độ World gốc** (`0.55f`/ô) | `ObjItem.cs:4-11`, `GameScene.cs:1258` |
| `player_pos[]` | `PlayerPosDef[]` | `{ x, y }` — tọa độ ô lưới spawn người chơi (`map_1.json`: `(5,7),(7,5),(11,1),(1,11)`) | `PlayerPosDef.cs:4-9`, `GameOfflineScene.cs:363-364` |
| `monsters[]` | `Monster[]` | `{ id, posX, posY, monsterId }` — quái đặt sẵn | `Monster.cs:4-13` |
| `items[]` | `ItemMap[]` | `{ id, posX, posY, itemId }` — vật phẩm đặt sẵn | `ItemMap.cs:4-13`, `GameScene.cs:1269-1276` |

> Nếu `box[].imgId == 0`: vẫn gán `type` logic nhưng **không spawn UI** (dùng cho viền `Floor` / `Water` đã vẽ sẵn trên `bgr.png`, `GameState.cs:539-542`, `MapCreator.cs:190-200`).

---

## 4. Kích thước Lưới, Tọa độ & Sorting

- **Kích thước lưới gốc:** `13 × 13` (`MapCreator.cs:11-13`, `GameScene.unity:4603-4604`). Viền biên 1 ô (`0` và `12`) là `TYPE_SQUARE (5)` với `imgId == 0` (`MapCreator.cs:79-97`), nên vùng chơi bên trong là **`11 × 11` (ô `1..11`)**.
- **Kích thước ô gốc:** `BoomConfig.squareEdge = 0.55f` (`BoomConfig.cs:5`). *(Trong project Unity 6 `BoomBa`, `GridManager.cs` dùng `cellSize = 1f` căn giữa bằng `_originOffset` — giữ `cellSize = 1f` cho gọn, và chuyển đổi `obj_item` bằng cách chia `0.55f` nếu dùng `obj_item`.)*
- **Hệ trục gốc:** `(0, 0)` ở góc **trên-trái**, X tăng sang **Phải**, Y lưới tăng xuống **Dưới** (World Y âm dần: `wy = -y * squareEdge`, `MapData.cs:50-58`, `GameInput.cs:31-37`).
- **Chuyển đổi gốc:**
  - Grid → World: `(x * 0.55f, -y * 0.55f)` (`MapData.cs:50-58`, `Square.cs:197-200`).
  - World → Grid: `x = (int)((wx + 0.275f)/0.55f)`, `y = (int)(Abs(wy - 0.275f)/0.55f)` (`MapData.cs:45-48`).
- **Sorting Y:** `sortingOrder = 1000 - (int)(y * 100f) + height + sortLayer[i]` (`GGSorting.cs:26-32`).
- **Camera gốc:** Orthographic size `3.2`, position `(3.2, -3.2, -10)` (`GameScene.unity:1770-1779, 1901-1902`). Không có clamp bounds trong `FollowCamera.cs:21-27` (`UNKNOWN` về script gắn `guid: 454b6d5b1e651c7a40c429e9cb1e6814`).

---

## 5. Bảng mã `box[].type` (`Square.cs:11-35`, `UnitUI.cs:5-61`)

| ID | Hằng | Tên / Hành vi | Đi bộ (`walkAbles`) | Tia nổ (`explosiveAble`) | Thống kê trong 267 map |
|---:|---|---|:---:|:---:|---:|
| `0` | `TYPE_EMPTY` | Sàn trống | ✅ | ✅ | mặc định |
| `4` | `TYPE_SQUARE_SOFT` | Vật cản mềm phá được (`Wood_<imgId>`) | ❌ | ❌ | 13.706 |
| `5` | `TYPE_SQUARE` | Tường cứng (`Stone_<imgId>` hoặc viền ẩn nếu `imgId==0`) | ❌ | ❌ | 15.951 |
| `7` | `TYPE_WATER` | Nước (chặn đi bộ & chặn Radar; AI heatmap bỏ qua) | ❌ | ❌ | 394 |
| `8` | `TYPE_GRASS` | Bụi cỏ (`Grass_<imgId>`) — ẩn người: `UNKNOWN` trên client | ✅ | ✅ | 2 |
| `9` | `TYPE_CALTROPS` | Bẫy chông (`Caltrops_<imgId>`) — dmg client: `UNKNOWN` | ✅ | ✅ | 114 |
| `12` | `TYPE_DROP_SQUARE` | Tường rơi runtime (chuyển thành `5`, tween BackOut `0.3s`) | ❌ | ❌ | runtime |
| `15` | `TYPE_PITS` | Hố (`Pits_<imgId>`) — hiệu ứng rơi client: `UNKNOWN` | ✅ | ✅ | 96 |
| `16` | `TYPE_MOVE_LEFT` | Băng chuyền Trái (`Move_Left_<imgId>`, auto-key `6`) | ✅ | ✅ | 73 |
| `17` | `TYPE_MOVE_RIGHT` | Băng chuyền Phải (`Move_Right_<imgId>`, auto-key `0`) | ✅ | ✅ | 70 |
| `18` | `TYPE_MOVE_UP` | Băng chuyền Lên (`Move_Up_<imgId>`, auto-key `3`) | ✅ | ✅ | 79 |
| `19` | `TYPE_MOVE_DOWN` | Băng chuyền Xuống (`Move_Down_<imgId>`, auto-key `9`) | ✅ | ✅ | 75 |

- **Băng chuyền (`Square.cs:65-154`, `GameScene.cs:1577-1645`):** Đứng yên tự đẩy với `speedConveyor = 10` (`Player.cs:54`), world speed = `speed / 10f` (`BoomConfig.cs:45-48`). Đi cùng chiều `+1`, ngược chiều `-1`, vuông góc `0`.
- **Tile băng trơn (`TYPE_ICE`):** Không tồn tại trong code gốc (`UNKNOWN`).

---

## 6. Màu nền Camera theo Theme (`Util.cs:82-118`)

| Theme (`background`) | Màu hex | Trích dẫn |
|---|---|---|
| `Grass`, `Desert` | `#C1AD73FF` | `Util.cs:85-88` |
| `Ice` | `#e0e9ed` | `Util.cs:89-92` |
| `Candy` | `#eee794` | `Util.cs:93-96` |
| `Volcano` | `#f3640000` *(chú ý alpha=00 trong code gốc; dùng alpha `FF` cho camera 2D)* | `Util.cs:97-100` |
| `Angcovat` | `#60755BFF` | `Util.cs:101-104` |
| `Sea` | `#5BCAFEFF` | `Util.cs:105-108` |
| `Gold`, `Gold1` | `#334E59FF` | `Util.cs:109-112` |
| `Boat` | `#63472500` *(chú ý alpha=00; dùng alpha `FF`)* | `Util.cs:113-116` |
