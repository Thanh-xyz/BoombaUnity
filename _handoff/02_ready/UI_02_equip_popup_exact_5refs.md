# UI_02 (MÀN 2: POPUP TRANG BỊ 6 TAB) — Dựng `EquipPanel` Chuẩn Từng Chi Tiết Theo 5 Ảnh Mẫu Gốc

> **5 Ảnh mẫu đối chiếu bắt buộc (đều ở `/home/thanh/Downloads/`):**
> - Tab 1 (**Nhân vật**): `/home/thanh/Downloads/boom-ba-online-08_HKHY.jpg`
> - Tab 2 (**Bom**): `/home/thanh/Downloads/boom-ba-online-8.jpg`
> - Tab 3 (**Thú cưng**): `/home/thanh/Downloads/2game-trai-nghiem-boom-ba-online-11s.jpg`
> - Tab 5 (**Phụ kiện 6 ô lục giác**): `/home/thanh/Downloads/images (5).jpeg`
> - Tab 6 (**Danh hiệu / Khung xanh neon**): `/home/thanh/Downloads/images (4).jpeg`
>
> **Ghi chú nhỏ dọn `UI_01`:** Khi đóng `EquipPanel` về Sảnh chính, đảm bảo ẩn hẳn viền hộp tối thừa nằm ngay dưới thẻ `THÁM HIỂM` trong `ui01_lobby_hinh1.png`.

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn Trong `BoomBa/Assets/BoomBaAssets/UI_Original/` (0 file thiếu)
- **Khung Popup kem & Tab:** `common/background/bgr_content_1.png` (9-slice kem sáng `#F4ECE0`), `common/background/bgr_content_6.png` (nâu viền ngoài), `common/tab/tab_0_on.png` (vàng cam đang chọn), `common/tab/tab_0_off.png` (nâu kem chưa chọn), `common/button/btn_close_1.png` (nút `X` đỏ tròn lớn).
- **Cột trái Preview & 3 Thanh Chỉ Số 10 Đoạn:** `equipscene/bgr_char.png`, `common/icon/{icon_hp,icon_atk,power,speed,bom}.png`.
- **Thẻ Item & Phụ Kiện Lục Giác:** `common/border/round_border{1..5}.png`, `equipscene/{bgr_item_lable,bgr_label,btn_info,gadget_bgr,gadget_lock,gadget_add}.png`, `roomscene/Lock.png`.

---

## 1B. Bảng Tọa Độ & Sprite Trích Trực Tiếp Từ `PopupEquip.prefab` Gốc (`MetaBomb_Exported` — 1136×640 scale lên 1280×720)
> **Lưu ý:** Dùng thẳng bảng tọa độ & tên sprite chính xác dưới đây (không copy `.prefab` cũ):
- `PopupEquip/Bgr`: `size=(1086, 606)`, `anchor=(0.5, 0.5)`, sprite = `common/background/bgr_round_1.png` (`Sliced`)
- `PopupEquip/Bgr/Brg_Content`: `pos=(0, -30)`, `size=(1050, 507)`, sprite = `common/background/bgr_content_1.png` (`Sliced`)
- `PopupEquip/Bgr/Button_Equip_Close`: `anchor=(1, 1)`, `pos=(-13, -21)`, `size=(64, 66)`, sprite = `common/button/btn_close_1.png`
- `PopupEquip/Bgr/Scroll View` (TabBar): `pos=(-10, 240)`, `size=(1028, 120)`
- `PanelCharacter` (Trái): `anchor=(0, 0.5)`, `pos=(10, 0)`, `size=(340, 480)`, sprite = `equipscene/bgr_char.png` (`Sliced`)
- `Scroll_Item` & `PanelSymbol` (Phải): `anchor=(1, 0.5)`, `pos=(-5, 0)`, `size=(690, 480)`, sprite = `common/background/bgr_content_2.png` (`Sliced`)
- `PanelGadget` (Tab 5): `anchor=(1, 0.5)`, `pos=(-30, 0)`, `size=(640, 480)`, sprite = `equipscene/gadget_bgr.png`, **6 ô `100×100` chuẩn tuyệt đối theo YAML gốc:**
  - `Slot 0` (Đỉnh trên, Lv.1): `anchor=(0.5, 1.0)`, `pos=(0, -10)`
  - `Slot 1` (Phải trên, Lv.5): `anchor=(1.0, 1.0)`, `pos=(-100, -90)`
  - `Slot 2` (Phải dưới, Lv.10): `anchor=(1.0, 0.0)`, `pos=(-100, 105)`
  - `Slot 3` (Đáy dưới, Lv.20): `anchor=(0.5, 0.0)`, `pos=(0, 10)`
  - `Slot 4` (Trái dưới, Lv.30): `anchor=(0.0, 0.0)`, `pos=(100, 105)`
  - `Slot 5` (Trái trên, Lv.40): `anchor=(0.0, 1.0)`, `pos=(100, -90)`
  - Huy hiệu cấp độ mỗi ô: `common/other/bgr_lvl_1.png` (`47×46`, `anchor=(1,0)`, `pos=(-5, 11.5)`)
  - Icon phụ kiện thật (copy PNG sạch sang `Assets/BoomBaAssets/UI_Original/gadget_icons/`): `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/gadget/gadget_*.png`

