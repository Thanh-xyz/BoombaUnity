# P17 — Đánh Bóng Đồ Hoạ Cuối Cùng (`LobbyScene` Layout Sạch, `LoadingScreen`, `EndGame` & `BattleHUD`)

> **Nguồn kiểm chứng:** Rà soát trực tiếp toàn bộ 8 ảnh chụp `Assets/Screenshots/p09_*` → `p16_*` sau khi hoàn tất `P02`–`P16`!
> **Mục tiêu:** Sửa dứt điểm 5 lỗi hiển thị & bố cục cuối cùng để toàn bộ game đạt chuẩn thương mại, sạch đẹp 100%, `Unity Console = 0 errors`.

---

## 1. 5 Lỗi Cụ Thể Bắt Được Từ Ảnh Chụp `p09`–`p16`

### Lỗi 1 — `SceneLoadingOverlay` (`p12_zombie_skins.png`): hiện raw JSON & thiếu ảnh nền `loading.png`
- **Hiện trạng:** Màn hình chuyển cảnh hiện nguyên chuỗi JSON `{"id":8,"desc":"Cửa hàng thanh lý..."}` và nền xanh đậm trơn.
- **Cách sửa (`Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs`):**
  - Parse đúng trường `"desc"` từ `Assets/BoomBaAssets/Database/tip.txt` (dùng `JsonUtility` với wrapper hoặc regex `"desc"\s*:\s*"([^"]+)"`), **chỉ hiển thị nội dung tiếng Việt** (VD: `"Mẹo: Cửa hàng thanh lý là nơi hệ thống mua lại đồ của bạn"`).
  - Gắn `Assets/BoomBaAssets/UI_Original/loading/loading.png` (hoặc `UI_Original/scene/background.png` full-screen `preserveAspect = false`) làm nền cho `SceneLoadingOverlay`.

### Lỗi 2 — `EndGamePanel` (`p10_themes_joystick.png`): 3 ngôi sao bị thành ô vuông vàng & 2 nút chồng lên nhau
- **Hiện trạng:** 3 sao đang là 3 hình vuông vàng trơn, và nút **`VỀ SẢNH`** đè lên nửa dưới nút **`CHƠI LẠI`**.
- **Cách sửa (`BattleScene.unity` / `BattleHUD.cs`):**
  - Gán sprite thật **`Assets/BoomBaAssets/UI_Original/roomscene/star_1.png`** (sao sáng) và **`star_0.png`** (sao tối) cho 3 `Image` sao (`preserveAspect = true`).
  - Đặt 2 nút **ngang hàng cạnh nhau** ở dưới cùng `EndGamePanel`:
    - `RestartButton` (`CHƠI LẠI`): `anchoredPosition = (-125, -130)`, `sizeDelta = (210, 56)`
    - `EndLobbyButton` (`VỀ SẢNH`): `anchoredPosition = (125, -130)`, `sizeDelta = (210, 56)`

### Lỗi 3 — `LobbyScene` (`p11`–`p16`): quá nhiều nút tràn cột 3 bị popup đè lên & chữ đầu chạm mũi tên vàng
- **Hiện trạng:** 12+ nút tính năng từ `P09`–`P16` bị tràn sang cột giữa, nằm ngay dưới `SlotPanel`/`WorldBossPanel`/`SkinPanel`, và chữ `"Boomer | Lv.1"` chạm nhẹ nút mũi tên vàng `BackToLogin`.
- **Cách sửa (`LobbyScene.unity` / `Editor/P17FinalPolishBuilder.cs`):**
  - **TopInfoBar:** dịch `PlayerNameText` sang phải `+45px` (`anchoredPosition.x = -335`) để không bao giờ chạm nút `BackToLogin`.
  - **Cột trái sát mép (`x = -548`, kích thước gọn `150×36`, cách nhau `44px`):** `QUÀ 7 NGÀY`, `NHIỆM VỤ`, `HỘP THƯ`, `QUYỀN LỢI VIP`, `CÀI ĐẶT`, và hàng nhỏ `Nhạc` / `SFX`.
  - **Thanh Dock ngang dưới đáy (`y = -322`, kích thước gọn `120×38`, chia đều 9 nút từ `x = -496` đến `+496`):** `RƯƠNG`, `VÒNG QUAY`, `SLOT`, `CỬA HÀNG`, `CHẾ TẠO`, `PHỤ KIỆN`, `PET ĂN`, `THỜI TRANG`, `BOSS TG`.
  - **Giữa-Trái (`Hero: x = -2.8`, `Pet: x = -4.2`, `Bomb: x = -1.6`):** bệ `bgr_char.png` đứng thoáng hoàn toàn, KHÔNG một nút nào đè lên!
  - **Cột phải (`x = +340`):** 5 nút chính (`TRANG BỊ`, `NÂNG CẤP`, `CHỌN MAP`, `CHIẾN DỊCH PvE`, `VÀO TRẬN!`) — toàn bộ tự ẩn sạch qua `SetMainMenuVisible(false)` khi mở bất kỳ popup nào (`anchoredPosition = (210, -10)`, `sizeDelta = (740, 480)` để không che thanh Dock dưới đáy!).

