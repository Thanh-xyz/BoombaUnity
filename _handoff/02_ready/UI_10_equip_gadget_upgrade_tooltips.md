# UI_10 (TRANG BỊ — PHẦN 3: POPUP CHỌN PHỤ KIỆN, NÂNG CẤP TRANG PHỤC & TOOLTIP KỸ NĂNG / TIẾN HÓA PET) — Dựng `PopupGadgetAll`, `PopupUpgradeAvatar`, `ToolTipInfoSkill` & `ToolTipUpgradePet` Chuẩn YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` + `ExportedUnityProject`):**
> - Prefab YAML: `Resources/prefabs/common/{PopupGadgetAll,ItemGadget,GadgetItem}.prefab`, `Resources/prefabs/equipscene/PopupUpgradeAvatar.prefab`, `Resources/prefabs/tooltip/{ToolTipInfoSkill,ToolTipUpgradePet}.prefab`
> - Logic C# gốc: `PopupGadgetAll.cs`, `PopupUpgradeAvatar.cs`, `ToolTipSkill.cs`, `ToolTipUpgradePet.cs`, `PanelGadget.cs`, `unlock_gadget.json`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & Spine JSON đã patch `3.4.02` trong Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng Có Sẵn + 2 Nhóm Asset Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Khung & Nút: `common/background/{bgr_round_1,bgr_content_1,bgr_content_10,bgr_content_12,bgr_content_23}.png`, `common/button/{btn_close_1,btn_type1_1}.png`, `common/border/round_border1..5.png`, `common/focus/{focus_item_0,focus_item_2}.png`, `effect/{mask_round,mask_ui}.png`.
  - Icon & Phụ kiện: `gadget_icons/gadget_1..24.png`, `common/icon/{icon_hp,icon_atk}.png`, `common/{Icon_Gold,item_gold}.png`, `common/other/{bgr_lvl_1,Shape}.png`, `equipscene/{bgr_label,info_symbol}.png`, `luckyspin/star.png`.
  - **Đá Mega (`gem_mega` trong `ToolTipUpgradePet`):** là sprite con cắt đúng tọa độ **`Rect(x=159, y=264, w=100, h=100)`** trên file đã có sẵn `Assets/BoomBaAssets/UI_Original/sprites/gameoffline.png` (không cần copy thêm file mới, cấu hình cắt Multiple Sprite hoặc tạo `Sprite.Create` đúng Rect này).
