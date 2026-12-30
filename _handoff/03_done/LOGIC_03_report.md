# Báo cáo hoàn thành LOGIC_03 — Chuẩn Hóa 7 Lỗi Logic Thám Hiểm, Cửa Hàng & Kinh Tế

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã test đủ 5 kịch bản Play Mode & chụp đủ 2 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Các lỗi logic đã sửa triệt để
1. **Thể lực, Vé càn quét & lượt đánh ngày thật trong Chiến dịch:**
   - [PlayerEconomy.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/PlayerEconomy.cs): bổ sung `Stamina` (`BoomBa_Stamina`, max `30`), `TrySpendStamina`, `AddStamina`, `SweepTickets` (`BoomBa_SweepTickets`, mặc định `25`), `TrySpendSweepTickets`.
   - [CampaignPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/CampaignPanelController.cs): theo dõi lượt đánh theo ngày `BoomBa_StageAttempts_{yyyyMMdd}_{stageId}` (tối đa `3/3`), chặn vào ải khóa / hết lượt / thiếu thể lực; `QuickSweep` bắt buộc ải đạt `3★`, đủ Vé & đủ `times * 5` Thể lực, và hiển thị số thật lên UI.
2. **Thống nhất hệ Ngũ hành Quái vật ở Thám Hiểm:**
   - [RoomBossExplorationController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/RoomBossExplorationController.cs): `GetMonsterElementName(int type)` gọi trực tiếp `ElementSystem.GetElementName(type)` (`1=Sét, 2=Cây, 3=Nước, 4=Lửa, 5=Đất`).
3. **Chặn tạo vàng vô hạn tab Thanh lý:**
   - [ShopAndSellPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs): chỉ seed 4 vật phẩm khởi đầu **1 lần duy nhất** qua cờ `BoomBa_ShopStarterSeeded` trong `EnsureLoaded()`; `PopulateSellCards()` chỉ hiện món có `GetItemQty > 0` (túi rỗng báo `"Túi đồ trống"`).
4. **Lưu cờ sở hữu khi mua Hero / Pet / Bom & chọn ô Phụ kiện trống:**
   - [ShopAndSellPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs): lưu `SetHeroOwned` / `SetPetOwned` / `BoomBa_BombOwned_{bId}`, chặn mua lại Hero/Pet đã sở hữu (`"(Đã sở hữu)"`), dùng `hDb.price` thật từ `character.txt`, và gắn Phụ kiện mua mới vào ô lục giác mở khóa đang trống đầu tiên.
5. **Làm mới Cửa hàng xoay hàng thật & đồng hồ đếm ngược thật:**
   - [ShopAndSellPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs): thêm `_shopRotationSeed` xoay danh sách `Consume` / `Bomb` / `Gadget` và `Update()` đếm ngược `bottomTimerText` (`hh:mm:ss`).
6. **Bàn rèn dùng Thể lực thật, số Bùa may mắn thật & xác suất `85% / 100%`:**
   - [PlayerEconomy.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/PlayerEconomy.cs): thêm `TryUpgradeBombWithChance(bombId, chancePercent, out upgraded, out newLevel, out cost)`.
   - [UpgradePanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/UpgradePanelController.cs): hiển thị `$"{PlayerEconomy.Stamina}/30"`, theo dõi `BoomBa_LuckyCharmQty` (`Bùa may mắn [5]`), chặn bật Bùa khi hết và quay đúng xác suất `85%` (hoặc `100%` và trừ 1 Bùa).
7. **Chế độ `Siêu Khó (RISKY)` nhân độ khó & phần thưởng thật:**
   - [GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs): thêm `IsSuperBossMode`, đồng bộ từ `RoomBossExplorationController.SetSuperMode`.
   - [MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs): nhân HP & ATK Quái/Boss `×1.6f` khi `IsSuperBossMode`.
   - [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs): nhân thưởng Gold & EXP `×1.5f` khi `IsSuperBossMode`.

## 2. Kết quả kiểm thử Play Mode (5 kịch bản) & Ảnh xác minh
- `Unity Console`: **0 errors**.
- Kết quả assertion runtime: `sweepBlocked=True` (ải <3★), `sweepOk=True`, `st=30->25`, `tk=25->24`, `elems=Sét/Cây/Nước/Lửa/Đất`, `super=True`, `shopSeed=0->1`, `forgeEnergyTxt=25/30`, `charmLbl=Bùa may mắn [5]`.
- Ảnh chụp:
  - `Assets/Screenshots/logic03_campaign_stamina_and_elements.png`
  - `Assets/Screenshots/logic03_shop_sell_and_forge_chance.png`
