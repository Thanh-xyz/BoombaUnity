# P18 — Thay Thế Toàn Bộ Đồ Hoạ UI Bằng Asset Gốc Thực Sự Của Boom Bá Online (`Texture2D`, `spine/ui`, `map_boss`, `Boom01-Idle_0`)

> **Lý do tạo gói này:** Dù `P17` đã dọn gọn bố cục, Sảnh (`p17_lobby_clean.png`) vẫn dùng toàn **nút chữ hình chữ nhật phẳng** (`RƯƠNG`, `VÒNG QUAY`, `SLOT`, `CỬA HÀNG`, `TRANG BỊ`, `VÀO TRẬN`) và `BattleHUD` (`p17_battle_endgame.png`) vẫn có **2 khung HP xám/xanh to đùng góc trên** + **nút SPACE màu xanh phẳng** + **Win hiện 0 sao**.
> Gói **`P18`** đưa đúng **25 icon hoạt hình gốc từ `MetaBomb_Exported/.../Texture2D/`**, **7 đảo 3D từ `map_boss.png`**, **4 tòa nhà Spine gốc (`spine/ui/`)**, và **nút bom 3D bóng `Boom01-Idle_0.png`** vào game để giao diện giống bản gốc YouTube!

---

## 1. Đường dẫn Asset Gốc Đã Kiểm Chứng 100% (Copy sạch PNG / Spine, KHÔNG copy `.meta`/`.asset`/`.mat`)

### A. 21 Sprite Icon & Thanh Hồ Sơ Sảnh Gốc → copy vào `Assets/BoomBaAssets/UI_Original/lobby_icons/`
Từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Texture2D/`:
- **Thanh Hồ Sơ Góc Trên Trái gốc:** `PlayerBGR.png` (`331×58`), `PlayerLevel.png` (`237×30`), `Avatar.png` (`98×98`), `bgr_ava.png` (`82×83`), `level_bgr.png` (`213×14`), `process_level.png` (`213×14`), `Add_Btn.png` (`59×59`)
- **14 Nút Icon Hoạt Hình Gốc (`96×87`):**
  - `chest.png` (Rương May Mắn)
  - `lucky_spin.png` (Vòng Quay)
  - `slotmachine.png` (Slot 3 Cuộn)
  - `shop.png` (Cửa Hàng)
  - `icon_graft.png` (Chế Tạo)
  - `upgrade_bomb.png` (Nâng Cấp Bom)
  - `mission.png` (Nhiệm Vụ)
  - `daily_mission.png` (Quà 7 Ngày)
  - `mail.png` (Hộp Thư)
  - `setting.png` (Cài Đặt)
  - `icon_vip_home.png` (VIP)
  - `rank.png` (Xếp Hạng)
  - `inventory.png` (Phụ Kiện / Túi)
  - `event.png` (Boss Thế Giới / Sự Kiện)

### B. 4 Tòa Nhà Spine Sảnh Gốc (đổi `"spine":"3.4.02"` trong JSON — đã kiểm chứng `transform=False, path=False, deform=False`!)
Từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/ui/` → copy vào `Assets/BoomBaAssets/Spine/ui/` (đổi `.atlas.atlas` → `.atlas.txt`):
- `trangbi/skeleton.{json,atlas.atlas,png}` (anim: `animation`) — Nút **TRANG BỊ**
- `thamhiem/skeleton.{json,atlas.atlas,png}` (anim: `Idle`) — Nút **THÁM HIỂM (Chiến dịch PvE)**
- `tranhcup/Cup.{json,atlas.atlas,png}` (anim: `Idle`) — Nút **TRANH CÚP (Vào Trận PvP/2v2/Zombie)**
- `loading/Boom01.{json,atlas.atlas,png}` (anim: `Idle`) — Quả bom nhún nhảy trên màn **Loading**!

### C. Asset Đã Có Sẵn Trong `BoomBa/Assets/BoomBaAssets/UI_Original/` (dùng ngay, không cần copy lại)
- **Nút Đặt Bom 3D Bóng Giống YouTube (`map_001.jpg`):** `Assets/BoomBaAssets/UI_Original/loading/bomb/Boom01-Idle_0.png` (và `homescene/boom_seaching.png`)
- **7 Đảo 3D Chiến Dịch / Chọn Map:** `Assets/BoomBaAssets/UI_Original/roomscene/map_boss.png` (`1352×756` — 7 hòn đảo có chữ tiếng Việt: *Khu Rừng*, *Băng Tuyết*, *Nham Thạch*, *Bánh Kẹo*, *Sa Mạc*, *Thuyền Chiến*, *Đại Dương*)
- **Ngôi Sao 3D & Banner EndGame gốc:** `Assets/BoomBaAssets/UI_Original/gamescene/popupendgame/{star,star_off,title_Win,title_Lose}.png`
- **Khung Đồng Hồ & Icon Tiền Tệ:** `Assets/BoomBaAssets/UI_Original/common/icon/{gold,gem,trophy,icon_star}.png`

---

## 2. Kế Hoạch Nâng Cấp Đồ Hoạ Chuẩn Game Gốc

