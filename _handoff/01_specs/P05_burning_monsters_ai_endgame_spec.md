# Spec Kỹ Thuật P05 — Trạng Thái `BURNING`/Cầu Cứu, Quái Vật Spine, Bot AI & Thắng/Thua

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Trạng thái `BURNING` / Cầu cứu & Giải cứu

### Hằng số & Animation đã kiểm chứng
- `PlayerStatus.BURNING = 22` (`PlayerStatus.cs:47`) — mã trạng thái server.
- `PlayerStatus.STATUS_BURNING = 10000` (`PlayerStatus.cs:3`) — mã lưu cục bộ trong `lstEffect`.
- `ANI_STUN = 17` → `"Stunned"` (`PlayerController.cs:29, 86`).
- `ANI_DIE = 6` → `"Die"` (`PlayerController.cs:28, 53`).
- `ANI_IDLE_DOWN = 0` → `"Idle_Down"` (`PlayerController.cs:28, 35`).

### Luồng Client (`PlayerController.cs:705-751, 765-768, 967-1018`, `GameState.cs:1029-1044, 1213-1219`)
- **`setBurning(true)`** (khi nhận `BURNING > 0` hoặc `hasEffect(STATUS_BURNING)`):
  - `lockMove = true` (chặn `movePlayer` tại `PlayerController.cs:629`).
  - Nếu là bản thân (`isMe()`), có `ITEM_REVIVAL >= 1`, chưa dùng (`!isUsedRevival`), không phải zombie: ẩn nút bom (`controlBomb`), hiện nút hồi sinh (`lstItemEquip[4]`).
  - Thêm `STATUS_BURNING` vào `lstEffect`, đặt `alpha = 1f`, màu trắng, ẩn `healthBar`, `aniBike`, `mPet`.
  - Chạy Spine animation `"Stunned"` (`loop = true`).
- **`setBurning(false)`** (được giải cứu hoặc dùng item hồi sinh):
  - `lockMove = false`, hiện lại `controlBomb` / ẩn `lstItemEquip[4]` (nếu `isMe()`).
  - Hiện lại `healthBar`, `aniBike`, `mPet`, xóa `STATUS_BURNING` khỏi `lstEffect`.
  - Chạy Spine animation `"Idle_Down"` (`loop = true`), phát SFX `cuuthuong.ogg`.
- **`die()`:** ẩn `nameTitle`/`healthBar`/`focus`/`arrow`/`shield`/`superMen`, xóa `lstPos`/`lstEffect`, chạy `"Die"` (`loop = false`) cho cả Player & Pet, đặt `isDeath = true`.

### Phần Server-Authoritative (`UNKNOWN` trong client C#)
- Thời gian đếm ngược trạng thái `BURNING` trước khi chết: **UNKNOWN**.
- Bán kính va chạm để đồng đội giải cứu hoặc địch kết liễu: **UNKNOWN**.
- Chuỗi hiển thị `"HELP!!!"`: **UNKNOWN** (không có trong `PlayerController.cs`/`GameState.cs`).
- **Mặc định khuyến nghị cho bản Offline/Local (`BoomBa`):** đếm ngược `5.0s`, bán kính cứu/kết liễu cùng ô hoặc `<= 0.85` unit, hiện label `"HELP!!!"` màu đỏ/vàng nổi trên đầu nhân vật khi đang `IsBurning`.

---

## 2. Quái vật Spine (`spine/monster/1..28`, `map.txt`, `element_monster.json`)

> [!CAUTION]
> **Ràng buộc tương thích Spine `3.4` Runtime:**
> Chỉ **`monster/1..15`** được xuất từ **Spine `3.4.02`** và dùng trực tiếp được trong `BoomBa`.
> **`monster/16..22` (`3.5.51`)** và **`monster/23..28` (`3.6.35`–`3.6.39`)** **KHÔNG** tương thích Spine `3.4` — **TUYỆT ĐỐI KHÔNG import** vào `BoomBa` cho tới khi nâng cấp/convert runtime.

