# UI_14 (THÁM HIỂM — PHẦN 2: ĐI SĂN, ĐẢO TINH THẠCH, BẢNG KHẮC CHẾ NGŨ HÀNH & CHI TIẾT BOSS THẾ GIỚI) — Dựng `PopupHunting`, `PopupMaterialAction`, `PopupSysTable`, `ItemWorldBoss` & `ItemRewardWorldBoss` Chuẩn YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - Prefab YAML: `Resources/prefabs/actionscene/{PopupHunting,ItemGateHunting,PopupMaterialAction,ItemGateMaterial,ItemRankMaterial,PopupSysTable,ItemWorldBoss,ItemRewardWorldBoss}.prefab`
> - Database gốc: `Resources/pack/database/element_monster.json` (5 hệ ngũ hành `Lửa / Đất / Sét / Nước / Cây`)
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn + 1 Nhóm PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Hoạt động Thám Hiểm (`actionscene/`): `actionscene/{action_1,action_2,action_3,action_5,title_disan,title_disan_Eng,title_tinhthach,element_table,icon_toxic,lable_lock}.png`.
  - Khung, Nút & Huy hiệu: `common/background/{bgr_round_7,bgr_content_21}.png`, `roomscene/bgr_chat.png`, `equipscene/bgr_item_lable.png`, `common/button/{btn_close_1,btn_type1_2,Add_btn_2}.png`, `common/border/round_border1.png`, `common/item_gold.png`, `common/other/bgr_lvl_3.png`, `clanscene/clan_rank1.png`, `avataricon/avatar_border.png`, `useravatar/ico_avatar_0.png`, `effect/mask_round.png`.
