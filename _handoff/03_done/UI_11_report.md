# Báo cáo hoàn thành UI_11 — Tab 7 Thú Cưỡi UFO (`PopupUFO`), `PopupChooseEquip` & `PopupBoomAll`

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã test Play Mode & chụp đủ 2 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Asset đã bổ sung (sạch, chuẩn URP 2D / Spine 3.4.02)
- `Assets/BoomBaAssets/Database/Ufo.txt`: dữ liệu gốc 5 thú cưỡi UFO (`Đĩa bay`, `TC1`, `Cá đuối`, `Đài sen`, `Cân đẩu vân`).
- `Assets/BoomBaAssets/UI_Original/ufo_icons/`: 5 icon `ico_ufo_1..5.png`.
- `Assets/BoomBaAssets/Spine/UFO/{1..5}/`: 5 Spine `UFO1..UFO5` (đã patch `"spine":"3.4.02"`, đổi `.atlas.atlas` → `.atlas.txt`, tạo `SkeletonDataAsset` + Material URP 2D `Sprite-Unlit-Default`).

## 2. Thay đổi chính
- **`Assets/_Project/Scripts/Core/UfoManager.cs`:** Đọc `Ufo.txt`, quản lý sở hữu / chọn / cấp độ / EXP UFO, cộng `+HP/+ATK` vào chỉ số `PanelCharacter`, và lưu 2 ô vật phẩm tiêu hao mang vào trận (`GetBattleItemSlot` / `SetBattleItemSlot`).
- **`Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs`:**
  - **Tab 7 `Thú cưỡi` (`ItemUFOGroup`):** 2 thẻ `ItemUFO` mỗi hàng (`bgr_item_lable`, `ico_ufo_1..5`, `PriceBtn` Gem khi chưa sở hữu, `Hp/Atk` `label_symbol` + `info_symbol` + `UsedTick` khi đã sở hữu), hiển thị `LeftUfoSpine` ngay dưới chân Hero trên bục `PanelCharacter`.
  - **`PopupUFO` (`740×520.8`):** Spine `UFO{id}` (`Idle`), thanh EXP `progress_bar4/5` + `+exp` xanh lá, HP/ATK, lưới nguyên liệu `bgr_content_7`, nút `Đồng ý`.
  - **`PopupChooseEquip` (`725×500`):** Tiêu đề `TRANG BỊ TRẬN`, khay 2 ô `Slot1/Slot2` trên `bgr_content_15` (bấm để tháo), lưới 5 cột vật phẩm tiêu hao trên `bgr_content_16` (chặn gắn trùng & báo đầy 2 ô).
  - **`PopupBoomAll` (`780×460`):** Lưới 2 cột `340×130` chọn nhanh Bom.
- **`Assets/_Project/Editor/UI11UfoAndChooseEquipBuilder.cs`:** Menu `BoomBa/UI_11/Build Tab 7 UFO, PopupUFO, ChooseEquip & BoomAll` mở rộng `PopupEquip` lên đủ 7 tab và dựng trọn bộ 3 popup trong `LobbyScene.unity`.

## 3. Xác minh & Ảnh chụp
- `Unity Console`: **0 errors**.
- `Assets/Screenshots/ui11_equip_ufo_tab_and_popup.png`: Tab 7 `Thú cưỡi` + `LeftUfoSpine` dưới chân Hero + `PopupUFO` với Spine `UFO1` sống động.
- `Assets/Screenshots/ui11_popup_choose_equip.png`: `PopupChooseEquip` với 2 ô `Slot1/Slot2` (`bgr_content_15`) & lưới vật phẩm tiêu hao (`bgr_content_16`).
