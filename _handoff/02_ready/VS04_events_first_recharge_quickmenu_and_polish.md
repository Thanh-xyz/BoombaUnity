# VS04 — Sự Kiện, Nạp Lần Đầu, Hướng Dẫn Nhanh & Vá 3 Lỗi Lặt Vặt (Vertical Slice #4)

> **Loại gói:** Vertical Slice #4 (**UI YAML gốc + Logic C# chuẩn gốc + Vá 3 lỗi tồn đọng + Kiểm thử Play Mode chung 1 gói**).  
> **Mục tiêu:** Hoàn thiện trọn bộ tính năng cuối cùng gồm **Sự Kiện (`PopupEvent`)**, **Quà Nạp Lần Đầu (`PopupFirstRecharge`)**, **Hướng Dẫn / Menu Nhanh (`QuickMenu` — đọc `quick_menu.json`)**, và **vá dứt điểm 3 lỗi vặt còn lại** (`WorldBoss` trùng thưởng Vàng, `SlotMachine` 9 icon & `winText`, `LuckySpin` thể lực & 6 múi `60°`).  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/VS04_report.md`.  
> **Nguồn chuẩn:**
> - YAML gốc: `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/event/{PopupEvent,EventDefault,ItemEventReward}.prefab`, `inform/PopupFirstRecharge.prefab`, `quickmenu/QuickMenu.prefab`.
> - Database thật: `Assets/BoomBaAssets/Database/quick_menu.json` (9 danh mục, 15 chức năng).

---

## 0. Tài nguyên (CHỈ COPY 1 FILE PNG — TUYỆT ĐỐI KHÔNG COPY `.meta`)

1. **Copy 1 file banner Nạp Lần Đầu:**
   - Từ: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/inform/first_recharge.png`
   - Đến: `Assets/BoomBaAssets/UI_Original/inform/first_recharge.png` (chỉnh `Texture Type = Sprite (2D and UI)`).
2. **Các sprite khác ĐÃ CÓ SẴN trong `Assets/BoomBaAssets/UI_Original/`:**
   - `lobby_icons/`: `event.png`, `online_mission.png`, `icon_vip_home.png`
   - `event/`: `bgr_event.png`, `event_balloon.png`, `event_doing.png`, `event_focus.png`, `event_title.png`
   - `common/background/`: `bgr_round_1.png`, `bgr_content_1.png`, `bgr_content_17.png`, `bgr_content_24.png`
   - `common/button/`: `btn_close_1.png`, `btn_type1_1.png`, `btn_type1_2.png`
   - `common/border/round_border2.png`, `common/tick.png`, `effect/mask_round.png`, `effect/mask_ui.png`, `equipscene/bgr_item_lable.png`, `mail/line.png`
   - `shopiap/`: `diamond_0.png` .. `diamond_5.png`, `the_thang.png`, `panel.png`

---

## Phần A — Vá 3 Lỗi Lặt Vặt Tồn Đọng