### Danh sách 15 Quái Spine `3.4.02` hợp lệ (`spine/monster/1..15`)
| ID | Tên file (`json`/`atlas.atlas`/`png`) | Animation có sẵn |
|---|---|---|
| `1` | `01_dinosaur` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `2` | `02` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `3` | `Boss01` | `Attack`, `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `4` | `skeleton` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `5` | `skeleton` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `6` | `boss_beast` | `Attack_Down/Right/Top`, `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `7` | `skeleton` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `8` | `skeleton` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `9` | `03_golem` | `Attack`, `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `10` | `Boss_jelly2` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `11` | `Boss_Jelly3` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `12` | `Boss04_jelly` | `Attack`, `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `13` | `skeleton` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `14` | `skeleton` | `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |
| `15` | `boss_dark` | `Attack`, `Idle_Down/Right/Top`, `Run_Down/Right/Top`, `Die` |

### Dữ liệu & Hành vi (`Monster.cs`, `MonsterStatus.cs`, `OffMonster.cs`, `GameOfflineScene.cs`)
- `Monster.cs:4-13`: `[Serializable]` gồm `id`, `posX`, `posY`, `monsterId`.
- `MonsterStatus.cs:1-22`: `STATUS_HP=0`, `STATUS_ANIMATION=1`, `STATUS_INVISIBLE=2`, `STATUS_BLOCK_DAMAGE=3`, `STATUS_IMMORTAL=4`, `ADD_EFFECT=7`, `STATUS_BOSS_DAMAGE=8`; `ANI_HIT=0`, `ANI_ATTACK=1`, `ANI_ATTACK_HAS_DIRECT=2`.
- `map.txt` (`gate_boss`, `252` màn): mỗi màn chứa `data_monster: [{id, atk, hp}]` (ví dụ màn 1–3: `monster id=1, hp=80..97, atk=13..16`).
- `element_monster.json`: ánh xạ 28 quái vào 5 hệ ngũ hành (`type: 1..5`).
- **Hành vi Offline (`OffMonster.cs:44-71`):**
  - Tuần tra ngang trục X theo `speed * frameTime`; gặp ô `!walkAbles()` thì đảo chiều (`isMoveRight = !isMoveRight`).
  - Va chạm cùng ô với người chơi → gây sát thương/chết (`currHp = 0f; die();`).
  - Bom nổ trúng (`GameOfflineScene.cs:96-143`): trừ HP (bản Offline 1 hit chết ngay), chạy `"Die"`, xóa khỏi `lstMonster`.
- AI của Boss/Quái Online: **UNKNOWN** (server-authoritative, client chỉ nội suy trong `GameState.cs:1386-1519`).

---

## 3. Bot AI Goal-Driven (`AIPlayer.cs`, `Goal_Think.cs`, `Goal_*.cs`)

### Mô hình tổng thể
- Dùng kiến trúc **Goal-Driven Agent** (`Goal_Think` + 5 Evaluator + `PathPlanner`).
- `Goal_Think.Arbitrate()` (`Goal_Think.cs:34-60`): duyệt theo thứ tự ưu tiên, **dừng ngay (`break`)** nếu gặp evaluator trả về `1.0`; nếu không, chọn điểm cao nhất (`>= max`).

### 5 Evaluator (Độ ưu tiên chuẩn gốc)
| Thứ tự | Evaluator | File:Line | Điểm trả về |
|---|---|---|---|
| 1 | `HideGoal_Evaluator` | `HideGoal_Evaluator.cs:5-23` | `1.0` nếu `Time.time - lastHideTime > 0.5f` (hoặc đang ở ô nguy hiểm); ngược lại `0.2`. |
| 2 | `WaitGoal_Evaluator` | `WaitGoal_Evaluator.cs:10-18` | `1.0` nếu vừa đặt bom phá tường (`justPutBombToExplore == true`), rồi reset cờ về `false`; ngược lại `0.0`. |
| 3 | `KillGoal_Evaluator` | `KillGoal_Evaluator.cs:10-21` | `0.9` nếu hết vật cản phá được (`noThingToExplore`); `0.6` nếu gần người chơi (`nearOtherPlayer`); ngược lại `0.0`. |
| 4 | `ExploreGoal_Evaluator` | `ExploreGoal_Evaluator.cs:10-20` | `0.0` nếu vừa đặt bom; ngược lại `0.3`. |
| 5 | `ItemGoal_Evaluator` | `ItemGoal_Evaluator.cs:10-18` | `0.5` nếu có item ăn được trong khoảng `2..10` bước (`AIPlayer.cs:97-118`); ngược lại `0.0`. |

### Các Goal cốt lõi
- **`Goal_PutBomb` (`Goal_PutBomb.cs:15-40`):** Chỉ đặt bom khi thỏa đồng thời: (1) ô hiện tại trống bom, (2) tìm được chỗ trốn an toàn (`findNotTooHeatPlaceToHide != null`), (3) không đứng trên ô nguy hiểm (`!isOnHeat`), (4) ô lân cận không nguy hiểm (`!isNeighborOnHeat`).
- **`Goal_Hide` (`Goal_Hide.cs:16-55`):** Tìm ô an toàn (`findPalceToHide`), tìm đường đi và theo path tới nơi.
- **`Goal_Kill` (`Goal_Kill.cs:20-62`):** Chọn đối thủ gần nhất, xếp subgoal LIFO (đi tới trước rồi đặt bom). Mỗi frame kiểm tra `canExplodeMapPos(...)`; nếu mục tiêu đã chạy khỏi tầm nổ thì hủy toàn bộ subgoal để tính lại.

---

## 4. Điều kiện Thắng / Thua / Hòa & Hệ thống 3 Sao

### Online (`PopupEndGame.cs:111-249`)
- Logic quyết định `teamWin` và `star`: **UNKNOWN** (server gửi `ProtoEndgame`).
- Client phân loại (`PopupEndGame.cs:111-130`):
  - `teamWin == -1`: nếu chế độ `BOSS` → **`LOSE`**, còn lại → **`DRAW`**.
  - `teamWin == teamId` → **`WIN`**.
  - Ngược lại → **`LOSE`**.

### Offline (`GameOfflineScene.cs:76-79, 139-177`, `PopupEndGameOffline.cs:34-69`)
- **Thua (`Lose`):** `timeGame <= 0f` hoặc `currentPlayer.currHp <= 0f` (hoặc trúng bom / chạm `OffMonster`).
- **Thắng (`Win`):** `lstMonster.Count == 0` (tiêu diệt hết quái/địch).
- **Delay mở Popup:** `0.8f` giây (`GameOfflineScene.cs:147-177`).
- **Công thức tính Sao Offline:**
  - `Win` & `time >= 120s` → **3 sao**
  - `Win` & `60s <= time < 120s` → **2 sao**
  - `Win` & `time < 60s` → **1 sao**
  - `Lose` / `Draw` → **0 sao**

### Asset VFX & SFX Endgame (`3.4.02`)
- `spine/effect/win/skeleton.{json,atlas.atlas,png}` — anims: `Start`, `Loop`
- `spine/effect/lose/skeleton.{json,atlas.atlas,png}` — anims: `Start`, `Loop`
- `spine/effect/draw/skeleton.{json,atlas.atlas,png}` — anims: `Start`, `Loop`
- `spine/effect/stageclear/skeleton.{json,atlas.atlas,png}` — anim: `StageClear`
- SFX (đã có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`): `win.ogg`, `lose.ogg`, `clearStage.ogg`, `cuuthuong.ogg`.
