# Spec Kỹ Thuật P13 — Máy Slot Machine (`3 Cuộn`), Cửa Hàng Tiêu Hao & Thanh Lý (`SellItem`)

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP)

---

## 1. Slot Machine 3 Cuộn (`SlotMachineScript.cs` & `SlotItemSMScript.cs`)
- **Số cuộn:** `3` cuộn (`SlotMachineScript.cs:220-224`).
- **Mức cược (`onBet`, `SlotMachineScript.cs:84-119`):** đơn vị **Gem** (`currentBet = status.minBet` tại `:195`), `"max"` làm tròn xuống bội số của `offsetBet`, `"-"` / `"+"` tăng giảm theo `offsetBet`, phát `"sm_bet"` (`:119`).
- **Vật lý quay & dừng tuần tự:**
  - Gia tốc hãm 3 cuộn: `-789f`, `-639f`, `-489f` (`SlotMachineScript.cs:225-257`).
  - Tốc độ khởi điểm: `3000f` (`SlotItemSMScript.cs:67-72`), sàn tối thiểu `400f` (`:168-171`).
  - Tween dừng cuối: `duration = 0.5f` (`SlotItemSMScript.cs:119-145`).
  - Khóa nút đóng khi `isSpinning == true` (`SlotMachineScript.cs:130-137`).
- **Lưu ý bug code gốc cần tránh:** `SlotMachineScript.cs:332-349` dùng `Mathf.RoundToInt(addGem * Time.deltaTime)` có thể bị kẹt ở `0` nếu `addGem` nhỏ → bản `BoomBa` nên dùng biến đếm `float` cộng dồn trong `~1.0s`.
- **SFX:** `sm_bet.ogg`, `sm_spinning.ogg` (loop), `sm_result.ogg` (mỗi cuộn dừng), `sm_cashout.ogg` (loop khi thắng), `popsicle_breaker.ogg`.
- **RNG & tích lũy Jackpot:** **`UNKNOWN`** trong C# client (server xử lý Event `231`/`232`).

### Bảng thưởng gốc (`pack/database/slot_machine.txt`)
- 10 biểu tượng (`id=1..10`): `Pika Long`, `UFO`, `Số 7`, `Chanh vàng`, `BAR×3`, `BAR×2`, `BAR`, `Pha lê`, `Dưa xanh`, `Kim cương`.
- 12 tổ hợp thưởng: `[1,1,1] = Jackpot (-1)`, `[2,2,2] = 500x`, `[3,3,3] = 100x`, `[4,4,4] = 100x`, `[5,5,5] = 50x`, `[6,6,6] = 40x`, `[7,7,7] = 30x`, `[8,8,8] = 20x`, `[9,9,9] = 20x`, `[10,10,10] = 10x`, `[10,10] = 5x`, `[10] = 2x`.

---

## 2. Cửa Hàng Tiêu Hao & Thanh Lý (`PopupSellItem.cs`, `item_consume.txt`, `thanhly.json`)
- **Công thức tổng giá bán (`PopupSellItem.cs:125`):**
  ```csharp
  long total = m_Number * dataPayOff[m_Model.itemModel.type][m_Model.itemModel.rank];
  ```
- **Tương tác tăng/giảm số lượng (`PopupSellItem.cs:38, 40, 110-165`):**
  - `TIME_CLICK = 0.2f`, `TIME_HOLD = 0.3f`, khoảng cách kéo tối đa `20f`.
  - Clamp `1 <= m_Number <= itemModel.number`.
- **Giá thanh lý (`thanhly.json`):** `rank 1 = 1000 Gold`, `rank 2 = 2000`, `rank 3 = 3000`, `rank 4 = 4000`, `rank 5 = 5000`.
- **Vật phẩm tiêu hao (`item_consume.txt`):** `X2 Exp (10 trận)`, `Super X2 Exp (100 trận)`, `Rương vàng`, `Chìa khóa vàng`, ...
