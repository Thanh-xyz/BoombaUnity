# UI_01 (MÀN 1: SẢNH CHÍNH) — Dựng `LobbyScene.unity` Chuẩn Từng Pixel Theo `/home/thanh/Downloads/Hinh_1.png`

> **Ảnh mẫu đối chiếu bắt buộc:** `/home/thanh/Downloads/Hinh_1.png`
> **Phạm vi:** **CHỈ làm duy nhất Màn 1 (`LobbyScene.unity`)**, giữ nguyên toàn bộ chức năng/popup đã làm từ `P06`–`P18` (chỉ thay bố cục & đồ hoạ màn Sảnh chính cho giống 100% `Hinh_1.png`).

---

## 1. Asset Gốc Đã Kiểm Chứng 100% (KHÔNG copy `.meta`/`.asset`/`.mat`, đổi `.atlas.atlas` → `.atlas.txt`)

### A. 5 Thẻ Chế Độ Chơi Giữa Màn Hình (`spine/ui/`) → `Assets/BoomBaAssets/Spine/ui/`
Từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/ui/`:
1. `thamhiem/skeleton.{json,atlas.atlas,png}` (anim: `Idle`) — **THÁM HIỂM** *(đã có từ P18)*
2. `trangbi/skeleton.{json,atlas.atlas,png}` (anim: `animation`) — **TRANG BỊ** *(đã có từ P18)*
3. `hoatdong/skeleton.{json,atlas.atlas,png}` (anim: `Idle`) — **HOẠT ĐỘNG** *(đổi `"spine":"3.4.02"` và `"deform"` → `"ffd"` trong JSON khi copy)*
4. `dautruong/skeleton.{json,atlas.atlas,png}` (anim: `Idle`) — **ĐẤU TRƯỜNG** *(đổi `"spine":"3.4.02"` và `"deform"` → `"ffd"` trong JSON khi copy)*
5. `luyentap/skeleton.{json,atlas.atlas,png}` (anim: `Idle`) — **LUYỆN TẬP** *(đổi `"spine":"3.4.02"` và `"deform"` → `"ffd"` trong JSON khi copy)*

*(Mọi `SkeletonAnimation`/`SkeletonGraphic` bắt buộc `pmaVertexColors = false`, shader `Universal Render Pipeline/2D/Sprite-Unlit-Default`, không hồng shader.)*

### B. 25 Icon & Thanh Hồ Sơ Gốc (`Texture2D/`) → copy bổ sung vào `Assets/BoomBaAssets/UI_Original/lobby_icons/`
Từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Texture2D/`:
- **Top Bar:** `Avatar.png`, `bgr_ava.png`, `PlayerBGR.png`, `PlayerLevel.png`, `level_bgr.png`, `process_level.png`, `Add_Btn.png`
- **Cột Trái (4 icon):** `icon_vip_home.png`, `daily_mission.png`, `event.png`, `online_mission.png`
- **Cột Phải (4 icon):** `rank.png`, `shop.png`, `clan.png`, `mission.png`
- **Thanh Đáy:** `chat.png`, `chest.png`, `lucky_spin.png`, `inventory.png`, `upgrade_bomb.png`, `menu_btn.png`
- **Menu phụ (mở từ `menu_btn.png`):** `mail.png`, `setting.png`, `slotmachine.png`, `icon_graft.png`
- **Icons tiền tệ có sẵn (`Assets/BoomBaAssets/UI_Original/common/icon/`):** `energy.png`, `gold.png`, `gem.png`, `trophy.png`.

---

## 2. Bố Cục `LobbyScene.unity` Chuẩn 1280×720 Theo `Hinh_1.png`

> **QUAN TRỌNG:** Ở màn Sảnh chính (`Hinh_1.png`), **KHÔNG đặt bục đứng nhân vật `bgr_char` hay preview Hero/Pet/Bomb ở giữa màn hình Sảnh** (preview Hero/Pet/Bomb chỉ hiện bên trái khi mở `EquipPanel` / `UpgradePanel`!). Nền toàn màn hình là `UI_Original/scene/background.png` (nền caro xanh đậm, KHÔNG phủ thanh đen lên Top Bar).

