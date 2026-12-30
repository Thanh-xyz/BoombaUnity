# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 3 Verified → Loop 4 Fixing BUG-008/009/010)

| ID | Mức độ | Mô tả | Nguyên nhân gốc | File / Thành phần | Worker | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|---|---|
| `BUG-008` | `P1` | `LobbySceneController.ClaimOnlineReward()` cộng `2,000 Gold + 10 Gem` mỗi lần bấm không có cooldown → spam nhận vô hạn | Thiếu kiểm tra timestamp/trạng thái cooldown | `Assets/_Project/Scripts/UI/LobbySceneController.cs:311-315` | 13 (`T-401`) | Thêm cooldown 300s (lưu `PlayerPrefs`), Unit Test #11 PASS | `IN_PROGRESS` |
| `BUG-009` | `P1` | Shop Bom cho mua bom đã sở hữu và cho chọn `qty` tới 10, trừ `price * qty` nhưng chỉ đặt cờ sở hữu `= 1` | Không chặn `IsBombOwned` và không ép `qty = 1` cho đồ duy nhất | `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs:343-351` | 13 (`T-401`) | Chặn mua lại bom đã sở hữu, ép `qty = 1` cho Hero/Pet/Bom/Skin | `IN_PROGRESS` |
| `BUG-010` | `P1` | Shop Gadget trừ `price * qty` nhưng chỉ gắn 1 Gadget vào ô trống đầu tiên; khi đủ 6 ô vẫn trừ tiền & báo thành công | Không kiểm tra ô trống trước khi trừ tiền | `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs:435-450` | 13 (`T-401`) | Chặn mua khi 6 ô đầy (không trừ tiền), ép `qty = 1` | `IN_PROGRESS` |
| `BUG-007` | `P2` | `GridManager.caltropsSprite` và `GridManager.pitSprite` bị `null` trong `BattleScene.unity` | Chưa gán sprite gốc `nail.png` & `Pit.png` | `Assets/_Project/Scenes/BattleScene.unity` | 14 (`T-302`) | Đã gán qua `unityMCP`, Save scene, 0 Console errors | `VERIFIED` |
| `BUG-005` | `P1` | `ApplySlow` và `ApplySpeedBoost` ghi đè chung 1 biến `SpeedMultiplier` | Dùng chung 1 float cho 2 timer | `Assets/_Project/Scripts/Player/UnitStats.cs` | 13 (`T-201`) | Tách `_slowFactor` & `_boostFactor`; Unit Test PASS | `VERIFIED` |
| `BUG-006` | `P1` | `BattleHUD.GoToNextCampaignStage` bỏ qua `TrySpendStamina` false & hard-code `5` | Thiếu check bool & `GetStageEnergyCost` | `Assets/_Project/Scripts/UI/BattleHUD.cs` | 13 (`T-201`) | Dùng `GetStageEnergyCost`, chặn khi thiếu stamina; Unit Test PASS | `VERIFIED` |
| `BUG-003` | `P2` | Quét Missing Script & Console trên 3 scene (`LoginScene`, `LobbyScene`, `BattleScene`) | Baseline audit | 3 Scenes (1,944 GameObjects) | 14 (`T-102`) | 0 Missing Scripts, 0 Console Errors | `VERIFIED` |
