# P13 — Máy Slot Machine (`3 Cuộn`), Cửa Hàng Tiêu Hao & Thanh Lý (`SellItem`)

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P13_slotmachine_shop_sell_spec.md`
> Unity đích: `6000.0.85f2` (2D URP)

---

## 1. Mục tiêu & Phạm vi
1. **Máy Slot Machine (`SlotMachinePanelController`):** 3 cuộn quay mượt theo đúng tốc độ & gia tốc hãm gốc (`3000f`, `-789f / -639f / -489f`), 10 biểu tượng + bảng trả thưởng `slot_machine.txt`, cược `Gem` (`+`, `-`, `MAX`), Jackpot pool offline (bắt đầu `5,000 Gem`) và đủ 5 SFX gốc.
2. **Cửa Hàng Tiêu Hao & Thanh Lý (`ShopAndSellPanelController`):**
   - Tab **Mua:** vật phẩm từ `item_consume.txt` (`X2 Exp`, `Super X2 Exp`, `Rương vàng`, `Chìa khóa vàng`).
   - Tab **Thanh lý:** bán đồ thừa theo giá `m_Number * dataPayOff[type][rank]` từ `thanhly.json` (`1,000..5,000 Gold`), giữ chuột `0.3s` tăng/giảm nhanh.

---

## 2. Đường dẫn Asset đã kiểm chứng (KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)
- **Database** (copy sang `Assets/BoomBaAssets/Database/` nếu chưa có):
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/slot_machine.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/item_consume.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/thanhly.json`
- **UI có sẵn (`Assets/BoomBaAssets/UI_Original/`):** `slotmachine/` (24 PNG), `shopscene/shop-roof.png`.
- **SFX có sẵn (`Assets/BoomBaAssets/Sounds/`):** `sm_bet.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `sm_cashout.ogg`, `popsicle_breaker.ogg`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P13_slotmachine_shop_sell_spec.md`.
- 3 cuộn: `speed = 3000f`, `decel = -789f / -639f / -489f`, `floor = 400f`, `tween = 0.5f`.
- Dùng biến đếm `float` cho `gemWin` (tránh bug `RoundToInt == 0` ở code gốc).

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/UI/SlotMachinePanelController.cs`: 3 cuộn + PayTable (`slot_machine.txt`), `minBet=10, offsetBet=10, maxBet=100`, khóa nút đóng khi đang quay, 5 SFX gốc.
2. `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs`: 2 Tab (`Mua` từ `item_consume.txt`, `Thanh lý` từ `thanhly.json` + giữ chuột `0.3s`).
3. Thêm nút **Slot Machine** & **Cửa Hàng** vào `LobbyScene`.
4. Editor Tool `Assets/_Project/Editor/P13SlotShopBuilder.cs` (`BoomBa/P13/Build SlotMachine & Shop UI`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP)
- Không copy `.meta`/`.asset`/`.prefab`/`.cs` từ APK.
- Không sửa hỏng `P02`–`P12`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test **Slot Machine:** đổi cược `+/- / MAX` (phát `sm_bet.ogg`), bấm quay 3 cuộn dừng tuần tự (`sm_spinning` → `sm_result`), thắng cộng `Gem` (không bị kẹt bộ đếm).
- [ ] Test **Cửa hàng & Thanh lý:** mua 1 vật phẩm tiêu hao, sau đó thanh lý lại nhận đúng `Gold` theo `thanhly.json`.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p13_slot_shop.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P13_report.md` và cập nhật `P13 = DONE` trong `_handoff/00_BOARD.md`.
