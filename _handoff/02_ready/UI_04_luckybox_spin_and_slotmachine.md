# UI_04 (MÀN 4: RƯƠNG MAY MẮN, VÒNG QUAY & SLOT MACHINE) — Dựng `PopupLuckyBox`, `PopupLuckySpin`, `SlotMachine` & `SMPayTable` Chuẩn Tọa Độ YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - `Resources/prefabs/common/PopupLuckyBox.prefab`
> - `Resources/prefabs/common/PopupLuckySpin.prefab`
> - `Resources/prefabs/slotmachine/SlotMachine.prefab` & `SMPayTable.prefab`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn + 3 PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - LuckyBox: `luckybox/{title_chest_gold,title_chest_gem}.png`, `common/background/{bgr_round_1,bgr_content_1,bgr_content_2,bgr_content_3,bgr_content_4}.png`, `common/button/{btn_close_1,btn_type1_1,btn_type1_4,btn_type1_5}.png`, `common/icon/{gold,gem,energy,atomic}.png`.
  - LuckySpin: `luckyspin/{bgr_lucky2,Ellipse-11,Ellipse,spin_1,spin_2,slot_hide,spin_hanger,star}.png`, `common/border/round_border5.png`, `gadget_icons/gadget_*.png`.
  - SlotMachine: `slotmachine/{bgr_round_sm,line_sm,bgr_item_sm1,extend_sm,bgr_slot_machine,title_slot_machine,title_slot_machine1,bgr_slot,bgr_digital,jackpot,bound_slot,bound_slot1,info,bet_max,bet-,bet+,spin,spin2}.png`, `actionscene/next_btn.png`.
  - TopBar: `PlayerBGR.png`, `Add_Btn.png` (đã có trong `UI_Original/lobby_icons/`).
