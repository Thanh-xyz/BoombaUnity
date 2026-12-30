# AUDIT_FIX_02 — Ánh xạ `itemId` Map chuẩn APK, Đồng hồ & Mua lượt Boss Thế Giới thật, và Chuẩn hóa `PopupEndGame` theo chế độ

> **Nguồn:** Tổng hợp Audit `A2_maps_themes_and_terrains.md` (`worker13`) và `C2_ui_battlehud_waiting_arena_endgame_exploration.md` (`worker15`), đã đối chiếu trực tiếp với `Item.cs`, `PopupWorldBossController.cs` và `PopupEndGame.cs` của APK 2018.
> **Mục tiêu:** Vá 3 nhóm lỗi UI & Logic thật ảnh hưởng trực tiếp tới Map `items[]`, Boss Thế Giới và Màn Kết Trận (`PopupEndGame`).

---

## Phần 1 — Ánh xạ đúng `itemId` gốc APK cho `data.items[]` trong `GridManager.cs`

- **Bằng chứng APK gốc (`ExportedUnityProject/.../Assembly-CSharp/Item.cs:3-43`):**
  - `1 = ITEM_BOMB` (`ExtraBomb`), `2 = ITEM_FIRE` (`ExtraFire`), `3 = ITEM_SHOES` (`ExtraSpeed`), `4 = ITEM_SHIELD` (`Shield`), `5 = ITEM_GLOVES` (`Gloves`), `7 = MAX_POWER` (`MaxPower`), `8 = MAX_SHOES` (`MaxSpeed`), `9 = PUSH_BOMB` (`PushBomb`), `13 = SUPPERMAN` (`Superman`), `42 = MAX_BOMB` (`MaxBomb`).
  - Trong `map_1.json` gốc có sẵn `itemId: 7` (`MAX_POWER`) và `itemId: 8` (`MAX_SHOES`).
- **Hiện trạng sai (`Assets/_Project/Scripts/Grid/GridManager.cs:334`):**
  - Đang dùng `var pData = powerUpTable[Mathf.Abs(it.itemId - 1) % powerUpTable.Length];` nên `itemId 7` bị biến thành `ExtraSpeed` và `itemId 8` bị biến thành `Heal`.
- **Cách sửa trong `Assets/_Project/Scripts/Grid/GridManager.cs`:**
  1. Thêm helper `private PowerUpData ResolvePowerUpByOriginalId(int itemId)`:
     - Map `itemId` → `PowerUpType`:
       - `1` → `PowerUpType.ExtraBomb`
       - `2` → `PowerUpType.ExtraFire`
       - `3` → `PowerUpType.ExtraSpeed`
       - `4` → `PowerUpType.Shield`
       - `5` → `PowerUpType.Gloves`
       - `7` → `PowerUpType.MaxPower`
       - `8` → `PowerUpType.MaxSpeed`
       - `9` → `PowerUpType.PushBomb`
       - `13` → `PowerUpType.Superman`
       - `42` → `PowerUpType.MaxBomb`
       - Mặc định (các ID coin/quái/khác chưa có trong `PowerUpType`) → `PowerUpType.Heal` (hoặc `ExtraBomb` nếu `Heal` không có trong bảng).
     - Duyệt `powerUpTable` tìm phần tử có `p != null && p.type == targetType`; nếu tìm thấy thì trả về, chỉ fallback `powerUpTable[0]` khi bảng thiếu asset.
  2. Thay dòng L334 trong `GridManager.cs` gọi `var pData = ResolvePowerUpByOriginalId(it.itemId);`.
  3. Đảm bảo trong `BattleScene.unity`, `GridManager.powerUpTable` chứa đủ cả **11 `PowerUpData` `.asset`** trong `Assets/_Project/Data/`:
     - Hiện có sẵn 8 asset: `PowerUp_Bomb`, `PowerUp_Fire`, `PowerUp_Speed`, `PowerUp_Heal`, `PowerUp_MaxPower`, `PowerUp_MaxSpeed`, `PowerUp_MaxBomb`, `PowerUp_Shield`.
     - Trong `AuditFix2Builder.cs`, **tạo mới 3 asset còn thiếu** nếu chưa tồn tại trên đĩa: `Assets/_Project/Data/PowerUp_PushBomb.asset` (`PowerUpType.PushBomb`, sprite `Item_9_PushBomb`), `Assets/_Project/Data/PowerUp_Gloves.asset` (`PowerUpType.Gloves`, sprite `Item_5_Gloves`), `Assets/_Project/Data/PowerUp_Superman.asset` (`PowerUpType.Superman`, sprite `Item_13_Superman`) — load sub-sprite từ `Assets/BoomBaAssets/Items/img01.png` qua `AssetDatabase.LoadAllAssetsAtPath` — rồi gán đủ 11 `PowerUpData` vào `GridManager.powerUpTable`.

