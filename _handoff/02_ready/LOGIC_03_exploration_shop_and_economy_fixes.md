# LOGIC_03 (PHẦN 3: CHUẨN HÓA LOGIC THÁM HIỂM, CỬA HÀNG & KINH TẾ) — Sửa 7 Lỗi Logic Đã Kiểm Chứng Trong `BoomBa/Assets/_Project/Scripts/`

> **Mục tiêu:** Khép lại đợt chuẩn hóa logic cho 3 phân hệ **Thám Hiểm (`CampaignPanelController`, `RoomBossExplorationController`)**, **Cửa Hàng (`ShopAndSellPanelController`)**, và **Bàn Rèn / Kinh Tế (`UpgradePanelController`, `PlayerEconomy`)**.
> **Nguyên tắc:** Sửa gọn, đúng chỗ, không phá vỡ UI/Spine `3.4.02` (`UI_01..UI_14`) và giữ tương thích với `LOGIC_01`, `LOGIC_02`.

---

## 1. Càn Quét Miễn Phí Vô Hạn, Vượt Ải Khóa & Gán Cứng Thể Lực / Vé Quét
- **File & dòng lỗi:** `UI/CampaignPanelController.cs:122-132, 184-198` & `Core/PlayerEconomy.cs`
  - `QuickSweep(times)` cộng thẳng Vàng & EXP miễn phí vô hạn (không cần đạt 3 sao, không trừ thể lực, không trừ vé càn quét).
  - `StartCampaignStage(stageId)` không kiểm tra ải đã mở khóa, lượt đánh `0/3` trong ngày, hay thể lực.
  - `RefreshView()` gán cứng `"Đã đánh 0/3 lần"`, `"25"`, `"5"`.
- **Cách sửa chuẩn:**
  1. Bổ sung vào `Core/PlayerEconomy.cs`:
     - `Stamina` (`BoomBa_Stamina`, mặc định `30`, tối đa `30`), `TrySpendStamina(int cost)`, `AddStamina(int amount)`.
     - `SweepTickets` (`BoomBa_SweepTickets`, mặc định `25`), `TrySpendSweepTickets(int count)`.
  2. Theo dõi lượt đánh mỗi ngày theo khóa `BoomBa_StageAttempts_{DateTime.Now:yyyyMMdd}_{stageId}` (tối đa `3` lượt/ngày).
  3. Tại `CampaignPanelController.StartCampaignStage(int stageId)`: chặn nếu `stageId > GameSessionConfig.CampaignUnlockedStage`, `attempts >= 3`, hoặc `!PlayerEconomy.TrySpendStamina(5)` (hiện thông báo rõ ở `gateFeedbackText`). Tăng lượt đánh khi vào ải.
  4. Tại `CampaignPanelController.QuickSweep(int times)`: yêu cầu `GameSessionConfig.GetStageStars(_selectedStageId) >= 3`, `PlayerEconomy.SweepTickets >= times`, và `PlayerEconomy.Stamina >= times * 5`; trừ đủ vé & thể lực trước khi cộng thưởng.
  5. Cập nhật `RefreshView()` hiển thị đúng `$"Đã đánh {attempts}/3 lần"`, `PlayerEconomy.SweepTickets.ToString()`, và `"5"`.

---

## 2. Sai Tên Hệ Ngũ Hành Quái Vật Trong Màn Thám Hiểm
- **File & dòng lỗi:** `UI/RoomBossExplorationController.cs:239, 348-359`
  - `RoomBossExplorationController.GetMonsterElementName` ánh xạ `1=Lửa, 2=Đất, 3=Sét, 4=Nước, 5=Cây`, **ngược hoàn toàn** với `Data/ElementSystem.cs:60-71` (`1=Sét, 2=Cây, 3=Nước, 4=Lửa, 5=Đất`) dùng trong tính sát thương thật!
- **Cách sửa chuẩn:**
  - Chuyển `GetMonsterElementName(int type)` gọi thẳng `BoomBa.Data.ElementSystem.GetElementName(type)` để 1 nguồn sự thật duy nhất giữa UI và Combat.

---

