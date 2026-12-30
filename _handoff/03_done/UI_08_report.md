# Báo cáo hoàn thành UI_08 (Màn 8: Chọn Nhân Vật, Phòng Chờ & Kết Quả Trận Đấu)

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **2 Ảnh xác nhận:**
  1. [ui08_select_character.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui08_select_character.png)
  2. [ui08_endgame_win.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui08_endgame_win.png)

## 1. Hạng mục đã triển khai
- Copy sạch PNG: 33 avatar `ico_avatar_*.png` (`Assets/BoomBaAssets/UI_Original/useravatar/`) và 68 huy hiệu bậc rank `rank_*.png` (`Assets/BoomBaAssets/UI_Original/rank/`).
- **`PopupSelectCharacter` (`820×580` trong `LoginScene.unity`):**
  - Cột trái `Detail` (`selectcharacter/bgr-select-char.png`) + **Spine Hero `SkeletonGraphic`** sống động đổi qua lại giữa `Sún Ngơ (Baby)` (`Player1`) & `Mốc Xoăn (Sanji)` (`Player21`) + hộp chỉ số `Idx` (`bgr_content_2`) với 3 thanh `Bomb / Power / Speed` (`progress_bar{,1,2,3}`) + chú thích `active2 / active1`.
  - Cột phải: 2 nút tròn `girl.png` / `boy.png`, ô nhập tên `bgr_content_20.png`, nút `Hoàn tất` (`btn_type1_1.png`).
- **`PopupEndGame` (`933×540` trong `BattleScene.unity`):**
  - Khung `bgr_content_16.png`, banner `title_Win.png` / `title_Lose.png` + Spine VFX `win / lose / draw`, **3 Sao vàng 3D `Star_1..3`** (`scale=0.82/1.0/0.82`), **4 ô thưởng `Exp / Gold / Trophy / Gem`** (`bgr_label.png`), 2 thẻ đội `Panel_User` (`bgr_content_20.png` + `ico_avatar_0.png` + `avatar_border.png` + `rank_2.png` + `Add_btn_2` + `report`), `PanelLoseAction` gợi ý khi thua, nút `Chơi lại` (`btn_type1_1`) & `Xác nhận` (`loginscene/btn_1`).
- Editor Tool: [UI08SelectCharRoomEndgameBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI08SelectCharRoomEndgameBuilder.cs) (`BoomBa/UI_08/Build SelectChar, RoomSlot & EndGame`).

## 2. Kiểm thử Play Mode
- Test mở `PopupSelectCharacter` trong `LoginScene` (Spine sống động + 3 thanh chỉ số + 2 nút chọn nhân vật) và Win 3 sao trong `BattleScene` (`Stars = 3`, 4 ô thưởng + 2 thẻ đội + nút `Xác nhận`), **`Unity Console = 0 errors`**.
