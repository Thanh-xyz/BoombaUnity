# PARITY_01 — Chuẩn Hóa Đồ Họa & Logic `BattleScene` + `PopupEndGame` Giống Game Gốc

> **Loại gói:** Parity Audit & Polish #1 (**Phát hiện trực tiếp từ ảnh chụp thực tế `BATTLE01`, `BATTLE03`, `DUNGEON01`**).  
> **Mục tiêu:** Sửa dứt điểm **7 lỗi chồng lấn UI & dữ liệu giả ở `BattleScene` / `PopupEndGame`** để trận đấu sắc nét, sạch sẽ và chuẩn xác như game gốc Boom Bá Online.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/PARITY_01_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Toàn bộ sprite cần dùng đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`:
- `common/background/bgr_content_16.png` (nền kem ấm cho `PopupEndGame` thay hộp trắng tinh)
- `effect/mask_round.png` & `common/border/round_border1.png` (2 nút tròn `[Q]` & `[E]`)

---

## Phần A — Sửa Dữ Liệu Thật & Layer `PopupEndGame` (`GameManager.cs` + `BattleHUD.cs`)

### A1. Lưu biến thưởng Cúp & Gem thật (`GameManager.cs`)
Trong [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs):
1. Thêm 2 property public:
   ```csharp
   public int LastRewardGem { get; private set; }
   public int LastTrophyDelta { get; private set; }
   ```
2. Trong `FinalizeEndMatch(MatchState result)`:
   - Khởi tạo `LastRewardGem = 0; LastTrophyDelta = 0;`.
   - Khi gọi `RankSystem.RecordPvpResult(result == MatchState.Win)` (chỉ ở PvP xếp hạng, không Practice, không PvE):
     ```csharp
     LastTrophyDelta = RankSystem.RecordPvpResult(result == MatchState.Win);
     ```
   - *(Đảm bảo ở ải Chiến dịch PvE, Luyện Tập, Đi Săn, Tinh Thạch thì `LastTrophyDelta == 0` — không hiện `+25` giả!)*

### A2. Sửa `BattleHUD.HandleMatchEnded` (`BattleHUD.cs`)
Trong [BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs#L515-L600):
1. **Chống đè nút lên `PopupEndGame`:**
   - Gọi `endGamePanel.transform.SetAsLastSibling();` ngay sau `endGamePanel.SetActive(true);`.
   - Ẩn toàn bộ cụm nút điều khiển trận đấu (`bombButton`, `skillButton`, `petSkillButton`, và tất cả phần tử trong `itemButtons`) khi `endGamePanel` mở (chống `[Q]`/`[E]` đè lên nút `Xác nhận` như ảnh `DUNGEON01_endgame_next_stage.png`).
2. **Sửa số Cúp & Gem giả cứng (L542–543):**
   - Thay `endTrophyText.text = isWin ? "+25" : "-10";` bằng:
     ```csharp
     int trophyDelta = GameManager.Instance != null ? GameManager.Instance.LastTrophyDelta : 0;
     if (endTrophyText != null)
         endTrophyText.text = trophyDelta >= 0 ? $"+{trophyDelta}" : trophyDelta.ToString();
     ```
   - Thay `endGemText.text = isWin ? "+5" : "+0";` bằng:
     ```csharp
     int rGem = GameManager.Instance != null ? GameManager.Instance.LastRewardGem : 0;
     if (endGemText != null)
         endGemText.text = $"+{rGem}";
     ```
3. **Sửa nút `Ải Tiếp Theo` đè lên thẻ `"BoomerVN (Đội Xanh)"`:**
   - Thay vì đặt `rRt.anchoredPosition + new Vector2(0f, 68f)`, xếp **3 nút nằm ngang sạch sẽ** ở hàng đáy `PopupEndGame`:
     - `restartButton` (`Chơi lại`): `x = -210`
     - `nextStageButton` (`Ải Tiếp Theo`): `x = 0` (chỉ hiện khi `hasNextStage`)
     - `endLobbyButton` (`Xác nhận`): `x = +210`
   - Đảm bảo không đè lên 2 thẻ đội ở trên (`y ≈ -45`) và giữ khoảng cách đáy an toàn.
4. **Sửa nền trắng tinh của `PopupEndGame`:**
   - Trong `BattleParityPolishBuilder` (Editor), gán `Assets/BoomBaAssets/UI_Original/common/background/bgr_content_16.png` (`Image.Type.Sliced`, màu `#FFFFFF` không bị mờ/trắng gắt) cho khung chính `endGamePanel` thay cho sprite trắng mặc định.

---

## Phần B — Dọn Sạch Bố Cục HUD `BattleScene` (`BattleHUD.cs` + `MonsterSpawner.cs` + Editor Builder)

1. **Dời `[Q]` & `[E]` ra lề phải (không che bàn cờ `13×13`):**
   - Hiện tại ảnh `BATTLE01_consumables_slots.png` cho thấy 2 ô vuông `[Q]`/`[E]` nằm đè lên góc dưới phải của bàn cờ `13×13`.
   - Trong Editor Builder `BattleParityPolishBuilder.cs`: chuyển `itemButtons[0]` & `itemButtons[1]` sang lề phải phía trên nút `X / Z / SPACE`, tạo dáng tròn bằng `effect/mask_round.png` + viền `common/border/round_border1.png` (kích thước `62×62`), nhìn đồng bộ 100% với cụm nút tròn gốc.