### (1) Top Bar (`y = +302`, trong suốt không thanh đen che nền)
- **Góc trên trái:**
  - `AvatarFrame` (`Avatar.png`, `96×96`, `x = -580, y = +304`) chứa chân dung `portraitSprite` của Hero đang chọn (`ico_chac_*`, `preserveAspect = true`) + huy hiệu hạng nhỏ ở góc dưới phải.
  - `PlayerInfoBar` (`PlayerBGR.png`, `310×62`, `x = -378, y = +306`):
    - Dòng trên: Tên người chơi (`22pt` trắng đậm viền đen, căn trái).
    - Dòng dưới: `Lv.X` + thanh EXP vàng (`level_bgr.png` + `process_level.png`) + `exp/maxExp`.
  - `TrophyRibbon` (`x = -192, y = +306`): icon `trophy.png` + số cúp trắng đậm (bấm mở Bảng Xếp Hạng).
- **3 Thanh Tài Nguyên ngang đều nhau (nền pill xanh dương đậm bán trong suốt `180×42`, icon bên trái, số trắng đậm `22pt` ở giữa, nút `Add_Btn.png` `40×40` bên phải):**
  - **Thể lực (`x = -25, y = +312`):** `energy.png` + `30/30` + `Add_Btn.png`
  - **Vàng (`x = +215, y = +312`):** `gold.png` + `PlayerEconomy.Gold` + `Add_Btn.png`
  - **Kim cương (`x = +455, y = +312`):** `gem.png` + `PlayerEconomy.Gem` + `Add_Btn.png`

### (2) Khu Trung Tâm — 5 Thẻ Chế Độ Chơi (3 Cột Bo Góc Viền Trắng 2px Y Hệt `Hinh_1.png`)
Dùng `RectMask2D` / bo góc + khung viền trắng mảnh `2px` bọc bên ngoài từng thẻ, chữ tiêu đề trắng đậm viền đen dày (`28–32pt`, viết HOA):
- **Cột 1 (Trái, cao full 2 hàng — `x = -332, y = +22, w = 290, h = 420`):**
  - **`THÁM HIỂM`** — Spine `spine/ui/thamhiem` (`Idle`), chữ góc trên trái `"THÁM HIỂM"`. Bấm → mở **`CampaignPanel`** (Chiến dịch PvE 15 ải + 5 Boss).
- **Cột 2 (Giữa, 2 thẻ dọc — `x = -12`):**
  - **Trên (`y = +142, w = 310, h = 180`):** **`TRANG BỊ`** — Spine `spine/ui/trangbi` (`animation`), chữ góc trên trái `"TRANG BỊ"`. Bấm → mở **`EquipPanel`** (lúc này mới hiện cụm preview Hero/Pet/Bomb bên trái!).
  - **Dưới (`y = -72, w = 310, h = 225`):** **`HOẠT ĐỘNG`** — Spine `spine/ui/hoatdong` (`Idle`), chữ góc dưới trái `"HOẠT ĐỘNG"`. Bấm → mở **`WorldBossPanel`** (Boss Thế Giới).
- **Cột 3 (Phải, 2 thẻ dọc — `x = +318`):**
  - **Trên (`y = +116, w = 310, h = 232`):** **`ĐẤU TRƯỜNG`** — Spine `spine/ui/dautruong` (`Idle`), chữ góc trên trái `"ĐẤU TRƯỜNG"` + phụ đề đỏ cam `"PvP • 2v2 • Zombie"`. Bấm → mở **`MapSelectPanel`** để chọn Map & Chế độ vào trận!
  - **Dưới (`y = -102, w = 310, h = 172`):** **`LUYỆN TẬP`** — Spine `spine/ui/luyentap` (`Idle`), chữ góc trên trái `"LUYỆN TẬP"`. Bấm → vào thẳng `BattleScene` chế độ luyện tập (`PvP Bot`, `Map #1`).

