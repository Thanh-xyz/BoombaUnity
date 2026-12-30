# LOGIC_01 (PHẦN 1: CHUẨN HÓA LOGIC TRẬN ĐẤU CỐT LÕI) — Sửa 10 Lỗi Logic Đã Kiểm Chứng Trong `BoomBa/Assets/_Project/Scripts/`

> **Mục tiêu:** Chuyển trọng tâm từ UI sang **chuẩn hóa logic thật** bên dưới trận đấu. Toàn bộ 10 lỗi dưới đây đều được rà trực tiếp trên mã nguồn hiện tại của `BoomBa` (`Assets/_Project/Scripts/`).
> **Nguyên tắc:** Sửa gọn, đúng chỗ, không phá vỡ UI/Spine `3.4.02` đang chạy ổn (`UI_01..UI_12`).

---

## 1. Boss & Pet 8 Tự Gây Sát Thương Lên Chính Mình / Đồng Đội
- **File & dòng lỗi:**
  - `Monster/BossController.cs:138` (`BossAttackRoutine()` gọi `BombManager.Instance.SpawnCrossExplosion(cell, 2, attackDamage)` — làm Boss tự dính sát thương của chính đòn đánh mình và đánh cả quái khác!).
  - `Player/PetSkillController.cs:211` (`case 8` Lân Lửa gọi `BombManager.Instance.SpawnCrossExplosion(..., 2, ...)` — làm người chơi & đồng đội tự trúng nổ!).
  - `Bomb/BombManager.cs:105` & `Bomb/BlastEffect.cs:26,131-159`.
- **Cách sửa chuẩn:**
  1. Thêm tham số tùy chọn vào `BombManager.SpawnCrossExplosion`:
     ```csharp
     public void SpawnCrossExplosion(Vector2Int origin, int range, int damage, int atkElement = 0, bool hitMonsters = true, UnitStats immuneUnit = null, int immuneTeamId = -1)
     ```
     và truyền tiếp vào `SpawnBlastSegment(...)` → `BlastEffect.Initialize(Vector2Int cell, Sprite sprite, int damage, SkeletonDataAsset spineVfx = null, int atkElement = 0, bool hitMonsters = true, UnitStats immuneUnit = null, int immuneTeamId = -1)`.
  2. Trong `BlastEffect.CheckUnitHits()`:
     - Bỏ qua `unit` nếu `unit == _immuneUnit` hoặc `(_immuneTeamId >= 0 && unit.teamId == _immuneTeamId)`.
     - Chỉ chạy vòng lặp gây sát thương lên `MonsterController.AllMonsters` khi `_hitMonsters == true`.
  3. Tại `BossController.BossAttackRoutine()`: gọi với `hitMonsters: false`.
  4. Tại `PetSkillController.cs` `case 8` (`Lân Lửa`): gọi với `immuneUnit: _ownerStats, immuneTeamId: _ownerStats.teamId`.

---

## 2. Kỹ Năng Hero & Pet Bỏ Qua Quái/Boss Và So Sánh `isPlayer` Thay Vì `teamId`
- **File & dòng lỗi:**
  - `Player/HeroSkillController.cs:155` (`case 6` Tiên cá: `target.isPlayer == _stats.isPlayer`).
  - `Player/PetSkillController.cs:167,180,196,268` (`case 5` gọi `DamageEnemiesAtCell`, `case 6` dòng 180, `case 7` dòng 196, `DamageEnemiesAtCell` dòng 268: đều kiểm tra `u.isPlayer == _ownerStats.isPlayer` — trong chế độ 2v2 sẽ đánh nhầm `Ally_Bot` (`teamId=0, isPlayer=false`), và **hoàn toàn không gây sát thương / không đóng băng / không làm chậm `MonsterController` / `BossController`!**).