---

## 2. Cấu Trúc `PopupEquip` Chuẩn 1200×640 (Khớp 100% Cả 5 Ảnh Mẫu)

### A. Khung Ngoài & 6 Tab Trên Cùng
- **Khung Popup (`1180×620`, chính giữa màn hình):** viền nâu ngoài (`bgr_content_6.png` bo góc) + thân kem sáng (`bgr_content_1.png`, `#F4ECE0`, `Image.Type.Sliced`).
- **Nút `X` (`btn_close_1.png`, `72×72`):** nổi hẳn góc trên phải (`anchoredPosition = (580, 298)`).
- **6 Tab ngang trên cùng (`y = +272`, mỗi tab `168×54`):**
  1. `Nhân vật` | 2. `Bom` | 3. `Thú cưng` | 4. `Trang phục` | 5. `Phụ kiện` | 6. `Danh hiệu`
  - Tab đang chọn dùng **`tab_0_on.png`** (vàng sáng `#FFBE00`, chữ nâu đậm); tab chưa chọn dùng **`tab_0_off.png`** (nâu kem).

### B. Cột Trái Cố Định (`x = -395, y = -22, w = 345, h = 515`) — Giống Hệt Cả 5 Ảnh Mẫu!
- **Nền:** `equipscene/bgr_char.png` (giữ đúng tỉ lệ dọc).
- **Khu vực bục đứng (nửa trên):**
  - Hiện cụm Spine Preview `3.4.02` (chỉ bật khi `EquipPanel` mở, ẩn khi đóng về Sảnh): **Pet bên trái**, **Hero ở giữa**, **Bom bên phải**, cùng nhãn **Danh hiệu** phía trên đầu Hero.
- **Hộp Chỉ Số (nửa dưới `bgr_char`, nền xanh đậm `#0B2238CC` bo góc):**
  - Hàng 1: `icon_hp.png` (trái tim đỏ) + **Tổng HP** to trắng đậm (`26pt`).
  - Hàng 2: `icon_atk.png` (tia lửa cam) + **Tổng ATK** to trắng đậm (`26pt`).
  - **3 Thanh Ô Vuông 10 Đoạn** (tạo 10 ô vuông nhỏ `18×14` liên tiếp cho mỗi thanh):
    1. **`Độ dài`** (`power.png`): ô `1..lengthMin` tô **xanh dương `#00A8FF`**, ô `lengthMin+1..lengthMax` tô **vàng `#FFB800`**, còn lại **đen `#111820`**.
    2. **`Tốc độ`** (`speed.png`): `speedMin` xanh dương, `speedMax` vàng.
    3. **`Số lượng`** (`bom.png`): `boomMin` xanh dương, `boomMax` vàng.
  - Dòng chú thích đáy: **`Mặc định [■ xanh dương]    Tối đa [■ vàng]`**.

### C. Khu Nội Dung Phải (`x = +190, y = -22, w = 770, h = 515`, có `ScrollRect` cuộn dọc mượt) — 6 Tab Đúng Từng Ảnh Mẫu
1. **Tab 1 — `Nhân vật` (`boom-ba-online-08_HKHY.jpg`):**
   - Lưới **2 cột** thẻ kem sáng (`365×225`, viền nét đứt / viền xám bo góc):
     - Trái: chân dung lớn `ico_chac_*` (`110×110`, `preserveAspect = true`) + tên Hero đậm ở dưới.
     - Phải: nút trạng thái/cấp (`Lv.X` hoặc `"Đang dùng"` ruy-băng đỏ góc trên phải) + thanh `icon_hp` + số HP + thanh `icon_atk` + số ATK.
     - Đáy phải: **icon skill tròn** (`skill_hero*_1.png`) + **tên kỹ năng** + nút `btn_info.png` (`i`).
