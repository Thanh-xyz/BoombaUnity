# Báo cáo hoàn thành P07 — Tiến trình Kinh tế (`Gold/Gem/EXP`), Nâng cấp (`Hero/Bom/Pet`), Quà 7 ngày & Mở rộng Đội hình (`3.4.02`)

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D, Spine `3.4` Runtime)
- **Trạng thái Unity Console:** **0 errors**

## 1. Tài nguyên & File đã tạo / cập nhật
### Asset sạch (100% Spine `3.4.02`, không copy `.meta`/`.asset`/`.mat`)
- Copy **Hero 7 (`Sóc`)**, **Pets `7..11`** (`Trâu Chọi`, `Lân Lửa`, `Tinh Linh`, `Heo Hớn`, `Rồng HP`), **Bombs `9..15`**, **3 Spine VFX** (`levelup`, `bomb_upgrade`, `open_card`) và **19 icon** tương ứng — tất cả đã tạo Material URP 2D (`Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`), `AtlasAsset` và `SkeletonDataAsset`.
- Tạo `Hero_7.asset` và `Pet_7..11.asset`.

### Script mới tạo & cập nhật
- `Assets/_Project/Scripts/Core/PlayerEconomy.cs`: lưu/tải `Gold` (`100,000`), `Gem` (`500`), `UserLevel/Exp`, `HeroLv/BombLv/PetLv`, đọc `upgrade_bomb.json` & `login_7_days.json`, công thức `ExpHeroUpLevel` / `ExpUserUpLevel` / `ExpPetUpLevel`, `TryUpgradeHero/Bomb/Pet`, `ClaimDailyReward`.
- `Assets/_Project/Scripts/UI/UpgradePanelController.cs` & `DailyRewardPanelController.cs`: Popup Nâng Cấp (Hero/Bom/Pet + VFX `levelup`/`bomb_upgrade` + `levelUp.ogg`) và Popup Quà 7 Ngày (`open_card` VFX + `GetGold.ogg`).
- Mở rộng `EquipPanelController.cs` (phân trang hiển thị đủ **7 Hero / 15 Bom / 11 Pet**), `LobbySceneController.cs` (thanh `Gold/Gem/Lv/EXP`), `HeroSkillController.cs` (Hero `7` Sóc — lướt Tốc hành + `ResetCooldown()`), `PetSkillController.cs` (Pets `7..11`), `UnitStats.cs` (`HeroLv`, `IsInvisible`, `ApplySlow`), `Bomb.cs` (`BombLv` từ `PlayerEconomy`), `GameManager.cs` & `BattleHUD.cs` (thưởng `Gold` & `EXP` cuối trận).
- `Assets/_Project/Editor/P07RosterUpgradeBuilder.cs` (`BoomBa/P07/Build Expanded Roster & Upgrade UI`).

## 2. Kết quả kiểm thử Play Mode
- **Quà 7 ngày:** Nhận Ngày 1 thành công (`Gold: 100,000 → 150,000`, phát VFX `open_card`).
- **Mở rộng đội hình:** Preview **Hero 7 (Sóc)**, **Pet 11 (Rồng HP)**, **Bom 15** đều `valid = True`, không hồng shader.
- **Nâng cấp Bom 1:** `Lv.1 → Lv.2`, trừ đúng `25,000 Gold` (`150,000 → 125,000`), `ATK: 100 → 125`, phát VFX `bomb_upgrade` + `levelUp.ogg`.
- **Thưởng cuối trận:** Thắng trong `BattleScene` cộng đúng `+1,000 Gold` (`125,000 → 126,000`) & `+100 EXP`, hiển thị trên `EndGamePanel`.
- Ảnh chụp xác nhận: `Assets/Screenshots/p07_upgrade_daily.png`.
- **Unity Console:** `0 errors`.
