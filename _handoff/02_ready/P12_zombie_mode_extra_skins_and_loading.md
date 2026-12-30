# P12 — Chế Độ Zombie, Mở Rộng Skin `Hero 8..17` / `Bom 16..25` & Loading Screen

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P12_zombie_skins_loading_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
1. **Chế độ Zombie Survival (`SelectedMode = 3`):** 4 nhân vật (Player + 3 Bot); 1 Bot ngẫu nhiên hóa Zombie (tint xanh lá, `+20%` tốc độ, `2.5×` HP, phát `zombie_skill.ogg`, không dùng hồi sinh khi `BURNING`). Chạm vào người sống sẽ lây nhiễm; người sống thắng nếu còn ít nhất 1 người khi hết giờ hoặc diệt hết Zombie; Zombie thắng khi lây nhiễm hết người sống.
2. **Mở rộng thêm 10 Hero Skin (`8..17`) & 10 Bom (`16..25`) chuẩn Spine `3.4.02`:** toàn bộ hiển thị & chọn được trong `EquipPanelController`.
3. **Loading Screen (`SceneLoadingOverlay`):** màn chuyển scene bất đồng bộ (`DontDestroyOnLoad`) dùng `loading.png` gốc và hiện ngẫu nhiên 1 trong 8 câu mẹo chơi từ `tip.txt`.

---

## 2. Đường dẫn Asset đã kiểm chứng (Không copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`, đổi `.atlas.atlas` → `.atlas.txt`)
- **Database:** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/tip.txt`
- **10 Hero Skin (`3.4.02`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/{8..17}/Player{8..17}.{json,atlas.atlas,png}` *(lưu ý: `2..10` là skin của **Sún Ngơ**, `11..20` là **Trẩu Tre** — gắn nhãn là Skin thay vì Hero độc lập!)*
- **10 Bom Spine (`3.4.02`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/{16..25}/Boom{16..25}.{json,atlas.atlas,png}`
- **10 Icon Bom:** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/bomb/ico_bomb_{16..25}.png`
- **UI & SFX có sẵn trong `BoomBa`:** `Assets/BoomBaAssets/UI_Original/loading/loading.png`, `Assets/BoomBaAssets/Sounds/zombie_skill.ogg`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P12_zombie_skins_loading_spec.md`.
- `RoomModel.ZOMBIE = 10`, Zombie phát `zombie_skill.ogg` và tắt nút hồi sinh khi `BURNING`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs`: singleton `DontDestroyOnLoad`, hàm `LoadSceneWithLoading(string sceneName)` dùng `SceneManager.LoadSceneAsync`, hiển thị `loading.png` + thanh tiến độ + mẹo ngẫu nhiên từ `tip.txt`.
2. **Zombie Mode (`SelectedMode = 3`):**
   - `UnitStats.cs`: thêm `public bool isZombie;` và `public void InfectAsZombie()` (tint xanh lá, `+20%` speed, `2.5×` HP, tắt `enableRescueState` / hồi sinh).
   - `GameManager.cs`: xử lý điều kiện thắng/thua Zombie Survival (hết giờ còn Survivor → Survivor Win; hết Survivor → Zombie Win).
   - `BotController.cs`: Bot Zombie chủ động truy đuổi Survivor gần nhất để lây nhiễm; Bot Survivor né Zombie.
   - `MapSelectPanelController.cs`: thêm chế độ **`Zombie Survival`** (`SelectedMode = 3`).
3. **Mở rộng kho Skin `3.4.02`:**
   - Mở rộng `EquipPanelController.cs` hỗ trợ **Hero `1..17`** & **Bom `1..25`** (tất cả `pmaVertexColors = false`, URP 2D shader).
4. Editor Tool `Assets/_Project/Editor/P12ZombieSkinsLoadingBuilder.cs` (`BoomBa/P12/Build Zombie Mode, Extra Skins & Loading`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- **KHÔNG** copy `hero/51+` hoặc `bomb/53+`.
- Mọi Spine mới bắt buộc `pmaVertexColors = false` và shader URP 2D (không hồng shader).
- Không sửa hỏng `P02`–`P11`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test **Loading Screen:** chuyển `LoginScene → LobbyScene → BattleScene` thấy `loading.png` + thanh tiến độ + tip tiếng Việt từ `tip.txt`.
- [ ] Test **Skin mới:** mở Trang bị chọn được `Hero 17` & `Bom 25` (preview `valid = True`, không hồng shader).
- [ ] Test **Zombie Mode:** vào trận thấy 1 Bot hóa Zombie xanh lá (`isZombie = True`), chạy nhanh hơn, chạm lây nhiễm Survivor & phát `zombie_skill.ogg`.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p12_zombie_skins.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P12_report.md` và cập nhật `P12 = DONE` trong `_handoff/00_BOARD.md`.
