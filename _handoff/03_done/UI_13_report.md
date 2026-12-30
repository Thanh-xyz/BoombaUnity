# Báo cáo hoàn thành UI_13 — Bản Đồ 7 Đảo 2 Chế Độ Thường / Siêu Khó, Phòng Boss, `RankBoss`, `ItemAvaMonster` & 13 Quái/Boss Spine (`monster/16..28`)

- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, đã test Play Mode & chụp đủ 2 ảnh xác minh)
- **Ngày hoàn thành:** 2026-12-29

## 1. Asset & Spine đã bổ sung (sạch, chuẩn URP 2D / Spine 3.4.02)
- `Assets/BoomBaAssets/UI_Original/avatar_monster/`: 26 chân dung quái/boss `ava_monster_*.png`.
- `Assets/BoomBaAssets/Database/element_monster.json`: dữ liệu hệ ngũ hành của 28 Quái/Boss (`1=Lửa, 2=Đất, 3=Sét, 4=Nước, 5=Cây`).
- `Assets/BoomBaAssets/Spine/monster/{16..28}/`: 13 Quái/Boss Spine bổ sung (hoàn thiện đủ 28/28 Quái/Boss, đã patch regex `"spine":"3.4.02"` & `"deform"→"ffd"`, Material URP 2D `Sprite-Unlit-Default`, gồm Đảo 5 `25/skeleton` và Đảo 6 `28/Boss_earless`).
- Cắt `Assets/BoomBaAssets/UI_Original/roomscene/map_boss_super.png` thành 7 đảo Siêu Khó khớp tọa độ `map_boss.png`.

## 2. Thay đổi chính
- **`Assets/_Project/Scripts/UI/RoomBossExplorationController.cs`:**
  - Chuyển đổi 2 chế độ **Thường (`map_boss.png` + `bgr_xephang.png`) / Siêu Khó (`map_boss_super.png` + `bgr_boss_super.png`)** bằng cặp nút `btn_normal` / `btn_super`.
  - Hiển thị đủ **7 Boss Spine thật** trên 7 đảo (`3/Boss01`, `6/boss_beast`, `15/boss_dark`, `12/Boss04_jelly`, `9/03_golem`, `25/skeleton`, `28/Boss_earless`, anim `Idle_Down`).
  - Cụm đáy: khung chat `bgr_chat`, nút `Items_btn` mở `PopupChooseEquip` (`UI_11`), nút `BXH Boss` mở `RankBoss`, và 2 ô tổ đội `Slot1`/`Slot2` (`bgr_ava`, `boos_room`, `ready`, `invite`).
  - **`ItemAvaMonster`** trong `PopupGateBoss`: đọc `element_monster.json` gắn nhãn ngũ hành nền đen `a=0.78`, bấm mở `ToolTopBoss` (`tip1_content` + `tip1_arrow`).
  - **`RankBoss` (`993.8×597`):** 2 tab `Tuần này` / `Tuần trước`, dropdown lọc theo 7 đảo (`ItemTypeMapRank`), bảng 3 cột `Chủ phòng / Thời gian / Đội` (`ItemRankBoss`) và 2 dòng kỷ lục đáy.
- **`Assets/_Project/Editor/UI13ExplorationRoomBossBuilder.cs`:** Menu `BoomBa/UI_13/Import Monster 16..28 & Build RoomBoss Exploration` import 13 Spine quái và dựng toàn bộ UI vào `LobbyScene.unity`.

## 3. Xác minh & Ảnh chụp
- `Unity Console`: **0 errors**.
- `Assets/Screenshots/ui13_exploration_super_mode_7bosses.png`: Chế độ **Siêu Khó** với nền `bgr_boss_super`, 7 đảo `map_boss_super`, đủ 7 Boss Spine thật (gồm Đảo 5 `25/skeleton` & Đảo 6 `28/Boss_earless`), nút `Thường/Siêu khó`, `Items_btn`, `BXH Boss` & 2 ô tổ đội.
- `Assets/Screenshots/ui13_rank_boss_and_monster_avatars.png`: Bảng `RankBoss` đầy đủ 2 tab, dropdown chọn Boss, 3 cột & 2 dòng thành tích tốt nhất (kèm `ItemAvaMonster` đã xác nhận hiển thị trong `PopupGateBoss`).