- **Cách sửa chuẩn:**
  1. Thay toàn bộ `target.isPlayer == _stats.isPlayer` / `u.isPlayer == _ownerStats.isPlayer` bằng `target.teamId == _stats.teamId` / `u.teamId == _ownerStats.teamId`.
  2. Thêm vào `Monster/MonsterController.cs`:
     - `public void ApplyFreeze(float duration)` (bỏ qua nếu `_isDead` hoặc là `BossController` đang `IsImmortalShielded`, khóa di chuyển & đổi tint băng giá).
     - `public void ApplySlow(float multiplier, float duration)` (giảm tốc độ di chuyển tạm thời, bỏ qua khi `_isDead` hoặc `IsImmortalShielded`).
  3. Cho **Hero 6 (Tiên cá)**, **Pet 3 (Mái Mơ)**, **Pet 5 (Khỉ Khờ)**, **Pet 6 (Ngựa Bảnh)**, và **Pet 7 (Trâu Chọi)** tác động trực tiếp cả lên `MonsterController.AllMonsters` (gây damage qua `TakeDamage(dmg, atkElement)`, đóng băng / làm chậm tương ứng).

---

## 3. Quái Vật Chỉ Đi Ngang 1D (`_dirX`) & Bỏ Qua Đồng Đội `Ally_Bot`
- **File & dòng lỗi:** `Monster/MonsterController.cs:100-126`
  - Quái hiện chỉ lắc qua lắc lại theo trục X (`_dirX = -_dirX`), không rẽ được lên/xuống quanh vật cản.
  - Kiểm tra va chạm chỉ xét `if (u == null || !u.isPlayer) continue;` — quái đi xuyên qua `Ally_Bot` (`teamId == 0, isPlayer == false`) không gây sát thương.
- **Cách sửa chuẩn:**
  1. Chuyển sang di chuyển lưới 4 hướng `Vector2Int _moveDir` ∈ `{up, down, left, right}`: khi đi tới tâm ô lưới, duyệt các ô kề đi được (`grid.IsWalkable(c, ignoreBombs: false)`), ưu tiên tránh ô đang nguy hiểm (`grid.IsCellDangerous(c)` tại `Grid/GridManager.cs:567` nếu có phương án khác), ưu tiên hướng tiến gần đơn vị `teamId == 0` còn sống gần nhất, và tránh quay đầu 180° ngay lập tức trừ khi gặp ngõ cụt.
  2. Phát hoạt ảnh đúng hướng (`Run_Top`, `Run_Down`, `Run_Right` kèm `FlipX = (_moveDir.x < 0)`); tự fallback sang `Idle_Down` nếu skeleton quái không có clip chạy (ví dụ `monster/16..20`).
  3. Sửa điều kiện chạm mục tiêu từ `!u.isPlayer` thành `u.teamId != 0`.

---

## 4. Lỗi Kết Thúc Khi Hết Giờ, Rò Rỉ Bot Địch Trong PvE & Công Thức Sao
- **File & dòng lỗi:** `Core/GameManager.cs:54-67,155-162,199-205`
  - Trong màn PvE Chiến dịch / Boss / Boss Thế Giới (`SelectedCampaignStageId > 0` hoặc `SelectedMode == 1`), `botStats` (Bot địch PvP) không bị tắt → xuất hiện thừa trong sân PvE.
  - Khi `TimeRemaining <= 0f`, code luôn so sánh `playerStats.CurrentHp` với `botStats.CurrentHp` cho **mọi chế độ** (kể cả Chiến dịch, Boss Thế Giới, Zombie!).
  - `ComputeStars(MatchState result, float timeRemaining)` gán cứng mốc `120f` / `60f` — sai hoàn toàn với trận Boss Thế Giới `60s`.
- **Cách sửa chuẩn:**
  1. Trong `GameManager.Start()`: nếu đang ở chế độ PvE thuần (`SelectedCampaignStageId > 0 || SelectedMode == 1`) và `botStats != null`, hủy đăng ký `OnDied` và gọi `botStats.gameObject.SetActive(false)`.
  2. Sửa logic `TimeRemaining <= 0f` theo từng chế độ:
     - **Boss Thế Giới (`campStage == 200`):** `ScheduleEndMatch(MatchState.Win)` (ghi nhận sát thương & trao thưởng).
     - **Chiến dịch / Boss PvE (`(campStage > 0 && campStage != 200) || SelectedMode == 1`):** `ScheduleEndMatch(MatchState.Lose)` (hết giờ chưa hạ hết quái/boss).
     - **Zombie (`SelectedMode == 3`):** nếu còn bất kỳ đơn vị `teamId == 0 && !isZombie && IsAlive` → `Win`, ngược lại `Lose`.
     - **PvP (`SelectedMode == 0 || 2`):** cộng tổng HP còn lại của `teamId == 0` so với `teamId == 1`.
  3. Sửa `ComputeStars(MatchState result, float timeRemaining, float totalDuration)`:
     - Nếu `result != MatchState.Win` → `0` sao.
     - Nếu `campStage == 200`: tính theo mốc sát thương Boss Thế Giới (hoặc 3 sao khi hoàn thành lượt 60s).
     - Các chế độ còn lại tính theo tỉ lệ `float ratio = timeRemaining / Mathf.Max(1f, totalDuration);` (`ratio >= 0.60f` → `3` sao, `ratio >= 0.30f` → `2` sao, còn lại `1` sao).

