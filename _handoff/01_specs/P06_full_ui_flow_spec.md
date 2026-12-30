# Spec Kỹ Thuật P06 — Luồng UI Hoàn Chỉnh `Login → Chọn Nhân Vật → Sảnh → Trang Bị → Chọn Map → Vào Trận`

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Asset UI đã có trong `BoomBa`:** `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/UI_Original/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Luồng Scene Gốc Trích Xuất Từ APK 2018

`LoginScene` → (`PopupSelectCharacter` nếu chưa tạo nhân vật) → `GameSelectScene` (Sảnh chính) → `PopupEquipController` (Hero / Bom / Pet) → `LevelScene` (Chọn màn Offline 3 sao) / `RoomTeamScene` / `RoomBossScene` → `BattleScene` → Về Sảnh.

> **Lưu ý:** Trong APK 2018 **không có** `HomeScene.cs`. Sảnh chính thực tế là **`GameSelectScene.cs`**, còn `ContentMenuController.cs` là controller của 3 tab xếp hạng WarClan (`ContentMenuController.cs:20-58`).

### 1.1 `LoginScene.cs` (`LoginScene.cs:105-162, 218-480, 1002-1025`)
- **Chơi ngay (Guest):** `loginGuest()` (`:467-470`).
- **Đăng nhập / Đăng ký / Chuyển đổi:** `showForm(type)` (`:218-277`), `btnFormAction()` (`:425-465`).
- **Chọn server & Vào game:** `selectServer(id)` cập nhật `UserModel.serverId`, `currentServer.text` (`:465-480`); `startGame()` kết nối socket (`:407-423`).
- **Chuyển scene sau đăng nhập (`eventId == 50`, `:1004-1017`):**
  - Nếu `CHARACTER == 0` → mở `PopupSelectCharacter`.
  - Ngược lại → `loadScene("GameSelectScene")`.

### 1.2 `PopupSelectCharacter.cs` (`PopupSelectCharacter.cs:10-173`)
- Hằng số: `CHAR_ID_GIRL = 1` (**Sún Ngơ**), `CHAR_ID_BOY = 3` (**Mốc Xoăn**) (`:10-12`).
- `charClick("boy" | "girl")` → hiển thị 3 thanh chỉ số (`boom_min/max`, `length_min/max`, `speed_min/max`), làm mờ lựa chọn còn lại (`alpha = 0.5f`) (`:52-119`).
- `doneClick()`: chặn tên rỗng (`Tennhanvatkhongdetrong`) hoặc chưa chọn (`m_CurrentCharId == 5`, `Banchuachonnhanvat`) (`:64-81`).

### 1.3 `GameSelectScene.cs` (Sảnh chính, `:96-143, 262-298, 343-536`)
- `UpdateInfoUser()` (`:262-298`): hiển thị avatar, `userName`, `Lv.`, thanh `exp`, `trophy`, `VIP`, `rank_Icon`.
- Menu chính (`:401-475`):
  - **Trang bị:** `showEquip()` → `PopupEquipController.showYourSelf()` (`:401-404`).
  - **Túi đồ / Nâng cấp Bom / Rương / Cửa hàng / Chế tạo:** `showInventory()`, `showShopMaterial()`, `showChest()`, `shopClick()`, `GraftClick()`.
  - **Vào trận:** `playMode(mode)` → `SOLO` / `TEAM` / `TRAIN` / `BOSS` (`:435-444, 519-536`).
- Đường chuyển sang `LevelScene` từ Sảnh: `UNKNOWN` trong `GameSelectScene.cs` (được điều phối từ `SwitchModeController.cs:18, 27`).

### 1.4 `PopupEquipController.cs` (`:10-24, 133-375, 516-796, 1291-1296`)
- **Tab IDs:** `0 = TAB_CHARACTER (type=17)`, `1 = TAB_BOOM (type=7)`, `2 = TAB_PET (type=12)`, `3 = TAB_AVATAR (type=4)`, `4 = TAB_JADE_TABLE` (trống), `5 = TAB_GADGET`, `6 = TAB_SYMBOL`, `7 = TAB_UFO`.
- **Preview & Tổng chỉ số (`ProcessInfoAvatar()`, `:777-796`):** cập nhật model preview trực tiếp, hiển thị `txt_hp`, `txt_atk` và 3 thanh `length / speed / boom`.
- **Lưu lựa chọn:** Online gửi `SetClothes(arrAvatar)` (`:551, :596, :632, :770, :932, :970`). Trong bản Offline `BoomBa`: lưu cục bộ qua **`PlayerPrefs` (`GameSessionConfig`)**.

### 1.5 Ba Item Controller (`BaseItemEquip.cs`, `ItemHeroEquipControl.cs`, `ItemBoomEquipController.cs`, `ItemPetEquipController.cs`)
- **Hero (`ItemHeroEquipControl.cs:48-77`):** icon `Util.createSpriteHero(avatarIdDef)`, `level_txt`, `hp_txt`, `atk_txt`, `txt_Name_Skill`, `iconSkillHero` (`skill_hero{id}_1.png`), `iconUsed`.
- **Bom (`ItemBoomEquipController.cs:19-41`):** icon `ico_bomb_{id}.png`, `level_txt`, `atk_txt`, hệ ngũ hành `Util.typeBomb[bombType]` (`1..5`).
- **Pet (`ItemPetEquipController.cs:54-148`):** icon `ico_pet_{id}.png`, khung `rank_pet_{rank}.png`, `level_txt`, `hp_txt`, `atk_txt`, 3 ô skill (`Lv1 / Lv15 / Lv30`, khóa `Lv15/30` nếu chưa đủ cấp).

### 1.6 `LevelScene.cs` & `ItemLevelControl.cs` (`LevelScene.cs:8-43`, `ItemLevelControl.cs:16-62`)
- `MAX_LEVEL_OFFLINE = 100`, chia 15 màn/trang.
- Kỷ lục sao lưu theo từng màn trong `DataManagerOffline.achievements`; hiển thị `slotStars[0..star-1]`.
- Chuyển sang trận bằng `SceneManager.LoadScene(...)`.

---

## 2. Kiểm Toán Tương Thích Spine `3.4.02` (Trang bị `Hero / Bomb / Pet`)

> [!CAUTION]
> **`BoomBa` đang chạy Spine `3.4` Runtime.** Chỉ import các asset xuất từ **`3.4.02`**, tuyệt đối **KHÔNG** import các ID mới hơn (`3.5.51`–`3.6.53`).

| Danh mục | Tổng thư mục | An toàn (`3.4.02`) | Không tương thích (`3.5–3.6`) | Phạm vi dùng trong `P06` |
|---|---|---|---|---|
| `pack/spine/hero` | `117` | **`50`** (gồm `1..15`, ...) | `67` (`51+`) | **6 Hero khởi đầu (`1..6`)** |
| `pack/spine/bomb` | `69` | **`53`** (gồm `1..15`, ...) | `16` (`53+`) | **8 Bom đầu (`1..8`)** |
| `pack/spine/pet` | `16` | **`11`** (`1..11`) | `5` (`100, 300, 400, 600, 1100`) | **6 Pet khởi đầu (`1..6`)** |

---

## 3. Dữ liệu 8 Bom Đầu (`pack/database/bomb.txt`)

| ID | Tên | `atk` | `sAtk` | `rank` | `type` (Hệ) | Icon | Spine (`3.4.02`) & Anims |
|---|---|---|---|---|---|---|---|
| `1` | **Bomb** | `100` | `25` | `1` | `5` | `ico_bomb_1.png` | `Boom1` (`Die`, `Idle`) |
| `2` | **Hồng ngọc** | `100` | `31` | `4` | `4` | `ico_bomb_2.png` | `Boom2` (`Idle`, `Idle_shop`) |
| `3` | **Cầu lửa** | `100` | `33` | `5` | `4` | `ico_bomb_3.png` | `Boom3` (`Idle`, `Idle_shop`) |
| `4` | **Tinh cầu** | `100` | `33` | `5` | `3` | `ico_bomb_4.png` | `Boom4` (`Idle`, `Idle_shop`) |
| `5` | **Rằn ri** | `100` | `31` | `4` | `2` | `ico_bomb_5.png` | `Boom5` (`Idle`, `Idle_shop`) |
| `6` | **Disco** | `100` | `33` | `5` | `2` | `ico_bomb_6.png` | `Boom6` (`Idle`, `Idle_shop`) |
| `7` | **UFO** | `100` | `33` | `5` | `1` | `ico_bomb_7.png` | `Boom7` (`Idle`, `Idle_shop`) |
| `8` | **Hồng cầu** | `100` | `31` | `4` | `4` | `ico_bomb_8.png` | `Boom8` (`Idle`, `Idle_shop`) |

---

## 4. 6 Map Đại Diện 6 Theme (`BoomBa/Assets/BoomBaAssets/Database/map/`)

| Theme (`background`) | File JSON | `mapId` | Số spawn (`player_pos`) |
|---|---|---|---|
| `Grass` | `map_1.json` | `1` | `4` |
| `Ice` | `map_1011.json` | `1011` | `4` |
| `Desert` | `map_1021.json` | `1021` | `4` |
| `Candy` | `map_1031.json` | `1031` | `4` |
| `Volcano` | `map_1041.json` | `1041` | `4` |
| `Boat` | `map_1051.json` | `1051` | `4` |