2. **Tab 2 — `Bom` (`boom-ba-online-8.jpg`):**
   - Lưới **2 cột** thẻ kem ấm (`365×118`, nền `#F7E8D0`, viền nâu đậm):
     - Trái: ô vuông `92×92` chứa `ico_bomb_*` + viền màu theo rank (`round_border1..5.png`) + **huy hiệu sao xanh cấp độ** góc dưới phải.
     - Phải: tên Bom đậm + dòng **`Hệ: Nước / Đất / Lửa / Sét / Cây`** tô đúng màu ngũ hành + thanh `icon_atk` + số ATK tổng.
     - Ruy-băng chéo đỏ **`"Đang dùng"`** ở góc trên phải của Bom đang chọn.
3. **Tab 3 — `Thú cưng` (`2game-trai-nghiem-boom-ba-online-11s.jpg`):**
   - Danh sách **1 cột** thẻ ngang rộng (`740×210`, nền kem `#F3DFC1`, viền nâu):
     - Nhãn tên Pet góc trên trái (`bgr_label.png`) + ruy-băng đỏ **`"Đang dùng"`** góc trên phải.
     - Trái: icon Pet lớn `ico_pet_*` (`115×115`, `preserveAspect = true`).
     - Phải: **3 ô tròn kỹ năng** (`Lv1` mở khóa, `Lv15` & `Lv30` hiện khóa vàng `Lock.png` + chữ đỏ `"Cấp độ 15"` / `"Cấp độ 30"` nếu Pet chưa đủ cấp) + 2 nút đáy **`Cho ăn`** (mở `PetFoodPanel`) & **`Nâng cấp`**.
4. **Tab 4 — `Trang phục`:**
   - Lưới **2 cột** thẻ kem (4 trang phục của Hero đang chọn từ `set_avatar.txt`: `Áo nữ`, `Hầu gái`, `Giáng sinh`, `Quân phục`), hiện `+HP` & ruy-băng `"Đang dùng"`.
5. **Tab 5 — `Phụ kiện` (`images (5).jpeg`):**
   - **Nền toàn vùng phải:** `equipscene/gadget_bgr.png` (hình lục giác cyan neon!).
   - Đặt đúng **6 ô phụ kiện tại 6 đỉnh hình lục giác** (kích thước `96×96`, viền xanh cyan):
     - Đỉnh trên `(0, +165)`: Slot 1 (`Lv.1`)
     - Phải trên `(+205, +75)`: Slot 2 (`Lv.5`)
     - Phải dưới `(+205, -85)`: Slot 3 (`Lv.10`)
     - Đáy dưới `(0, -175)`: Slot 4 (`Lv.20`)
     - Trái dưới `(-205, -85)`: Slot 5 (`Lv.30`)
     - Trái trên `(-205, +75)`: Slot 6 (`Lv.40`)
   - Ô chưa đủ cấp hiện khóa vàng **`gadget_lock.png`** + `"Lv. X"`; ô mở chưa gắn hiện `gadget_add.png`; ô đã gắn hiện tên/icon + cấp độ xanh góc dưới phải. Bấm vào để gắn/tháo/nâng cấp ngay!
6. **Tab 6 — `Danh hiệu` (`images (4).jpeg`):**
   - Lưới **2 cột** thẻ **xanh đậm viền cyan glowing (`bgr_item_lable.png`)** (`365×165`), tên danh hiệu to vàng ở giữa, đáy hiện `icon_hp + HP` & `icon_atk + ATK`, ruy-băng đỏ `"Đang dùng"` góc trên phải.

---

## 3. Kiểm chứng Bắt Buộc (Chụp 3 Ảnh Đối Chiếu Trực Tiếp Với 5 Ảnh Mẫu)
- [ ] Tạo & chạy menu **`BoomBa/UI_02/Build PopupEquip Exact 5 Refs`**.
- [ ] `Unity Console = 0 errors`.
- [ ] Chụp **`Assets/Screenshots/ui02_equip_hero_bomb.png`** (Tab Nhân vật hoặc Tab Bom — khung kem sáng, 6 tab vàng/nâu trên đỉnh, cột trái `bgr_char` + 3 thanh 10 đoạn xanh/vàng, ruy-băng `"Đang dùng"`).
- [ ] Chụp **`Assets/Screenshots/ui02_equip_pet.png`** (Tab Thú cưng — thẻ ngang rộng, 3 ô skill tròn có khóa `Cấp độ 15 / 30`).
- [ ] Chụp **`Assets/Screenshots/ui02_equip_gadget.png`** (Tab Phụ kiện — nền `gadget_bgr.png` lục giác cyan, 6 ô nằm đúng 6 đỉnh lục giác quanh tâm).
- [ ] Ghi báo cáo vào `_handoff/03_done/UI_02_report.md` và đánh dấu `UI_02 = DONE` trong `_handoff/00_BOARD.md`.