2. **Chống chồng `killFeedPanel` lên `bossHpPanel`:**
   - Trong ảnh `BATTLE03_boss_telegraph.png`, banner `"SUDDEN DEATH!"` dính sát ngay dưới thanh HP Boss.
   - Trong `BattleHUD.PushKillFeed(string message)` và `Update()`: nếu `bossHpPanel != null && bossHpPanel.activeSelf`, dời `killFeedPanel` (`RectTransform.anchoredPosition.y`) xuống dưới thanh HP Boss `54px` (`baseY - 54f`); khi không có Boss giữ ở vị trí top-center bình thường (`baseY`).
3. **Nền tối mờ sau chữ góc trên trái/phải:**
   - Thêm 1 `Image` nền pill màu `new Color(0f, 0f, 0f, 0.45f)` (raycastTarget = `false`) phía sau `playerStatsSummaryText` (`Bom: 1 | Lửa: 1 | Tốc: 4.4`) và `botNameText` (`VuaBom_VN`) để chữ luôn đọc rõ trên cả nền sáng (Đá/Sa mạc/Băng/Chiến thuyền).
4. **Hết chồng chữ đầu ải (`MonsterSpawner.cs`):**
   - Trong ảnh `DUNGEON01_stage60_boss25.png`, dòng vàng `"ẢI 60: Thuyền chiến 10!"` bị chồng nét với chữ vàng khác giữa màn hình.
   - Trong [MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs#L140-L150): đổi `FloatingText.Spawn(Vector3.zero, $"ẢI {stageId}: ...", Color.yellow)` thành:
     ```csharp
     if (BattleHUD.Instance != null)
         BattleHUD.Instance.PushKillFeed($"ẢI {stageId}: {(stage != null ? stage.name : "PvE")}");
     else
         FloatingText.Spawn(Vector3.zero, $"ẢI {stageId}: {(stage != null ? stage.name : "PvE")}!", Color.yellow);
     ```
5. **Editor Builder `Assets/_Project/Scripts/Editor/BattleParityPolishBuilder.cs`:**
   - MenuItem: **`[MenuItem("BoomBa/Vertical Slices/Build PARITY_01 Battle HUD & EndGame Polish")]`** (idempotent).
   - Áp dụng sprite `bgr_content_16.png` cho `endGamePanel`, dời `[Q]`/`[E]` tròn sang lề phải, thêm pill nền mờ cho `playerStatsSummaryText` & `botNameText`, rồi lưu `Assets/_Project/Scenes/BattleScene.unity`.

---

## Phần C — Kiểm Thử Tự Động Play Mode (`BattleScene.unity`) & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/PARITY_01_report.md`:
1. **Test 1 — `[Q]`/`[E]` không che bàn cờ & ẩn khi `EndGame`:** Xác nhận 2 nút `[Q]`/`[E]` nằm ngoài khu vực tâm bàn cờ (lề phải), và khi `endGamePanel.activeSelf == true` thì cả `itemButtons[0/1]`, `bombButton`, `skillButton`, `petSkillButton` đều bị ẩn.
2. **Test 2 — `EndGame` không hiện `+25 Cúp / +5 Gem` giả ở PvE:** Chạy thắng 1 ải Chiến dịch (`SelectedCampaignStageId = 1`, `SelectedMode = 1`) → xác nhận `GameManager.Instance.LastTrophyDelta == 0`, `endTrophyText.text == "+0"`, `endGemText.text == "+0"`.
3. **Test 3 — `EndGame` xếp ngang 3 nút sạch sẽ:** Xác nhận khi thắng Ải 1, `restartButton`, `nextStageButton`, `endLobbyButton` nằm thẳng hàng ngang (khác tọa độ `x`, không đè lên nhau và không đè lên thẻ đội).
4. **Test 4 — `killFeedPanel` tự né `bossHpPanel`:** Bật `bossHpPanel`, gọi `PushKillFeed("SUDDEN DEATH!")` → xác nhận `killFeedPanel.y` thấp hơn khi không có Boss.
5. **Test 5 — Đầu ải không chồng chữ:** Vào Ải 60 (`map_60.json`) → thông báo `"ẢI 60: Thuyền chiến 10"` hiển thị gọn trên `killFeedPanel`.

Chụp **3 ảnh xác minh**:
- `PARITY01_battle_hud_clean.png` (`[Q]`/`[E]` tròn lề phải, chữ có nền mờ)
- `PARITY01_boss_killfeed_no_overlap.png` (Boss HP Bar + `killFeedPanel` tách rõ)
- `PARITY01_endgame_clean.png` (`PopupEndGame` nền kem gốc `bgr_content_16`, 3 nút ngang, số Cúp/Gem thật, không bị `[Q]`/`[E]` đè)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/PARITY_01_report.md`.
