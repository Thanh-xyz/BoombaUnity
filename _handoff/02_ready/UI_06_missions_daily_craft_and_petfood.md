# UI_06 (MÀN 6: NHIỆM VỤ, QUÀ 7 NGÀY, CHẾ TẠO & CHO PET ĂN) — Dựng `PopupMission`, `PopupSigninForRewards`, `PopupGraft` & `PopupPetFood` Chuẩn Tọa Độ YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - `Resources/prefabs/missionscene/PopupMission.prefab` & `ItemMission.prefab`
> - `Resources/prefabs/reward/PopupSigninForRewards.prefab`
> - `Resources/prefabs/graftscene/PopupGraft.prefab`
> - `Resources/prefabs/equipscene/PopupPetFood.prefab`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn + 3 PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Nhiệm vụ & Điểm danh: `common/background/{bgr_round_1,bgr_content_1,bgr_content_17}.png`, `common/tab/tab_3_2_on.png`, `common/button/{btn_close_1,btn_type1_1,btn_type1_2}.png`, `luckyspin/Rounded-Rectangle-41.png`, `homescene/LinkFacebook.png`, `reward/signin-reward-title_Eng.png`.
  - Chế tạo (`Graft`): `common/background/{bgr_round_7,bgr_round_8,bgr_content_21}.png`, `warclan/bgr_title.png`, `graftscene/bgr_graft.png`, `common/border/round_border1.png`, `common/button/btn_type1_5.png`.
  - Cho Pet ăn (`PetFood`): `common/background/{bgr_round_4,bgr_content_7}.png`, `equipscene/{rank_pet_1,bgr_label}.png`, `common/other/bgr_lvl_2.png`, `common/progress/{progress_bar4,progress_bar5}.png`, `common/icon/{icon_hp,icon_atk}.png`.