- **Copy thêm 1 nhóm PNG sạch từ `MetaBomb_Exported` (chưa có trong `BoomBa`):**
  - **25 Icon Nguyên liệu Tinh Thạch (`material_1..25.png` cho `ItemRankMaterial`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/material/material_*.png` → `Assets/BoomBaAssets/UI_Original/material_icons/`

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupHunting` (`835×556`, Đi Săn Vàng & Mảnh) & `ItemGateHunting` (`745×130`)
- `BgrPopup`: `#000000` (`a=0.59`); `Bgr`: `size=(835, 556)`, `common/background/bgr_round_7.png` (`Sliced`).
- Tiêu đề đỉnh `Text`: `pos=(0, 253.4)`, **`"ĐI SĂN"`** (`24pt`, `#FDB700`, hoặc `actionscene/title_disan.png`).
- `Close`: `anchor=(1, 1)`, `pos=(-13, -9)`, `size=(65, 67)`, `btn_close_1.png`.
- **Khu trên trái `Enemy` (`370×120`, `anchor=(0.5, 1)`, `pos=(-199, -78)`, `roomscene/bgr_chat.png`):** nhãn cyan `#61F9FF` `18pt` `"Tiêu diệt"` (`pos=(7, 75)`) + dải chân dung quái mục tiêu (`ItemAvaMonster` từ `UI_13`).
- **Khu trên phải:**
  - `Label_Stt` (`anchor=(1, 0.5)`, `pos=(-38, 181)`, `size=(275, 43)`, `actionscene/lable_lock.png`): số lượt Đi Săn còn lại (`16pt` trắng) + nút cộng `AddTimesWar` (`50×50`, `Add_btn_2.png`).
  - `Desc` (`anchor=(0.5, 1)`, `pos=(200, -127)`, `size=(370, 70)`, `roomscene/bgr_chat.png`): `"* Cấp VIP càng cao số lượt tham gia càng nhiều."` (`18pt`, `#61F9FF`).
- **Danh sách ải `Gate` (`773×317.9`, `anchor=(0.5, 1)`, `pos=(0, -209.1)`, `bgr_content_21.png` `Sliced`):** `GridLayoutGroup` (`cell=(745, 130)`):
  - Mỗi hàng **`ItemGateHunting`** (`745×130`, `equipscene/bgr_item_lable.png` `Sliced`):
    - Nhãn `"ĐI SĂN"` (`pos=(25, 0)`, `22pt` trắng) + `Level` (`pos=(160, 4.5)`, `35pt` trắng, cấp độ ải `1..5`).
    - Phần thưởng `Reward` (`pos=(327, 0)`, `90×90`, `common/item_gold.png` + `round_border1.png` `100×100` + `"80K"` `22pt` trắng).
    - Nút vào trận `Button_Revice` (`anchor=(1, 0.5)`, `pos=(-21, 0)`, `size=(190, 60)`, `btn_type1_2.png` `Sliced`, `"Tham gia"` `20pt` trắng).

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupMaterialAction` (`898×577`, Đảo Tinh Thạch), `ItemGateMaterial` (`819×130`) & `ItemRankMaterial`
- `Bgr`: `size=(898, 577)`, `bgr_round_7.png` (`Sliced`), tiêu đề **`"TINH THẠCH"`** (`pos=(0, 244)`, `24pt`, `#FDB700`), `Close` (`pos=(-18.9, -21.6)`, `65×67`).
- Khu trên giống `PopupHunting`: `Enemy` (`pos=(-238, -71)`, `370×120`, `"Mục tiêu"` `#61F9FF`), `Label_Stt` (`pos=(-50, 199)`, `275×43`, `lable_lock.png` + `Add_btn_2.png`), `Desc` (`pos=(219, -120)`, `370×70`).
- **Danh sách ải `GridPanel` (`846.1×354`, `pos=(0, -198)`, `bgr_content_21.png`):** `GridLayoutGroup` (`cell=(819, 130)`):
  - Mỗi hàng **`ItemGateMaterial`** (`819×130`, `equipscene/bgr_item_lable.png` `Sliced`):
    - `"Tinh thạch:"` (`pos=(18, 0)`, `20pt` trắng) + `Level` (`pos=(126, 4.5)`, `35pt` trắng).
    - `Icon` (`pos=(201, 0)`): gắn **`ItemRankMaterial`** (`100×100`: `mask_round.png` + `material_icons/material_*.png` + `round_border1.png`).
    - Hiệu ứng độc địa hình `Toxic` (`pos=(421, 0)`, `58×46`, `actionscene/icon_toxic.png` + `Text_toxic` màu xanh lá **`#7CEA3E` `20pt`** + nút `InfoToxic` `80×80` mở `ToolTipInfoSkill`).
    - Nút `Button_Revice` (`anchor=(1, 0.5)`, `pos=(-21, 0)`, `190×60`, `btn_type1_2.png`).

---

## 4. Bảng Tọa Độ YAML Gốc — `PopupSysTable` (`539×339`, Bảng Ngũ Hành) & Thẻ Chi Tiết `PopupWorldBoss`
- **`PopupSysTable` (Mở từ nút Ngũ Hành trong Thám Hiểm / Chiến dịch):**
  - `Image`: `size=(539, 339)`, sprite = **`actionscene/element_table.png`**.
  - `Close`: `pos=(261, 166)`, `size=(60, 60)`, `btn_close_1.png`.
  - 5 nhãn hệ (`x = -96.1`, `20pt`, `#323232`): `Lửa` (`y=104.4`), `Đất` (`y=57.9`), `Sét` (`y=7.6`), `Nước` (`y=-43.1`), `Cây` (`y=-91.6`) + nhãn `Khắc chế` (`pos=(164.5, -121.8)`).
- **Hoàn thiện 2 thẻ hàng thật cho `PopupWorldBoss` & `PopupRewardWorldBoss` (từ `UI_05`):**
  - **`ItemWorldBoss` (`655×110`, `bgr_item_lable.png`):** huy hiệu hạng `bgrSTT` (`pos=(25, 0)`, `65×67`, `clanscene/clan_rank1.png`, số `30pt`), avatar tròn (`pos=(136.7, 0)`, `70×70` `mask_round.png` + `ico_avatar_*.png` + `avatar_border.png` `75×75`), `Level` (`pos=(220, 0)`, `55×54`, `bgr_lvl_3.png`, `#5F2800`), `Name` (`pos=(285.8, 0)`, `20pt` trắng), và sát thương `ATK` (`pos=(554, 0)`, `20pt`, xanh ngọc **`#00FFCC`**).
  - **`ItemRewardWorldBoss` (`600×110`, `bgr_item_lable.png`):** `bgrSTT` (`pos=(25, 0)`, `65×67`, `clan_rank1.png`) + dải phần thưởng `Reward` (`pos=(116, 0)`).

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Copy đủ 25 icon `material_1..25.png` sang `Assets/BoomBaAssets/UI_Original/material_icons/`.
2. Nối thẻ Spine **`HOẠT ĐỘNG`** (và lối tắt trong Thám Hiểm) hiển thị 3 hoạt động PvE dùng đúng banner gốc (`action_1.png` Đi Săn → `PopupHunting`, `action_2.png` Tinh Thạch → `PopupMaterialAction`, `action_3.png` Boss Thế Giới → `PopupWorldBoss` dùng thẻ `ItemWorldBoss` / `ItemRewardWorldBoss`) + nút mở **`PopupSysTable`** (Bảng Khắc Chế Ngũ Hành).
3. `Unity Console = 0 errors`.
4. Chụp 3 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui14_popup_hunting.png` (`PopupHunting` khung `bgr_round_7`, `Enemy` + `Label_Stt` + danh sách `ItemGateHunting` thưởng vàng).
   - `ui14_popup_material_action.png` (`PopupMaterialAction` thấy rõ `ItemGateMaterial` có `material_*.png` + `icon_toxic.png` `#7CEA3E`).
   - `ui14_popup_sys_table.png` (`PopupSysTable` hiển thị sắc nét `actionscene/element_table.png` + 5 hệ ngũ hành).
5. Viết báo cáo ngắn tại `_handoff/03_done/UI_14_report.md` và cập nhật `UI_14` → `DONE` trên `00_BOARD.md`.
