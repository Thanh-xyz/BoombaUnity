# Spec Kỹ Thuật P15 — Trang Phục Theo Hero (`set_avatar`), Danh Hiệu (`Symbol`) & Đá Khảm (`Stone`)

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Trang Phục (`AvatarModel.cs` & `pack/database/set_avatar.txt`)
- Mặc định: `type = 4; rank = 1;` (`AvatarModel.cs:32-36`).
- **Công thức chỉ số theo cấp (`AvatarModel.cs:38-56`):**
  - `getTotalAtk(level) = atk + (((level - 1) * sAtk >= 0) ? ((level - 1) * sAtk) : 0)` (`:38-41`)
  - `getTotalHp(level) = hp + (((level - 1) * sHp >= 0) ? ((level - 1) * sHp) : 0)` (`:43-46`)
- **Dữ liệu mẫu `set_avatar.txt` (mỗi trang phục gắn riêng với `characterId` & `imageId`):**
  - `id=1`: `Áo nữ` (`char=1`, `img=1`, `hp=200 +200/lv`)
  - `id=2`: `Hầu gái` (`char=1`, `img=2`, `hp=200 +300/lv`)
  - `id=3`: `Giáng sinh` (`char=1`, `img=3`, `hp=200 +200/lv`)
  - `id=4`: `Quân phục` (`char=1`, `img=4`, `hp=200 +300/lv`)
- **Bonus theo bộ / cộng dồn nhiều trang phục:** **`UNKNOWN`** trong `AvatarModel.cs`.

---

## 2. Danh Hiệu (`SymbolModel.cs`, `ItemSymbolController.cs` & `pack/database/Symbol.txt`)
- Mặc định: `type = 28` (`SymbolModel.cs:24-27`).
- Chỉ số phẳng `atk`, `hp` (không scaling theo level) (`SymbolModel.cs:12-14`).
- Kiểm tra đang đeo: `mAvatar.getAvatarId(PlayerAvatar.SYMBOL) == id` (`SymbolModel.cs:29-33`).
- Hiển thị (`ItemSymbolController.cs:22-46`): chưa sở hữu hiện `"?"` & sprite `*_hide`; đã sở hữu hiện thẳng `hp`, `atk`.
- **Dữ liệu mẫu `Symbol.txt`:** `Boomer` (`Lv5`, `+20 ATK, +20 HP`), `Đấu sĩ` (`150 trận`, `+50 ATK`), `Quan hệ rộng` (`30 bạn`, `+50 HP`), `Tay to` (`1000 trận`, `+100 ATK`).
- **Cộng dồn nhiều danh hiệu:** **`UNKNOWN`** trong 2 file đã đọc.

---

## 3. Đá Khảm (`StoneModel.cs` & `pack/database/stone.txt`)
- Mặc định: `type = 27` (`StoneModel.cs:21-24`).
- Điểm tổng: `getPoint() => hp + atk` (`StoneModel.cs:26-29`).
- **Dữ liệu mẫu `stone.txt`:**
  - `Huyết thạch cấp 1..5`: `+1, 5, 10, 50, 100 HP`.
  - `Phá thạch cấp 1..5`: `+1, 5, 10, 50, 100 ATK`.
- **Công thức scaling / khảm nhiều viên:** **`UNKNOWN`** trong `StoneModel.cs`.
