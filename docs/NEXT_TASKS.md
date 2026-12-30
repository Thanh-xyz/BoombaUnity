# Next Tasks — Boom Bá Online (3-Worker Continuous Queue)

Cập nhật lần cuối: 2026-12-30 (Loop 1 Queue)

## Đang chạy (Loop 1)
- **`T-101` [P1] — Worker 13 (Bug Hunter):** Quét sâu bug logic/runtime/null-ref/physics/AI/UI trong `Assets/_Project/Scripts/` (trọng tâm: `PlayerController`, `Bomb`, `BombManager`, `BlastEffect`, `UnitStats`, `MonsterController`, `BossController`, `BotController`, `HeroSkillController`, `PetSkillController`, `GameManager`, `BattleHUD`).
  - *Tiêu chí nghiệm thu:* Danh sách bug thật kèm `file:line`, root cause, mức độ ưu tiên (`P0/P1/P2`), không trùng bug đã sửa.
- **`T-102` [P1] — Worker 14 (Unity MCP):** Kết nối `unityMCP`, kiểm tra Unity Console, chạy `run_tests` (`BoomBaRegressionTests`), quét Missing Script / Missing Reference / Sorting Layer / Collider trên cả 3 scene (`LoginScene`, `LobbyScene`, `BattleScene`) & test nhanh Play Mode.
  - *Tiêu chí nghiệm thu:* Báo cáo thực tế từ `unityMCP` (Console, Test Runner result, danh sách Missing Ref nếu có).
- **`T-103` [P1] — Worker 15 (Original Game QA):** Đối chiếu sâu gameplay, combat, sát thương (`Bomb.ComputeDamage`), cua góc `GameInput`, 7 Hero Skills, 11 Pet Skills, 11 Battle Items, Boss AI & VFX giữa BoomBa hiện tại và APK 1.5.0 / MetaBomb.
  - *Tiêu chí nghiệm thu:* Danh sách sai lệch có bằng chứng 2 chiều (`APK file:line` vs `BoomBa file:line`) + tiêu chí kiểm thử cụ thể cho Loop 2.

## Hàng đợi tiếp theo (Loop 2+)
- **`T-201` [P0/P1] — Worker 13:** Sửa triệt để các bug C# P0/P1 tìm thấy ở Loop 1 + mở rộng `BoomBaRegressionTests.cs` phủ các bug vừa sửa.
- **`T-202` [P1] — Worker 14:** Áp các sửa đổi Unity Scene/Prefab/VFX/Audio qua `unityMCP` + chạy Play Mode kiểm chứng thực tế + chụp screenshot xác minh.
- **`T-203` [P1] — Worker 15:** Kiểm chứng lại từng mục sau khi Loop 2 sửa xong, cập nhật `QA_COMPARISON.md` và tìm đợt sai lệch sâu hơn cho Loop 3.