### Lỗi 4 — `BattleHUD` (`p09_team2v2_spin.png` & `hotfix02_battle.png`): nút `SPACE` dính ô vuông đen & `X/Z` lấn mép map
- **Cách sửa (`BattleScene.unity` / `BattleHUD.cs`):**
  - Nút `BombButton` (`SPACE`): dùng icon bom nền trong suốt **`Assets/BoomBaAssets/UI_Original/common/icon/bom.png`** (hoặc bọc trong `Mask` tròn) để loại bỏ hoàn toàn hình vuông đen thò ra khỏi vòng tròn!
  - Dịch 2 nút **`X`** và **`Z`** sang phải **`+95px`** sát vào góc phải bên cạnh nút `SPACE` để toàn bộ khung map `13×13` thoáng 100% không bị nút che mép.
  - Tăng nhẹ kích thước vòng chân xanh lá của Player trong `OverheadUnitUI.cs` (`scale = 0.85f`, `sortingOrder = -1` trên layer `Characters`) cho nổi rõ như game gốc YouTube.

### Lỗi 5 — `PlayerEconomy.cs` (`p14_gadget_petfood_vip.png`): EXP `199/149` chưa tự lên cấp
- **Cách sửa (`Assets/_Project/Scripts/Core/PlayerEconomy.cs`):** Đảm bảo trong `AddUserExp(int amount)` và khi khởi tạo `Load()` luôn chạy vòng `while (UserExp >= GetUserExpRequired(UserLevel))` để trừ EXP dư và tăng `UserLevel++` tự động.

---

## 2. Checklist Kiểm thử Play Mode & Ảnh Chụp Bắt Buộc
- [ ] Tạo & chạy menu **`BoomBa/P17/Apply Final Visual & Layout Polish`**.
- [ ] `Unity Console = 0 errors`.
- [ ] Chụp **`Assets/Screenshots/p17_lobby_clean.png`**: Sảnh chính gọn gàng, 0 nút đè nhau, 0 chữ chạm mũi tên, nhân vật preview đứng giữa-trái rõ nét, mở popup không bị nút nào thò phía sau.
- [ ] Chụp **`Assets/Screenshots/p17_battle_endgame.png`**: `BattleScene` nút `SPACE` tròn hoàn toàn (không ô vuông đen), `X/Z` không đè mép map, `EndGamePanel` hiện 3 ngôi sao thật (`star_1.png`) và 2 nút `CHƠI LẠI` / `VỀ SẢNH` nằm ngang không chồng nhau.
- [ ] Chụp **`Assets/Screenshots/p17_loading_fixed.png`**: `SceneLoadingOverlay` hiện ảnh nền `loading.png` + câu mẹo tiếng Việt sạch (KHÔNG còn raw JSON `{"id":...}`).
- [ ] Ghi báo cáo vào `_handoff/03_done/P17_report.md` và cập nhật `P17 = DONE` trong `_handoff/00_BOARD.md`.