## 3. Lỗ Hổng Tạo Vàng Vô Hạn Ở Tab Thanh Lý (`ShopAndSellPanelController`)
- **File & dòng lỗi:** `UI/ShopAndSellPanelController.cs:395-396` (trong `PopulateSellCards`, dòng `389-416`)
  - `PopulateSellCards()` tự bơm lại `3` món miễn phí cho `item 0..3` mỗi khi số lượng về `0` → người chơi bán hết rồi mở lại tab để kiếm Vàng vô hạn!
- **Cách sửa chuẩn:**
  - Chỉ khởi tạo vật phẩm mẫu **1 lần duy nhất** bằng cờ `BoomBa_ShopStarterSeeded` trong `EnsureLoaded()`/`Initialize()`, tuyệt đối không đặt trong `PopulateSellCards()`.
  - Trong `PopulateSellCards()`: chỉ hiển thị thẻ có `GetItemQty(item.id) > 0` (nếu túi rỗng thì hiện dòng `"Túi đồ trống"`).

---

## 4. Mua Hero / Pet / Bom Ở Cửa Hàng Không Đánh Dấu Sở Hữu
- **File & dòng lỗi:** `UI/ShopAndSellPanelController.cs:296-387` (`EquipGadget(0, g.id)` ở dòng `379`)
  - Mua Bom / Hero / Pet chỉ gán `Selected*Id` mà **không lưu cờ sở hữu** (`EquipPanelController.SetHeroOwned`, `EquipPanelController.SetPetOwned`, `BoomBa_BombOwned_{bId}`).
  - Mua Phụ kiện luôn ghi đè vào ô `0` (`GadgetManager.EquipGadget(0, g.id)`).
- **Cách sửa chuẩn:**
  1. Khi mua thành công: gọi `EquipPanelController.SetHeroOwned(h.heroId, true)` / `SetPetOwned(p.id, true)` / `PlayerPrefs.SetInt($"BoomBa_BombOwned_{bId}", 1)`.
  2. Chặn mua lại Hero/Pet đã sở hữu (hiển thị nhãn `"Đã sở hữu"`).
  3. Dùng giá `hDb.price` thật từ `character.txt` cho Hero trong Cửa hàng (thay vì `200 + i * 100`).
  4. Khi mua Phụ kiện: tìm ô lục giác đã mở khóa đang trống đầu tiên (`GetEquippedGadgetId(s) == 0 && IsSlotUnlocked(s)`) để gắn thay vì luôn ghi đè ô `0`.

---

## 5. Nút Làm Mới Cửa Hàng Trừ 10 Gem Nhưng Không Đổi Hàng & Đồng Hồ Đứng Yên
- **File & dòng lỗi:** `UI/ShopAndSellPanelController.cs:192-201, 232-236`
  - `OnRefreshShopClicked()` trừ 10 Gem rồi vẽ lại đúng danh sách cũ; `bottomTimerText` gán cứng `"02:59:45"`.
- **Cách sửa chuẩn:**
  - Thêm `_shopRotationSeed` tăng mỗi khi bấm Làm mới (xoay vòng danh sách vật phẩm hiển thị trong tab `Consume` / `Gadget` / `Bomb`).
  - Thêm `Update()` đếm ngược thời gian làm mới tự động thật cho `bottomTimerText` (`hh:mm:ss`); khi về `0` thì tự tăng `_shopRotationSeed` và reset chu kỳ.

---

## 6. Bàn Rèn Nâng Cấp Bỏ Qua Tỉ Lệ `85%`, Số Lượng Bùa May Mắn & Thể Lực Thật
- **File & dòng lỗi:** `UI/UpgradePanelController.cs:74, 110, 163-171, 279-303`
  - `topEnergyText` gán cứng `"30/30"`.
  - `_useLuckyCharm` bật/tắt tự do không kiểm tra số lượng Bùa trong túi.
  - `OnUpgradeClicked()` bỏ qua tỉ lệ `85%` đang hiển thị, luôn nâng cấp thành công 100%.
