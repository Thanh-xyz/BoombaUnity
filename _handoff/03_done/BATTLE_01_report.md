# Báo Cáo Hoàn Thành — BATTLE_01 (Vật Phẩm Q/E, Intro Đếm Ngược, Sudden Death & Kill Feed)

- **Ngày hoàn thành:** 2026-12-29
- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, 5/5 kịch bản Play Mode `PASS`, đủ 3 ảnh xác minh)
- **Scene chỉnh sửa:** `Assets/_Project/Scenes/BattleScene.unity`

---

## 1. Phần A — 2 Ô Vật Phẩm Tiêu Hao Trong Trận (`Q` / `E`)

1. **[BattleConsumableController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Battle/BattleConsumableController.cs)** (tạo mới)
   - Đọc trực tiếp 2 ô trang bị từ `UfoManager.GetBattleItemSlot(0/1)` (`2` lượt/trận, cooldown `6s`), ánh xạ 6 hiệu ứng thật: `SelfRescueNeedle` (Kim Đâm tự cứu ngay cả khi `IsBurning == true`), `HealPotion` (+35% MaxHp), `ShieldScroll` (`ApplyShieldBuff(0.85f, 5f)` + `isShielded`), `SpeedBoots` (`ApplySpeedBoost(1.35f, 5f)`), `BombPowerUp` (`ApplyTempMaxBombs(6f)` + `ApplyRadarMaxRange(6f)`), `StealthCloak` (`ApplyInvisibilityMaxSpeed(5f)`).
   - Gọi `FloatingText.Spawn(...)` và `BattleHUD.Instance?.PushKillFeed(...)` mỗi khi sử dụng.
2. **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs)**
   - Bổ sung `ApplySpeedBoost(float mult, float duration)`, `ScaleMaxHp(float mult)` (cho Bang Chiến Cao Cấp), `ClearInvulnerability()`.
3. **[PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs)** & **[BotController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs)**
   - Nối phím tắt `Q`/`E` trước khối `if (_stats.IsBurning)` để Kim Đâm tự cứu hoạt động ngay khi đang bị nhốt bóng nước.
   - Khóa di chuyển người chơi & AI Bot trong suốt `GameManager.Instance.IsCountdownActive`.

---

## 2. Phần B & C — Intro Đếm Ngược, Sudden Death, Đối Thủ / Bang Chiến & HUD

1. **[GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs)**
   - Chọn map theo cổng Bang Chiến (`SelectedWarClanGateId` `1..11` ánh xạ vào `FeaturedMaps`).
   - Bổ sung `BuildSuddenDeathSpiral()` (xoắn ốc chiều kim đồng hồ từ ngoài vào trong, chừa vùng an toàn 3×3 ở tâm), `DropNextSuddenDeathBlock()` và `DropSuddenDeathBlock(Vector2Int)` (phá obstacle/bomb/pickup, đặt `HardWall` màu `#5A2A2A`, gây `999` sát thương nghiền nát đơn vị/quái đứng đè ô, kích `CameraShake.Instance?.Shake(0.12f, 0.06f)`).
2. **[GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs)**
   - Intro Countdown `3 - 2 - 1 - CHIẾN!` (`IsCountdownActive`, `OnCountdownTick`, `StartIntroCountdown()`, `SkipIntroCountdown()`), khóa trừ `TimeRemaining` khi đang đếm ngược.
   - Sudden Death 30s cuối PvP (`IsSuddenDeathActive`, `SuddenDeathBlocksDropped`, `OnSuddenDeathStarted`, `TriggerSuddenDeathNow()`, rơi mỗi `0.45s`).
   - Nối `MatchedOpponentHeroId` cho `botStats` và tăng HP `×1.35f` khi `SelectedWarClanGateId > 0 && IsWarClanSuperMode`.
3. **[BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs)** & **[BattlePolishBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Editor/BattlePolishBuilder.cs)**
   - Thêm `BattleHUD.Instance`, 2 nút tròn `[Q]`/`[E]` kèm cooldown overlay & số lượt, `CountdownBanner` (`fontSize=84`), `KillFeedPanel` (`PushKillFeed`, tự hiện cảnh báo Sudden Death), và `botNameText` hiển thị `MatchedOpponentName`.
   - MenuItem `BoomBa/Vertical Slices/Build BATTLE_01 Battle Polish` (idempotent) đã chạy và lưu `BattleScene.unity`.

---

## 3. Kết Quả Kiểm Thử Play Mode (5/5 PASS)

| Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|
| **Test 1 — Intro Countdown** | **PASS** | `IsCountdownActive == True`, `CountdownBanner` hiển thị `"3"`, đồng hồ trận bị khóa; gọi `SkipIntroCountdown()` → `IsCountdownActive == False`, banner ẩn. |
| **Test 2 — 2 Ô Vật Phẩm (`Q`/`E` & Kim Đâm)** | **PASS** | `EnterBurning()` → `TryUseSlot(0)` (Kim Đâm) cứu sống ngay (`IsBurning=False`, charges `2→1`, CD `>0`); giảm HP xuống `25` → `TryUseSlot(1)` (Bình Máu) hồi đúng `+44` (`+35% MaxHp`, lên `69`, charges `2→1`). |
| **Test 3 — Sudden Death Spiral** | **PASS** | `TriggerSuddenDeathNow()` → `IsSuddenDeathActive=True`, `blocks>=1`, ô rơi thành `CellType.HardWall`; rơi khối đá lên ô có Bot đứng đè gây sát thương nghiền nát (`crush=True`). |
| **Test 4 — Nối Đối Thủ Ghép Trận** | **PASS** | Đặt `MatchedOpponentName="VuaBom_VN"` → `BattleHUD.botNameText.text == "VuaBom_VN"`. |
| **Test 5 — Kill Feed** | **PASS** | `PushKillFeed("Bạn đã hạ gục VuaBom_VN!")` → `killFeedPanel.activeSelf == True` và `killFeedText.text` khớp chính xác. |

- **Unity Console:** `0 errors`.

---

## 4. Ảnh Xác Minh

- [BATTLE01_countdown_hud.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLE01_countdown_hud.png)
- [BATTLE01_consumables_slots.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLE01_consumables_slots.png)
- [BATTLE01_sudden_death.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLE01_sudden_death.png)
