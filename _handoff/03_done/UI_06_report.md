# Báo cáo hoàn thành UI_06 (Màn 6: Nhiệm Vụ, Quà 7 Ngày, Chế Tạo & Cho Pet Ăn)

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **3 Ảnh xác nhận:**
  1. [ui06_popup_mission.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui06_popup_mission.png)
  2. [ui06_popup_graft.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui06_popup_graft.png)
  3. [ui06_popup_petfood.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui06_popup_petfood.png)

## 1. Hạng mục đã triển khai
- **`PopupMission` (`986×586`):** khung `bgr_round_1.png`, 3 tab `tab_3_2_on.png` (`Hàng ngày / Điểm danh / Quà 7 ngày`), 5 thẻ `ItemMission` (`bgr_content_17.png`) + nút `btn_type1_1/2` nối `MissionManager`.
- **`PopupSigninForRewards` (`1060×580`):** dải tiêu đề `signin-reward-title_Eng.png` + `"ĐIỂM DANH 7 NGÀY"` vàng `#E8DE00` + 7 thẻ ngày nối `PlayerEconomy`.
- **`PopupGraft` (`1078×600`):** khung `bgr_round_7.png`, thanh tiêu đề `warclan/bgr_title.png`, cột trái `bgr_content_21.png` + vòng phép `graftscene/bgr_graft.png` + ô kết quả `round_border1.png` + **6 ô `SlotSoul 0..5`** (`bgr_round_8.png`) + nút `Chế tạo` (`btn_type1_5.png`), cột phải kho công thức `material.json`.
- **`PopupPetFood` (`740×564`):** khung `bgr_round_1.png`, `PanelPet` (`bgr_round_4.png`, nhãn `rank_pet_1.png`, chân dung Pet, huy hiệu `bgr_lvl_2.png`, thanh EXP `progress_bar4/5`, 2 ô `HP/ATK` `bgr_label.png`), khay thức ăn `bgr_content_7.png` (whitelist `pet.food`), nút `Hoàn tất` (`btn_type1_1.png`) & hủy rollback.
- Editor Tool: [UI06MissionsDailyCraftPetFoodBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI06MissionsDailyCraftPetFoodBuilder.cs) (`BoomBa/UI_06/Build Mission, Daily, Craft & PetFood`).

## 2. Kiểm thử Play Mode
- Mở kiểm tra đủ `PopupMission`, `PopupGraft`, `PopupPetFood` trong Play Mode, **`Unity Console = 0 errors`**.