- **Copy thêm PNG sạch từ `MetaBomb_Exported` (nếu chưa có trong `BoomBa/Assets/BoomBaAssets/UI_Original/`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_round.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_round.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_ui.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_ui.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/consume/consume_110.png` (và các `pack/petfood/*.png`, `pack/material/*.png` nếu thiếu) → `Assets/BoomBaAssets/UI_Original/consume/`

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupMission` (`986×586`) & `ItemMission` (`900px`)
- `BgrPopup`: `#000000` (`a=0.47`).
- `Bgr`: `size=(986, 586)`, `bgr_round_1.png` (`Sliced`).
- `TabGroup`: `anchor=(0, 0.5)`, `pos=(28, 240)` — 3 tab ngang `159×63`, sprite `common/tab/tab_3_2_on.png`, chữ `#423B33` `22pt`: **`Hàng ngày`**, **`Điểm danh`**, **`Quà 7 ngày`**.
- `bgrContent`: `pos=(0, -25)`, `size=(930, 490)`, `bgr_content_1.png` (`Sliced`).
- `ScrollRect`: `pos=(0, -25)`, `size=(904, 467)` chứa danh sách **`ItemMission`** (`width=900`, `height=110`):
  - Nền: `common/background/bgr_content_17.png` (`Sliced`, hoặc `luckyspin/Rounded-Rectangle-41.png`).
  - `Name`: chữ trắng đậm `25pt`; `Descript`: chữ trắng `#F9F9F9` `20pt`.
  - `hGroup`: `GroupReward` (icon phần thưởng bên trái) + nút **`Claim_btn`** (`common/button/btn_type1_2.png` `Sliced`, chữ trắng `25pt` hiển thị tiến độ `"0/1"` → `"Nhận"` → `"Đã nhận"`, nối thẳng vào `P11` MissionManager).
- `Close`: `anchor=(1, 1)`, `pos=(-18, -18)`, `size=(64, 66)`, `btn_close_1.png`.

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupSigninForRewards` (`1060×580`, Quà 7 Ngày)
- `BgrPopup`: `#000000` (`a=0.50`).
- `Content`: `size=(1060, 580)`, `bgr_round_1.png` (`Sliced`).
- Tiêu đề đỉnh: dải `reward/signin-reward-title_Eng.png` (`anchor=(0.5,1)`, `pos=(0, -20)`, `size=(416, 50)`) + chữ vàng **`"ĐIỂM DANH 7 NGÀY"`** (`pos=(0, -40.6)`, `28pt`, `#E8DE00`).
- `ScrollRect`: `anchor=(0.5, 1)`, `pos=(0, -80)`, `size=(1020, 480)`, `bgr_content_1.png` (`Sliced`) → `Viewport` (`size=(-90, -30)`, `mask_ui.png`) → `GridPool` (7 thẻ ngày 1..7 từ `P07`, làm nổi bật ngày hôm nay + dấu tick đã nhận).
- `Close`: `anchor=(1, 1)`, `size=(64, 66)`, `btn_close_1.png`.

---

## 4. Bảng Tọa Độ YAML Gốc — `PopupGraft` (`1078×600`, Lò Chế Tạo 3→1 / 6 Ô Nguyên Liệu)
- `BgrPopup`: `#000000` (`a=0.67`).
- `Content`: `size=(1078, 600)`, `bgr_round_7.png` (`Sliced`).
- Thanh tiêu đề đỉnh `Title`: `anchor=(0, 1)-(1, 1)`, `pos=(0, -6)`, `size=(-12, 56)`, `warclan/bgr_title.png` (`Sliced`), nhãn **`"Chế tạo"`** (`anchor=(0, 0.5)`, `pos=(83.8, -1)`, `24pt` trắng) + `Scrollview/TabGroup` (`pos=(332, 1)`, `size=(680, 50)`).
- `Button_Close`: `anchor=(1, 1)`, `pos=(-13, -21)`, `size=(64, 66)`, `btn_close_1.png`.
- **Cột Trái `Gadget/Panel` (`bgr_content_21.png` `Sliced`):**
  - Vòng tròn phép thuật `bgr`: `anchor=(0.5, 1)`, `pos=(0, -9)`, `size=(294, 276)`, sprite = `graftscene/bgr_graft.png`.
  - Ô kết quả trung tâm `ItemUI`: `anchor=(0.5, 1)`, `pos=(0, -85)`, `size=(100, 100)` (`mask_round.png` + `round_border1.png`).
  - **6 Ô nguyên liệu `SlotSoul 0..5`** (`80×80` mỗi ô, viền `bgr_round_8.png`, số lượng trắng `18pt` góc dưới phải):
    - Hàng trên (`y = +3`): `x = -106, 0, +106`.
    - Hàng dưới (`y = -83`): `x = -106, 0, +106`.
  - Nút **`Chế tạo` (`Action`):** `anchor=(0.5, 0)`, `pos=(0, 4)`, `size=(160, 60)`, `common/button/btn_type1_5.png` (`Sliced`), chữ trắng `25pt`.
- **Cột Phải `Main/Brg_Content` (`bgr_content_21.png` `Sliced`):** `PanelGraft/Viewport/gridGroup` — danh sách công thức chế tạo (`material.json` từ `P11`).

---

## 5. Bảng Tọa Độ YAML Gốc — `PopupPetFood` (`740×564`, Cho Pet Ăn Nâng Cấp)
- `BgrPopup`: `#000000` (`a=0.71`).
- `Content`: `size=(740, 564)`, `bgr_round_1.png` (`Sliced`) → `BgrContent` (`-50, -50`, `bgr_content_1.png`).
- Tiêu đề đỉnh: **`"CHO THÚ CƯNG ĂN"`** (`anchor=(0.5, 1)`, `pos=(0, -5.3)`, `28pt`, `#FDB700`).
- **Khung Pet trên `PanelPet` (`630×240`, `anchor=(0.5, 1)`, `pos=(0, -79)`):**
  - Nền: `bgr_round_4.png` (`Sliced`).
  - Nhãn tên Pet `Boder`: `pos=(93.2, 217.4)`, `size=(181, 38)`, `equipscene/rank_pet_1.png`, tên trắng `17pt`.
  - Chân dung `IconPet`: `anchor=(0.5, 1)`, `pos=(-208, -43)`, `size=(150, 150)`.
  - Thanh EXP `InfoPet/Level` (`343×30`, `equipscene/bgr_label.png`): huy hiệu cấp `bgr_lvl_2.png` (`47×46`, `pos=(-158, 3)`, chữ `#312F2F` `18pt`) + thanh EXP `230×16` (`progress_bar4.png` nền + `progress_bar5.png` `Filled` + chữ trắng `13pt` `"50/100"` + hiệu ứng xanh lá `#77E17C` `"+50"`).
  - 2 ô chỉ số `Hp` (`pos=(220, -35)`) & `Atk` (`pos=(433, -35)`): mỗi ô `160×30`, `equipscene/bgr_label.png` + `icon_hp.png`/`icon_atk.png` (`40×39`) + số trắng `18pt`.
- **Khay Thức ăn `GridView`:** `pos=(0, -106)`, `size=(620, 125)`, `bgr_content_7.png` (`Sliced`) — hiển thị thức ăn `pet.food` (whitelist từ `P14`), nếu trống hiện `"Chưa có thức ăn thú cưng."` (`20pt`, `#323232`).
- Nút **`Hoàn tất` (`Button_Accept`):** `pos=(0, -211)`, `size=(190, 60)`, `btn_type1_1.png` (`Sliced`), chữ trắng `25pt` (lưu EXP mới; bấm `Button_Close` `60×62` góc trên phải để hủy & rollback như `P14`).

---

## 6. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nối đúng 4 nút: **`Nhiệm vụ`** (Dock phải Sảnh) → `PopupMission`, **`Điểm danh`** (Dock trái Sảnh) → `PopupSigninForRewards`, **`Chế tạo`** (Dock phải Sảnh) → `PopupGraft`, nút **`Cho ăn`** trong Tab 3 `PopupEquip` → `PopupPetFood`.
2. `Unity Console = 0 errors`.
3. Chụp 3 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui06_popup_mission.png` (mở `PopupMission` thấy rõ 3 tab `tab_3_2_on` & thẻ nhiệm vụ `bgr_content_17` + nút nhận thưởng).
   - `ui06_popup_graft.png` (mở `PopupGraft` thấy rõ khung `bgr_round_7`, vòng phép `bgr_graft`, 6 ô `SlotSoul` `bgr_round_8`, nút `Chế tạo`).
   - `ui06_popup_petfood.png` (mở `PopupPetFood` thấy rõ `PanelPet` `bgr_round_4`, thanh EXP `progress_bar4/5`, `HP/ATK`, khay thức ăn `bgr_content_7`).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_06_report.md` và cập nhật `UI_06` → `DONE` trên `00_BOARD.md`.
