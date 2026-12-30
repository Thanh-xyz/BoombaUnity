# Báo cáo hoàn thành P15 — Trang Phục Theo Hero (`set_avatar`), Danh Hiệu (`Symbol`) & Đá Khảm (`Stone`)

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **Ảnh xác nhận:** [p15_skins_symbols_stones.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/p15_skins_symbols_stones.png)

## 1. Hạng mục đã triển khai
1. **`CosmeticBonusManager.cs`** ([CosmeticBonusManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/CosmeticBonusManager.cs)):
   - Nạp chuẩn database `set_avatar.txt` (`114` trang phục), `Symbol.txt` (`18` danh hiệu) và `stone.txt` (`10` loại đá `Huyết thạch 1..5`, `Phá thạch 1..5`).
   - Lưu trang phục, danh hiệu và 3 ô đá khảm qua `PlayerPrefs`; cung cấp `GetTotalCosmeticHp()`, `GetTotalCosmeticAtk()` và `ActiveSymbolName`.
2. **Tích hợp vào `BattleScene`:**
   - Cộng thẳng chỉ số HP/ATK từ Thời trang, Danh hiệu, Đá khảm vào `UnitStats` của Player (`Player_TiLun` trong trận: `MaxHP = 385`, `ATK = 185`, không ảnh hưởng Bot).
   - Hiển thị nhãn `[Danh hiệu]` trên đầu nhân vật trong `OverheadUnitUI` (`[Boomer] BoomerVN`).
3. **`SkinSymbolStonePanelController.cs`** ([SkinSymbolStonePanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SkinSymbolStonePanelController.cs)) & **Editor Tool `P15CosmeticsBuilder.cs`** ([P15CosmeticsBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/P15CosmeticsBuilder.cs)):
   - Menu `BoomBa/P15/Build Skin, Symbol & Stone UI` dựng nút `THỜI TRANG / ĐÁ` và panel 3 tab (`TRANG PHỤC`, `DANH HIỆU`, `ĐÁ KHẢM`) trong `LobbyScene`.
   - Đổi trang phục Hero 1 (`Áo nữ` `Player1`, `Hầu gái` `Player2`, `Giáng sinh` `Player3`, `Quân phục` `Player4`) cập nhật ngay `SkeletonGraphic` preview với `pmaVertexColors = false`.

## 2. Kết quả kiểm thử Play Mode
- Đổi trang phục Hero 1 sang **`Giáng sinh` (`Player3_SkeletonData`)**: preview Spine đổi ngay sang bộ Giáng sinh, `+200 HP`.
- Đeo danh hiệu **`Boomer`**: `+20 HP / +20 ATK`, hiển thị `[Boomer] BoomerVN` trên đầu nhân vật trong `BattleScene`.
- Khảm đá **`Huyết thạch cấp 5` (`+100 HP`)**, **`Phá thạch cấp 3` (`+10 ATK`)**, **`Phá thạch cấp 5` (`+100 ATK`)**: tổng bonus đạt `+320 HP | +130 ATK` (Lobby `HP: 430 | ATK: 340`).
- `Unity Console = 0 errors`.
