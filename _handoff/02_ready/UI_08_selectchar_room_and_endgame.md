# UI_08 (MÀN 8: CHỌN NHÂN VẬT, PHÒNG CHỜ & KẾT QUẢ TRẬN ĐẤU) — Dựng `PopupSelectCharacter`, `Slot_Battle`, `PopupEndGame`, `PopupEndGameOffline` & `PopupStageClear` Chuẩn Tọa Độ YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - `Resources/prefabs/roomscene/PopupSelectCharacter.prefab`
> - `Resources/prefabs/common/Slot_Battle.prefab`
> - `Resources/prefabs/common/PopupEndGame.prefab`, `PopupEndGameOffline.prefab` & `PopupStageClear.prefab`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn + 4 Nhóm PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Chọn nhân vật (`PopupSelectCharacter`): `common/background/{bgr_round_1,bgr_content_1,bgr_content_2,bgr_content_20}.png`, `selectcharacter/{bgr-select-char,boy,girl,active1,active2}.png`, `common/progress/{progress_bar,progress_bar1,progress_bar2,progress_bar3}.png`, `common/icon/{bom,power,speed}.png`, `common/button/btn_type1_1.png`.
  - Phòng chờ (`Slot_Battle`): `common/background/{bgr_content_6,bgr_content_10}.png`, `equipscene/Rounded.png`, `avataricon/avatar_border.png`.
  - Kết quả trận (`PopupEndGame` / `PopupEndGameOffline` / `PopupStageClear`): `common/background/{bgr_content_15,bgr_content_16,bgr_content_20}.png`, `gamescene/popupendgame/{title_Win,star_off}.png`, `gamescene/event_2.png`, `equipscene/bgr_label.png`, `common/icon/{exp,gold,trophy,gem}.png`, `common/button/{Add_btn_2,report}.png`, `loginscene/btn_1.png`, `sprites/gameoffline/{game_over,btn1,btn2,btn3}.png`, `setting/{btn_play,btn_out_game}.png`, và `chest.png`, `upgrade_bomb.png` (trong `UI_Original/lobby_icons/`).
  - Spine VFX `win / lose / draw / stageclear` đã có từ `P05`.
