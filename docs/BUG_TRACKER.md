# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 5 Verified → Loop 6 Fixing BUG-014)

| ID | Mức độ | Mô tả | Nguyên nhân gốc | File / Thành phần | Worker | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|---|---|
| `BUG-014` | `P1` | `ClanManager.RecordWarClanBattle` cộng điểm cổng & 800/3,000 Gold dù người chơi chưa gia nhập bang (`!HasClan`) | Chỉ check `HasClan` ở dòng cộng EXP (L364), bỏ sót ở đầu hàm | `Assets/_Project/Scripts/Core/ClanManager.cs:353-366` | 13 (`T-601`) | Guard `if (!HasClan) return;` ngay đầu hàm + Unit Test #13 PASS | `IN_PROGRESS` |
| `BUG-011` | `P0` | Quái gây sát thương mỗi frame trong `Update()` ở 60 FPS khi trùng ô | Thiếu `contactDamageCooldown` | `Assets/_Project/Scripts/Monster/MonsterController.cs` | 13 (`T-501`) | Cooldown `1.0s` cho va chạm & Burning execute, compile 0 errors | `VERIFIED` |
| `BUG-012` | `P1` | Độc Tinh Thạch trừ cố định `2 + level` HP và bỏ qua đồng đội | Công thức tạm chỉ áp `playerStats` | `Assets/_Project/Scripts/Core/GameManager.cs` | 13 (`T-501`) | `ComputeMaterialPoisonDamage` theo `% MaxHp` & level, áp đội 0; Test #12 PASS | `VERIFIED` |
| `BUG-013` | `P2` | 3 dòng `TextureImporter.spritesheet` sinh warning `CS0618` trên Unity 6 | API cũ trong 2 Editor Builder | `P18AuthenticArtBuilder.cs`, `UI13ExplorationRoomBossBuilder.cs` | 14 (`T-502`) | **0 compiler warnings & 0 errors** trong Unity Console | `VERIFIED` |
| `BUG-008` | `P1` | `ClaimOnlineReward()` spam cộng `2,000 Gold + 10 Gem` vô hạn | Thiếu cooldown timestamp | `LobbySceneController.cs` | 13 (`T-401`) | Cooldown `300s`, Test #11 PASS | `VERIFIED` |
| `BUG-009` | `P1` | Shop Bom cho mua trùng & trừ `price * qty` | Thiếu check `IsBombOwned` & `qty = 1` | `ShopAndSellPanelController.cs` | 13 (`T-401`) | Chặn mua trùng, ép `qty = 1` | `VERIFIED` |
| `BUG-010` | `P1` | Shop Gadget trừ tiền khi đầy 6 ô | Không check ô trống trước trừ Gold | `ShopAndSellPanelController.cs` | 13 (`T-401`) | Check ô trống trước trừ Gold, ép `qty = 1` | `VERIFIED` |
| `BUG-007` | `P2` | `GridManager.caltropsSprite`/`pitSprite` null trên `BattleScene.unity` | Chưa gán sprite gốc | `BattleScene.unity` | 14 (`T-302`) | Gán `nail.png`/`Pit.png`, 0 errors | `VERIFIED` |
| `BUG-005` | `P1` | `ApplySlow` & `ApplySpeedBoost` ghi đè chung `SpeedMultiplier` | Dùng chung 1 float | `UnitStats.cs` | 13 (`T-201`) | Tách `_slowFactor`/`_boostFactor`, Test PASS | `VERIFIED` |
| `BUG-006` | `P1` | `BattleHUD.GoToNextCampaignStage` bỏ qua `TrySpendStamina` false | Thiếu check bool & `GetStageEnergyCost` | `BattleHUD.cs` | 13 (`T-201`) | Check bool & `GetStageEnergyCost`, Test PASS | `VERIFIED` |
| `BUG-003` | `P2` | Quét Missing Script & Console trên 3 scene | Baseline audit | 3 Scenes (1,944 GO) | 14 (`T-102`) | 0 Missing Scripts, 0 Console Errors | `VERIFIED` |
