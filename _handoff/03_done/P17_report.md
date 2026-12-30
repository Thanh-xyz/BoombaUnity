# Báo cáo hoàn thành P17 — Đánh Bóng Đồ Hoạ Cuối Cùng (`LobbyScene` Layout Sạch, `LoadingScreen`, `EndGame` & `BattleHUD`)

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **3 Ảnh xác nhận:**
  1. [p17_lobby_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/p17_lobby_clean.png)
  2. [p17_battle_endgame.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/p17_battle_endgame.png)
  3. [p17_loading_fixed.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/p17_loading_fixed.png)

## 1. 5 Lỗi đã sửa dứt điểm
1. **`SceneLoadingOverlay.cs`** ([SceneLoadingOverlay.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs)):
   - Parse đúng trường `"desc"` từ `tip.txt` bằng Regex, hiển thị sạch tiếng Việt (`"Mẹo: Hợp thành trang bị hay thú cưng khi đủ mảnh ghép"`), loại bỏ hoàn toàn raw JSON `{"id":...}`.
   - Tự động nạp nền full-screen `Assets/BoomBaAssets/UI_Original/scene/background.png` (`preserveAspect = false`) thay cho nền trống / sprite giọt mưa trong suốt.
2. **`EndGamePanel` (`BattleHUD.cs` & `BattleScene.unity`):**
   - Gắn sprite thật `star_1.png` (sao sáng) và `star_0.png` (sao tối) cho 3 ngôi sao (`preserveAspect = true`), loại bỏ 3 ô vuông vàng.
   - Đưa 2 nút `CHƠI LẠI` (`-125, -110`) và `VỀ SẢNH` (`+125, -110`) về cùng parent/anchor nằm ngang song song trong khung `EndGamePanel`, hết chồng đè.
3. **`LobbyScene` Layout Sạch (`P17FinalPolishBuilder.cs` & `LobbySceneController.cs`):**
   - Dịch `PlayerNameText` sang `x = -335` không chạm mũi tên `BackToLogin`.
   - Gom 5 nút hệ thống (`QUÀ 7 NGÀY`, `NHIỆM VỤ`, `HỘP THƯ`, `QUYỀN LỢI VIP`, `CÀI ĐẶT` + `Nhạc`/`SFX`) gọn vào **Dock trái** (`x = -548`).
   - Gom 9 nút tính năng (`RƯƠNG`, `VÒNG QUAY`, `SLOT`, `CỬA HÀNG`, `CHẾ TẠO`, `PHỤ KIỆN`, `PET ĂN`, `THỜI TRANG`, `BOSS TG`) chia đều vào **Dock ngang dưới đáy** (`y = -322`).
   - Giữ khu vực giữa-trái (`Hero/Pet/Bomb`) thoáng 100%, cột phải 5 nút chính (`TRANG BỊ`, `NÂNG CẤP`, `CHỌN MAP`, `CHIẾN DỊCH PvE`, `VÀO TRẬN!`) tự ẩn sạch khi mở popup (`740×480` tại `(210, -10)`).
4. **`BattleHUD` & `OverheadUnitUI.cs`:**
   - Nút `SPACE` dùng icon bom nền trong suốt `UI_Original/common/icon/bom.png`, không còn ô vuông đen.
   - Dịch 2 nút `X` và `Z` sang phải sát góc phải để khung map `13×13` thoáng 100%.
   - Tăng vòng chân xanh lá của Player trong `OverheadUnitUI.cs` lên `scale = (0.85, 0.42, 1)`, `sortingLayerName = "Characters"`, `sortingOrder = -1`.
5. **`PlayerEconomy.cs`:**
   - Thêm `NormalizeUserLevel()` trong `EnsureInitialized()` (kèm vòng `while` trong `AddUserExp`) để tự động lên cấp ngay khi `UserExp >= ExpUserUpLevel(UserLevel)` (đã verify `Lv.1 199/149` → tự động lên `Lv.2 50/185`).

## 2. Công cụ Editor
- Đã tạo và thực thi menu **`BoomBa/P17/Apply Final Visual & Layout Polish`** trong [P17FinalPolishBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/P17FinalPolishBuilder.cs).
- Toàn bộ Play Mode test trên `LobbyScene`, `SceneLoadingOverlay` và `BattleScene` đạt **`Unity Console = 0 errors`**.
