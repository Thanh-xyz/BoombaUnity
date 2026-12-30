# Spec Kỹ Thuật P16 — Boss Thế Giới, Hộp Thư (`Mail`) & Cài Đặt (`Setting`)

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Boss Thế Giới (`PopupWorldBossController.cs` & `GiftWorldBossController.cs`)
- Trạng thái mở/đóng: `opened = (data.status == 1)` (`PopupWorldBossController.cs:37-46`).
- Đếm ngược `"hh/mm/ss"` trong `Update()` (`PopupWorldBossController.cs:63-86`).
- Bảng xếp hạng sát thương: `rank = i + 1`, `level`, `name`, `totalAtk` (`PopupWorldBossController.cs:48-58`).
- **Bug gốc cần tránh:** `PopupWorldBossController.cs:88-89` đọc nhầm `actionGoldHunting.timesAttack` thay vì `actionBoss.timesAttack`.
- **Lịch mở cố định, công thức sát thương & bảng thưởng chi tiết:** **`UNKNOWN`** (server-side).

---

## 2. Hộp Thư (`MailController.cs` & `ItemMailController.cs`)
- Bộ đếm chưa đọc `countUnReadMail` & chấm đỏ notify ID `4` (`MailController.cs:135-145, 187-190`).
- Cắt tiêu đề: nếu `title.Length > 11` → lấy 8 ký tự đầu + `"..."` (`ItemMailController.cs:28-39`).
- Đọc thư không có quà đánh dấu `received = 1` ngay (`MailController.cs:43-49`); nhận quà ẩn `receiveBtn` và gọi `ReceivedMsgBonus` (`:59-72, 95-103`).
- **Bug gốc cần tránh:** `SortMailByTime` (`MailController.cs:208-225`) không cập nhật biến tạm sau khi swap → bản `BoomBa` dùng `List.Sort`.
- **Nút xóa thư:** **`UNKNOWN` / không tồn tại** trong `MailController.cs`.

---

## 3. Cài Đặt (`PopupSetting.cs` & `UserSettingModel.cs`)
- Nhạc nền: `GGSoundManager.onOffMusic()` (`"Music"`, `PopupSetting.cs:46-54, 167-171`).
- Hiệu ứng âm thanh: `GGSoundManager.onOffSFX()` (`"SFX"`, `PopupSetting.cs:45, 55-62, 161-165`).
- Chế độ điều khiển (`PlayerPrefs` key `"JoyStick3"`, mặc định `1`, `UserSettingModel.cs:5-11, 20-30`, `PopupSetting.cs:63-92, 131-151`):
  - `0 = CONTROL_DPAD` | `1 = CONTROL_JOYSTICK_MOVE` | `2 = CONTROL_JOYSTICK_FIX_NEW` | `3 = CONTROL_JOYSTICK_FIX_OLD`.
- Hiển thị tên trong trận (`PlayerPrefs` key `"DisplayName"`, mặc định `1`, `UserSettingModel.cs:22, 28`, `PopupSetting.cs:91-98, 173-190`): bật/tắt tên trên đầu nhân vật (`OverheadUnitUI`).
- **Giftcode & Đăng xuất:** **`UNKNOWN` / không có** trong `PopupSetting.cs` (dù có sprite `btn_gift_code.png`, `btn_logout.png` trong `UI_Original/setting/`).
