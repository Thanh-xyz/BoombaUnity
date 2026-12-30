# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 14 Completed — **34/34 BUGS FIXED/VERIFIED, 0 OPEN P0/P1**)

| ID | Mức độ | Mô tả | File / Thành phần | Worker | Trạng thái |
|---|---|---|---|---|---|
| `BUG-037` | `P2` | `LoginSceneController.OnConfirmCharacter` không giới hạn độ dài tên hoặc lọc ký tự điều khiển | `LoginSceneController.cs` | 14 (`T-1402`) | `FIXED` |
| `BUG-036` | `P2` | `AudioManager.ToggleSfx()` không mute/stop `sfxSource` ngay khi tắt SFX | `AudioManager.cs` | 14 (`T-1402`) | `FIXED` |
| `BUG-035` | `P1` | `PlayerEconomy` cộng Gold/Gem/Stamina/SweepTickets/UserExp không chống tràn `int` & thiếu trần cấp 99 | `PlayerEconomy.cs` | 14 (`T-1402`) | `FIXED` |
| `BUG-034` | `P2` | `MailPanelController` không disable `claimSelectedButton` khi thư đã nhận/trống và không reset `_selectedMailId` | `MailPanelController.cs` | 15 (`T-1303`) | `VERIFIED` |
| `BUG-033` | `P1` | `RankSystem.TryClaimRankMilestone` khóa cờ nhận trước khi cộng thưởng; thiếu `RecordPvpDraw()` tách riêng PvP hòa | `RankSystem.cs` | 14 (`T-1302`) | `FIXED` |
| `BUG-032` | `P2` | `GameManager` bật PvP Sudden Death (rơi khối) nhầm trong chế độ Zombie (`SelectedMode == 3`) và Hoạt động | `GameManager.cs` | 13 (`T-1301`) | `FIXED` |
| `BUG-031` | `P2` | `PetFoodPanelController` không khóa `_pendingPetId`, đổi Pet trước khi xác nhận sẽ cộng EXP nhầm Pet | `PetFoodPanelController.cs` | 15 (`T-1203`) | `VERIFIED` |
| `BUG-030` | `P2` | `MonsterSpawner` tăng `spawned` kể cả khi `SpawnNormalInternal`/`SpawnBossInternal` trả `null` | `MonsterSpawner.cs` | 13 (`T-1201`) | `FIXED` |
| `BUG-029` | `P1` | `CampaignPanelController.QuickSweep` bỏ qua giới hạn lượt ngày `times_atk` và không tăng lượt đã dùng | `CampaignPanelController.cs` | 14 (`T-1202`) | `FIXED` |
| `BUG-028` | `P1` | `CampaignPanelController.QuickSweep` không kiểm tra `IsStageUnlocked(_selectedStageId)` | `CampaignPanelController.cs` | 14 (`T-1202`) | `FIXED` |
| `BUG-027` | `P2` | `BattleConsumableController` fallback ID lạ sang Bình cứu hỏa & vẫn trừ lượt Giày nhảy/lướt khi thiếu `PlayerController` | `BattleConsumableController.cs` | 13 (`T-1101`) | `VERIFIED` |
| `BUG-026` | `P1` | `CraftPanelController.CraftTier` không kiểm tra `fromTier` trong dải `1..2`, cho tạo bậc ngoài hệ thống | `CraftPanelController.cs` | 15 (`T-1103`) | `FIXED` |
| `BUG-025` | `P1` | `LuckyBoxPanelController.OpenGoldBox`/`OpenGemBox` tính sai giá hoặc trừ tiền không thưởng khi `count` khác `1`/`10` | `LuckyBoxPanelController.cs` | 15 (`T-1103`) | `FIXED` |
| `BUG-024` | `P1` | Pet 10 (Heo Hớn `Rải bomb`) chỉ đặt cố định 5 bom thay vì `5 + số bom hiện có` theo `pet.txt` | `PetSkillController.cs` | 13 (`T-1001`) | `VERIFIED` |
| `BUG-023` | `P1` | Pet 7 (Trâu Chọi `Trâu húc`) nổ tức thời thiếu 2s kích hoạt & dùng `3.5f` thay vì 3 ô | `PetSkillController.cs` | 13 (`T-1001`) | `FIXED` |
| `BUG-022` | `P1` | Pet 6 (Ngựa Bảnh `Đứng hình`) đóng băng tức thời thiếu 2s kích hoạt & dùng `4.5f` thay vì 4 ô | `PetSkillController.cs` | 13 (`T-1001`) | `FIXED` |
| `BUG-021` | `P1` | Pet 4 (Gấu Tồ `Bomb hóa lá`) hồi cố định 20% MaxHP thay vì hấp thụ 20% sát thương bom trong phạm vi 2 ô | `PetSkillController.cs` | 13 (`T-1001`) | `FIXED` |
| `BUG-020` | `P1` | Bấm tab Knockout tự gọi `SetTournamentStage(GROUP_8)` cho phép bỏ vòng bảng & farm thưởng Knockout vô hạn | `ArenaPanelController.cs`, `ArenaTournamentManager.cs` | 13 (`T-901`) | `VERIFIED` (Test #14 PASS) |
| `BUG-015` | `P1` | `Bomb.ThrowInDirection()` không check `IsOccupiedByUnitOrMonster()` & không `ClearRadarPreview()` lúc bay | `Bomb.cs` | 13 (`T-801`) | `VERIFIED` |
| `BUG-016` | `P1` | `FireTrailPatch` tick sau khi kết trận & đẻ chồng nhiều patch cùng cell | `PetSkillController.cs` | 14 (`T-802`) | `VERIFIED` |
| `BUG-017` | `P2` | `PetFollower` đổi Fly/Follower → Mount không reset `_baseVisualPos` & không hủy `_jumpRoutine` | `PetFollower.cs` | 14 (`T-802`) | `VERIFIED` |
| `BUG-018` | `P1` | `BotController.TrySafePlaceBomb()` cho BFS đi xuyên qua `hypotheticalBlast` | `BotController.cs` | 13 (`T-801`) | `VERIFIED` |
| `BUG-019` | `P2` | SFX gốc `PlayAlert`, `PlayLens`, `PlayBombInvisible` chưa có caller gameplay | `GameManager`, `BossController`, `BattleConsumableController`, `PetSkillController` | 14 (`T-802`) | `VERIFIED` |
| `BUG-014` | `P1` | `ClanManager.RecordWarClanBattle` cộng điểm cổng & Gold dù `!HasClan` | `ClanManager.cs` | 13 (`T-601`) | `VERIFIED` (Test #13 PASS) |
| `BUG-011` | `P0` | Quái gây sát thương mỗi frame trong `Update()` ở 60 FPS khi trùng ô | `MonsterController.cs` | 13 (`T-501`) | `VERIFIED` |
| `BUG-012` | `P1` | Độc Tinh Thạch trừ cố định `2 + level` HP và bỏ qua đồng đội | `GameManager.cs` | 13 (`T-501`) | `VERIFIED` (Test #12 PASS) |
| `BUG-013` | `P2` | 3 dòng `TextureImporter.spritesheet` sinh warning `CS0618` trên Unity 6 | `P18AuthenticArtBuilder.cs`, `UI13ExplorationRoomBossBuilder.cs` | 14 (`T-502`) | `VERIFIED` (0 warnings) |
| `BUG-008` | `P1` | `ClaimOnlineReward()` spam cộng `2,000 Gold + 10 Gem` vô hạn | `LobbySceneController.cs` | 13 (`T-401`) | `VERIFIED` (Test #11 PASS) |
| `BUG-009` | `P1` | Shop Bom cho mua trùng & trừ `price * qty` | `ShopAndSellPanelController.cs` | 13 (`T-401`) | `VERIFIED` |
| `BUG-010` | `P1` | Shop Gadget trừ tiền khi đầy 6 ô | `ShopAndSellPanelController.cs` | 13 (`T-401`) | `VERIFIED` |
| `BUG-007` | `P2` | `GridManager.caltropsSprite`/`pitSprite` null trên `BattleScene.unity` | `BattleScene.unity` | 14 (`T-302`) | `VERIFIED` |
| `BUG-005` | `P1` | `ApplySlow` & `ApplySpeedBoost` ghi đè chung `SpeedMultiplier` | `UnitStats.cs` | 13 (`T-201`) | `VERIFIED` (Test #9 PASS) |
| `BUG-006` | `P1` | `BattleHUD.GoToNextCampaignStage` bỏ qua `TrySpendStamina` false & hard-code `5` | `BattleHUD.cs` | 13 (`T-201`) | `VERIFIED` (Test #10 PASS) |
| `BUG-003` | `P2` | Quét Missing Script & Console trên 3 scene (1,944 GameObjects) | 3 Scenes | 14 (`T-102`) | `VERIFIED` (0 missing) |
