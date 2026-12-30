# Spec Kỹ Thuật P07 — Tiến Trình Kinh Tế, Nâng Cấp (`Hero/Bom/Pet`), Quà 7 Ngày & Mở Rộng Đội Hình (`3.4.02`)

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Công Thức Nâng Cấp & Kinh Tế Gốc

### 1.1 `BombConstant.cs` & `BombModel.cs`
| Hạng mục | Công thức chuẩn gốc | Trích dẫn |
|---|---|---|
| EXP Hero lên cấp | `(int)Mathf.Round(120f * Mathf.Pow(1.23f, currLvl))` | `BombConstant.cs:65-68` |
| EXP User lên cấp | `(int)Mathf.Round(120f * Mathf.Pow(1.24f, currLvl))` | `BombConstant.cs:60-63` |
| EXP Pet lên cấp | `Mathf.Round(500f * Mathf.Pow(1.4f, nextLvl - 1))` | `BombConstant.cs:55-58` |
| Mảnh Pet lên sao | `(currStar + 1) * 50` | `BombConstant.cs:50-53` |
| Mảnh Avatar lên cấp | `(currLvl + 1) * 50` | `BombConstant.cs:45-48` |
| Vàng nâng Avatar | `0` (tỉ lệ `100%`) | `BombConstant.cs:70-78` |
| Vàng nâng Bom | Tra `upgrade_bomb.json[nextLevel].gold` | `BombConstant.cs:80-83` |
| ATK Bom theo cấp | `atk + ((level - 1) * sAtk >= 0 ? (level - 1) * sAtk : 0)` | `BombModel.cs:50-59` |
| Mốc Max (`LEVEL_*_MAX`, `STAR_PET_MAX`) | Runtime config từ server → **`UNKNOWN`** trong C# client | `BombConstant.cs:21-43` |

### 1.2 Nâng cấp Bom (`UpgradeBoomController.cs`)
- Tab: `TAB_BOMB = 0`, `TAB_GADGET = 2` (`:10-12`).
- Nguyên liệu (`type = 8`): bắt buộc cùng hệ `materialType == itemBomb.bombType` (`:232-252`).
- Đá may mắn (`LUCKY_STONE`): cộng thêm `percentLucky = 30f` (+30%) (`:201-210`).
- Tỉ lệ hiển thị mỗi slot nguyên liệu: `Mathf.Round((float)material.point / (float)requirePoint * 100f)` (`:377-395`), tra `requirePoint` từ `upgrade_bomb.json`.
- **Chi phí mẫu `upgrade_bomb.json`:**
  - Lv2: `25,000` Gold, `5` point | Lv3: `37,500`, `10` | Lv4: `50,000`, `15` | Lv5: `62,500`, `20` | Lv10: `125,000`, `45` | Lv20: `250,000`, `95`.
