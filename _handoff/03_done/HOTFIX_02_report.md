# Báo cáo hoàn thành HOTFIX_02 — Chỉnh Chuẩn Đồ Hoạ & Bố Cục Giống Game Gốc YouTube

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D, Spine `3.4` Runtime)
- **Trạng thái Unity Console:** **0 errors**

## 1. 6 Lỗi Đồ Hoạ & Bố Cục Đã Sửa
### A. `BattleScene.unity` — `BattleHUD` & Trên sân đấu
1. **Xóa lỗi chồng 2 mặt avatar góc trên trái:** Gỡ sprite tĩnh cũ trên `PlayerAvatarFrame`, chỉ giữ duy nhất 1 `playerPortraitImage` (`preserveAspect = true`) khớp 100% Hero đang chơi.
2. **Thanh HP + tên trên đầu nhân vật & vòng chân xanh lá dưới chân Player:** Tạo mới `Assets/_Project/Scripts/UI/OverheadUnitUI.cs` gắn lên `Player_TiLun` & `Bot_TrauTre` — hiển thị tên trắng có bóng đen (`BoomerVN`, `Trẩu Tre`), thanh máu xanh lá (Player) / đỏ (Bot) tự ẩn khi `BURNING`/`Die`, và vòng tròn xanh lá (`#4CFF4CE6`) dưới chân Player.
3. **3 nút góc dưới phải (`Bomb` / `Z` / `X`) tròn gọn theo cung tròn giống `map_001.jpg`:** `Bomb` (`SPACE`) hình tròn to với icon bom chính giữa (`preserveAspect = true`), nút `Z` (Hero Skill) & `X` (Pet Skill) bo tròn bằng `Mask` + viền `circle.png` kèm badge góc phải dưới `Z` / `X` và ẩn sạch khung vuông cũ.
4. **Khung hình Camera thoáng sát chuẩn YouTube:** `Main Camera` `orthographicSize = 6.15f`, thu gọn 2 thanh HUD góc trên (`scale = 0.88`).

### B. `LobbyScene.unity` — Chống xuyên nút & Cắt mép nút `X`
5. **Chống xuyên nút menu Sảnh qua popup:** Thêm `SetMainMenuVisible(bool)` trong `LobbySceneController.cs` tự ẩn nhóm nút menu phải khi mở bất kỳ panel nào và hiện lại khi bấm `X` đóng panel; tăng alpha nền popup lên `0.97f`.
6. **Kéo nút `X` gọn 100% trong khung hình:** Đặt 5 panel bên phải tại `(210, -30)` và nút `CloseButton` tại `(330, 228)` qua `Assets/_Project/Editor/Hotfix02VisualParityTool.cs` (`BoomBa/HOTFIX_02/Apply Visual Parity Fixes`).

## 2. Ảnh chụp kiểm chứng & Console
- `Assets/Screenshots/hotfix02_lobby.png`: Sảnh + `EquipPanel` sạch 100%, không còn nút xuyên nền, nút `X` nằm gọn hoàn toàn trong màn hình, preview Hero/Pet/Bomb đứng rõ bên trái.
- `Assets/Screenshots/hotfix02_battle.png`: Avatar góc trên trái chỉ 1 mặt duy nhất, Player & Bot có tên + thanh HP trên đầu, Player có vòng chân xanh lá rõ nét, 3 nút `Bomb / Z / X` tròn gọn góc dưới phải.
- **Unity Console:** `0 errors`.