- **Copy thêm PNG sạch từ `MetaBomb_Exported` (nếu chưa có trong `BoomBa/Assets/BoomBaAssets/UI_Original/`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_round.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_round.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_ui.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_ui.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/slotmachine/item_sm_*.png` → `Assets/BoomBaAssets/UI_Original/slotmachine_items/` (đảm bảo copy đủ tất cả icon cuộn `item_sm_*.png`).

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupLuckyBox` (2 Rương Song Song: Rương Vàng & Rương Kim Cương)
- `BgrPopup`: stretch full, `#000000` (`a=0.71`).
- `Button_Close`: `anchor=(1, 1)`, `pos=(526, 276)` (tương đương góc trên phải khung `BoxRight`), `size=(64, 66)`, `btn_close_1.png`.
- **Cột Trái `BoxLeft` (Rương Vàng):** `pos=(-287, -35)`, `size=(475, 540)`, nền `bgr_round_1.png` (`Sliced`):
  - `bgr_content` (`437.5×534`, `pos=(0, 11)`, `bgr_content_1.png`) → `bgr_content (1)` (`424×478`, `pos=(0, -18)`, `bgr_content_2.png`).
  - **`BroadTitle` (Đầu rương vàng):** `pos=(0, 259)`, `size=(527, 165)`, sprite = `luckybox/title_chest_gold.png`, chữ **`"Rương Vàng"`** (`24pt`, `#F9D612`, `pos=(0, 37.8)`).
  - Nhãn `Note`: `pos=(-105, 206)`, `"Có thể nhận:"` (`19pt`, `#565656`).
  - `Scroll View` xem trước phần thưởng: `pos=(0, 82)`, `size=(400, 270)`.
  - Đồng hồ miễn phí: `TimeFreeOpen` (`pos=(41, -69)`, `#565656` + giá trị `#9900A5` `17pt`), `NumberFreeOpen` (`pos=(41, -98)`, `"Lượt miễn phí:"` + `"0/5"` `#9900A5`).
  - 2 hộp giá (`174×55`, `bgr_content_3.png` `Sliced`, kèm `gold.png` `35×35` + số trắng `20pt`): `Price_1_Gold` (`pos=(-110, -142)`), `Price_10_Gold` (`pos=(112, -142)`).
  - 2 nút mở rương: `Spin_1_Gold` (`pos=(-110, -206)`, `size=(164, 60)`, `btn_type1_4.png`, `"Mở 1 lần"` `18pt`) & `Spin_10_Gold` (`pos=(109, -206)`, `size=(170, 66)`, `btn_type1_1.png`, `"Mở 10 lần"` `18pt`).
- **Cột Phải `BoxRight` (Rương Kim Cương):** `pos=(252, -35)`, `size=(475, 540)`, nền `bgr_content_4.png` (`Sliced`), cấu trúc y hệt `BoxLeft` nhưng dùng:
  - `BroadTitle`: `luckybox/title_chest_gem.png`, chữ **`"Rương Kim Cương"`** (`24pt`, `#CC98FF`).
  - `Price_1_Gem` / `Price_10_Gem` dùng icon `gem.png` (`35×35`).
  - `Spin_1_Gem`: `btn_type1_5.png` (tím), `Spin_10_Gem`: `btn_type1_1.png` (xanh/vàng).
  - Ghi chú bảo hiểm: `"Mở 10 lần chắc chắn nhận thú cưng"` (`pos=(1, -62)`, `18pt`, `#004CFF`).

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupLuckySpin` (Bánh Xe 6 Múi Tròn + Danh Sách Phần Thưởng Phải)
- `BgrPopup`: `#000000` (`a=0.94`), `Top_Bar` (`anchor=(0.5, 1)`, `pos=(0, -5)`) hiện `Stamina / Gold / Diamond` (`PlayerBGR.png`).
- `Bgr`: `pos=(0, -27)`, `size=(960, 552)`, `luckyspin/bgr_lucky2.png` (`Sliced`), tiêu đề `title`: `pos=(0, 230.6)`, **`"VÒNG QUAY MAY MẮN"`** (`28pt`, `#FFC03C`).
- **Bánh xe trái `bgrspin`:** `pos=(-291, -10)`, `size=(447, 447)`, sprite = `luckyspin/Ellipse-11.png`:
  - `LuckySpin` xoay 6 múi `Slot 0..5` cách nhau `60°` quanh tâm: mỗi múi `Content` (`pos=(0, 100)`, `size=(186, 186)`) luân phiên **`luckyspin/spin_1.png`** (múi chẵn) & **`luckyspin/spin_2.png`** (múi lẻ), highlight `slot_hide.png` (`a=0.78`), ô item `65×65` (`pos=(0, -48)`, `mask_round.png` + `round_border5.png` + tên `#76482A` `20pt`).
  - Viền vòng tròn ngoài `elipse`: `412×412`, `luckyspin/Ellipse.png`.
  - **Nút trung tâm `SpinBtn`:** `pos=(0, 0)`, `size=(255, 310)`, `scale=(0.5, 0.5)`, sprite = `luckyspin/spin_hanger.png` (mũi tên chỉ lên trên!), chữ **`"QUAY"`** (`45pt` trắng, `pos=(0, 33.6)`), giá Gem (`gem.png` + `"10"` trắng).
  - Đáy bánh xe `Refresh` (`anchor=(0.5, 0)`): `"Tự động làm mới:"` (`20pt` trắng) + đồng hồ `#FF1E1E`.
- **Khung phải `bgrcontent`:** `pos=(75, -10)`, `size=(778, 415)`, `luckyspin/bgr_lucky2.png` (`Sliced`), nút `Close` (`64×66`, `anchor=(1,1)`, `pos=(-5, -5)`), dòng trên `"Tăng +1 [star.png] mỗi lượt quay"` (`#FF9000` `20pt`), `Scroll View` lịch sử / danh sách phần thưởng (`pos=(122.5, 0)`, `size=(-245, 0)`).

---

## 4. Bảng Tọa Độ YAML Gốc — `SlotMachine` (Máy Quay 3 Cuộn + Jackpot LED Đỏ) & `SMPayTable`
- **Máy chính `Rounds`:** `pos=(0, -25)`, `size=(720, 448)`, nền `slotmachine/bgr_slot_machine.png`.
  - `Title` (Đỉnh máy nhấp nháy): `anchor=(0.5, 1)`, `pos=(0, 15)`, `size=(392, 116)`, luân phiên `title_slot_machine.png` & `title_slot_machine1.png`.
  - **`Main` (Khung 3 cuộn):** `anchor=(0, 0.5)`, `pos=(74, 0)`, `size=(372, 236)`, nền `slotmachine/bgr_slot.png`.
    - **`JackPot` LED đỏ:** `anchor=(1, 1)`, `pos=(10, 14)`, `size=(270, 44)`, nền `bgr_digital.png` (`Sliced`), nhãn `jackpot.png` (`136×32`), `gem.png` (`40×39`), số LED đỏ **`40pt` `#FF1111`**.
    - **3 Cuộn `Slots` (`SlotItemSM 0..2`):** đặt tại `x = -115, 0, +115`, mỗi cuộn `100×200` (có `Mask` `mask_ui.png`), mỗi ô icon `100×100` (`item_sm_*.png`) xếp dọc cách nhau `100px` (`y = 150, 50, -50`).
    - Viền đèn chớp `Bound`: luân phiên `bound_slot.png` & `bound_slot1.png`.
    - **Hộp `Pay` đáy (`412×74`, `anchor=(0.5, 0)`, `pos=(0, -5)`):**
      - Trái `Win` (`200×44`, `bgr_digital.png`): chữ vàng `#F0E30B` `"WIN"`, `gem.png`, số LED đỏ `30pt` `#FF1111`.
      - Phải `Bet` (`200×44`, `bgr_digital.png`): chữ trắng `"BET"`, `gem.png`, số LED đỏ `30pt` `#FF1111`.
  - **Cột nút phải `Action` (`150×366`, `anchor=(1, 0)`, `pos=(-60.5, 25.5)`):** xếp dọc 5 nút chuẩn sprite gốc:
    1. `Info` (`124×60`, `slotmachine/info.png`) — mở `SMPayTable`.
    2. `BetMax` (`124×60`, `slotmachine/bet_max.png`).
    3. `Bet-` (`124×60`, `slotmachine/bet-.png`).
    4. `Bet+` (`124×60`, `slotmachine/bet+.png`).
    5. `Spin` (`148.8×72`, `slotmachine/spin.png` khi sẵn sàng / `spin2.png` khi đang quay).
  - Nút mở rộng bảng Top bên trái `Extend`: `anchor=(0, 0.5)`, `size=(36, 40)`, `scale=(-1, 1)`, `extend_sm.png` → bật/tắt bảng `Top` (`380×420`, `bgr_round_sm.png`, tiêu đề `#1AFBDC`, đường kẻ `line_sm.png`, header `bgr_item_sm1.png`).
- **Bảng thưởng `SMPayTable`:** `size=(716, 550)`, `bgr_round_sm.png` (`Sliced`), tiêu đề `"Bảng Thưởng"` (`27pt`, `#1AFBDC`), `Close` (`70×70`, `btn_close_1.png`), dòng chú thích vàng `#F5CD15` `"Thưởng nhân theo mức cược"`, các hàng `SMPayCell` (`700px`, `bgr_item_sm1.png`) gồm 3 icon bên trái + mũi tên `actionscene/next_btn.png` (`34×49`, `scale=(-1,1)`) + hệ số trắng `30pt` hoặc `jackpot.png`.

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nối nút **`Rương`** (Dock đáy Sảnh) → `PopupLuckyBox`, **`Quay`** (Dock đáy Sảnh) → `PopupLuckySpin`, **`Slot Machine`** (Dock trái Sảnh) → `SlotMachine`, giữ nguyên toàn bộ logic phần thưởng & 5 SFX đã làm ở `P09` và `P13`.
2. `Unity Console = 0 errors`.
3. Chụp 3 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui04_luckybox.png` (2 rương Vàng & Kim Cương song song đúng `title_chest_gold`/`title_chest_gem`).
   - `ui04_luckyspin.png` (bánh xe 6 múi `spin_1/spin_2` + nút `spin_hanger` + danh sách phải).
   - `ui04_slotmachine.png` (máy 3 cuộn `bgr_slot_machine`, LED đỏ `JackPot/Win/Bet`, 5 nút `Info/BetMax/Bet-/Bet+/Spin`).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_04_report.md` và cập nhật `UI_04` → `DONE` trên `00_BOARD.md`.
