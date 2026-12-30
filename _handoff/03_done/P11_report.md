# Báo cáo hoàn thành P11 — Nhiệm Vụ Hàng Ngày, Chế Tạo Nguyên Liệu (`Graft`) & Xếp Hạng Cúp (`Rank`)

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D)
- **Trạng thái Unity Console:** **0 errors**

## 1. File đã tạo & cập nhật
- `Assets/_Project/Scripts/Core/MissionManager.cs` & `Assets/_Project/Scripts/UI/MissionPanelController.cs`: 5 nhiệm vụ hàng ngày (`NOT_COMPLETE = 0`, `COMPLETE = 1`, `RECIEVED = 3`) + chấm đỏ thông báo trên `LobbyScene`, nối tự động sự kiện đặt bom (`BombManager`), diệt quái (`MonsterController`), chơi/thắng trận (`GameManager`), nâng cấp (`PlayerEconomy`).
- `Assets/_Project/Scripts/Core/RankSystem.cs`: đọc `rank.txt`, cộng/trừ `Trophy` sau mỗi trận PvP/2v2, hiển thị tên hạng & huy hiệu `Rank_1..7` ngay trên hồ sơ Sảnh.
- `Assets/_Project/Scripts/UI/CraftPanelController.cs`: đọc `material.json`, ghép `3×` nguyên liệu bậc `N` → `1×` bậc `N+1` + mua bậc 1 bằng Gold + `open_chest.ogg`.
- `Assets/_Project/Editor/P11MissionCraftRankBuilder.cs` (`BoomBa/P11/Build Mission, Craft & Rank UI`).

## 2. Kết quả kiểm thử Play Mode
- **Nhiệm vụ:** Hoàn thành nhiệm vụ nâng cấp → chấm đỏ bật (`True`) → nhận thưởng thành công → chuyển `RECIEVED = 3`.
- **Chế tạo:** Ghép `3×` Bậc 1 (`9 → 6`) → nhận `1×` Bậc 2 (`0 → 1`).
- **Xếp hạng:** Thắng PvP tăng Trophy (`80 → 105`, `+25`), tự động thăng hạng `Chưa xếp hạng → Đồng 5`.
- Ảnh chụp xác nhận: `Assets/Screenshots/p11_missions_craft_rank.png`.
- **Unity Console:** `0 errors`.