- Roll xác suất nâng cấp thực tế chạy trên server (`UNKNOWN` trong client C#).

### 1.3 Loại tiền tệ (`PriceType.cs:3-10`)
- `0 = NotSale`, `1 = Gold`, `2 = Gem`, `3 = Boss`, `4 = Medal`.
- Giá bán động các tab Shop (`TAB_VATPHAM=3`, `TAB_CHODEN=200`, `TAB_BOSS=201`, `TAB_HUYCHUONG=202`, `TAB_VIP=203`, `TAB_THOITRANG=204`, `TAB_THANHLY=0`): do server gửi qua `ProtoShopList` (`UNKNOWN` trong client C#).

---

## 2. Quà Đăng Nhập 7 Ngày (`pack/database/login_7_days.json`)
| Ngày | Mô tả | `bonus` gốc | Quy đổi Offline khuyến nghị (`BoomBa`) |
|---|---|---|---|
| `1` | Quà đăng nhập ngày 1 | `[1, 50000]` | `+50,000 Gold` |
| `2` | Quà đăng nhập ngày 2 | `[1, 70000]` | `+70,000 Gold` |
| `3` | Quà đăng nhập ngày 3 | `[1, 100000]` | `+100,000 Gold` |
| `4` | Quà đăng nhập ngày 4 | `[1, 100000, 4, 4, 1]` | `+100,000 Gold` + bonus `Gem/EXP` |
| `5` | Quà đăng nhập ngày 5 | `[1, 100000, 4, 25, 1]` | `+100,000 Gold` + bonus `Gem/EXP` |
| `6` | Quà đăng nhập ngày 6 | `[1, 100000, 3, 3, 20]` | `+100,000 Gold` + bonus `Gem/EXP` |
| `7` | Quà đăng nhập ngày 7 | `[1, 100000, 8, 4, 20]` | `+100,000 Gold` + bonus `Gem/EXP` |

---

## 3. Mở Rộng Đội Hình (`100% Spine 3.4.02`)

### 3.1 Hero `7` — **Sóc** (`character.txt`)
- `id=7`, `avatarId=84`, Spine `Player7` (`3.4.02`), Icon `ico_chac_84.png`, Skill icon `skill_hero7_1.png`.
- Chỉ số: `hp=65 (+65/lv)`, `atk=55 (+55/lv)`, `boom=1..5`, `len=1..7`, `spd=5..10`.
- Kỹ năng: **Tốc hành** (`CD 15s`, `id=1023, effect=14, value=[35], duration=5`) — *"Lướt về phía trước."* (Phía client: `dash` thẳng thời gian cố định `0.3f`, `PlayerController.cs:587-617`).

### 3.2 Pets `7..11` (`pet.txt`, toàn bộ `3.4.02`)
| ID | Tên | HP (`+sHp`) | ATK (`+sAtk`) | `rank` | `lstBike` | Skill Lv1 (Chủ động) | Passive Lv15 | Passive Lv30 |
|---|---|---|---|---|---|---|---|---|
| `7` | **Trâu Chọi** | `70 (+18)` | `30 (+12)` | `3` | `[7]` | **Trâu húc** (`CD 35s`): nổ phạm vi 3 ô, 40% dmg (tối đa 40% HP), giảm 1 tốc | `Bom+1, MaxSpd+1` | `HP+15%, ATK+5%` |
| `8` | **Lân Lửa** | `30 (+12)` | `70 (+18)` | `3` | `[8]` | **Xả Linh Tinh** (`CD 30s`): tạo đám lửa 10s, 20% dmg (tối đa 20% HP) | `Spd+1, MaxSpd+1` | `ATK+25%` |
| `9` | **Tinh Linh** | `60 (+13)` | `40 (+17)` | `2` | `[]` | **Tàng hình** (`CD 20s`): max tốc + tàng hình 8s | `Spd+1, MaxSpd+1` | `ATK+20%` |
| `10` | **Heo Hớn** | `55 (+16)` | `45 (+14)` | `5` | `[10]` | **Rải bomb** (`CD 45s`): ném 5 quả bom + số bom đang có về trước | `Bom+1, MaxBom+1` | `HP+15%, ATK+5%` |
| `11` | **Rồng HP** | `60 (+13)` | `40 (+17)` | `5` | `[11]` | **Thần tốc** (`CD 30s`): hồi 100% thời gian hồi chiêu Hero | `Bom+2` | `ATK+15%, HP+5%` |

*(Ghi chú: không import `pet/1100` vì là Spine `3.6.43`.)*

### 3.3 Bombs `9..15` (`pack/spine/bomb/9..15`, `pack/bomb/ico_bomb_9..15.png`)
- Đều đã kiểm chứng là **Spine `3.4.02`** (an toàn trong runtime `BoomBa`).

### 3.4 Spine VFX & SFX (`3.4.02`)
- `spine/effect/levelup/skeleton.{json,atlas.atlas,png}` (anim: `LevelUp`)
- `spine/effect/bomb_upgrade/bomb_upgrade.{json,atlas.atlas,png}` (anim: `Upgrade`)
- `spine/effect/open_card/cardopen.{json,atlas.atlas,png}` (anim: `Start`)
- SFX đã có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`: `levelUp.ogg`, `GetGold.ogg`, `open_chest.ogg`.
