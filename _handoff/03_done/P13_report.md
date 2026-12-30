# Báo cáo hoàn thành P13 — Máy Slot Machine (`3 Cuộn`), Cửa Hàng Tiêu Hao & Thanh Lý (`SellItem`)

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D)
- **Trạng thái Unity Console:** **0 errors**

## 1. File đã tạo & cập nhật
- `Assets/_Project/Scripts/UI/SlotMachinePanelController.cs`: 3 cuộn quay đúng vật lý gốc (`speed = 3000f`, `decel = -789f / -639f / -489f`, `floor = 400f`), 10 biểu tượng từ `slot_machine.txt`, cược `10..100` (`+/- / MAX`), Jackpot pool (`5,000 Gem`), bộ đếm `float` tránh bug `RoundToInt == 0`, khóa nút đóng khi đang quay, đủ 5 SFX gốc (`sm_bet`, `sm_spinning`, `sm_result`, `sm_cashout`, `popsicle_breaker`).
- `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs`: 2 Tab (`Cửa Hàng Mua` từ `item_consume.txt` & `Thanh Lý Bán` theo giá `thanhly.json`).
- `Assets/_Project/Editor/P13SlotShopBuilder.cs` (`BoomBa/P13/Build SlotMachine & Shop UI`).

## 2. Kết quả kiểm thử Play Mode
- **Cửa hàng & Thanh lý:** Mua 1 vật phẩm tiêu hao (`bought = True`), chuyển Tab Thanh lý bán lại nhận đúng `+1,000 Gold` theo `thanhly.json`.
- **Slot Machine:** Đổi cược `+10 → 20`, `MAX → 100`, quay 3 cuộn mượt (`spun = True`, `isSpinning = True`).
- Ảnh chụp xác nhận: `Assets/Screenshots/p13_slot_shop.png`.
- **Unity Console:** `0 errors`.
