# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 8 Verified → Loop 9 Fixing BUG-020)

| ID | Mức độ | Mô tả | Nguyên nhân gốc | File / Thành phần | Worker | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|---|---|
| `BUG-020` | `P1` | Bấm tab Knockout trong `ArenaPanelController` tự gọi `SetTournamentStage(GROUP_8)`, cho phép bỏ qua vòng bảng & nhận lặp thưởng Knockout vô hạn | Thao tác đổi tab UI ghi đè trực tiếp trạng thái vòng đấu | `ArenaPanelController.cs:82-91`, `ArenaTournamentManager.cs:161-169, 212-240` | 13 (`T-901`) | Tách tab hiển thị khỏi stage, chỉ tiến vòng hợp lệ & nhận thưởng 1 lần/vòng, Test #14 PASS | `IN_PROGRESS` |
| `BUG-015` | `P1` | `Bomb.ThrowInDirection()` không check `IsOccupiedByUnitOrMonster()` & không `ClearRadarPreview()` lúc bay | Chỉ check `IsWalkable()` và giữ tile radar cũ | `Assets/_Project/Scripts/Bomb/Bomb.cs` | 13 (`T-801`) | Tránh ô chiếm chỗ, xóa & chặn vẽ radar lúc bay, refresh khi đáp | `VERIFIED` |
| `BUG-016` | `P1` | `FireTrailPatch` tiếp tục tick sau khi kết trận & đẻ chồng nhiều patch cùng cell | Thiếu check `MatchState.Playing` & cell registry | `Assets/_Project/Scripts/Player/PetSkillController.cs` | 14 (`T-802`) | Dừng/hủy khi hết `Playing`, dedupe theo cell | `VERIFIED` |
| `BUG-017` | `P2` | `PetFollower` đổi Fly/Follower → Mount không reset `_baseVisualPos` & không hủy `_jumpRoutine` | Branch mount `return` sớm, coroutine không lưu handle | `Assets/_Project/Scripts/Player/PetFollower.cs` | 14 (`T-802`) | Stop `_jumpRoutine` & reset `_baseVisualPos` | `VERIFIED` |
| `BUG-018` | `P1` | `BotController.TrySafePlaceBomb()` cho BFS đi xuyên qua `hypotheticalBlast` | Thiếu `forbiddenMidCells` trong escape BFS | `Assets/_Project/Scripts/AI/BotController.cs` | 13 (`T-801`) | Chặn bước trung gian thuộc `hypotheticalBlast` | `VERIFIED` |
| `BUG-019` | `P2` | SFX gốc `PlayAlert`, `PlayLens`, `PlayBombInvisible` chưa có caller gameplay | Thiếu lời gọi ở Sudden Death, Boss Enrage, item 43/46, Pet 9 | `GameManager.cs`, `BossController.cs`, `BattleConsumableController.cs`, `PetSkillController.cs` | 14 (`T-802`) | Đã nối đủ caller, 0 console errors | `VERIFIED` |
| `BUG-003..014` | `P0–P2` | 11 bug từ Loop 1–6 | Đã sửa & kiểm chứng (`7d14a4a`) | 10 files | 13 / 14 | **13/13 EditMode tests PASS**, 0 Errors/Warnings | `VERIFIED` |
