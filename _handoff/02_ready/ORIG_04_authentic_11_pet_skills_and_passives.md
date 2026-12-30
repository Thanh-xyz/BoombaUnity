# ORIG_04 — Chuẩn Hóa 11/11 Kỹ Năng Pet & Nội Tại Lv.15 / Lv.30 Theo `pet.txt` Gốc

> **Loại gói:** Gói nhỏ #4 / 4 (đối chiếu 100% `Assets/BoomBaAssets/Database/pet.txt`).  
> **Phụ thuộc:** **Phải chạy `ORIG_02` trước** (dùng `Bomb.DisarmWithoutExploding()` được thêm ở `ORIG_02` Mục B2).  
> **Mục tiêu:** Sửa dứt điểm các sai lệch kỹ năng chủ động ở **`PetSkillController.cs`** và bổ sung **nội tại thật Lv.15 & Lv.30** từ `pet.txt` vào **`UnitStats.cs`**.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/ORIG_04_report.md`.

---

## 0. Đối Chiếu Chuẩn `pet.txt` (Các Sai Lệch Đã Phát Hiện)

| Pet | Kỹ năng gốc (`pet.txt`) | Sai lệch hiện tại | Cách sửa chuẩn gốc |
|---|---|---|---|
| **Pet 4 — Gấu Tồ** | `Bomb hóa lá` (`CD 30s`, phạm vi 2 ô, hồi 20%) | Gọi `Destroy(allBombs[i].gameObject)` thô làm rò bộ đếm bom! | Gọi **`allBombs[i].DisarmWithoutExploding()`**! |
| **Pet 7 — Trâu Chọi** | `Trâu húc` (`CD 35s`, **`40% ATK`, cap `40% HP`**, slow, 3 ô) | Đang dùng `35% ATK` không cap `40% HP`. | Đổi sang `atkRatio = 0.40f, hpCapRatio = 0.40f`. |
| **Pet 8 — Lân Lửa** | `Xả Linh Tinh` (**`CD 30s`**, `10s` rải lửa mặt đất, `20%` cap `20% HP`) | Đang `CD 35s`, chỉ nổ 1 lần + buff berserk tự chế. | Đổi `CD = 30s`, bật trạng thái rải ô lửa **`10s`** (mỗi ô tồn tại `10s` / `20% ATK` cap `20% HP`, miễn team mình). |
| **Pet 9 — Tinh Linh** | `Tàng hình` (**`CD 20s`**, **`target: 1` cả đội** max tốc + tàng hình `8s`) | Đang `CD 35s` và chỉ buff bản thân! | Đổi **`CD = 20s`** và buff cho **tất cả đồng đội còn sống (`u.teamId == _ownerStats.teamId`)**. |
| **Pet 10 — Heo Hớn** | `Rải bomb` (**`CD 45s`**, **ném tối đa `5` quả bom** về phía trước) | Đang `CD 30s` và chỉ đặt `2` bom (bị kẹt `MaxBombs`)! | Đổi **`CD = 45s`**, đặt tối đa **`5` bom** qua **`BombManager.TryPlaceBonusBomb(...)`** (không bị chặn bởi `MaxBombs`). |
| **Pet 11 — Rồng HP** | `Thần tốc` (**`CD 30s`**, **`target: 1` cả đội** hồi 100% CD Hero) | Đang `CD 40s` và chỉ hồi cho bản thân! | Đổi **`CD = 30s`** và reset `HeroSkillController.ResetCooldown()` cho **toàn đội (`teamId`)**. |

---

## Phần A — Các Bản Vá Cụ Thể

### A1. `BombManager.cs`
- Thêm `public bool TryPlaceBonusBomb(UnitStats owner, Vector2Int cell)` — giống `TryPlaceBomb` nhưng **bỏ qua check `active >= owner.MaxBombs`** để **Pet 10 (Heo Hớn)** đặt đủ 5 quả bom thưởng đúng `pet.txt`.

### A2. `PetSkillController.cs`
- Áp dụng đủ **6 bản vá** trong bảng trên (`Pet 4, 7, 8, 9, 10, 11`).
- Với **Pet 8 (`Lân Lửa`)**: thêm coroutine `FireTrailRoutine(10f)` rải vòng lửa dưới chân mỗi `0.65s` (tự miễn sát thương cho `teamId == _ownerStats.teamId`, dùng `DamageEnemiesAtCell(cell, petAtk, 0.20f, 0.20f)`).
- Giữ nguyên chuẩn `Pet 1, 2, 3, 5, 6` (đã khớp `pet.txt`).

### A3. Nội Tại Thật `Pet Lv.15` & `Lv.30` (`UnitStats.cs` — `InitFromData()`)
Trong [UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs#L150-L195) khi `isPlayer`:
- Nếu `petLv >= 15` (theo đúng `skills[1]` trong `pet.txt`):
  - `1`: `+1 MoveSpeed step`, `+1 MaxBombs`
  - `2`: `+2 MaxBombsCap`
  - `3`: `+2 BombRange`
  - `4`: `+2 MoveSpeed step`
  - `5`: `+1 MoveSpeed step`, `+1 MaxBombs`
  - `6, 8, 9`: `+1 MoveSpeed step`, `+1 MaxSpeed`
  - `7`: `+1 MaxBombs`, `+1 MaxSpeed`
  - `10`: `+1 MaxBombs`, `+1 MaxBombsCap`
  - `11`: `+2 MaxBombs`
- Nếu `petLv >= 30` (theo đúng `skills[2]` trong `pet.txt`):
  - `1, 4, 6, 9`: `+20% ATK` (`8`: `+25% ATK` theo mô tả)
  - `2, 5`: `+20% HP`
  - `3`: `+10% HP, +10% ATK`
  - `7, 10`: `+15% HP, +5% ATK`
  - `11`: `+5% HP, +15% ATK`
*(Đảm bảo clamp `MaxBombs <= MaxBombsCap`, `BombRange <= MaxRangeCap`, `MoveSpeed <= MaxSpeedUnits`.)*

---

## Phần B — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 4 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/ORIG_04_report.md`:
1. **Test 1 — Pet 4 (`Gấu Tồ`):** Đặt bom gần Player, dùng skill Pet 4 → `GridManager.HasBombAt(cell) == false` và `BombManager.GetActiveBombCount(playerStats) == 0`.
2. **Test 2 — Pet 9 (`Tinh Linh`) & Pet 11 (`Rồng HP`) buff cả đội:** Trong chế độ 2v2, dùng Pet 9 → cả Player và Ally Bot đều `IsInvisible == true` (`CD == 20s`); dùng Pet 11 → reset cooldown Hero cho cả đội (`CD == 30s`).
3. **Test 3 — Pet 10 (`Heo Hớn`):** Dùng skill ở hành lang trống → đặt được nhiều hơn `MaxBombs` (tối đa `5` bom), `CD == 45s`.
4. **Test 4 — Nội tại `Lv.15` & `Lv.30`:** Đặt `PetLv = 30` cho Pet 3 (`Mái Mơ`) và gọi `InitFromData()` → `BombRange` tăng `+2`, `HP` và `ATK` tăng thêm `+10%`.

Chụp **2 ảnh xác minh**:
- `ORIG04_pet8_fire_trail.png` (Lân Lửa rải lửa mặt đất 10s)
- `ORIG04_pet10_5_bombs.png` (Heo Hớn rải bom liên tiếp phía trước)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 4/4 test PASS, 2 ảnh đã chụp, viết báo cáo `_handoff/03_done/ORIG_04_report.md`.