---

## 5. Thiếu Chỉ Số Pet, Thú Cưỡi UFO & Skin Trang Phục Khi Vào Trận
- **File & dòng lỗi:** `Player/UnitStats.cs:147-155` & `Player/HeroSkillController.cs:62-75`.
  - `UnitStats.InitFromData()` mới cộng `GadgetManager.GetTotalBonusHp/Atk()` và `CosmeticBonusManager.GetTotalCosmeticHp/Atk()`, **bỏ sót hoàn toàn chỉ số từ `Pet` đang trang bị và `UFO` đang trang bị (`UfoManager.GetTotalBonusHp()` / `UfoManager.GetTotalBonusAtk()`)**.
  - Khi vào `BattleScene`, `HeroSkillController` luôn dùng `characterData.skeletonDataAsset` mặc định mà không kiểm tra Trang phục đang chọn (`CosmeticBonusManager.GetActiveSkin()`).
- **Cách sửa chuẩn:**
  1. Trong `UnitStats.InitFromData()` (khi `isPlayer`):
     - Cộng thêm `UfoManager.GetTotalBonusHp()` và `UfoManager.GetTotalBonusAtk()`.
     - Cộng thêm `HP / ATK` của Pet đang trang bị (`GameSessionConfig.SelectedPetId` kết hợp `PlayerEconomy.GetPetLevel(petId)` qua `PetSkillController.petCatalog` hoặc `PetData`).
  2. Thêm field tùy chọn `public FullEquipRosterCatalog fullRosterCatalog;` vào `HeroSkillController.cs` (gán `FullEquipRosterCatalog.asset` trong Inspector/scene). Trong `HeroSkillController.SwitchHeroById()` / `Start()` (khi `isPlayer`): nếu `fullRosterCatalog != null`, `CosmeticBonusManager.GetActiveSkin()` khác `null` và `skin.characterId == target.heroId`, ưu tiên lấy `SkeletonDataAsset` từ `fullRosterCatalog.GetHeroSkeleton(skin.id)` (nếu tồn tại) để áp dụng ngoại hình Trang phục thật vào trận đấu.

---

## 6. VFX Nổ Ngũ Hành Bị Bỏ Qua & Catalog 67 Bom
- **File & dòng lỗi:** `Bomb/BombManager.cs:66-75,93-103`
  - `PickExplosionVfx()` luôn trả về `defaultExplosionVfx`, **bỏ qua tham số `atkElement` và mảng `elementExplosionVfx`**.
  - `TryPlaceBomb()` chỉ tìm trong mảng cũ `bombCatalog`, không dùng `FullEquipRosterCatalog.GetBombSkeleton(SelectedBombId)` (đã có đủ 67 Bom từ `UI_12`, tự fallback `Boom1` cho `53/54`).
- **Cách sửa chuẩn:**
  1. Đổi thành `PickExplosionVfx(int atkElement)` và ánh xạ `atkElement` (`1..5`) sang `elementExplosionVfx` (fallback `defaultExplosionVfx` nếu phần tử null/ngoài khoảng).
  2. Thêm field tùy chọn `public FullEquipRosterCatalog fullRosterCatalog;` vào `BombManager.cs` (gán `FullEquipRosterCatalog.asset` trong Inspector/scene). Trong `TryPlaceBomb()`: ưu tiên lấy skeleton từ `fullRosterCatalog.GetBombSkeleton(GameSessionConfig.SelectedBombId)` (nếu `fullRosterCatalog != null`), không có thì fallback `bombCatalog`.