### (3) Cột Icon Bên Trái (`x = -575`, 4 icon `68×68` trong suốt + nhãn trắng viền đen dưới icon)
1. `y = +185`: `icon_vip_home.png` — **`VIP`** (mở `VipBenefitPanel`)
2. `y = +78`: `daily_mission.png` — **`Điểm danh`** (mở `DailyRewardPanel`, chấm đỏ `!`)
3. `y = -32`: `event.png` — **`Sự kiện`** (mở `SlotMachinePanel`, chấm đỏ `!`)
4. `y = -145`: `online_mission.png` — **`Online\nNhận quà`** (nhận quà Gold/Gem theo timer xanh lá)

### (4) Cột Icon Bên Phải (`x = +575`, 4 icon `68×68` trong suốt + nhãn trắng viền đen dưới icon)
1. `y = +185`: `rank.png` — **`Bảng\nxếp hạng`** (mở `WorldBossPanel` / Rank)
2. `y = +78`: `shop.png` — **`Cửa hàng`** (mở `ShopAndSellPanel`)
3. `y = -32`: `clan.png` — **`Hộp thư`** (hoặc dùng `mail.png` mở `MailPanel`, chấm đỏ!)
4. `y = -145`: `mission.png` — **`Nhiệm vụ`** (mở `MissionPanel`, chấm đỏ!)

### (5) Thanh Dưới Đáy (`y = -285`, 2 khung bo tròn tối viền sáng mảnh `1px` y hệt `Hinh_1.png`)
- **Khung Trái (`x = -335, w = 550, h = 92`):**
  - Icon `chat.png` (`60×56`) + chữ `CHAT` bên trái + 2 dòng tin nhắn màu xanh/đỏ mẫu (`(TG) BoomerVN: Chào mừng tới Boom Bá Online!`, `(HT) Hệ thống: Nhập giftcode BOOMBA2026 trong Cài Đặt!`).
- **Khung Phải (`x = +290, w = 640, h = 92`):**
  - 4 icon gốc (`64×60`) + nhãn trắng viền đen:
    1. `chest.png` — **`Rương báu`** (mở `LuckyBoxPanel`)
    2. `lucky_spin.png` — **`Quay may mắn`** (mở `LuckySpinPanel`)
    3. `inventory.png` — **`Túi đồ`** (mở `GadgetPanel` / `SkinSymbolStonePanel` / `PetFoodPanel`)
    4. `upgrade_bomb.png` — **`Nâng cấp`** (mở `UpgradePanel` / `CraftPanel`)
  - Góc phải cùng (`x = +565, y = -285`): nút tròn lớn **`menu_btn.png`** (`96×96`, có chấm đỏ `!`) → bấm để mở/đóng **Menu Mở Rộng** gồm các nút phụ (`Cài Đặt`, `Chế Tạo`, `Thời Trang`, `Pet Ăn`, `Đăng Xuất`).

---

## 3. Kiểm chứng Bắt Buộc (So Khớp Trực Tiếp Với `/home/thanh/Downloads/Hinh_1.png`)
- [ ] Tạo & chạy menu **`BoomBa/UI_01/Build Lobby Exact Hinh_1`**.
- [ ] `Unity Console = 0 errors`.
- [ ] Chụp **`Assets/Screenshots/ui01_lobby_hinh1.png`**: so trực tiếp với `Hinh_1.png`:
  - Top Bar: Avatar + `PlayerBGR` + EXP vàng + Cúp tím + 3 thanh tài nguyên có nút `+` xanh lá (KHÔNG nền đen).
  - Center: đủ **5 thẻ lớn** (`THÁM HIỂM`, `TRANG BỊ`, `HOẠT ĐỘNG`, `ĐẤU TRƯỜNG`, `LUYỆN TẬP`) hiển thị đúng artwork Spine gốc sắc nét, viền trắng bo góc, KHÔNG bị che bởi bục nhân vật.
  - Trái (4 icon), Phải (4 icon), Đáy (khung CHAT trái + 4 icon Rương/Quay/Túi/Nâng cấp + nút tròn xanh `menu_btn` góc phải dưới).
- [ ] Test bấm lần lượt từng thẻ/icon mở đúng popup tương ứng và đóng mượt.
- [ ] Ghi báo cáo vào `_handoff/03_done/UI_01_report.md` và đánh dấu `UI_01 = DONE` trong `_handoff/00_BOARD.md`.