### A1. Sửa trùng thưởng Vàng Boss Thế Giới (`GameManager.cs`)
Trong [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs#L284-L308) (`FinalizeEndMatch`):
- Khi `campStage == 200` (Boss Thế Giới), `WorldBossManager.RecordBattleDamage` **đã gửi `wbGold` qua `MailManager.AddMail`**.
- Sửa dòng `PlayerEconomy.AddGold(LastRewardGold);` thành:
  ```csharp
  if (campStage != 200)
      PlayerEconomy.AddGold(LastRewardGold);
  ```
  *(Vẫn giữ `PlayerEconomy.AddUserExp(LastRewardExp);` để người chơi nhận EXP cuối trận.)*

### A2. Sửa `SlotMachinePanelController.cs` (Đổi 9 icon khi quay + cập nhật `winText`)
Trong [SlotMachinePanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SlotMachinePanelController.cs#L155-L206) (`SpinReelsRoutine`):
- Khi đang quay từng cuộn `r = 0..2`, cập nhật luôn 3 ô icon của cuộn đó trong `reelIconImages` (`idx = r * 3 + row`, nếu `slotItemSprites != null && slotItemSprites.Length > 0`, gán `slotItemSprites[(sym + row - 1 + n) % n]`).
- Khi cuộn `r` dừng, khóa icon hàng giữa theo `finalIdx[r] % n` (và hàng trên/dưới liền kề).
- Sau khi tính `gemWin`, cập nhật:
  ```csharp
  if (winText != null) winText.text = gemWin.ToString("N0");
  ```

### A3. Sửa `LuckySpinPanelController.cs` (Thể lực thật + 6 múi `60°`)
Trong [LuckySpinPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LuckySpinPanelController.cs#L15-L66):
- Thay `topEnergyText.text = "30/30";` bằng:
  ```csharp
  topEnergyText.text = $"{PlayerEconomy.Stamina}/{PlayerEconomy.MaxStamina}";
  ```
- Đồng bộ mảng `Slices` xuống **6 múi (`60°`)** khớp đúng bánh xe gốc `UI_04`:
  1. `("+15,000 Gold", 15000, 0, 0)`
  2. `("+20 Gem",      0, 20, 0)`
  3. `("+30,000 Gold", 30000, 0, 0)`
  4. `("+150 EXP",     0, 0, 150)`
  5. `("+50,000 Gold", 50000, 0, 0)`
  6. `("+50 Gem",      0, 50, 0)`

---

## Phần B — Logic Cốt Lõi (`Assets/_Project/Scripts/Core/EventAndQuickMenuManager.cs`)

1. **Sự Kiện (`PopupEvent`) — 4 sự kiện theo tiến trình thật:**
   - Model `EventMilestone { int target; int gold; int gem; int stamina; int sweepTickets; string desc; }`.
   - Model `EventDefinition { int id; string title; string timeRange; string desc; Func<int> getProgress; EventMilestone[] milestones; }`.
   - 4 sự kiện đọc dữ liệu thật từ `PlayerEconomy` & `RankSystem`:
     1. **`id=0` Tiêu Kim Cương Tích Lũy** (`PlayerEconomy.TotalGemSpent`): mốc `100 / 300 / 1,000 Gem`.
     2. **`id=1` Đua Cấp Tân Thủ** (`PlayerEconomy.UserLevel`): mốc `Lv.2 / Lv.5 / Lv.10`.
     3. **`id=2` Đua Cúp Đấu Trường** (`RankSystem.Trophy`): mốc `100 / 500 / 1,500 Cúp`.
     4. **`id=3` Điểm Danh 7 Ngày** (`PlayerEconomy.DailyClaimedCount`): mốc `1 / 3 / 7 ngày`.
   - Nhận thưởng mốc 1 lần duy nhất (`PlayerPrefs` key `BoomBa_EvtClaim_{eventId}_{milestoneIdx}`):
     - `public static bool IsMilestoneClaimed(int eventId, int milestoneIdx)`
     - `public static bool CanClaimMilestone(int eventId, int milestoneIdx)`
     - `public static bool TryClaimMilestone(int eventId, int milestoneIdx, out string rewardSummary)`
     - `public static bool HasAnyClaimableEvent` (hiện chấm đỏ trên nút `Sự kiện` ở Lobby).

2. **Nạp Lần Đầu (`PopupFirstRecharge`):**
   - `HasFirstRecharged` (`BoomBa_FirstRecharged`), `HasClaimedFirstRecharge` (`BoomBa_FirstRechargeClaimed`), `HideFirstRechargeToday` (`BoomBa_HideFirstRechDate == DateTime.Now.ToString("yyyy-MM-dd")`).
   - `public static void SimulateRechargePack(int gemAmount)` — cộng `gemAmount` Gem thật qua `PlayerEconomy.AddGem(gemAmount)` và bật `HasFirstRecharged = true`.
   - `public static bool TryClaimFirstRechargeReward(out string msg)` — chỉ thành công khi `HasFirstRecharged && !HasClaimedFirstRecharge`; cộng **`+50,000 Gold` + `+200 Gem`** (và đánh dấu nhận 1 lần duy nhất).

3. **Hướng Dẫn / Menu Nhanh (`QuickMenu` — đọc `Assets/BoomBaAssets/Database/quick_menu.json`):**
   - Parse toàn bộ **`QuickMenu` (9 danh mục)** và **`Functions` (15 chức năng)** bằng `JsonUtility`.
   - Model `QuickMenuCategory { public int id; public string name; public int[] functions; }`, `QuickMenuFunc { public int id; public string name; public string desc; }`.
   - `public static IReadOnlyList<QuickMenuCategory> GetCategories()`
   - `public static QuickMenuFunc GetFunctionById(int funcId)`

---

## Phần C — Giao Diện Chuẩn YAML Gốc (`Assets/_Project/Scripts/UI/` + Editor Builder)

### C1. `EventPopupController.cs` (chuẩn `PopupEvent.prefab` — `1066×600`)
- Khung `bgr_round_1.png` + `bgr_content_1.png`, tiêu đề `event/event_title.png` (`412×85`), nút đóng `btn_close_1.png` (`64×66`).
- Cột trái (`340×518`, `event/bgr_event.png`): 4 tab sự kiện (`event_focus.png` / `event_doing.png`).
- Cột phải (`670×518`): tiêu đề sự kiện, thời gian, giá trị hiện tại, icon `event_balloon.png`, danh sách thẻ mốc `ItemEventReward` kèm tiến độ thật và nút **`Nhận`** (`btn_type1_1.png` / `btn_type1_2.png`).

### C2. `FirstRechargePopupController.cs` (chuẩn `PopupFirstRecharge.prefab` — `1136×640`)
- Banner toàn màn `UI_Original/inform/first_recharge.png`, nút đóng `btn_close_1.png`.
- Checkbox `Toggle` `"Không thông báo hôm nay"` (`mask_round.png` + `round_border2.png` + `tick.png`) lưu `HideFirstRechargeToday`.
- Nút **`Action`** (`200×65`, `btn_type1_1.png`):
  - Chưa nạp → `"Nạp ngay (+100 Gem)"` (gọi `SimulateRechargePack(100)`).
  - Đã nạp chưa nhận → `"Nhận Quà Nạp Đầu"` (gọi `TryClaimFirstRechargeReward`).
  - Đã nhận → `"Đã nhận"` (disable nút).

### C3. `QuickMenuPopupController.cs` (chuẩn `QuickMenu.prefab` — `1066×500`)
- Khung `bgr_content_24.png`, tiêu đề `bgr_item_lable.png` (`"Trưởng Thành"`), nút đóng `btn_close_1.png`.
- Cột trái (`222` rộng + đường kẻ `mail/line.png`): **9 danh mục** đọc trực tiếp từ `quick_menu.json`.
- Cột phải: các chức năng thuộc danh mục đang chọn (`name`, `desc`, nút **`Đi tới`** nhảy thẳng tới panel thật tương ứng trong `LobbySceneController`:
  - `1, 2, 4, 5` → `OpenCampaignPanel()`
  - `3` → `OpenFirstRechargePanel()` (hoặc `OpenShopPanel()`)
  - `6` → `OpenUpgradePanel()`
  - `7` → `OpenLuckyBoxPanel()`
  - `8` → `OpenLuckySpinPanel()`
  - `9, 11, 14` → `OpenEquipPanel()`
  - `10` → `OpenPetFoodPanel()`
  - `12, 13` → `OpenShopPanel()`
  - `15` → `OpenRoomTeamPanel(false)` (nếu có) hoặc `OpenRankTopPanel()`).

### C4. Cập nhật `LobbySceneController.cs` & Editor Builder `EventsAndQuickMenuBuilder.cs`
- Thêm vào [LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):
  - `public Button eventButton;`, `public GameObject eventRedDot;`
  - `public Button firstRechargeButton;`, `public Button quickMenuButton;`
  - `public EventPopupController eventPanel;`, `public FirstRechargePopupController firstRechargePanel;`, `public QuickMenuPopupController quickMenuPanel;`
  - Các hàm `OpenEventPanel()`, `OpenFirstRechargePanel()`, `OpenQuickMenuPanel()`, ẩn cả 3 trong `CloseAllSubPanels()`, cập nhật `eventRedDot` trong `RefreshAll()`.
- Tạo `Assets/_Project/Scripts/Editor/EventsAndQuickMenuBuilder.cs` với MenuItem **`[MenuItem("BoomBa/Vertical Slices/Build VS04 Events FirstRecharge & QuickMenu")]`** (idempotent): copy `first_recharge.png` (không copy `.meta`), dựng đủ 3 popup trong `LobbyScene.unity`, nối nút & lưu scene.

---

## Phần D — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 5 kịch bản trong Play Mode (`LobbyScene`), ghi kết quả vào `_handoff/03_done/VS04_report.md`:
1. **Test 1 — Sự Kiện (`PopupEvent`):** Mở từ Lobby, xác nhận đủ 4 sự kiện. Sau khi tiêu >= 100 Gem (`PlayerEconomy.TotalGemSpent`), `CanClaimMilestone(0, 0) == true`; claim lần 1 cộng thật Gold/Gem; claim lần 2 trả `false`.
2. **Test 2 — Nạp Lần Đầu (`PopupFirstRecharge`):** Trước khi nạp, `TryClaimFirstRechargeReward` trả `false`. Gọi `SimulateRechargePack(100)` → cộng `+100 Gem`, `HasFirstRecharged == true`. Claim lần 1 cộng `+50,000 Gold`, `+200 Gem`; claim lần 2 trả `false`.
3. **Test 3 — `QuickMenu` (`quick_menu.json`):** Parse đủ **9 danh mục & 15 chức năng**, bấm **`Đi tới`** chức năng #6 (`Nâng cấp`) mở đúng `upgradePanel`.
4. **Test 4 — Polish `LuckySpin` & `SlotMachine`:** `LuckySpinPanelController` có đúng **6 múi** (`Slices.Length == 6`) và `topEnergyText` khớp `PlayerEconomy.Stamina`. `SlotMachinePanelController` sau khi quay cập nhật `reelIconImages` & `winText`.
5. **Test 5 — Fix WorldBoss Double-Gold (`GameManager.cs`):** Xác nhận khi `campStage == 200`, `FinalizeEndMatch` KHÔNG gọi `PlayerEconomy.AddGold(LastRewardGold)` (chỉ gửi Vàng 1 lần qua `MailManager.AddMail`).

Chụp **3 ảnh xác minh**:
- `VS04_popup_event.png` (`PopupEvent` đang mở)
- `VS04_first_recharge.png` (`PopupFirstRecharge` banner gốc)
- `VS04_quick_menu.png` (`QuickMenu` 9 danh mục)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/VS04_report.md`.
