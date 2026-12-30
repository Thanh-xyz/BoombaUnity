# Spec Kỹ Thuật P12 — Chế Độ Zombie, Mở Rộng Skin `Hero 8..17` / `Bom 16..25` & Loading Screen

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Chế Độ Zombie (`RoomModel.cs`, `PlayerController.cs`, `PopupEndGame.cs`)
- **Hằng số chế độ (`RoomModel.cs:6-22`):** `SOLO=0`, `TEAM=1`, `BOSS=2`, `TRAIN=3`, `HOATDONG=4`, `WAR_CLAN=5`, `ARENA=6`, **`ZOMBIE=10`**, `GLOBAL=12`.
- **Hành vi `mPlayer.isZombie` phía client (`PlayerController.cs`):**
  - Khi nhận `IMMORTAL`/`BLOCK_DAMAGE`: nếu `isZombie == true` phát SFX **`"zombie_skill"`** thay vì `"shield"` (`PlayerController.cs:466-486`).
  - Khi `setBurning(true)`: điều kiện `&& !mPlayer.isZombie` (`PlayerController.cs:967-971`) → Zombie **không** hiện nút dùng vật phẩm hồi sinh.
- **Endgame (`PopupEndGame.cs:204-241`):** nhánh `isZombieBattle` phân phe theo `aPoint[5] > 0f`.
- **Tốc độ, biến hình avatar, quy tắc lây nhiễm & công thức `aPoint[5]`:** **`UNKNOWN`** trong C# client (định nghĩa default offline trong prompt `P12`).

---

## 2. Mở Rộng Skin `3.4.02` (`pack/spine/hero/8..17` & `pack/spine/bomb/16..25`)
- **10 Hero Skin (`3.4.02` đã kiểm chứng):** `Player8..Player17` (`pack/spine/hero/8..17/`).
- **10 Bom mới (`3.4.02` đã kiểm chứng):** `Boom16..Boom25` (`pack/spine/bomb/16..25/`) + icon `pack/bomb/ico_bomb_16..25.png`.

---

## 3. Loading Screen & Mẹo Chơi Gốc (`pack/database/tip.txt`)
- Nền có sẵn: `BoomBa/Assets/BoomBaAssets/UI_Original/loading/loading.png`.
- 8 câu mẹo gốc tiếng Việt trong `tip.txt` (tinh luyện bom, kỹ năng pet Lv15/30, Rùa ú nu thấy tàng hình, ghép mảnh, thứ hạng, +15 HP/ATK mỗi cấp, cửa hàng thanh lý).