---

## 7. Bom Trượt (`PushBomb`) Đi Xuyên Qua Nhân Vật & Quái Vật
- **File & dòng lỗi:** `Bomb/Bomb.cs:105-120`
  - Khi `_isSliding == true`, code chỉ kiểm tra `grid.IsWalkable(nextCell, ignoreBombs: false)`, không kiểm tra có `UnitStats` hoặc `MonsterController` đứng chắn ở `nextCell` hay không.
- **Cách sửa chuẩn:**
  - Trước khi di chuyển bom sang `nextCell`, kiểm tra nếu bất kỳ `UnitStats` còn sống (`IsAlive`) hoặc `MonsterController` còn sống (`IsAlive`) đang đứng ở `nextCell` thì dừng trượt (`_isSliding = false`) và snap về tâm ô `_cell`.

---

## 8. `MonsterSpawner` Chưa Hỗ Trợ Đủ 28 Quái/Boss (`monster/16..28`)
- **File & dòng lỗi:** `Monster/MonsterSpawner.cs:35,122-125,208-216`
  - `IsBossMonsterId(int id)` mới chỉ kiểm tra `3, 6, 9, 12, 15` (thiếu 2 Boss Đảo 5 & Đảo 6 là `25` và `28` đã chuẩn bị ở `UI_13`).
- **Cách sửa chuẩn:**
  - Mở rộng `IsBossMonsterId(int id)` thêm `25` và `28`, bổ sung tên hiển thị trong `GetBossDisplayName(int id)` cho `25` (`"Boss 25"`) và `28` (`"Boss Earless"`), và hỗ trợ mảng `monsterSkeletons` dài đủ 28 phần tử (hoặc kẹp biên an toàn khi chưa import `UI_13`).

---

## 9. Lỗ Hổng Tự Cứu Bằng Phím `R` & Kẹt Trạng Thái `BURNING` Khi Chơi Đơn
- **File & dòng lỗi:** `Player/PlayerController.cs:115` & `Player/UnitStats.cs:447`.
  - Bấm `R` tự hồi sinh ngay giữa trận đấu thật bất cứ lúc nào.
  - Khi chơi solo (không có đồng đội `teamId == 0` nào khác còn sống), người chơi hết máu vẫn bị kẹt trong trạng thái `HELP!!!` 5 giây vô ích.
- **Cách sửa chuẩn:**
  1. Trong `PlayerController.cs`: khóa phím tự cứu debug vào `#if UNITY_EDITOR` và yêu cầu tổ hợp `Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.R)`.
  2. Trong `UnitStats.TakeDamage()`: chỉ gọi `EnterBurning()` khi còn ít nhất **1 đồng đội còn sống khác** (`teamId == 0 && u != this && u.IsAlive`) có thể chạy tới cứu; nếu chơi đơn thì tử vong ngay và kết thúc trận gọn gàng.

---

## 10. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. `Unity Console = 0 errors`.
2. Kiểm thử Play Mode xác nhận đủ 5 kịch bản logic:
   - Boss tấn công không tự mất máu / không giết quái cùng phe.
   - Quái di chuyển 4 hướng quanh vật cản & nhận sát thương/đóng băng từ kỹ năng Hero/Pet.
   - Hết giờ ở Chiến dịch PvE = `Lose`, Boss Thế Giới = `Win`, Zombie = `Win` (nếu còn người sống).
   - Kỹ năng `Pet 8 (Lân Lửa)` không gây sát thương lên người chơi & đồng đội.
   - Trong 2v2, kỹ năng tấn công Hero/Pet không đánh nhầm `Ally_Bot`.
3. Chụp 2 ảnh xác minh lưu tại `Assets/Screenshots/`:
   - `logic01_battle_boss_and_monsters.png` (trận PvE Boss không còn Bot địch PvP thừa, quái di chuyển 4 hướng).
   - `logic01_battle_skills_and_stats.png` (chỉ số MaxHp/AttackPower trong trận đã cộng đủ Hero + Pet + UFO + Gadget + Cosmetic, skin Trang phục khớp).
4. Viết báo cáo ngắn tại `_handoff/03_done/LOGIC_01_report.md` và cập nhật `LOGIC_01` → `DONE` trên `00_BOARD.md`.
