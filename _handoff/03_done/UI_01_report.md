# Báo cáo hoàn thành UI_01 (Màn 1: Sảnh Chính) — Dựng `LobbyScene.unity` Chuẩn Theo `Hinh_1.png`

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **Ảnh đối chiếu mẫu:** `/home/thanh/Downloads/Hinh_1.png`
- **Ảnh chụp xác nhận:** [ui01_lobby_hinh1.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui01_lobby_hinh1.png)

## 1. Asset gốc đã copy & import (KHÔNG copy `.meta`/`.asset`/`.mat`)
- **5 Thẻ Chế Độ Chơi Spine UI (`Assets/BoomBaAssets/Spine/ui/`):**
  - `thamhiem/skeleton` (`Idle`), `trangbi/skeleton` (`animation`), `hoatdong/skeleton` (`Idle`), `dautruong/skeleton` (`Idle`), `luyentap/skeleton` (`Idle`) — đã patch `"spine":"3.4.02"` và `"deform"` → `"ffd"`, import URP 2D Sprite-Unlit-Default, 0 lỗi hồng shader.
- **25 Icon & Thanh Hồ Sơ gốc (`Assets/BoomBaAssets/UI_Original/lobby_icons/` + `common/icon/`):** `Avatar`, `bgr_ava`, `PlayerBGR`, `PlayerLevel`, `level_bgr`, `process_level`, `Add_Btn`, `icon_vip_home`, `daily_mission`, `event`, `online_mission`, `rank`, `shop`, `clan`, `mission`, `chat`, `chest`, `lucky_spin`, `inventory`, `upgrade_bomb`, `menu_btn`, `mail`, `setting`, `slotmachine`, `icon_graft`, cùng `energy`, `gold`, `gem`, `trophy`.

## 2. Chi tiết triển khai (`LobbySceneController.cs` & `UI01LobbyHinh1Builder.cs`)
- **Top Bar trong suốt trên nền caro `scene/background.png`:** Avatar chân dung Hero đang chọn + `PlayerBGR` (`Boomer`, `Lv.X`, thanh EXP vàng `exp/maxExp`) + Cúp tím + 3 thanh tài nguyên Thể lực (`30/30`), Vàng (`PlayerEconomy.Gold`), Kim cương (`PlayerEconomy.Gem`) kèm nút `+` xanh lá.
- **5 Thẻ Spine trung tâm (3 cột bo góc):**
  - Cột 1: **`THÁM HIỂM`** → `CampaignPanel`
  - Cột 2: **`TRANG BỊ`** → `EquipPanel` (chỉ bật cụm preview Hero/Pet/Bomb & bệ `bgr_char` khi mở Equip/Upgrade/Cosmetic; ẩn hoàn toàn ở Sảnh chính đúng `Hinh_1.png`), **`HOẠT ĐỘNG`** → `WorldBossPanel`
  - Cột 3: **`ĐẤU TRƯỜNG`** (`PvP • 2v2 • Zombie`) → `MapSelectPanel`, **`LUYỆN TẬP`** → vào thẳng `BattleScene`
- **Cột trái (4 icon):** `VIP`, `Điểm danh` (`!`), `Sự kiện` (`!`), `Online Nhận quà` (`00:05:00`).
- **Cột phải (4 icon):** `Bảng xếp hạng`, `Cửa hàng`, `Hộp thư`, `Nhiệm vụ`.
- **Thanh đáy:** Khung `CHAT` bên trái (2 dòng tin mẫu màu xanh/đỏ), khung phải gồm 4 icon (`Rương báu`, `Quay may mắn`, `Túi đồ`, `Nâng cấp`) và nút tròn xanh `menu_btn` (`!`) mở/đóng `ExtraMenuDrawer` (`Cài Đặt`, `Chế Tạo`, `Thời Trang`, `Pet Ăn`, `Đăng Xuất`).

## 3. Kiểm thử Play Mode
- Đã chạy menu **`BoomBa/UI_01/Build Lobby Exact Hinh_1`** trong [UI01LobbyHinh1Builder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI01LobbyHinh1Builder.cs).
- Đã test bấm lần lượt các thẻ (`THÁM HIỂM`, `TRANG BỊ`, `HOẠT ĐỘNG`, `ĐẤU TRƯỜNG`, `menu_btn`): mọi popup mở/đóng mượt, `EquipPanel` tự hiện preview Spine và `CloseAllSubPanels()` quay lại đúng màn Sảnh chính `Hinh_1.png`, **`Unity Console = 0 errors`**.
