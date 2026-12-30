# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Loop 8 Verified (`BUG-015..019` fixed, `13/13 Tests PASS`, `0 Errors/Warnings`)
- **Fixed `BUG-015` (`Bomb.cs`):** `ThrowInDirection()` tránh ô bị chiếm bởi unit/monster; xóa và chặn vẽ lại radar preview trong lúc bom đang bay, refresh khi bom đáp.
- **Fixed `BUG-018` (`BotController.cs`):** Thêm `forbiddenMidCells` vào BFS của `TrySafePlaceBomb()` để bot không chạy xuyên qua tia nổ giả định.
- **Fixed `BUG-016` (`PetSkillController.cs`):** `FireTrailRoutine` & `FireTrailPatch` dừng/hủy ngay khi kết thúc trận (`State != Playing`), dedupe tối đa 1 patch/cell (reset lifetime).
- **Fixed `BUG-017` (`PetFollower.cs`):** Lưu/hủy `_jumpRoutine` và luôn reset `localPosition = _baseVisualPos` khi đổi pet/mode.
- **Fixed `BUG-019` (Audio Callers):** Nối `PlayAlert` (Sudden Death & Boss Enrage), `PlayLens` (item 43), `PlayBombInvisible` (item 46 & Pet 9).
- **Verified:** **13/13 EditMode tests PASS (1.05s)**, 0 Compiler Errors, 0 Compiler Warnings.

## [2026-12-30] — Loop 1–6 (`7d14a4a`, `c2290fc`, `9e5db98`, `708810b`, `d375fda`)
- Đóng 11 bug (`BUG-003..014`), **13/13 EditMode tests PASS**, Build Linux64 `Succeeded`.
