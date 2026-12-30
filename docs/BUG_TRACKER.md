# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 4 Verified → Loop 5 Fixing BUG-011/012 & 3 CS0618 Warnings)

| ID | Mức độ | Mô tả | Nguyên nhân gốc | File / Thành phần | Worker | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|---|---|
| `BUG-011` | `P0` | Quái gây sát thương **mỗi frame** trong `Update()` khi trùng ô với Player (chết tức thì ở 60 FPS) | Không có `contactDamageCooldown` trong `MonsterController.cs:152-164` | `Assets/_Project/Scripts/Monster/MonsterController.cs` | 13 (`T-501`) | Thêm cooldown `1.0s` cho va chạm & Burning execute, không tụt HP theo FPS | `IN_PROGRESS` |
| `BUG-012` | `P1` | Độc Tinh Thạch trừ cố định `2 + level` HP (lệch mô tả `10/20/35/50/70%`) và bỏ qua đồng đội | Công thức tạm `2 + level` chỉ áp lên `playerStats` | `Assets/_Project/Scripts/Core/GameManager.cs:236-246` | 13 (`T-501`) | `ComputeMaterialPoisonDamage(maxHp, level)` tỉ lệ theo `maxHp` & level, áp đội 0, Unit Test #12 PASS | `IN_PROGRESS` |
| `BUG-013` | `P2` | 3 dòng `TextureImporter.spritesheet` sinh warning `CS0618` trên Unity 6 | API cũ trong 2 Editor Builder | `P18AuthenticArtBuilder.cs:77,103`, `UI13ExplorationRoomBossBuilder.cs:342` | 14 (`T-502`) | 0 compiler warnings & 0 errors trong Unity Console | `IN_PROGRESS` |
| `BUG-008` | `P1` | `ClaimOnlineReward()` spam cộng `2,000 Gold + 10 Gem` vô hạn | Thiếu cooldown timestamp | `Assets/_Project/Scripts/UI/LobbySceneController.cs` | 13 (`T-401`) | Cooldown `300s`, Test #11 `LobbyOnlineReward_EnforcesCooldownAfterClaim` PASS | `VERIFIED` |
| `BUG-009` | `P1` | Shop Bom cho mua trùng bom đã sở hữu & trừ `price * qty` | Thiếu check `IsBombOwned` & ép `qty = 1` | `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs` | 13 (`T-401`) | Chặn mua trùng Bom, ép `qty = 1` cho đồ duy nhất | `VERIFIED` |
| `BUG-010` | `P1` | Shop Gadget trừ tiền khi đầy 6 ô & cho mua >1 nhưng chỉ gắn 1 | Không check ô trống trước khi trừ Gold | `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs` | 13 (`T-401`) | Check ô trống trước khi trừ Gold, ép `qty = 1` | `VERIFIED` |
| `BUG-007` | `P2` | `GridManager.caltropsSprite`/`pitSprite` null trên `BattleScene.unity` | Chưa gán sprite gốc | `Assets/_Project/Scenes/BattleScene.unity` | 14 (`T-302`) | Gán `nail.png`/`Pit.png`, Save scene, 0 errors | `VERIFIED` |
| `BUG-005` | `P1` | `ApplySlow` & `ApplySpeedBoost` ghi đè chung `SpeedMultiplier` | Dùng chung 1 float | `Assets/_Project/Scripts/Player/UnitStats.cs` | 13 (`T-201`) | Tách `_slowFactor`/`_boostFactor`, Test PASS | `VERIFIED` |
| `BUG-006` | `P1` | `BattleHUD.GoToNextCampaignStage` bỏ qua `TrySpendStamina` false | Thiếu check bool & `GetStageEnergyCost` | `Assets/_Project/Scripts/UI/BattleHUD.cs` | 13 (`T-201`) | Check bool & dùng `GetStageEnergyCost`, Test PASS | `VERIFIED` |
| `BUG-003` | `P2` | Missing Script & Console trên 3 scene | Baseline audit | 3 Scenes (1,944 GameObjects) | 14 (`T-102`) | 0 Missing Scripts, 0 Console Errors | `VERIFIED` |
