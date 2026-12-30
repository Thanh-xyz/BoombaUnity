# Báo cáo hoàn thành UI_14 — `PopupHunting`, `PopupMaterialAction`, `PopupSysTable` & Thẻ Chi Tiết `PopupWorldBoss`

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã test Play Mode & chụp đủ 3 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Asset đã bổ sung (PNG sạch)
- `Assets/BoomBaAssets/UI_Original/material_icons/`: 25 icon nguyên liệu tinh thạch `material_1..25.png`.

## 2. Thay đổi chính
- **`Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs`:**
  - **`PopupActivityHub`:** Nối 3 banner hoạt động PvE (`action_1.png` Đi Săn, `action_2.png` Đảo Tinh Thạch, `action_3.png` Boss Thế Giới) + nút mở `PopupSysTable`.
  - **`PopupHunting` (`835×556`):** Khung `bgr_round_7`, tiêu đề `"ĐI SĂN"` (`#FDB700`), khu `Enemy` (`bgr_chat` + 3 `ava_monster_*`), `Label_Stt` (`lable_lock` + `Add_btn_2` mua lượt), `Desc` cyan `#61F9FF`, và 5 hàng `ItemGateHunting` (`bgr_item_lable`, thưởng vàng `80K..400K`, nút `Tham gia` `btn_type1_2`).
  - **`PopupMaterialAction` (`898×577`):** Khung `bgr_round_7`, tiêu đề `"TINH THẠCH"`, khu `Enemy` / `Label_Stt` / `Desc`, và 5 hàng `ItemGateMaterial` (`bgr_item_lable`, `ItemRankMaterial` dùng `material_*.png` + `round_border1`, hiệu ứng độc `icon_toxic.png` + chữ `#7CEA3E` `"Độc 10%..70%"` bấm mở tooltip, nút `Tham gia`).
  - **`PopupSysTable` (`539×339`):** Hiển thị `actionscene/element_table.png`, 5 nhãn hệ `#323232` (`Lửa`, `Đất`, `Sét`, `Nước`, `Cây`) khớp từng hàng + nhãn `"Khắc chế"` và nút `btn_close_1`.
- **`Assets/_Project/Editor/UI14ExplorationActivitiesBuilder.cs`:** Menu `BoomBa/UI_14/Build Hunting, MaterialAction, SysTable & WorldBoss Cards` dựng toàn bộ UI vào `LobbyScene.unity`.

## 3. Xác minh & Ảnh chụp
- `Unity Console`: **0 errors**.
- `Assets/Screenshots/ui14_popup_hunting.png`: `PopupHunting` khung `bgr_round_7`, `Enemy` + `Label_Stt` + danh sách `ItemGateHunting` thưởng vàng `80K/120K`.
- `Assets/Screenshots/ui14_popup_material_action.png`: `PopupMaterialAction` với `ItemGateMaterial` (`material_*.png`, `icon_toxic.png` + `#7CEA3E`).
- `Assets/Screenshots/ui14_popup_sys_table.png`: `PopupSysTable` hiển thị sắc nét `element_table.png` + 5 hệ ngũ hành & `"Khắc chế"`.
