# HOTFIX_02 (ƯU TIÊN) — Chỉnh Chuẩn Đồ Hoạ & Bố Cục Giống Game Gốc YouTube

> **Cơ sở đối chiếu:** So sánh trực tiếp `Assets/Screenshots/hotfix01_lobby_fixed.png` & `hotfix01_battle_fixed.png` với ảnh chụp gameplay thật từ YouTube (`Assets/BoomBaAssets/Maps_Ref/map_001.jpg`, `map_005.jpg`).
> *(Lưu ý: `HOTFIX_01` đã sửa chuẩn 100% model Spine — `Tí Lùn`, `Mốc Xoăn`, `Trẩu Tre` giờ khớp y hệt game gốc trên YouTube! Gói này vá tiếp 6 lỗi hiển thị/bố cục còn lại.)*

---

## 1. 6 Lỗi Đồ Hoạ / Bố Cục Cần Sửa Ngay

### A. `BattleScene.unity` — `BattleHUD` & Hiển thị trên sân
1. **Lỗi chồng 2 mặt avatar ở góc trên trái (`hotfix01_battle_fixed.png`):**
   - Trong hộp HP góc trên trái đang có **2 ảnh chồng nhau** (ảnh `Sún Ngơ` cũ nằm dưới `PlayerPortrait` `Mốc Xoăn`).
   - **Cách sửa:** Xóa/tắt ảnh tĩnh cũ dưới `PlayerPortrait`, chỉ giữ duy nhất 1 `Image` `playerPortraitImage` (`preserveAspect = true`).
2. **Thiếu thanh máu + tên trên đầu nhân vật & vòng chân xanh lá dưới chân Player (đặc trưng Boom Bá Online trên YouTube):**
   - **Cách sửa:** Tạo component `Assets/_Project/Scripts/UI/OverheadUnitUI.cs` (World-Space Canvas hoặc Sprite bar đơn giản, SortingLayer `"VFX"`, Order `50`) gắn cho Player & Bot (và Quái):
     - Tên nhân vật trắng có viền đen (VD: `BoomerVN`, `Trẩu Tre`).
     - Thanh HP nhỏ ngay trên đầu (**xanh lá** cho Player/Đồng đội, **đỏ** cho Địch).
     - Vòng tròn **xanh lá** dưới chân Player (`Assets/BoomBaAssets/UI_Original/homescene/circle.png` tint xanh lá `#4CFF4CCC` hoặc Spine `Focus_ring` nếu đã có).
3. **Nút bấm góc dưới phải (`Bomb` / `Z` / `X`) bị vuông & lệch tâm bom:**
   - Trong ảnh YouTube (`map_001.jpg`, `map_005.jpg`), 3 nút xếp thành **cung tròn gọn góc dưới phải**:
     - **`Bomb` (Space):** hình tròn to nhất góc dưới phải, icon quả bom nằm **chính giữa** (`preserveAspect = true`, không cắt góc).
     - **`Z` (Hero Skill):** hình tròn (dùng `Mask` tròn hoặc sprite `circle.png`) nằm bên trái nút Bomb, gắn badge chữ **`Z`** nhỏ ở góc phải dưới nút.
     - **`X` (Pet Skill):** hình tròn nằm ngay phía trên nút `Z`, gắn badge chữ **`X`** nhỏ ở góc phải dưới nút.
4. **Khung hình Camera đấu trường thoáng & sát chuẩn YouTube hơn:**
   - Giảm nhẹ `Main Camera` `orthographicSize` từ `6.55` xuống **`6.05`–`6.20`** (đảm bảo vẫn thấy trọn viền 13×13, không cắt hàng trên/dưới) và thu gọn 2 thanh HUD góc trên cho thoáng mặt sân đấu.

### B. `LobbyScene.unity` — Chống xuyên nút & Cắt mép nút `X`
5. **Nút menu Sảnh (`TRANG BỊ`, `CHỌN MAP`, `VÀO TRẬN`, `NÂNG CẤP`) bị lộ xuyên qua nền popup (`hotfix01_lobby_fixed.png`):**
   - **Cách sửa:** Tạo hàm `SetMainMenuVisible(bool visible)` trong `LobbySceneController.cs`: hễ bất kỳ panel bên phải nào (`EquipPanel`, `MapSelectPanel`, `UpgradePanel`, `DailyRewardPanel`, `CampaignPanel`, ...) đang mở thì **ẩn nhóm nút menu phải**, khi đóng hết panel mới hiện lại. Đồng thời tăng alpha nền các popup lên **`0.97f`**.
6. **Nút đóng `X` (`CloseButton`) bị cắt mất một nửa ở mép phải màn hình (`hotfix01_lobby_fixed.png`):**
   - **Cách sửa:** Kéo `CloseButton` trên tất cả panel bên phải vào trong (`anchoredPosition = (330, 228)` thay vì `355+`, hoặc kéo panel sang trái nhẹ `anchoredPosition = (210, -30)`).

---

## 2. Checklist Kiểm chứng & Ảnh Chụp Bắt Buộc
- [ ] `Unity Console = 0 errors`.
- [ ] Chụp **`Assets/Screenshots/hotfix02_lobby.png`**: mở `LobbyScene` + `EquipPanel` → KHÔNG còn nút menu xuyên qua popup, nút **`X`** nằm gọn 100% trong khung hình, nhân vật preview đứng rõ bên trái.
- [ ] Chụp **`Assets/Screenshots/hotfix02_battle.png`**: vào `BattleScene` → avatar góc trên trái **CHỈ 1 mặt duy nhất** (không chồng), Player & Bot có **tên + thanh máu trên đầu**, Player có **vòng tròn xanh lá dưới chân**, 3 nút **`Bomb / Z / X`** tròn gọn góc dưới phải giống `map_001.jpg`.
- [ ] Ghi báo cáo ngắn gọn vào `_handoff/03_done/HOTFIX_02_report.md` và đánh dấu `HOTFIX_02 = DONE` trong `_handoff/00_BOARD.md`.