- **Copy thêm PNG sạch từ `MetaBomb_Exported` (nếu chưa có trong `BoomBa/Assets/BoomBaAssets/UI_Original/`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_round.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_round.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_ui.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_ui.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/useravatar/ico_avatar_0.png` (và các `ico_avatar_*.png` nếu muốn dùng avatar người chơi) → `Assets/BoomBaAssets/UI_Original/useravatar/`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/rank/rank_*.png` (huy hiệu bậc rank `80×80`, gồm `rank_2.png`) → `Assets/BoomBaAssets/UI_Original/rank/`

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupSelectCharacter` (`800×575`, Tạo Nhân Vật Khởi Đầu)
- `BgrPopup`: `#000000` (`a=0.50`, `mask_ui.png`).
- `Content`: `size=(800, 575)`, `bgr_round_1.png` (`Sliced`), tiêu đề **`"Chọn Nhân Vật"`** (`anchor=(0.5, 1)`, `35pt`, `#FDB700`).
- `Panel`: `pos=(0, -67)`, `size=(-36, -85)`, `bgr_content_1.png` (`Sliced`):
  - **Cột Trái `Detail` (`309×445`, `anchor=(0, 0.5)`, `pos=(33, 0)`):** nền `selectcharacter/bgr-select-char.png`:
    - `Spine/Char`: `anchor=(0.5, 1)`, `pos=(0, -100)`, `scale=(1.5, 1.5)` — Spine Hero `Sanji` / `Baby` (`pmaVertexColors = false`).
    - Hộp chỉ số đáy `Idx` (`278×182`, `anchor=(0.5, 0)`, `pos=(0, 5)`, `bgr_content_2.png`):
      - 3 thanh `191×15` (`progress_bar3` nền + `progress_bar2` Max + `progress_bar1` Def + `progress_bar` viền) tại `x=51.5`, `y = -37 (Bomb), -80.5 (Power), -122.5 (Speed)` kèm icon `bom/power/speed.png` (`38×39`).
      - Chú thích đáy (`y=-150`): `"Mặc định"` (`pos=(40, -150)` + `active2.png` `18×18`) & `"Tối đa"` (`pos=(168, -150)` + `active1.png` `18×18`).
  - **Cột Phải `Char` (`350×445`, `anchor=(1, 0.5)`, `pos=(-30, 0)`):**
    - 2 nút chọn nhân vật `114×114`: `Boy` (`selectcharacter/boy.png`, `"Sanji"` `#000000` `20pt`) & `Girl` (`selectcharacter/girl.png`, `"Baby"`).
    - Ô nhập tên `InputField`: `anchor=(0.5, 0)`, `pos=(0, 123)`, `size=(350, 70)`, `bgr_content_20.png` (`Sliced`), placeholder `"Tên nhân vật ..."` (`20pt`, `#323232`).
    - Nút **`Hoàn tất`**: `anchor=(0.5, 0)`, `pos=(0, 5)`, `size=(204, 79.2)`, `btn_type1_1.png`, chữ trắng `25pt`.

---

## 3. Bảng Tọa Độ YAML Gốc — `Slot_Battle` (Thẻ Đấu Thủ Phòng Chờ 1v1 / 2v2)
- Khung ngoài: `bgr_content_6.png` (`Sliced`) → lõi `Image` (`-20, -20`, `bgr_content_10.png`).
- **Khu Spine Trái `Avatar` (`200×140`, `pos=(-70.2, 1)`):** nền `equipscene/Rounded.png`, gồm 3 Spine `SkeletonGraphic`:
  - `Pet`: `pos=(-64.3, -49.5)` | `Player`: `pos=(0, -28.7)` | `Bomb`: `pos=(64, -28.7)`.
- **Cụm Avatar & Rank Phải:** `AvatarIcon` (`pos=(117, 14)`, `size=(100, 100)`, `ico_avatar_0.png`) + viền `avatar_border.png` (`106×106`) + `IconRank` (`pos=(49, 42)`, `size=(80, 80)`, `rank_*.png`) + `PlayerName` (`pos=(111, -61)`, `20pt`, `#323232`).

---

## 4. Bảng Tọa Độ YAML Gốc — `PopupEndGame`, `PopupEndGameOffline` & `PopupStageClear`

### A. `PopupEndGame` (Kết Quả PvP / PvE Chuẩn Gốc `933px`, `scale=0.9`)
- `BgrPopup`: `#000000` (`a=0.82`).
- `Bgr`: `pos=(0, -50)`, `width=933`, `bgr_content_16.png` (`Sliced`).
- `Animation` đỉnh (`anchor=(0.5, 1)`, `pos=(0, -5.3)`): Spine VFX `win / lose / draw` (`pmaVertexColors = false`) hoặc `Title` (`677×162`, `title_Win.png`).
- **3 Sao `Panel_Star` (`y = -140`):** `Star_1` (`pos=(-131, 0)`, `scale=0.8`), `Star_2` (`pos=(0, 0)`, `scale=1.0`), `Star_3` (`pos=(131, 0)`, `scale=0.8`), kích thước `114×129`, sao tắt `star_off.png`, sao sáng `star.png` (`3D` đã dùng ở `P18`).
- **4 Ô Phần Thưởng `Panel_Exp` (`150×40` mỗi ô, `bgr_label.png` `Sliced`, số trắng `27pt`):**
  - `Exp` (`pos=(75, -44)`, `exp.png` `90×58`), `Gold` (`pos=(290, -44)`, `gold.png` `56×55`), `Trophy` (`pos=(505, -44)`, `trophy.png` `47×46`), `Diamond` (`gem.png` `47×46`).
- **Dải Vật Phẩm Rơi `ScrollVer`:** `pos=(466.5, -205)`, `size=(635, 130)`, `bgr_content_15.png`.
- **Khi Thua (`PanelLoseAction` `933×193`):** dòng `"Bạn hãy tăng sức mạnh bằng cách:"` (`25pt`, `#323232`) + 3 nút gợi ý: `Upgrade` (`96×87`, `upgrade_bomb.png`), `Discovery` (`332×119`, `gamescene/event_2.png`, `"THÁM HIỂM"` `28pt` `#F8FF8A`), `Chest` (`96×87`, `chest.png`).
- **Danh Sách Đấu Thủ 2 Đội (`Panel_User`):** 2 cột `Left`/`Right`, mỗi thẻ `PlayerView1` (`426×100`, `bgr_content_20.png`): `AvatarMask` (`70×70`, `mask_round.png` + `ico_avatar_0.png`) + `IconBorder` (`80×80`, `avatar_border.png`) + `LabelName` (`20pt` trắng) + `Add_btn_2.png` (`65×65`) + `report.png` (`56×58`).
- **Nút Đáy `Button` (`276.4×77.3`, `anchor=(0.5, 0)`):** `loginscene/btn_1.png` (`Sliced`), `"Xác nhận"` (`25pt` trắng).

### B. `PopupEndGameOffline` & `PopupStageClear` (Kết Quả PvE / Chiến Dịch)
- `PopupEndGameOffline`: tiêu đề `game_over.png` (`452×96`) khi thua / `TextWin` (`70pt`, `#FFE44C`, `"Qua màn!"`) khi thắng + 3 sao `114×129` (`x=-131, 0, +131`) + 3 nút `sprites/gameoffline/btn3.png` (`Chơi lại`), `btn1.png` (`Bản đồ`), `btn2.png` (`Màn tiếp theo`, `268×76`).
- `PopupStageClear`: Spine `stageclear` ở giữa + chữ `"STAGE CLEAR"` (`40pt`, `#3BD7E5`) + `"RANK: S"` (`#F90909` `40pt`) + 2 nút tròn `104×104` đáy: `OutGame` (`pos=(-110, -0.7)`, `setting/btn_out_game.png`) & `Continue` (`pos=(110, -0.7)`, `setting/btn_play.png`).

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Áp dụng layout chuẩn YAML gốc cho `PopupSelectCharacter` (khi tạo mới ở `LoginScene`), `Slot_Battle` (màn chờ Đấu trường / Luyện tập), và `PopupEndGame` / `PopupStageClear` trong `BattleScene` (giữ nguyên logic cộng thưởng & sửa lỗi 3 sao từ `P18`).
2. `Unity Console = 0 errors`.
3. Chụp 2 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui08_select_character.png` (`PopupSelectCharacter` thấy rõ `bgr-select-char`, Spine Hero, 3 thanh `Bomb/Power/Speed`, nút `Boy/Girl` & ô nhập tên).
   - `ui08_endgame_win.png` (`PopupEndGame` khi thắng thấy rõ `bgr_content_16`, Spine `win`, 3 sao sáng `Star_1..3`, 4 ô `Exp/Gold/Trophy`, nút `loginscene/btn_1`).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_08_report.md` và cập nhật `UI_08` → `DONE` trên `00_BOARD.md`.
