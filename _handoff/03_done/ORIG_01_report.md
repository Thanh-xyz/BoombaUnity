# Báo cáo hoàn thành ORIG_01 — Căn Tâm Bom Chuẩn Toán Học, Đổi Map PvP Đa Dạng & Dọn Khung Hình `BattleHUD`

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **4/4 PASS**

---

## 1. Các thay đổi đã thực hiện

### A1. Căn tâm Bom chuẩn toán học (`y = 0`, `scale = 1.55`)
- **[Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs#L50-L53):** Đặt `_spineAnim.transform.localPosition = Vector3.zero;` (bỏ hoàn toàn offset `y = -0.32f` trước đây) và `_spineAnim.transform.localScale = new Vector3(1.55f, 1.55f, 1f);`.
- **[Bomb.prefab](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Prefabs/Bomb.prefab):** Cập nhật `SpineVisual` về `localPosition = (0, 0, 0)`, `localScale = (1.55, 1.55, 1)`, `pmaVertexColors = false` qua `Orig01BattleHudBuilder`.

### A2. Đổi Map PvP đa dạng theo 10 chủ đề
- **[SearchArenaOverlay.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SearchArenaOverlay.cs#L95-L118):** Thêm hàm `PickRandomPvpMapId(int previousMapId)` và gọi trong `SearchRoutine` khi `!GameSessionConfig.IsPracticeMode` (Đấu Xếp Hạng / Đấu Trường) để chọn ngẫu nhiên bản đồ từ 10 chủ đề trong `MapArchiveCatalog` (tránh lặp lại map trận trước). Giữ nguyên map người chơi chọn khi ở Phòng Luyện Tập (`IsPracticeMode == true`).
- **[RoomTeamPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/RoomTeamPanelController.cs#L231-L254):** Khi ở chế độ Đấu Xếp Hạng (`!practice`), hiển thị `"Bản đồ: Ngẫu nhiên (10 chủ đề)"`; giữ hiển thị tên map cụ thể khi ở Phòng Luyện Tập.

### A3. Dọn sạch 2 thanh xám dài đè bàn cờ `13×13`
- **[Orig01BattleHudBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Editor/Orig01BattleHudBuilder.cs):** MenuItem `BoomBa/Vertical Slices/Build ORIG_01 Bomb Center Random Map & Clean HUD` (idempotent):
  - Thu gọn `playerStatsSummaryText` và pill `PARITY01_PlayerStatsPill` về **`168×26`** (`fontSize = 13`, BestFit `10..13`, nền `Color(0,0,0,0.48f)`), nằm gọn hoàn toàn trong lề trái ngay dưới đồng hồ.
  - Thu gọn `botNameText` và pill `PARITY01_BotNamePill` về **`156×26`** (`fontSize = 15`, BestFit `11..15`, nền `Color(0,0,0,0.48f)`), neo góc trên phải `(-16, -82)` ngay phía trên nút Chat/Pause, không chạm bàn cờ `13×13`.
  - Giữ gọn cụm `[Q]`/`[E]` (`BATTLE01_Consumables`) trong lề phải phía trên cụm `X / Z / SPACE`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Bom nằm đúng tâm ô (`y = 0`)** | **PASS** | `placed=True`, `cell=(5, 5)`, `localPos=(0.00, 0.00, 0.00)`, `localScale=(1.55, 1.55, 1.00)`. |
| 2 | **PvP không kẹt ở 1 map Băng** | **PASS** | 5 lần gọi `PickRandomPvpMapId` từ `map_11` cho ra 5 map thuộc 5 chủ đề khác nhau: `[2702, 61, 1028, 2003, 3101]` (`gold1, sea, desert, grass, angcovat`). |
| 3 | **HUD sạch không đè bàn cờ** | **PASS** | `PARITY01_PlayerStatsPill = 168.0×26.0` (`<= 180px`), `PARITY01_BotNamePill = 156.0×26.0` (`<= 170px`), nằm hoàn toàn trong 2 lề trái/phải. |
| 4 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [ORIG01_bomb_centered_hud_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG01_bomb_centered_hud_clean.png) (đã sao lưu tại [_handoff/03_done/screenshots/ORIG01_bomb_centered_hud_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/ORIG01_bomb_centered_hud_clean.png))
- [ORIG01_pvp_random_map_variety.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG01_pvp_random_map_variety.png) (đã sao lưu tại [_handoff/03_done/screenshots/ORIG01_pvp_random_map_variety.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/ORIG01_pvp_random_map_variety.png))
