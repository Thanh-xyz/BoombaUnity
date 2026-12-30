# P03 Spec — Bomb, Ngòi nổ, Tia nổ chữ thập, Nổ dây chuyền, HP/Damage & Power-up Items

Trạng thái: **VERIFIED** (đối chiếu trực tiếp mã C# Mono 2018 và `MetaBomb_Exported` + `BoomBa/Assets/`).

> **Lưu ý kiến trúc gốc:** Bản online là **Server-Authoritative** (`GameState.cs:114-199`). Các hằng số chỉ nằm trên server được ghi rõ là `UNKNOWN` và kèm đề xuất tuning cho bản remake.

---

## 1. Quy tắc đặt bom (`Bomb.cs`, `Player.cs`, `GameScene.cs`)

- **Grid snap:** `BoomConfig.squareEdge = 0.55f` (`BoomConfig.cs:5`); snap về tâm ô `map.getUnit(mPos)` (`GameScene.cs:735-790`, `MapData.cs:46-59`).
- **Số bom tối đa:** `numberBoom > boomInMap + lstBoomPre.Count` (`Player.cs:77-96`).
  - `BoomConfig.startBomb = 5`, `maxBomb = 5` (`BoomConfig.cs:17, 23`).
  - Offline / Tutorial khởi tạo `numberBoom = 1` (`GameOfflineScene.cs:265`, `GameTutorialScene.cs:380`).
  - Cap theo từng Hero đọc từ `character.txt` (`HeroModel.cs:13-15`).
- **Chống đặt đè cùng ô:** Kiểm tra `map.getSquare(block).aBomb.Count == 0` (`GameScene.cs:1545-1575`) và duyệt `lstBoomPre` (`Player.cs:77-96`). Nếu đã có bom ở ô đó, client gốc gửi `ThrowBomb = 25` (nếu có găng tay ném bom, `GameInput.cs:106`).
- **Đi xuyên bom vừa đặt cho tới khi rời ô:** `Square.walkAbles()` trả `false` khi `aBomb.Count > 0` (`Square.cs:60-63`), nhưng `GameState.move()` chỉ kiểm tra ô đích `square2.walkAbles()` và ô chéo `oppSquare.walkAbles()` (`GameState.cs:620-690`). Trong `BoomBa`, `Bomb.cs:82,103` dùng `_col.isTrigger = true` khi đặt và đổi sang `false` khi chủ bom rời khỏi bán kính `0.78f` — tương đương hành vi gốc!

---

## 2. Thời gian ngòi nổ & Nổ dây chuyền

- **Ngòi nổ (Fuse Duration):**
  - `BoomConfig.boomTimeWait = 3f` (`BoomConfig.cs:25`).
  - `OffBomb.cs:17-22` (Offline): `1.5f` giây.
  - `BombUI.TIME_EXPLOSIVE = 5f` (`BombUI.cs:28, 111-120`) là client safety timeout (reset khi ném/nhảy).
  - `PathUtil.isAboutToExplode`: `> 2f` (`PathUtil.cs:370-379`).
  - Ngòi nổ server online chính xác: `UNKNOWN` (khuyến nghị bản remake dùng `2.5f–3.0f`, cho phép chỉnh trong `BombData`).
- **Nổ dây chuyền (Chain-Reaction):** Server online gửi gói `ProtoBoom` với `status == UnitUpdate.BOMB_EXPLOSIVE (0)` (`GameState.cs:260-303`); `GameOfflineScene.cs:195-234` không có loop kích nổ bom khác. Delay dây chuyền gốc: `UNKNOWN` (đề xuất remake: `0.06f` giây để tạo cảm giác nổ liên hoàn mượt và dễ nhìn).

---

## 3. Lan tia nổ chữ thập (Cross-Shaped Explosion)

- `UnitEventBomb` nhận 4 độ dài độc lập `lengUp/Right/Down/Left` từ `ProtoBoom.BombLength[0..3]` (`GameState.cs:281-285`, `Bomb.cs:9-15`).
- `GameScene.removeBombUI` (`GameScene.cs:1454-1486`) spawn prefab `Explosive_<imgBomb>` (`BombModel.imgExplosive = { 1, 5, 6, 7, 1, 8 }`, `BombModel.cs:5`) theo 4 hướng và kẹp trong biên map.
- Radar (`GameScene.cs:1671-1748`) dừng nhánh ngay khi `!square.explosiveAble()` (`Square.cs:152-155`):
  - **Chặn tia (`false`):** `TYPE_SQUARE (5)`, `TYPE_SQUARE_SOFT (4)`, `TYPE_WATER (7)`.
  - **Cho đi qua (`true`):** `TYPE_EMPTY (0)`, `TYPE_GRASS (8)`, `TYPE_CALTROPS (9)`, `TYPE_PITS (15)`, `TYPE_MOVE_* (16..19)`.
- **Quy tắc phá khối mềm:** `TYPE_SQUARE_SOFT (4)` bị chuyển về `0` khi dính nổ (`GameState.cs:835-844`). Server có dừng ngay sau 1 khối mềm hay xuyên tiếp: `UNKNOWN` (theo chuẩn Radar/Bomberman và `BombManager.cs` hiện tại: **dừng nhánh sau khi phá 1 khối mềm**).

---

## 4. HP, Sát thương, Bất tử tạm & Trạng thái `BURNING` (`HELP!!!`)

- **Công thức tổng chỉ số (`HeroModel.cs:43-51`, `BombModel.cs:56-59`):**
  - `Hero.getTotalAtk(level) = atk + max(0, (level - 1) * sAtk)` (`HeroModel.cs:43-46`)
  - `Hero.getTotalHp(level) = hp + max(0, (level - 1) * sHp)` (`HeroModel.cs:48-51`)
  - `Bomb.getTotalAtk(level) = atkBoom + max(0, (level - 1) * sAtkBoom)` (`BombModel.cs:56-59`)
- **Trúng đòn (`GameState.cs:1066-1096`, `PlayerController.cs:190-198`):**
  - Cập nhật `currHp`, hiện chữ nổi `"-<delta>"` màu `#AA0000` (hồi máu `"+<delta>"` màu `#33CC33`).
  - `hit()` (`PlayerController.cs:190-193`) đổi màu đỏ `Color.red` trong **`0.5f` giây** (`PlayerController.cs:197-198`), rồi trả về `Color.white` (hoặc `Color.blue` nếu dính `CHAOTIC`/`AUTO_BOOMB`).
  - Offline: `GameTutorialScene.cs:127-153` trừ `100f` (`maxHp = 500f`); `GameOfflineScene.cs:91-146` trừ hết `maxHp`.
- **I-frame tự động sau hit:** `UNKNOWN` trong client C# gốc (`UnitStats.cs` hiện có `invulnerableDuration = 1.0f`; có thể giữ `0.6f–1.0f` làm safety remake để 1 vụ nổ đa tia không trừ máu lặp).
- **Khiên miễn sát thương:** `PlayerStatus.IMMORTAL = 2` / `BLOCK_DAMAGE = 33` bật visual shield và phát SFX `"shield"` (`PlayerController.cs:369-388`).
- **Trạng thái chờ cứu (`BURNING`):** `PlayerStatus.BURNING = 22` (`PlayerStatus.cs:47`), khóa di chuyển `lockMove = true`, phát animation Spine `"Stunned"` (index `17`, `PlayerController.cs:30, 80, 962-1020`). Thoát `BURNING` chạy `"Idle_Down"` và phát SFX `"cuuthuong"`. Khi chết hẳn (`die()`), phát `"Die"` (không loop, `PlayerController.cs:718-760`). Thời gian đếm ngược `BURNING`: `UNKNOWN`.

---

## 5. Dữ liệu thật `character.txt` & `bomb.txt` (đã có trong `BoomBa/Assets/BoomBaAssets/Database/`)

### 5.1. 7 Nhân vật đầu tiên trong `character.txt`
> **Lưu ý định dạng JSON gốc:** Cả `character.txt` và `bomb.txt` đều là **JSON array ở top-level (`[...]`)**, riêng `character.txt` **trộn lẫn số nguyên không ngoặc kép** (ví dụ Hero 1, 4: `"id": 1, "boom_min": 1`) **và số nguyên bọc chuỗi** (ví dụ Hero 2, 3, 5, 6, 7: `"id": "2", "boom_min": "1"`). Không parse thẳng bằng `JsonUtility.FromJson` mà phải chuẩn hóa/parse bằng `Newtonsoft.Json` hoặc regex/wrapper.

### 5.2. Quy đổi `speed_min/max` (`4..10`) sang Unity 6 `UnitStats.MoveSpeed`
- Trong bản gốc, `BoomConfig.parseSpeed(s) = s / 10f` chỉ cho `0.4..1.0` trên ô `squareEdge = 0.55f`.
- Với `cellSize = 1f` trong `BoomBa` (tốc độ mặc định ~`4.2–4.5 u/s`, cap cũ `7.5 u/s`), dùng công thức remake rõ ràng: **`moveSpeedUnits = 2.6f + speedLevel * 0.45f`** (tương ứng `speed=4 → 4.4 u/s`, `speed=5 → 4.85 u/s`, `speed=9 → 6.65 u/s`, `speed=10 → 7.1 u/s`).

| `id` | `name` | `boom_min..max` | `length_min..max` | `speed_min..max` | `hp (+shp)` | `atk (+satk)` | `skill_name` |
|---:|---|:-:|:-:|:-:|:-:|:-:|---|
| 1 | Sún Ngơ | 1..8 | 1..7 | 4..9 | 65 (+55) | 55 (+45) | Hồi máu |
| 2 | Trẩu Tre | 1..7 | 2..10 | 4..9 | 45 (+30) | 75 (+70) | Lá chắn |
| 3 | Mốc Xoăn | 2..8 | 2..8 | 4..9 | 60 (+50) | 60 (+50) | Cuồng bạo |
| 4 | Phệ Dô | 2..10 | 1..9 | 4..7 | 80 (+70) | 40 (+30) | Bẫy gấu |
| 5 | Tí Lùn | 1..5 | 1..7 | 5..10 | 55 (+45) | 65 (+55) | Bật nhảy |
| 6 | Tiên cá | 2..7 | 2..7 | 4..8 | 55 (+45) | 65 (+65) | Thôi miên |
| 7 | Sóc | 1..5 | 1..7 | 5..10 | 65 (+65) | 55 (+55) | Tốc hành |

### 5.3. 6 Bom đầu tiên trong `bomb.txt`
- `id=1`: Bomb (`atk=100, sAtk=25, rank=1, type=5`)
- `id=2`: Hồng ngọc (`atk=100, sAtk=31, rank=4, type=4`)
- `id=3`: Cầu lửa (`atk=100, sAtk=33, rank=5, type=4`)
- `id=4`: Tinh cầu (`atk=100, sAtk=33, rank=5, type=3`)
- `id=5`: Rằn ri (`atk=100, sAtk=31, rank=4, type=2`)
- `id=6`: Disco (`atk=100, sAtk=33, rank=5, type=2`)

---

## 6. Pickup Items & Đường dẫn Sprite đã xác minh (`Item.cs:3-45` → `MetaBomb_Exported`)

Nguồn atlas: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/sprites/img01.png`

| ID | Hằng số (`Item.cs`) | Tác dụng / Nhãn client | Prefab gốc → Sprite asset (`m_Rect` Unity bottom-left) |
|---:|---|---|---|
| `1` | `ITEM_BOMB` | `+1 Sobom` | `Item_1` → `img01_17.asset` (`x=7, y=815, w=52, h=50`) |
| `2` | `ITEM_FIRE` | `+1 Dodai` | `Item_2` → `img01_18.asset` (`x=70, y=816, w=43, h=65`) |
| `3` | `ITEM_SHOES` | `+1 Tocdo` | `Item_3` → `img01_34.asset` (`x=7, y=748, w=52, h=58`) |
| `4` | `ITEM_SHIELD` | Khiên (`IMMORTAL`/`BLOCK_DAMAGE`) | *Không có `Item_4.prefab` trong `prefabs/game/item/` → `UNKNOWN` (dùng effect shield)* |
| `5` | `ITEM_GLOVES` | Ném bom (`GLOVES`) | `Item_5` → `img01_22.asset` (`x=233.02675, y=814, w=54.973248, h=46`) |
| `6` | `ITEM_INVISIBLE` | Tàng hình (`INVISIBLE`) | *Không có `Item_6.prefab` → `UNKNOWN`* |
| `7` | `MAX_POWER` | `"Power Max"` | `Item_7` → `img01_20.asset` (`x=121, y=813, w=46, h=67`) |
| `8` | `MAX_SHOES` | `"Speed Max"` | `Item_8` → `img01_35.asset` (`x=64, y=748, w=52, h=56`) |
| `9` | `PUSH_BOMB` | Đá bom (`speed = 12f`, `BombUI.cs:24`) | `Item_9` → `img01_36.asset` (`x=121, y=748, w=62, h=51`) |
| `10` | `VIOLETMONSTER` | Yểm bùa (`amulet`) | `Item_10` → `img01_26.asset` (`x=492, y=815, w=43, h=53`) |
| `11` | `BLUEMONSTER` | Yểm bùa | `Item_11` → `img01_24.asset` (`x=371, y=816, w=51, h=49`) |
| `12` | `REDMONSTER` | `"Spd Max + Dabom"` | `Item_12` → `img01_25.asset` (`x=430, y=816, w=53, h=52`) |
| `13` | `SUPPERMAN` | `"Super Men"` | `Item_13` → `img01_37.asset` (`x=199, y=748, w=51, h=51`) |
| `41` | `RESET_SKILL` | Hồi chiêu | `Item_41` → `img01_74.asset` (`x=244, y=679, w=54, h=53`) |
| `42` | `MAX_BOMB` | `"Bomb Max"` | `Item_42` → `img01_75.asset` (`x=314, y=674, w=52, h=55`) |

- **Tỷ lệ rơi item từ khối mềm:** `UNKNOWN` trong client C# (trong `GridManager.cs` hiện là `0.42f`).
- **Hằng số speed (`BoomConfig.cs:9-19, 44-47`):** `startSpeed = 2f`, `maxSpeed = 4f`, `increaseStepSpeed = 0.1f`, `parseSpeed(s) = s / 10f`, `frameTime = 0.03f` (`GameState.cs:45`).

---

## 7. VFX Nổ Spine & Âm thanh `.ogg` đã xác minh

- **Spine Explosion VFX** (`/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/explosive/`):
  - `kim/`: `skeleton.atlas.atlas`, `skeleton.json`, `skeleton.png` (`animations=['animation']`)
  - `moc/`: `skeleton.atlas.atlas`, `skeleton.json`, `skeleton.png` (`animations=['animation']`)
  - `tho/`: `skeleton.atlas.atlas`, `skeleton.json`, `skeleton.png` (`animations=['animation']`)
  - `thuy/`: `skeleton.atlas.atlas`, `skeleton.json`, `skeleton.png` (`animations=['animation']`) — **đã import sẵn** tại `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Spine/effect/explosive/thuy/`!
- **Âm thanh `.ogg` (đã xác minh cả 14 file có sẵn trong `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Sounds/`):**
  `DropBomb.ogg`, `ThrowBomb.ogg`, `explosive.ogg`, `ItemCollect.ogg`, `shield.ogg`, `cuuthuong.ogg`, `jump.ogg`, `powerup.ogg`, `cure.ogg`, `ReadyGo.ogg`, `win.ogg`, `lose.ogg`, `Battle_Grass_0.ogg`, `Battle_Ice.ogg`.
