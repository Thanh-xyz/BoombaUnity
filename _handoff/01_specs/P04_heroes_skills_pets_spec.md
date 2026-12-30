# Spec Kỹ Thuật P04 — 6 Nhân Vật Khởi Đầu, 6 Kỹ Năng Riêng, Pet & Kỹ Năng Pet

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Bảng 6 Nhân Vật Khởi Đầu (`pack/database/character.txt`)

> **Lưu ý JSON quan trọng:** `character.txt` là mảng JSON trộn lẫn kiểu `int` và `string` (`id=1` và `id=4` dùng số nguyên không ngoặc kép; `id=2, 3, 5, 6` dùng chuỗi `"2"`, `"45"`, ...). Khi parse trong Unity C#, bắt buộc chuẩn hóa chuỗi số về `int` trước khi dùng.

| ID | Tên | `avatarId` | Spine (`3.4.02`) | HP (`+sHp/lv`) | ATK (`+sAtk/lv`) | Bom (`min..max`) | Lửa (`min..max`) | Tốc (`min..max`) | Kỹ năng | `skill.id` / `effect` | Cooldown | Tham số JSON (`skill.data`) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `1` | **Sún Ngơ** | `1` | `Player1` | `65 (+55)` | `55 (+45)` | `1..8` | `1..7` | `4..9` | **Hồi máu** | `1004` / `effect: 1` | `60s` | `value: [50], target: 1, duration: 0` — Hồi 50% MaxHP của bản thân cho cả đội. |
| `2` | **Trẩu Tre** | `11` | `Player2` | `45 (+30)` | `75 (+70)` | `1..7` | `2..10` | `4..9` | **Lá chắn** | `1018` / `effect: 0` | `60s` | `value: [95], target: 1, duration: 4` — Giảm 95% sát thương nhận vào cho cả đội *(mô tả text ghi "3s", JSON `duration: 4`)*. |
| `3` | **Mốc Xoăn** | `21` | `Player3` | `60 (+50)` | `60 (+50)` | `2..8` | `2..8` | `4..9` | **Cuồng bạo** | `1005` / `effect: 2` | `30s` | `value: [50], target: 0, duration: 15` — Tăng 50% sát thương trong 15s. |
| `4` | **Phệ Dô** | `31` | `Player4` | `80 (+70)` | `40 (+30)` | `2..10` | `1..9` | `4..7` | **Bẫy gấu** | `1007` / — | `10s` | `value: [43, 30], target: 0, duration: 0` — Đặt 1 bẫy gấu `img=43` (`UnitUI.cs:74-81`), 30% sát thương, tối đa 30% máu đối thủ. |
| `5` | **Tí Lùn** | `41` | `Player5` | `55 (+45)` | `65 (+55)` | `1..5` | `1..7` | `5..10` | **Bật nhảy** | `32` / — | `15s` | `value: [0], target: 0, duration: 0` — Nhảy qua vật cản tối đa 4 ô. |
| `6` | **Tiên cá** | `51` | `Player6` | `55 (+45)` | `65 (+65)` | `2..7` | `2..7` | `4..8` | **Thôi miên** | `1021` / `effect: 14` | `60s` | `value: [35], target: 0, duration: 5` — Tạo vùng ảnh hưởng 5s gây 35% sát thương, làm đối thủ rối loạn. |

### Công thức chỉ số theo cấp độ (`HeroModel.cs:41-49`)
- `getTotalAtk(level) = atk + ((level - 1) * sAtk >= 0 ? (level - 1) * sAtk : 0)`
- `getTotalHp(level) = hp + ((level - 1) * sHp >= 0 ? (level - 1) * sHp : 0)`

