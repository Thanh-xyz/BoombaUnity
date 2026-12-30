# Báo cáo hoàn thành LOGIC_02 — Chuẩn Hóa 9 Lỗi Logic Trang Bị, Chỉ Số & Tiến Trình

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã test đủ 5 kịch bản Play Mode & chụp đủ 2 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Các lỗi logic đã sửa triệt để
1. **Chặn ghép mảnh Pet miễn phí (`"Hợp thành"`):** [EquipPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipPanelController.cs) kiểm tra `frags >= fragNeed`, vô hiệu hóa & làm mờ nút khi thiếu mảnh, trừ đúng `fragNeed` trước khi gọi `SetPetOwned(petId, true)`.
2. **Chặn mở khóa & nâng cấp Skin miễn phí:** [EquipPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipPanelController.cs) chỉ cho xem trước ngoại hình khi bấm Skin chưa sở hữu (tuyệt đối không gọi `SetSkinOwned(..., true)`), và ẩn nút `Button_Upgrade` (`SetActive(owned)`) trên Skin chưa sở hữu.
3. **Tính đúng cấp độ Trang phục & chặn tràn Skin sang Hero khác:** [CosmeticBonusManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/CosmeticBonusManager.cs) đọc cấp thật `BoomBa_SkinLv_{skin.id}` trong `GetTotalCosmeticHp/Atk()`, và `GetActiveSkin()` chỉ trả về Skin thuộc `GameSessionConfig.SelectedHeroId`.
4. **Cộng phần thưởng Sao Pet (`+15%/sao`) & icon tiến hóa `evolutionAvatar`:** Áp dụng `starMult = 1f + (star - 1) * 0.15f` đồng nhất trong [EquipPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipPanelController.cs), [PetFoodPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/PetFoodPanelController.cs) và [UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs); thêm `evolutionAvatar` vào [HeroDatabaseLoader.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/HeroDatabaseLoader.cs) và hiển thị trên `petLv2Icon` trong [EquipSubPopupsController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipSubPopupsController.cs).
5. **Chặn gắn trùng 1 Phụ kiện vào cả 6 ô lục giác:** [GadgetManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GadgetManager.cs) tự động tháo `gadgetId` khỏi ô cũ nếu người chơi gắn sang ô mới.
6. **Thanh EXP thật thay vì số giả cứng:** [EquipPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipPanelController.cs) đọc thẳng `BoomBa_HeroExp_{id}`, `BoomBa_PetExp_{id}`, `BoomBa_SkinExp_{id}` khớp với `PetFoodPanelController`.
7. **Tên & mô tả kỹ năng 2/3 thật của 11 Pet:** [EquipPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipPanelController.cs) đọc `skill_name_1/15/30` và `skill_1/15/30` từ `pet.txt`.
8. **Giá Hero thật từ `character.txt`:** Thêm `public int price;` vào `HeroDbEntry` ([GameDatabaseLoader.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/GameDatabaseLoader.cs)) và dùng trên nút mua Hero trong `EquipPanelController`.
9. **Khớp tỉ lệ nâng cấp Trang phục `100 %`:** Sửa `int pct = 100;` trong [EquipSubPopupsController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EquipSubPopupsController.cs) khớp `BombConstant.PercentAvatarUpLevel`.

## 2. Kết quả kiểm thử Play Mode (5 kịch bản) & Ảnh xác minh
- `Unity Console`: **0 errors**.
- Kết quả assertion runtime: `skinHp=300->1100` (Lv.1→Lv.5), `leakedToHero7=False`, `gadgetSlot0=0, gadgetSlot1=1` (tự tháo ô cũ, không trùng), `h5Price=1200` (đúng `character.txt`), tên skill `Cánh cụt` = `Tinh mắt / Tăng Tốc / Hăng máu`, EXP `Rùa Ú Nu` = `320/700` khớp `PlayerPrefs`.
- Ảnh chụp:
  - `Assets/Screenshots/logic02_equip_pet_real_skills_and_exp.png`
  - `Assets/Screenshots/logic02_equip_gadget_nodup_and_stats.png`
