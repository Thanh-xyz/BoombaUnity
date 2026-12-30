# UI_11 (TRANG BỊ — PHẦN 4: TAB 7 THÚ CƯỠI UFO, CHỌN NHANH BOM & VẬT PHẨM TRƯỚC TRẬN) — Dựng `PopupUFO`, `ItemUFOGroup`, `PopupChooseEquip` & `PopupBoomAll` Chuẩn YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` + `ExportedUnityProject`):**
> - Prefab YAML: `Resources/prefabs/equipscene/{PopupUFO,ItemUFOGroup}.prefab`, `Resources/prefabs/roomscene/{PopupChooseEquip,ItemEquip}.prefab`, `Resources/prefabs/common/PopupBoomAll.prefab`
> - Database gốc: `Resources/pack/database/Ufo.txt` (5 thú cưỡi UFO)
> - Logic C# gốc: `PopupChooseEquip.cs`, `PopupEquip.prefab` (`PanelUFO` — Tab thứ 7 trong màn Trang bị!)
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & Spine JSON đã patch `3.4.02` trong Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng Có Sẵn + 3 Nhóm Asset Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Khung & Nút: `common/background/{bgr_round_1,bgr_round_4,bgr_content_1,bgr_content_7,bgr_content_15,bgr_content_16}.png`, `common/button/{btn_close_1,btn_type1_1}.png`, `common/border/round_border1.png`, `common/focus/focus_item_2.png`, `effect/mask_round.png`.
  - Icon & Thẻ: `equipscene/{bgr_item_lable,bgr_label,btn_join,info_symbol,label_symbol}.png`, `common/icon/{gem,icon_hp,icon_atk}.png`, `common/progress/{progress_bar4,progress_bar5}.png`, `consume/consume_*.png`.
