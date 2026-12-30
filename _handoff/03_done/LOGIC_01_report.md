# Báo cáo hoàn thành LOGIC_01 — Chuẩn Hóa 10 Lỗi Logic Trận Đấu Cốt Lõi

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã kiểm thử đủ 5 kịch bản Play Mode & chụp đủ 2 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Các lỗi logic đã sửa triệt để
1. **Boss & Pet 8 tự đánh mình / đồng đội:**
   - [BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs) & [BlastEffect.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BlastEffect.cs): bổ sung `hitMonsters`, `immuneUnit`, `immuneTeamId` cho `SpawnCrossExplosion` → `BlastEffect.Initialize` → `CheckUnitHits()`.
   - [BossController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/BossController.cs): đòn đánh Boss gọi `hitMonsters: false`.
   - [PetSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PetSkillController.cs): `case 8` (Lân Lửa) gọi `immuneUnit: _ownerStats, immuneTeamId: _ownerStats.teamId`.
2. **Kỹ năng Hero/Pet bỏ qua Quái/Boss & dùng `isPlayer` thay vì `teamId`:**
   - [HeroSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/HeroSkillController.cs) (`case 6` Tiên cá) & [PetSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PetSkillController.cs) (`case 3, 5, 6, 7` + `DamageEnemiesAtCell`): đổi sang so sánh `teamId`, tác động trực tiếp lên `MonsterController.AllMonsters` (`TakeDamage`, `ApplyFreeze`, `ApplySlow`).
   - [MonsterController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterController.cs): bổ sung `ApplyFreeze(float)` & `ApplySlow(float, float)` (tôn trọng `BossController.IsImmortalShielded`).
3. **Quái di chuyển 4 hướng & chạm đồng đội `teamId == 0`:**
   - [MonsterController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterController.cs): chuyển sang lưới 4 hướng `Vector2Int`, né ô nguy hiểm (`grid.IsCellDangerous(c)`), đuổi đơn vị `teamId == 0` gần nhất, tránh quay đầu 180°, phát đúng `Run_Top/Run_Down/Run_Right` (fallback `Idle_Down`), và kiểm tra va chạm theo `u.teamId != 0`.
4. **Rò Bot địch PvP trong PvE, Hết giờ & Công thức Sao:**
   - [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs): tắt `botStats` trong PvE thuần; chia nhánh hết giờ chuẩn (World Boss = `Win`, Chiến dịch/Boss PvE = `Lose`, Zombie = `Win` nếu còn người sống `teamId == 0 && !isZombie`, PvP = so tổng HP theo đội); sửa `ComputeStars(result, timeRemaining, totalDuration)` theo tỉ lệ `>= 60%` (3★) / `>= 30%` (2★) / 1★.
5. **Thiếu chỉ số Pet, UFO & Skin Trang phục khi vào trận:**
   - [UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs): cộng thêm `UfoManager.GetTotalBonusHp/Atk()` và chỉ số Pet đang trang bị (`HeroDatabaseLoader.GetPetById` + `PlayerEconomy.GetPetLevel`).
   - [HeroSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/HeroSkillController.cs): gắn `fullRosterCatalog` (`FullEquipRosterCatalog.asset`) để áp dụng đúng Spine Trang phục đang chọn (`CosmeticBonusManager.GetActiveSkin().id`) khi vào `BattleScene`.
6. **VFX nổ Ngũ hành & 67 Bom:**
   - [BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs): sửa `PickExplosionVfx(int atkElement)` dùng `elementExplosionVfx` và ưu tiên `fullRosterCatalog.GetBombSkeleton(SelectedBombId)`.
7. **Bom trượt (`PushBomb`) dừng trước nhân vật & quái vật:**
   - [Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs): kiểm tra `IsOccupiedByUnitOrMonster(grid, nextCell)` để dừng trượt và snap tâm ô.
8. **`MonsterSpawner` hỗ trợ đủ 28 Quái/Boss:**
   - [MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs): mở rộng `IsBossMonsterId` & `GetBossDisplayName` cho Boss `25` (`Boss 25`) và `28` (`Boss Earless`), gán đủ 28 Spine qua [Logic01BattleSceneWirer.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/Logic01BattleSceneWirer.cs).
9. **Khóa phím `R` debug & tránh kẹt `BURNING` khi chơi đơn:**
   - [PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs): khóa tự cứu vào `#if UNITY_EDITOR` + `LeftControl + R`.
   - [UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs): chỉ gọi `EnterBurning()` khi còn ít nhất 1 đồng đội `teamId == teamId` khác còn sống.

## 2. Kết quả kiểm thử Play Mode (5 kịch bản) & Ảnh xác minh
- `Unity Console`: **0 errors**.
- Kịch bản PvE `Boss_28` (`Boss Earless`): `botHidden=True`, `bossHp=260->260` (Boss không tự mất máu khi đánh), `monsters=4`, `frozen=True` (Pet 6 đóng băng quái), `playerHp=555->555` (Pet 8 Lân Lửa không tự đánh người chơi), `maxHp=555, atk=696`.
- Kịch bản 2v2: `allyHp=45->45` (Pet 7 & Pet 8 không đánh nhầm `Ally_Bot`), `skin=Player3_SkeletonData` (đổi đúng trang phục Giáng sinh vào trận), `stars60s=3/2/1`.
- Ảnh chụp:
  - `Assets/Screenshots/logic01_battle_boss_and_monsters.png`
  - `Assets/Screenshots/logic01_battle_skills_and_stats.png`
