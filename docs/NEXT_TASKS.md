# Next Tasks — Boom Bá Online (Continuous Offline Loop 7+)

Cập nhật lần cuối: 2026-12-30 (Loop 7 Running)

## Đang chạy (Loop 7 — Deep Runtime, Physics/AI & Audio/VFX Polish)
- **`T-701` [P1] — Worker 13:** Quét sâu edge-case vật lý & AI trong `Bomb.cs`, `PlayerController.cs`, `BotController.cs`, `PetFollower.cs`, `PetSkillController.cs` (đá/ném bom, băng chuyền, radar cleanup, bot kẹt tường/tự sát, pet mount/follower).
- **`T-702` [P1] — Worker 14:** Chạy PlayMode thực tế trên `BattleScene` & `LobbyScene` qua `unityMCP` để bắt mọi runtime exception/warning/null-ref mà static scan không thấy.
- **`T-703` [P1] — Worker 15:** Kiểm kê tất cả SFX trong `AudioManager.cs` xem method nào đã khai báo nhưng CHƯA được gọi trong gameplay + đối chiếu tìm asset VFX gốc trong `MetaBomb_Exported` cho Mermaid/Fire.

## Hàng đợi tiếp theo (Loop 8+)
- **`T-801` — Worker 13:** Sửa toàn bộ bug P0/P1 phát hiện ở Loop 7 + nối đủ các SFX gốc còn thiếu caller + mở rộng `BoomBaRegressionTests.cs`.
- **`T-802` — Worker 14:** Áp sửa Unity Scene/Prefab (nếu cần), chạy `run_tests` + PlayMode verify + chạy lại Build Standalone Linux64 mới nhất để xác nhận bản build sạch 100%.
- **`T-803` — Worker 15:** QA xác minh hồi quy sau Loop 8 và kiểm tra tiếp các chế độ phụ (Zombie, Arena 16, Bang Chiến, Đi Săn, Tinh Thạch).
