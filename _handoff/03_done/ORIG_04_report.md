# Báo cáo hoàn thành ORIG_04 — Chuẩn Hóa 11/11 Kỹ Năng Pet & Nội Tại Lv.15 / Lv.30 Theo `pet.txt` Gốc

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **4/4 PASS**

---

## 1. Các thay đổi đã thực hiện

- **[BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs#L52-L72):**
  - Thêm `TryPlaceBonusBomb(UnitStats owner, Vector2Int cell)` bỏ qua giới hạn `MaxBombs` để Pet 10 (*Heo Hớn*) có thể rải đủ tối đa 5 quả bom liên tiếp.
- **[PetSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PetSkillController.cs):**
  - **Pet 4 — Gấu Tồ (`CD 30s`):** Gọi `Bomb.DisarmWithoutExploding()` (không rò bộ đếm bom) và hồi `20% MaxHp`.
  - **Pet 7 — Trâu Chọi (`CD 35s`):** Sát thương `40% ATK` tối đa `40% MaxHp` (cả địch & quái) + `ApplySlow(0.55f, 4f)`.
  - **Pet 8 — Lân Lửa (`CD 30s`):** Coroutine `FireTrailRoutine(10f)` rải các ô lửa `FireTrailPatch` tồn tại `10s` dưới chân (`20% ATK` cap `20% HP`, miễn sát thương cho team mình).
  - **Pet 9 — Tinh Linh (`CD 20s`):** Buff tàng hình + max tốc `8s` cho **toàn đội** (`u.teamId == _ownerStats.teamId`).
  - **Pet 10 — Heo Hớn (`CD 45s`):** Rải tối đa **`5` bom** phía trước qua `BombManager.TryPlaceBonusBomb`.
  - **Pet 11 — Rồng HP (`CD 30s`):** Gọi `HeroSkillController.ResetCooldown()` cho **toàn đội** (`teamId`).
  - Thêm `StartExactCooldown(float)` đảm bảo thời gian hồi chiêu khớp chính xác `pet.txt`.
- **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs#L185-L245):**
  - Bổ sung đủ nội tại thật **`Pet Lv.15`** (`1..11`: tăng `MoveSpeed`/`MaxSpeed`/`MaxBombs`/`MaxBombsCap`/`BombRange`) và **`Pet Lv.30`** (`+20%/+25% ATK`, `+20% HP`, `+10%/+10%`, `+15%/+5%`, `+5%/+15%`) kèm clamp an toàn theo cap.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Pet 4 (`Gấu Tồ`) hóa giải bom không rò đếm** | **PASS** | `placed=True`, `active: 1 → 0`, `hasBombAfter=False`. |
| 2 | **Pet 9 (`CD 20s`) & Pet 11 (`CD 30s`) buff cả đội** | **PASS** | Pet 9: `Player` & `Ally` đều `IsInvisible=True` (`CD=20s`); Pet 11: reset `HeroSkill` CD của cả 2 về `0.0s` (`CD=30s`). |
| 3 | **Pet 10 (`Heo Hớn`, `CD 45s`) rải 5 bom** | **PASS** | Với `MaxBombs=1`, vẫn rải đủ **`5` bom** dọc hành lang, `CD=45s`. |
| 4 | **Nội tại `Lv.15` & `Lv.30` (Pet 3 Mái Mơ)** | **PASS** | `BombRange: 1 → 3` (`+2`), `HP: 135 → 627`, `ATK: 125 → 616`. |
| 5 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [ORIG04_pet8_fire_trail.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG04_pet8_fire_trail.png)
- [ORIG04_pet10_5_bombs.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG04_pet10_5_bombs.png)