- **Copy thêm 2 nhóm asset sạch từ `MetaBomb_Exported`:**
  1. **Ảnh Trang phục (`ico_body_*.png` cho `PopupUpgradeAvatar`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/avatar/ico_body_*.png` → `Assets/BoomBaAssets/UI_Original/avatar_body/`
  2. **VFX mũi tên tiến hóa Pet (`Eff_uppet`):** từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/arrow_pet/` copy **chỉ 3 file sạch**: `Eff_uppet.json`, `Eff_uppet.atlas.atlas` (**đổi tên thành `Eff_uppet.atlas.txt`**), `Eff_uppet.png` (không copy `.meta`/`.asset`/`.mat`) → `Assets/BoomBaAssets/Spine/VFX/arrow_pet/`, **patch `"spine": "3.4.02"`**, tạo Material URP 2D `Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false` (`tf=False, path=False`, anim `Idle`/`Run2`).

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupGadgetAll` (`700×460`) & `GadgetItem` (`300×140`)
> Mở ra khi bấm vào bất kỳ ô nào trong 6 ô lục giác Tab 5 (`unlock_gadget.json`: mở khóa ở User Lv `1, 5, 10, 20, 30, 40`).
- `BgrPopup`: `#000000` (`a=0.50`), bấm ra ngoài để đóng.
- `Content`: `size=(700, 460)`, `bgr_round_1.png` (`Sliced`) → `ScrollView` (`-40, -40`, `bgr_content_1.png`) → `Viewport` (`-40, -40`) → `gGroup` (`GridLayoutGroup`: **`cellSize=(300, 140)`**, **`spacing=(10, 10)`**, 2 cột).
- `Close`: `anchor=(1, 1)`, `pos=(-7, -4.1)`, `size=(64, 66)`, `btn_close_1.png`.
- **Thẻ `GadgetItem` (`300×140`, `bgr_content_10.png` `Sliced`, hoặc `ItemGadget` `295×130`):**
  - `ItemUI` (`anchor=(0, 1)`, `pos=(10, -12)`, `size=(90, 90)`): `mask_round.png` + `gadget_*.png` + `round_border1..5.png` + `Level` (`47×46`, `anchor=(1, 0)`, `pos=(-7, 10)`, `bgr_lvl_1.png`, chữ trắng `20pt`).
  - `Info` (`pos=(50, 0)`, `size=(-100, 0)`):
    - `Name`: `anchor=(0, 1)-(1, 1)`, `pos=(-20, -20)`, `20pt`, nâu **`#694D2F`**.
    - `line`: `pos=(-5, -50)`, `height=2`, `common/other/Shape.png`.
    - `Idx`: 2 thanh `Hp` & `Atk` (`140×30`, `equipscene/bgr_label.png`, `icon_hp/icon_atk.png` `40×40`, số trắng `20pt`) + nút `Info` (`35×35`, `info_symbol.png`).
  - `Used`: `anchor=(1, 1)`, `size=(84, 42.3)`, `focus_item_2.png` (hiện khi phụ kiện đang gắn ở ô khác); `Focus`: `focus_item_0.png`.
  - **Logic (`PopupGadgetAll.cs`):** bấm chọn 1 `GadgetItem` → gắn ngay vào Slot lục giác đang mở, tự động tính lại tổng `HP`/`ATK` trên `PanelCharacter` và đóng `PopupGadgetAll`.

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupUpgradeAvatar` (`584×345`, Nâng Cấp Trang Phục)
> Mở ra khi bấm `Button_Upgrade` (`btn_upgrade.png`) trên thẻ `ItemAvatar` (Tab 4 — Trang phục).
- `BgrPopup`: `#000000` (`a=0.64`).
- `Bgr`: `size=(584, 345)`, `bgr_round_1.png` (`Sliced`) → `bgrcontent` (`-36, -36`, `bgr_content_1.png`).
- `Close`: `anchor=(1, 1)`, `pos=(-16, -16.4)`, `size=(64, 66)`, `btn_close_1.png`.
- **Hộp thông tin trên `bgrInfo` (`pos=(0, 79)`, `size=(-88, -222)`, `bgr_content_12.png` `Sliced`):**
  - `ItemUI`: `pos=(-188.9, 0)`, `size=(100, 100)` (`mask_round.png` + `avatar_body/ico_body_*.png` + `round_border1..5.png`).
  - `Name`: `pos=(-75, 34)`, `20pt` trắng.
  - `CurrLvl`: `pos=(-21, 0)`, `"Cấp độ hiện tại:"` (`20pt`, `#4F4B4B`) + số trắng (`pos=(183.3, 0)`).
  - `NextLvl`: `pos=(-18, -33)`, `"Cấp độ tiếp theo:"` (`20pt`, `#4F4B4B`) + số trắng (`pos=(186, 0)`).
- **Thông số nâng cấp đáy:**
  - `Price`: `pos=(-82, -10.3)`, `"Giá:"` (`#4F4B4B`, `20pt`) + hộp `BgrPrice` (`pos=(119, 0)`, `175×30`, `equipscene/bgr_label.png`, `Icon_Gold.png` `30×30` + số vàng).
  - `Percent`: `pos=(-18, -47.3)`, `"Tỉ lệ thành công:"` (`#4F4B4B`, `20pt`) + giá trị trắng (`100 %` theo `BombConstant.PercentAvatarUpLevel`).
  - `Button_Upgrade`: `pos=(0, -104.4)`, `size=(175, 65)`, `btn_type1_1.png` (`Sliced`), `"Nâng cấp"` (`20pt` trắng).

---

## 4. Bảng Tọa Độ YAML Gốc — `ToolTipInfoSkill` (`680px`) & `ToolTipUpgradePet` (`700px`)

### A. `ToolTipInfoSkill` (Xem Chi Tiết Kỹ Năng Hero / Pet / Danh Hiệu)
- `BgrPopup`: `#000000` (`a=0.39`), bấm bất kỳ đâu để đóng.
- `Content`: `width=680` (tự co chiều cao theo chữ, `STANDARD_WIDTH=300`, `PREFERRED_WIDTH=350` khi cao > `70` theo `ToolTipSkill.cs`), nền `common/background/bgr_content_23.png` (`Sliced`).
- `Name`: chữ trắng đậm `20pt`; `Desc/Text`: mô tả màu xanh cyan **`#45FEF3` `20pt`**.

### B. `ToolTipUpgradePet` (Tiến Hóa Pet Lên Bậc Mới)
- `BgrPopup`: `#000000` (`a=0.39`, `mask_ui.png`).
- `Content`: `width=700`, `common/background/bgr_content_23.png` (`Sliced`):
  - **Hàng `TienHoa`:** `PetLv1` (`mask_round` + chân dung Pet hiện tại + `round_border1..5`) → mũi tên Spine `next` (`Eff_uppet` anim `Idle`) → `PetLv2` (chân dung Pet sau tiến hóa) + VFX `lvup` (tái sử dụng `Assets/BoomBaAssets/Spine/effect/levelup/skeleton_SkeletonData.asset` có sẵn từ `P07`) khi tiến hóa thành công.
  - **Khu `PetInfo` (`Require`):**
    - Nhãn `"Yêu cầu:"` (`20pt` trắng).
    - Điều kiện 1: icon `luckyspin/star.png` + nhãn cyan `#45E3FF` `"Sao"` + số vàng `#FFD800` `"{pet.star} / {requiredStar}"` (`20pt`).
    - Điều kiện 2: icon `gem_mega` (`Rect(159,264,100,100)` trên `sprites/gameoffline.png`) + nhãn cyan `#45E3FF` `"Đá Mega"` + số vàng `#FFD800` `"{ownedMega} / {requiredMega}"` (`20pt`).
    - Dòng `Stat`: `"Tăng thêm +{bonus}% máu và tấn công của thú cưng"` (`20pt` trắng).
  - **Nút `Action`:** `width=151.5`, `btn_type1_1.png` (`Sliced`), chữ trắng `20pt` **`"Tiến hóa"`**.

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nối hoàn chỉnh các điểm bấm trong `PopupEquip`:
   - Bấm 1 ô lục giác Tab 5 → mở `PopupGadgetAll` chọn/thay phụ kiện và cập nhật HP/ATK ngay lập tức.
   - Bấm `btn_upgrade` ở Tab 4 → mở `PopupUpgradeAvatar`; bấm `btn_upgrade` hàng Sao ở Tab 3 → mở `ToolTipUpgradePet`.
   - Bấm nút `i` (`btn_info`/`info_symbol`) ở Tab 1/3/6 → mở `ToolTipInfoSkill`.
2. `Unity Console = 0 errors`.
3. Chụp 3 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui10_popup_gadget_all.png` (`PopupGadgetAll` lưới 2 cột `GadgetItem` `300×140` + `bgr_lvl_1` + `focus_item_2`).
   - `ui10_popup_upgrade_avatar.png` (`PopupUpgradeAvatar` có `ico_body_*.png`, cấp hiện tại/tiếp theo, giá & tỉ lệ).
   - `ui10_tooltip_upgrade_pet.png` (`ToolTipUpgradePet` nền `bgr_content_23`, `PetLv1 -> Eff_uppet -> PetLv2`, `Star` + `gem_mega` + nút `Tiến hóa`).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_10_report.md` và cập nhật `UI_10` → `DONE` trên `00_BOARD.md`.
