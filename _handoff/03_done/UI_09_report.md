# Báo cáo hoàn thành UI_09 — Chuẩn hóa 6 Thẻ Item YAML trong `PopupEquip`

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã test Play Mode & chụp đủ 2 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Asset đã bổ sung (PNG sạch)
- `Assets/BoomBaAssets/UI_Original/danh_hieu/`: 18 banner minh họa thật `ico_danh_hieu_1..18.png`.
- `Assets/BoomBaAssets/UI_Original/hero_icons/`: 114 chân dung `ico_chac_*.png`.
- `Assets/BoomBaAssets/UI_Original/pet_skills/`: 33 icon kỹ năng thú cưng `skill_pet*.png`.

## 2. Thay đổi chính
- **`Assets/_Project/Scripts/UI/EquipPanelController.cs`:**
  - Chuẩn hóa 6 thẻ item chuẩn YAML + chuyển đổi sprite Owned/Unowned (`bgr_content_6` / `bgr_content_6_hide`, `bgr_round_4` / `bgr_round_6`, `Rounded` / `Rounded_hide`, `bgr_label` / `lable_hide`, `bgr_item_lable` / `bgr_item_lable_hide`, `icon_hp/atk` vs `icon_hp_hide/atk_hide`, `focus_item_2` `UsedTick`, `focus_item_0` `Focus`):
    - **`ItemHero`**: chân dung `Rounded`, `LevelPanel` (`bgr_lvl_2` + `progress_bar4/5`, công thức `ExpHeroUpLevel`) khi sở hữu, `CostPanel` (`btn_join` + `gem`) khi chưa sở hữu, nút `Button_Info`.
    - **`ItemBoom`**: `mask_round` + `ico_bomb_*` + `round_border1..5` + `bgr_lvl_1`, tên, hệ ngũ hành, `Shape` divider, thanh ATK + `info_symbol`.
    - **`ItemPet`**: nhãn `rank_pet_1..5`, cặp nút chuyển đổi **`Cơ bản` (`btn_cb/btn_cb1`) / `Đặc biệt` (`bnt_db/bnt_db1`)**; chế độ Cơ bản hiện thanh `Level` (`ExpPetUpLevel`) & `Star` (`(star+1)*50`) + nút `btn_upgrade` + Unowned `"Mảnh ghép"` / `"Hợp thành"`; chế độ Đặc biệt hiện 3 ô kỹ năng tròn `Ellipse` + `skill_pet{id}_{1..3}` + ổ khóa `Lock.png` (`Cấp độ 15`/`30`).
    - **`ItemAvatar`**: nhãn `rank_pet_1`, thanh cấp `(lv+1)*50` + nút `btn_upgrade`, HP/ATK.
    - **`ItemSymbol`**: nền `bgr_item_lable` / `bgr_item_lable_hide`, banner minh họa thật `ico_danh_hieu_{id}.png` (`262×92`), thanh HP/ATK `label_symbol` / `lable_hide` + `"?"` khi chưa sở hữu.
    - **`ItemEquipBarrier`**: dải phân cách `"Chưa sở hữu"` tách nhóm Đã sở hữu và Chưa sở hữu.
- **`Assets/_Project/Editor/UI09EquipCardsBuilder.cs`:** Menu `BoomBa/UI_09/Wire 6 Exact YAML Equip Card Sprites` thiết lập 9-slice & gán đủ sprite vào `PopupEquip` trong `LobbyScene.unity`.

## 3. Xác minh & Ảnh chụp
- `Unity Console`: **0 errors**.
- `Assets/Screenshots/ui09_equip_pet_base_vs_special.png`: Tab Thú cưng hiện đủ thanh Level/Star `progress_bar4/5`, nút `btn_upgrade`, cặp nút `Cơ bản`/`Đặc biệt`, dải `Chưa sở hữu` & thẻ Unowned xám.
- `Assets/Screenshots/ui09_equip_symbol_real_banners.png`: Tab Danh hiệu hiện rõ banner thật `ico_danh_hieu_*.png`, `bgr_item_lable`/`label_symbol`, dải `Chưa sở hữu` & thẻ Unowned xám `"?"`.