### A. `LobbyScene.unity` — Biến Sảnh Thành Sảnh Boom Bá Online Thật
1. **Thay toàn bộ nút chữ phẳng ở Dock trái & Dock đáy bằng 14 Icon hoạt hình gốc (`96×87`, `preserveAspect = true`):**
   - Mỗi nút chỉ gồm **Icon `64×64` trong suốt** + **chữ nhãn nhỏ 13pt màu trắng viền đen** ngay phía dưới (bỏ sạch nền nút chữ nhật xám/xanh cũ!).
   - Gắn `Gold` icon (`common/icon/gold.png`) & `Gem` icon (`common/icon/gem.png`) + cụm `PlayerBGR.png` / `Avatar.png` / `level_bgr.png` / `process_level.png` lên góc trên trái giống hệt `GameSelectScene` gốc!
2. **Thay các nút chữ nhật to bên phải bằng 3 biểu tượng lớn có ảnh gốc / Spine `spine/ui/`:**
   - **TRANH CÚP (Vào Trận)** dùng Spine `tranhcup` (hoặc nút nổi bật kèm cúp vàng).
   - **THÁM HIỂM (Chiến Dịch PvE)** dùng Spine `thamhiem`.
   - **TRANG BỊ** dùng Spine `trangbi`.
   - Toàn bộ tự ẩn khi mở bất kỳ popup nào (`SetMainMenuVisible(false)`).
3. **Cắt 7 hòn đảo 3D từ `roomscene/map_boss.png`** (dùng Multiple Sprite rects từ `MetaBomb_Exported/.../roomscene/map_boss_0..6.asset` hoặc chia lưới 4×2 sạch) hiển thị trực tiếp trong `MapSelectPanel` & `CampaignPanel`!

### B. `BattleScene.unity` — Chuẩn Giao Diện Trận Đấu YouTube (`map_001.jpg`, `map_005.jpg`)
1. **Gỡ bỏ 2 khung HP xám/xanh to đùng góc trên trái & phải** (vì máu đã hiển thị trực tiếp trên đầu mỗi nhân vật qua `OverheadUnitUI` giống game gốc YouTube!):
   - Góc trên trái chỉ giữ **Đồng hồ đếm ngược gọn (`02:58`)** + dòng chỉ số mini `Bom / Lửa / Tốc`.
   - Góc trên phải chỉ giữ **Chat + Pause** gọn đẹp như `map_001.jpg`.
2. **Sửa nút `SPACE` (Đặt Bom) góc dưới phải:**
   - Thay `common/icon/bom.png` màu xanh phẳng bằng **`Assets/BoomBaAssets/UI_Original/loading/bomb/Boom01-Idle_0.png`** (`preserveAspect = true`, nằm giữa vòng tròn trắng/xám mờ `circle.png`) — khớp 100% nút bom 3D bóng trên YouTube!
3. **Sửa lỗi `EndGamePanel` hiện `0 SAO` khi Chiến Thắng & thay bằng Sao 3D gốc:**
   - Kiểm tra `GameManager.cs`: khi `result == MatchState.Win`, `StarCount` **BẮT BUỘC `>= 1`** (`TimeRemaining >= 120` → 3 sao, `>= 60` → 2 sao, `< 60` → 1 sao) và truyền đúng `StarCount` trước khi invoke `OnMatchEnded`!
   - Dùng **`gamescene/popupendgame/star.png`** (sao vàng 3D) & **`star_off.png`** (sao bạc 3D) + `title_Win.png` / `title_Lose.png`.

### C. `SceneLoadingOverlay.cs` — Thêm Quả Bom Hoạt Hình Đang Chạy
- Hiển thị thêm sprite hoạt hình **quả bom `Boom01-Idle_0..7.png`** (chuyển frame 10 FPS ngay trên thanh tiến độ xanh) + dòng `Mẹo: ...` tiếng Việt sắc nét.

---

## 3. Checklist Kiểm thử Play Mode & Ảnh Chụp Bắt Buộc
- [ ] Tạo & chạy menu **`BoomBa/P18/Apply Authentic Original Art Overhaul`**.
- [ ] `Unity Console = 0 errors` (không có lỗi Spine version hay thiếu sprite).
- [ ] Chụp **`Assets/Screenshots/p18_lobby_original.png`**: Sảnh hiển thị đủ **icon hoạt hình gốc (`chest`, `lucky_spin`, `slotmachine`, `shop`, `mission`, `mail`, `setting`, `vip`, ...)**, cụm `PlayerBGR` + `Gold`/`Gem` icon góc trên, không còn các hàng nút chữ xám/xanh phẳng.
- [ ] Chụp **`Assets/Screenshots/p18_battle_original.png`**: Trận đấu thoáng sạch 2 góc trên giống `map_001.jpg` (chỉ có đồng hồ góc trái & Chat/Pause góc phải), nút **`SPACE`** là quả bom 3D bóng `Boom01-Idle_0.png` giống YouTube.
- [ ] Chụp **`Assets/Screenshots/p18_endgame_stars.png`**: Màn Chiến Thắng hiển thị đúng **`3 SAO` vàng 3D (`star.png`)** (KHÔNG còn lỗi `0 SAO`!).
- [ ] Ghi báo cáo vào `_handoff/03_done/P18_report.md` và cập nhật `P18 = DONE` trong `_handoff/00_BOARD.md`.