---

## Phần 2 — Đồng hồ đếm ngược thật & Mua thêm lượt thật cho `PopupWorldBoss`

- **Bằng chứng APK gốc (`PopupWorldBossController.cs:59-90, 125-128`):**
  - Đồng hồ đếm ngược giảm từng giây theo thời gian thật (`Update`), nút Thêm lượt cho phép mua thêm lượt đánh.
- **Hiện trạng sai:**
  - `Assets/_Project/Scripts/UI/WorldBossPanelController.cs:52-53`: `timerText.text = "00:59:58";` bị hard-code cố định, không bao giờ chạy.
  - `WorldBossPanelController.cs:40-45`: `addAttemptButton` chỉ gán text `"Lượt đánh Boss Thế Giới tự hồi 3/3 mỗi ngày!"`, không cộng lượt.
  - `Assets/_Project/Scripts/Core/WorldBossManager.cs`: chưa có hàm `AddAttempts(int count)`.
- **Cách sửa:**
  1. **`Assets/_Project/Scripts/Core/WorldBossManager.cs`:**
     - Thêm hằng `public const int BuyAttemptGemCost = 20;` và hàm:
       ```csharp
       public static void AddAttempts(int amount)
       {
           EnsureDailyAttempts();
           if (amount <= 0) return;
           int next = AttemptsLeft + amount;
           PlayerPrefs.SetInt(KeyAttemptsLeft, next);
           PlayerPrefs.Save();
       }
       ```
  2. **`Assets/_Project/Scripts/UI/WorldBossPanelController.cs`:**
     - Thêm biến `private float _countdownSeconds = 3600f;` (khởi tạo theo thời gian còn lại tới cuối giờ hiện tại `(59 - now.Minute) * 60 + (59 - now.Second)`, tối thiểu 60s) và `Update()` giảm `_countdownSeconds -= Time.unscaledDeltaTime`, tự cuốn vòng `3600f` khi về `<= 0`, cập nhật `timerText.text = $"{h:00}:{m:00}:{s:00}"` mỗi giây khi panel đang active.
     - Sửa `addAttemptButton` gọi hàm `OnBuyAttempt()`:
       - Kiểm tra `PlayerEconomy.TrySpendGem(WorldBossManager.BuyAttemptGemCost)`:
         - Nếu đủ Gem: gọi `WorldBossManager.AddAttempts(1)`, gọi `RefreshView()`, cập nhật `_lobby?.RefreshAll()`, hiện thông báo `"Đã mua +1 lượt Boss Thế Giới (-20 Gem)!"`.
         - Nếu thiếu Gem: hiện thông báo `"Không đủ 20 Kim Cương để mua thêm lượt!"`.

---

## Phần 3 — Chuẩn hóa `PopupEndGame` theo APK gốc (`BattleHUD.cs:590-708`)

- **Bằng chứng APK gốc (`PopupEndGame.cs:128-181`):**
  - Chỉ bật cụm **3 sao (`Panel_Star`)** khi trận đấu là **PvE Campaign / Boss** (không hiện 3 sao cho trận PvP/Arena/Boss Thế Giới/Đi Săn/Tinh Thạch).
  - Phân biệt rõ 3 trạng thái **`Win` / `Draw` / `Lose`** (không dùng nhầm `loseTitleSprite` cho `Draw` khi đã có `drawVfx` hoặc ẩn sprite title khi `Draw` để Spine `drawVfx` hiển thị sạch).
  - Phân tách rõ phần thưởng theo chế độ trận đấu.