- **Copy thêm 3 nhóm asset sạch từ `MetaBomb_Exported`:**
  1. **5 Icon Thú cưỡi UFO (`ico_ufo_1..5.png`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/ufo/ico_ufo_*.png` → `Assets/BoomBaAssets/UI_Original/ufo_icons/`
  2. **5 Spine Thú cưỡi UFO (`UFO1..UFO5`, `tf=False, path=False`, anim `Idle`):** từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/ufo/{1,2,3,4,5}/` copy **chỉ 3 file sạch mỗi thư mục**: `UFO{id}.json`, `UFO{id}.atlas.atlas` (**đổi tên thành `UFO{id}.atlas.txt`**), `UFO{id}.png` (tuyệt đối không copy `.meta`/`.asset`/`.mat` trong thư mục nguồn) → `Assets/BoomBaAssets/Spine/UFO/{1..5}/`, **patch `"spine": "3.4.02"`**, tạo Material URP 2D `Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`.
  3. **Database `Ufo.txt`:** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/Ufo.txt` → copy sang `Assets/BoomBaAssets/Database/Ufo.txt`.

---

## 2. Dữ Liệu Chuẩn 5 Thú Cưỡi UFO Từ `Ufo.txt` Gốc

| ID | Tên UFO | Điều kiện mở (`des`) | Hiệu ứng (`effect`) | +ATK | +HP | Giá Gem (`price`) | Spine (`3.4.02`) |
|---|---|---|---|---:|---:|---:|---|
| 1 | **Đĩa bay** | Đạt level 5 | ATK 20 HP 20 | 0 | 0 | 0 | `UFO1` (`Idle`) |
| 2 | **TC1** | Xếp hạng 150 trận | ATK 50 | 500 | 500 | 3000 | `UFO2` (`Idle`) |
| 3 | **Cá đuối** | Có 30 bạn | HP 50 | 0 | 500 | 1500 | `UFO3` (`Idle`) |
| 4 | **Đài sen** | Rank 1000 trận | ATK 100 | 300 | 0 | 500 | `UFO4` (`Idle`) |
| 5 | **Cân đẩu vân** | TOP 1 sát thương boss thế giới | ATK 150 HP 150 | 150 | 150 | 1000 | `UFO5` (`Idle`) |

---

## 3. Bảng Tọa Độ YAML Gốc — Tab 7 `ItemUFOGroup` & `PopupUFO` (`740×520.8`)

### A. Thêm Tab 7 **`Thú cưỡi (UFO)`** Vào `PopupEquip` (`ItemUFOGroup`, `638×184`)
- Mở rộng thanh Tab trên cùng của `PopupEquip` lên **7 tab** (`Nhân vật | Bom | Thú cưng | Trang phục | Phụ kiện | Danh hiệu | Thú cưỡi`) đúng 7 tab trong `PopupEquip.prefab` gốc.
- Mỗi hàng `ItemUFOGroup` (`638×184`) chứa **2 thẻ `ItemUFO`** (`312×184`, trái `anchor=(0,0.5)` / phải `anchor=(1,0.5)`), nền `equipscene/bgr_item_lable.png` (`Sliced`):
  - `IconUFO`: `anchor=(0.5, 1)`, `pos=(0, -18)`, `size=(224, 120)`, sprite = `ufo_icons/ico_ufo_{id}.png`.
  - Khi chưa sở hữu hiện `CostPanel/PriceBtn` (`anchor=(0.5, 1)`, `pos=(-75, -152)`, `size=(156, 42)`, `equipscene/btn_join.png` `Sliced`, `gem.png` `30×31` + giá trắng `18pt`).
  - Khi đã sở hữu hiện `Infobase`: `Hp` (`pos=(-83.7, -71)`, `123×29`, `label_symbol.png` + `icon_hp.png` `47×46`) & `Atk` (`pos=(62.9, -71)`, `123×29`, `label_symbol.png` + `icon_atk.png` `47×46`) + nút `Button_Info` (`pos=(63.1, -32)`, `40×41`, `info_symbol.png`).
  - `UsedTick`: `pos=(97.2, 62.2)`, `size=(117.6, 59.2)`, `focus_item_2.png` + chữ `"Đang dùng"` (`12pt`, `#FFF4F4`).
  - Khi chọn 1 UFO đã sở hữu: hiển thị **Spine `UFO{id}`** bên dưới chân Hero trên bục `PanelCharacter` và cộng `+HP/+ATK` vào `UnitStats`!

### B. `PopupUFO` (`740×520.8`, Nâng Cấp Thú Cưỡi UFO)
- `BgrPopup`: `#000000` (`a=0.71`); `Content`: `size=(740, 520.8)`, `bgr_round_1.png` → `BgrContent` (`-50, -50`, `bgr_content_1.png`).
- `PanelUFO` (`630×240`, `anchor=(0.5, 1)`, `pos=(0, -44)`, `bgr_round_4.png`):
  - `aniUfo`: `pos=(-220, 0)`, `size=(100, 100)` — **Spine `SkeletonGraphic`** `UFO{id}` (`Idle`, `pmaVertexColors = false`).
  - `NameUFO`: `pos=(0, 52)`, `181×38`, `17pt` trắng.
  - Thanh EXP `InfoUFO/Level`: `pos=(11, 70)`, `343×30`, `equipscene/bgr_label.png`, `ExpBgr` (`327×16`, `progress_bar4/5.png`, chữ `13pt` trắng, hiệu ứng xanh lá `#77E17C` `"+50"`).
  - `Hp` (`pos=(220, -35)`, `160×30`) & `Atk` (`pos=(433, -35)`, `160×30`).
- `GridView`: `anchor=(0.5, 1)`, `pos=(0, -353)`, `size=(620, 125)`, `bgr_content_7.png`, lưới nguyên liệu `cell=(100, 100)`, `sp=(5, 0)`, chữ rỗng `#323232` `20pt`.
- `Button_Close`: `anchor=(1, 1)`, `pos=(-8, -16)`, `size=(60, 62)`, `btn_close_1.png`; `Button_Accept`: `pos=(0, -199)`, `size=(190, 60)`, `btn_type1_1.png`, `"Đồng ý"` (`25pt` trắng).

---

## 4. Bảng Tọa Độ YAML Gốc — `PopupChooseEquip` (`725×500`) & `PopupBoomAll` (`780×460`)

### A. `PopupChooseEquip` (Chọn 2 Vật Phẩm Tiêu Hao Mang Vào Trận, `PopupChooseEquip.cs`)
- `BgrPopup`: `#000000` (`a=0.39`); `Bgr`: `size=(725, 500)`, `bgr_round_1.png` → `bgr` (`677×420`, `pos=(0, -61)`, `bgr_content_1.png`).
- `BoardName`: `anchor=(0.5, 1)`, `pos=(0, -12)`, `"TRANG BỊ TRẬN"` (`28pt` trắng); `Button_Close`: `anchor=(1, 1)`, `pos=(-16, -20)`, `64×66`, `btn_close_1.png`.
- **Khay 2 Ô Mang Theo `bgr_slot`:** `anchor=(0.5, 1)`, `pos=(0, -81)`, `size=(240, 120)`, `bgr_content_15.png` (`Sliced`):
  - `Slot1` (`pos=(-52.7, 0)`, `90×90`) & `Slot2` (`pos=(53.3, 0)`, `90×90`): mỗi ô gồm `mask_round.png` + icon vật phẩm + `round_border1.png` — bấm vào ô đã gắn để tháo ra (`slotClick` trong `PopupChooseEquip.cs`).
- **Kho Vật Phẩm `Scroll_Item`:** `pos=(0, -89)`, `size=(630, 250)`, `bgr_content_16.png` (`Sliced`), `GridItem`: `cell=(100, 100)`, `sp=(5, 5)`, mỗi ô `ItemEquip` (`100×100`) hiện `Icon` + `Number` (`pos=(0, -35.6)`, `20pt` trắng). Không cho gắn trùng cùng 1 ID vào cả 2 ô (`Toast_ItemUsed`), báo đầy nếu đủ 2 ô (`Toast_FullSlot`).

### B. `PopupBoomAll` (`780×460`, Chọn Nhanh Toàn Bộ Bom)
- `BgrPopup`: `#000000` (`a=0.50`); `Content`: `size=(780, 460)`, `bgr_round_1.png` → `ScrollView` (`-40, -40`, `bgr_content_1.png`) → `gGroup` (`GridLayoutGroup`: **`cellSize=(340, 130)`**, **`spacing=(10, 10)`** — tái sử dụng thẻ `ItemBoom` từ `UI_09`).
- `Close`: `anchor=(1, 1)`, `pos=(-7, -4.1)`, `64×66`, `btn_close_1.png`.

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Thêm Tab 7 **`Thú cưỡi`** vào `PopupEquip` (tải 5 UFO từ `Ufo.txt`, hiện 5 ảnh `ico_ufo_1..5.png`, bấm vào UFO mở `PopupUFO` có Spine `UFO1..5` đang chạy `Idle` và cộng chỉ số khi trang bị).
2. Nối nút **`Vật phẩm trận`** (trong màn chuẩn bị Đấu trường / Phòng chờ) mở `PopupChooseEquip` gắn 2 ô vật phẩm tiêu hao, và nối `PopupBoomAll` để chọn nhanh Bom.
3. `Unity Console = 0 errors`.
4. Chụp 2 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui11_equip_ufo_tab_and_popup.png` (Tab 7 Thú cưỡi với 5 thẻ `ItemUFO` + `PopupUFO` hiện Spine `UFO1` sống động).
   - `ui11_popup_choose_equip.png` (`PopupChooseEquip` thấy rõ 2 ô `Slot1/Slot2` trên `bgr_content_15` + lưới vật phẩm tiêu hao `bgr_content_16`).
5. Viết báo cáo ngắn tại `_handoff/03_done/UI_11_report.md` và cập nhật `UI_11` → `DONE` trên `00_BOARD.md`.
