# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 2 Verified → Loop 3 Running)

| ID | Mức độ | Mô tả | Nguyên nhân gốc | File / Thành phần | Worker | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|---|---|
| `BUG-005` | `P1` | `ApplySlow` và `ApplySpeedBoost` ghi đè chung 1 biến `SpeedMultiplier`, khi 1 hiệu ứng hết trước thì hệ số hiệu ứng kia bị kẹt sai | Dùng 1 float `SpeedMultiplier` chung cho cả 2 timer | `Assets/_Project/Scripts/Player/UnitStats.cs` | 13 (`T-201`) | Tách `_slowFactor` & `_boostFactor`; `UnitStats_SlowAndSpeedBoost_DoNotClobberEachOther` PASS (10/10 tests) | `VERIFIED` |
| `BUG-006` | `P1` | `BattleHUD.GoToNextCampaignStage` bỏ qua `false` từ `TrySpendStamina(5)` và hard-code `5` thay vì `1` cho Ải Thường | Thiếu check bool & chưa dùng `GetStageEnergyCost` | `Assets/_Project/Scripts/UI/BattleHUD.cs` | 13 (`T-201`) | Dùng `CampaignPanelController.GetStageEnergyCost`, chặn khi thiếu stamina; `CampaignPanel_GetStageEnergyCost_MatchesMapTxt` PASS | `VERIFIED` |
| `BUG-007` | `P2` | `GridManager.caltropsSprite` và `GridManager.pitSprite` đang `null` trong serialization của `BattleScene.unity` | Chưa gán trực tiếp sprite `nail.png` & `Pit.png` | `Assets/_Project/Scenes/BattleScene.unity` | 14 (`T-302`) | Gán sprite gốc qua `unityMCP`, Save scene, Console = 0 errors | `IN_PROGRESS` |
| `BUG-001` | `P1` | `MermaidHypnosisZone` & fallback lửa Pet còn nhánh procedural sprite | Chờ đối chiếu ma trận VFX/Skills (`T-303`) | `HeroSkillController.cs`, `PetSkillController.cs` | 15 (`T-303`) | Lập bảng đối chiếu 7 Hero / 11 Pet / 11 Item chuẩn DB gốc | `OPEN` |
| `BUG-003` | `P2` | Quét Missing Script & Console trên 3 scene (`LoginScene`, `LobbyScene`, `BattleScene`) | Baseline audit | 3 Scenes (1,944 GameObjects) | 14 (`T-102`) | 0 Missing Scripts, 0 Console Errors | `VERIFIED` |