- **Cách sửa trong `Assets/_Project/Scripts/UI/BattleHUD.cs` (`HandleMatchEnded` L590–665):**
  1. **Xác định chế độ trận đấu (khớp chính xác các field thật trong `GameSessionConfig.cs`):**
     ```csharp
     int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;
     bool isWorldBoss = (campStage == 200);
     bool isHunting = (GameSessionConfig.SelectedActivityType == 1);
     bool isMaterial = (GameSessionConfig.SelectedActivityType == 2);
     bool isWarClan = (GameSessionConfig.SelectedWarClanGateId > 0);
     bool isCampaignStage = !isHunting && !isMaterial && !isWarClan && ((campStage >= 1 && campStage <= 70) || (campStage >= 1001 && campStage <= 1070));
     bool showStars = isCampaignStage;
     ```
  2. **Ẩn/Hiện cụm 3 sao chuẩn gốc:**
     - Nếu `starIcons != null`: với từng `starIcons[i] != null`, set `starIcons[i].gameObject.SetActive(showStars);`. Chỉ cập nhật sprite `starOnSprite`/`starOffSprite` khi `showStars == true`.
  3. **Sửa tiêu đề `Draw` không dùng nhầm `loseTitleSprite`:**
     - Khi `isDraw`: nếu có `drawVfx != null` thì ẩn `endGameTitleImage.gameObject.SetActive(false)` (để Spine `drawVfx` hiện sạch, không bị đè chữ THUA!), còn nếu không có `drawVfx` thì chỉ tint trung tính thay vì hiện chữ `THUA`. Khi `isWin || !isDraw`: bật `endGameTitleImage.gameObject.SetActive(true)`.
  4. **Dòng phụ đề (`endGameSubtitleText`) chuẩn theo chế độ:**
     - Nếu `isWorldBoss`: hiện tổng sát thương `WorldBossManager.CurrentSessionDamage:N0 DMG` + thưởng Gold/Gem.
     - Nếu `isCampaignStage && isWin`: giữ `CHIẾN THẮNG ({stars} SAO)!` + Gold/EXP.
     - Nếu PvP / Arena (`!isCampaignStage && !isWorldBoss`): khi `isWin` hiện `CHIẾN THẮNG!` (bỏ cụm `({stars} SAO)` sai lệch), khi `isDraw` hiện `HÒA TRẬN!`, kèm `+Gold | +EXP` (và Cúp nếu có `trophyDelta != 0`).

---

## Phần 4 — Editor Builder & Kiểm thử Play Mode (Bắt buộc)

1. Tạo `Assets/_Project/Editor/AuditFix2Builder.cs` (Menu `BoomBa/Audit/Apply Audit Fix 02`):
   - Tạo mới 3 asset còn thiếu nếu chưa có (`PowerUp_PushBomb.asset`, `PowerUp_Gloves.asset`, `PowerUp_Superman.asset`) gắn đúng sprite `Item_9_PushBomb`, `Item_5_Gloves`, `Item_13_Superman` từ `Assets/BoomBaAssets/Items/img01.png`.
   - Mở `BattleScene.unity`, tìm `GridManager`, quét toàn bộ 11 `PowerUpData` `.asset` trong `Assets/_Project/Data/` và gán đầy đủ vào `GridManager.powerUpTable`, Save `BattleScene.unity`.
2. **Tiêu chí nghiệm thu:**
   - `Unity Console = 0 errors`.
   - **Test 1 (`map_1.json` `items[]`):** Tải `map_1` trong Play Mode → xác nhận `itemId: 7` spawn đúng `PowerUpType.MaxPower` và `itemId: 8` spawn đúng `PowerUpType.MaxSpeed` (không còn modulo ra `ExtraSpeed`/`Heal`).
   - **Test 2 (`PopupWorldBoss`):** Mở `PopupWorldBoss` → đồng hồ `timerText` giảm từng giây theo thời gian thực; bấm nút Thêm lượt trừ đúng `20 Gem` và tăng `AttemptsLeft` thêm `+1`.
   - **Test 3 (`PopupEndGame` PvP vs PvE & Draw):**
     - Thắng PvP → **ẩn 3 ngôi sao**, tiêu đề không ghi `(3 SAO)`.
     - Thắng PvE Campaign (ví dụ ải `1`) → **hiện đủ 3 ngôi sao** + nút `Ải Tiếp Theo`.
     - Hòa (`Draw`) → không hiện sprite `THUA`.
   - Chụp **2 ảnh xác minh** vào `_handoff/03_done/screenshots/` (`AUDIT_FIX_02_worldboss_timer.png` và `AUDIT_FIX_02_endgame_pvp_nostars.png`), ghi `_handoff/03_done/AUDIT_FIX_02_report.md`, cập nhật `_handoff/00_BOARD.md` thành `DONE`.