- **Cách sửa chuẩn:**
  1. Hiển thị `$"{PlayerEconomy.Stamina}/30"` tại `topEnergyText`.
  2. Theo dõi số lượng Bùa may mắn thật (`BoomBa_LuckyCharmQty`, mặc định `5`); không cho bật `_useLuckyCharm` khi số lượng `<= 0` và hiện số lượng còn lại trên `luckyCharmLabel`.
  3. Do `PlayerEconomy.KeyBombLvPrefix` là `private` và `TryUpgradeBomb` luôn tăng cấp khi trừ Vàng, thêm hàm hỗ trợ trong `Core/PlayerEconomy.cs`:
     `public static bool TryUpgradeBombWithChance(int bombId, int chancePercent, out bool upgraded, out int newLevel, out int cost)` — trừ Gold trước, quay `UnityEngine.Random.Range(0, 100) < chancePercent`, chỉ tăng `KeyBombLvPrefix` & gọi `MissionManager.ReportEvent(MissionEventType.UpgradeAny, 1)` khi `upgraded == true`.
  4. Tại `OnUpgradeClicked()` khi `_target == UpgradeTarget.Bomb`: truyền `chance = _useLuckyCharm ? 100 : 85` vào `TryUpgradeBombWithChance(...)` (và trừ 1 Bùa nếu đang bật). Nếu `upgraded == false`, giữ nguyên cấp và báo đỏ `"Nâng cấp thất bại! (Đã dùng {cost:N0} Gold)"`.

---

## 7. Chế Độ `Siêu Khó (RISKY)` Chỉ Đổi Ảnh Nền, Chưa Đổi Độ Khó & Phần Thưởng
- **File & dòng lỗi:** `UI/RoomBossExplorationController.cs:177-182`, `Core/GameSessionConfig.cs`, `Monster/MonsterSpawner.cs`, `Core/GameManager.cs`
  - `SetSuperMode(bool super)` hiện chỉ đổi sprite nền & đảo, không tác động tới HP/ATK Quái/Boss hay thưởng sau trận.
- **Cách sửa chuẩn:**
  1. Thêm `public static bool IsSuperBossMode;` vào `Core/GameSessionConfig.cs`.
  2. Đồng bộ `GameSessionConfig.IsSuperBossMode = super;` trong `RoomBossExplorationController.SetSuperMode(bool super)`.
  3. Trong `MonsterSpawner.cs` (khi `campStage >= 1 && campStage <= 15 && GameSessionConfig.IsSuperBossMode`): nhân HP & ATK Quái/Boss lên `1.6f`.
  4. Trong `GameManager.FinalizeEndMatch()` (khi `campStage >= 1 && campStage <= 15 && GameSessionConfig.IsSuperBossMode`): nhân thưởng Gold & EXP lên `1.5f`.

---

## 8. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. `Unity Console = 0 errors`.
2. Kiểm thử Play Mode xác nhận đủ 5 kịch bản:
   - Càn quét ải chưa đủ 3 sao bị chặn; càn quét ải đủ 3 sao trừ đúng Vé & Thể lực.
   - Nhãn hệ Quái/Boss ở `PopupGateBoss` khớp 100% với `ElementSystem.GetElementName` (`1=Sét, 2=Cây, 3=Nước, 4=Lửa, 5=Đất`).
   - Tab Thanh lý bán hết không tự hồi lại đồ miễn phí; mua Hero/Pet/Bom ở Cửa hàng cập nhật đúng cờ sở hữu bên `PopupEquip`.
   - Nút Làm mới Cửa hàng xoay danh sách & đồng hồ đếm ngược chạy thật.
   - Bàn rèn hiển thị đúng Thể lực & số Bùa may mắn, quay đúng xác suất `85%` / `100%`.
3. Chụp 2 ảnh xác minh lưu tại `Assets/Screenshots/`:
   - `logic03_campaign_stamina_and_elements.png` (Chiến dịch hiện đúng lượt đánh/vé/thể lực thật & hệ quái khớp `ElementSystem`).
   - `logic03_shop_sell_and_forge_chance.png` (Cửa hàng đồng hồ chạy thật / tab Thanh lý không hồi miễn phí hoặc Bàn rèn hiện số Bùa & thể lực thật).
4. Viết báo cáo ngắn tại `_handoff/03_done/LOGIC_03_report.md` và cập nhật `LOGIC_03` → `DONE` trên `00_BOARD.md`.
