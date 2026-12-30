# P15 — Trang Phục Theo Hero (`set_avatar`), Danh Hiệu (`Symbol`) & Đá Khảm (`Stone`)

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P15_skins_symbols_stones_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
1. **Trang phục chuẩn theo từng Hero (`set_avatar.txt`):** cho phép đổi trang phục đúng `characterId` (ví dụ Hero 1 **Sún Ngơ** đổi giữa `Áo nữ` `Player1`, `Hầu gái` `Player2`, `Giáng sinh` `Player3`, `Quân phục` `Player4`), áp dụng `hp + Max(0, (lvl-1)*sHp)`.
2. **Danh hiệu (`Symbol.txt`):** hiển thị danh hiệu đạt được (`Boomer`, `Đấu sĩ`, `Quan hệ rộng`, `Tay to`, ...) kèm cộng chỉ số phẳng `HP/ATK` và **gắn nhãn danh hiệu ngay trên đầu nhân vật** (`LobbyScene` & `OverheadUnitUI`).
3. **Đá khảm (`stone.txt`):** 3 ô khảm đá (`Huyết thạch 1..5` +HP, `Phá thạch 1..5` +ATK), cộng thẳng vào `UnitStats` trong trận.

---

## 2. Đường dẫn Asset đã kiểm chứng (KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)
- **Database** (copy sang `Assets/BoomBaAssets/Database/` nếu chưa có):
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/set_avatar.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/Symbol.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/stone.txt`
- **Spine Trang phục Hero 1 (`3.4.02`, đã có trong `BoomBa`):** `Assets/BoomBaAssets/Spine/hero/{1,2,3,4}/Player{1,2,3,4}_SkeletonData.asset`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P15_skins_symbols_stones_spec.md`.
- Trang phục: `getTotalHp/Atk(level) = base + Max(0, (level - 1) * step)`.
- Danh hiệu: chỉ số phẳng `atk`/`hp`. Đá khảm: `getPoint() = hp + atk`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/Core/CosmeticBonusManager.cs`: nạp `set_avatar.txt`, `Symbol.txt`, `stone.txt`, lưu lựa chọn qua `PlayerPrefs`, cung cấp `GetTotalCosmeticHp()`, `GetTotalCosmeticAtk()`, `ActiveSymbolName`.
2. Cộng bonus vào `UnitStats` (trong `BattleScene`) & `OverheadUnitUI` (hiện `[Danh hiệu]` trên tên nhân vật).
3. `Assets/_Project/Scripts/UI/SkinSymbolStonePanelController.cs`: 3 tab (`Trang Phục`, `Danh Hiệu`, `Đá Khảm`) gắn trong `LobbyScene`.
4. Editor Tool `Assets/_Project/Editor/P15CosmeticsBuilder.cs` (`BoomBa/P15/Build Skin, Symbol & Stone UI`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Không sửa hỏng `HOTFIX_01`, `HOTFIX_02`, hoặc `P02`–`P14`.
- Mọi Spine skin dùng `pmaVertexColors = false`, URP 2D shader.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test đổi trang phục Hero 1 (`Áo nữ` → `Giáng sinh` `Player3`) thấy preview Spine đổi ngay và `+HP` cộng vào `UnitStats`.
- [ ] Test đeo danh hiệu `Boomer` thấy `+20 ATK / +20 HP` và nhãn `[Boomer]` hiện trên đầu nhân vật trong `BattleScene`.
- [ ] Test khảm đá `Huyết thạch` / `Phá thạch` tăng đúng `HP/ATK`.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p15_skins_symbols_stones.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P15_report.md` và cập nhật `P15 = DONE` trong `_handoff/00_BOARD.md`.