### Cơ chế thực thi phía Client (C# Mono 2018)
> **Lưu ý kiến trúc Server-Authoritative:** Logic tính toán sát thương/thời lượng chi tiết của các mã `1004`, `1005`, `1007`, `1018`, `1021` chạy trên server cũ (`UNKNOWN` trong client C#). Phía client chỉ định nghĩa cơ chế hiển thị/input/VFX/SFX dưới đây:

1. **Hồi máu (`id=1`, `effect=1`):**
   - Preload `Effect_1` (`GameScene.cs:1091`).
   - VFX: `spine/effect/buff_heal` (animation `Buff_Heal`, Spine `3.4.02`).
   - Cập nhật HP qua `STT_UPDATE_HP (24)`, hiện text xanh `"+<delta>"` (`GameState.cs:1049-1079`).
   - SFX: `cure.ogg`.
2. **Lá chắn (`id=2`, `effect=0`):**
   - Trạng thái `IMMORTAL = 2` / `BLOCK_DAMAGE = 33` (`PlayerStatus.cs:7, 67`).
   - Bật/tắt GameObject `shield` (`PlayerController.cs:482-502, 570-573`).
   - VFX: `spine/game/shield/Shield` (animation `animation`, Spine `3.4.02`).
   - SFX: `shield.ogg`.
3. **Cuồng bạo (`id=3`, `effect=2`):**
   - Preload `Effect_2` (`GameScene.cs:1095`).
   - VFX: `spine/effect/buff_atk` (animation `Buff_Atk`, Spine `3.4.02`, **2 file PNG**: `skeleton.png`, `skeleton2.png`).
   - Floating text `"+<infor> Atk"` màu `#33CC33` khi nhận `STT_POWER_ATK (27)` (`GameState.cs:1094-1100`).
4. **Bẫy gấu (`id=4`, `img=43`):**
   - Preload `Item_1001` (`GameScene.cs:1097`).
   - `UnitUI.isTrap(img)` trả `true` khi `img == 43` (`UnitUI.cs:74-81`).
   - Đồng đội nhìn thấy bẫy; địch **không thấy** bẫy trừ khi có Radar/chống tàng hình (`GameScene.cs:544-556, 898-909`).
   - Sprite: `images/map/trap.png`.
   - SFX: `bear_trap.ogg`.
5. **Bật nhảy (`id=5`, `skill=32`):**
   - Quỹ đạo parabol Bézier bậc 2 (`GGJump.cs:47-121`, `PlayerController.cs:1030-1044`): `height = 1f`, `time = 0.5f`, công thức `(1-u)^2 * P1 + 2(1-u)u * P2 + u^2 * P3` với `P2.y = max(P1.y, target.y) + height`.
   - Pet nhảy theo sau delay `0.16f` nếu `!mPetModel.isFly(avatarID)` (`PetController.cs:94-112`).
   - SFX: `jump.ogg`.
6. **Thôi miên (`id=6`, `effect=14`):**
   - Preload `Effect_14`, `Item_1022` (`GameScene.cs:1100`).
   - Trạng thái `CHAOTIC = 6` / `AUTO_BOOMB = 8` (`PlayerStatus.cs:15, 19`).
   - Tô nhân vật `Color.blue` khi dính (`PlayerController.cs:503-506`), trả `Color.white` khi hết (`PlayerController.cs:582-585`).
   - Đảo hướng phím 180° bằng `GameInput.getKeyMoonWalk(key)` (`GameInput.cs:238-245`, `PlayerController.cs:1066-1120, 1212-1216`): `[0..11] -> [6, 7, 8, 9, 10, 11, 0, 1, 2, 3, 4, 5]`.
   - SFX: `amulet.ogg`.

---

## 2. Bảng 6 Pet Khởi Đầu (`pack/database/pet.txt`)

| ID | Tên | Spine (`3.4.02`) | HP (`+sHp`) | ATK (`+sAtk`) | `lstBike` / `lstFly` | Skill Lv1 (Chủ động) | Passive Lv15 | Passive Lv30 | VFX (`3.4.02`) & SFX |
|---|---|---|---|---|---|---|---|---|---|
| `1` | **Cánh cụt** | `Pet1` | `45 (+14)` | `55 (+16)` | `[]` / `[]` | **Tinh mắt** (`CD 30s, 30s`): thấy tầm nổ bom + vị trí bẫy, chủ nhân tăng tối đa độ dài bom. | `SPEED_MIN +1`, `BOOM_MIN +1` | `ATK +20%` | `spine/effect/pet_penguin` (`Active`), `rada.ogg` |
| `2` | **Rùa Ú Nu** | `Pet2` | `55 (+16)` | `45 (+14)` | `[]` / `[]` | **Check Hàng** (`CD 30s, 10s`): thấy tàng hình, chủ nhân tăng tối đa số lượng bom. | `BOOM_MAX +2` | `HP +20%` | `spine/effect/turtle` (`Active`) |
| `3` | **Mái Mơ** | `Pet3` | `50 (+15)` | `50 (+15)` | `[]` / `fly:[300]` | **Mưa trứng** (`CD 40s`): thả 10 quả trứng, 30% dmg, tối đa 30% HP mục tiêu. | `LENGTH_MIN +2` | `HP +10%, ATK +10%` | `spine/effect/pet_chicken` (`Active`) & `pet_chicken/egg` (`Active`) |
| `4` | **Gấu Tồ** | `Pet4` | `45 (+14)` | `55 (+16)` | `bike:[400]` / `[]` | **Bomb hóa lá** (`CD 30s`): biến bom phạm vi 2 ô thành lá trúc, hồi 20% dmg bom thành máu. | `SPEED_MIN +2` | `ATK +20%` | `spine/effect/pet_panda` (`Active`) & `pet_panda/no` (`Active`) |
| `5` | **Khỉ Khờ** | `Pet5` *(có `Skill_Down/Right/Top`)* | `60 (+17)` | `40 (+13)` | `[]` / `[]` | **Chuối như ý** (`CD 40s`): đập gậy hướng trước mặt, rộng 3 ô, 40% dmg, tối đa 40% HP mục tiêu. | `SPEED_MIN +1`, `BOOM_MIN +1` | `HP +20%` | `spine/effect/banana` (`Hit`) |
| `6` | **Ngựa Bảnh** | `Pet6` *(có `*_Pet`, `Stun`)* | `40 (+13)` | `60 (+17)` | `bike:[6]` / `[]` | **Đứng Hình** (`CD 40s, 2s`): bất động đối thủ phạm vi 4 ô trong 2s. | `SPEED_MIN +1`, `SPEED_MAX +1` | `ATK +20%` | `spine/effect/pet_ngua/freeze2s` (`Idle`) *(KHÔNG dùng `freeze_aura` vì là `3.5.51`!)* |

### Hằng số & Công thức Pet (`PetModel.cs:5-21, 80-167`)
- Mã chỉ số `dataLevel15` / `dataLevel30` (mảng cặp `[type, value]`):
  - `BOOM_MIN = 0`, `BOOM_MAX = 1`, `LENGTH_MIN = 2`, `LENGTH_MAX = 3`, `SPEED_MIN = 4`, `SPEED_MAX = 5`, `HP = 6`, `ATK = 7`, `LEVEL_MAX = 30`.
- `getTotalStat(level)`:
  1. `val = max(0, base + (level - 1) * step * (star + 1))`
  2. Cộng % mốc Lv15 nếu `level >= 15`
  3. Cộng % mốc Lv30 nếu `level >= 30`
  4. Cộng tiến hóa nếu `petLv > 0`: `val += val * (100 + evolutionStat[petLv - 1]) / 100`

### Theo dõi, Cưỡi Pet & Animation Skill Pet (`PetController.cs`, `PlayerController.cs:294-334`)
- **Pet đi theo (`!isBike`):**
  - Tốc độ: `mPet.speed = mPlayer.speed - 0.3f` (mặc định `1.2f`) (`PetController.cs:11`, `PlayerController.cs:698-701`).
  - Hàng đợi điểm đến `lstPos`: tối đa `10` điểm, pop khi cách `<= 0.55f` (`PetController.cs:114-142, 220-229`).
  - Khi dừng `> 0.15f`, chuyển từ `Run_*` sang `Idle_*` (`PetController.cs:256-259`).
  - Nhảy theo Player sau `0.16f` nếu `!isFly` (`PetController.cs:94-112`).
- **Cưỡi Pet (`isBike == true`, ví dụ `Pet6` với `lstBike=[6]`):**
  - Gắn `aniBike` đồng bộ trên Player, dùng bộ animation `Idle_Down_Pet / Idle_Right_Pet / Idle_Top_Pet / Run_Down_Pet / Run_Right_Pet / Run_Top_Pet` (`PlayerController.cs:314-321, 783-795`).
- **Animation Skill Pet (`PetController.cs:40-71`):**
  - `SKILL_UP = 0` → `"Skill_Top"`, `SKILL_RIGHT = 1` → `"Skill_Right"` (`scale.x = 1`), `SKILL_DOWN = 2` → `"Skill_Down"`, `SKILL_LEFT = 3` → `"Skill_Right"` (`scale.x = -1`).
  - Chuyển `sortingLayerName = "Effect"`, dịch trùng vị trí Player, `lockMove = true`, phát non-loop; xong trả về `"Idle_Down"` và `sortingLayerName = "Characters"`.

---

## 3. Input, Cooldown & Quy ước Sprite/Spine (`Util.cs`)

- **Model (`SkillModel.cs:1-16`):** `SKILL_HERO = 0`, `SKILL_PET = 1`, `ITEM_EQUIP = 2`.
- **Input (`GameScene.cs:260-291`, `GameInput.cs:96-106`):** `UseSkillHero (22)`, `UseSkillPet (23)`, `UseItemRevival (24)`, `UseEquip (27)`.
- **Cooldown (`GameState.cs:1080-1093`, `ItemEquip.cs:96-114`):** `STT_USER_SKILL (25)` khóa nút skill Hero, `STT_PET_SKILL (26)` khóa nút skill Pet; `fillAmount = timeCountDown / maxTime`.
- **Mapping Asset (`Util.cs:316-380, 462-478`):**
  - Hero portrait: `pack/hero/ico_chac_{1,11,21,31,41,51}.png`
  - Pet icon: `pack/pet/ico_pet_{1..6}.png`
  - Skill Hero icon: `pack/skill/skill_hero{1..6}_1.png`
  - Skill Pet icon: `pack/skill/skill_pet{1..6}_1.png`
  - Spine Hero: `pack/spine/hero/{1..6}/Player{1..6}.{json,atlas.atlas,png}` (anims: `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Idle_*_Pet`, `Run_*_Pet`, `Stunned`, `Die`)
  - Spine Pet: `pack/spine/pet/{1..6}/Pet{1..6}.{json,atlas.atlas,png}` (anims: `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die`, riêng `Pet5` có `Skill_*`, riêng `Pet6` có `*_Pet`, `Stun`)
