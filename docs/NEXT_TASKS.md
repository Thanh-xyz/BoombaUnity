# Next Tasks — Boom Bá Online

Cập nhật lần cuối: 2026-12-30 (Offline Milestone Complete — 0 P0/P1 Bugs)

## Trạng thái Offline hiện tại
- **11/11 bug phát hiện qua 6 vòng liên tục đều đã `VERIFIED`.**
- **13/13 EditMode Unit Tests PASS (`0.82s`), 0 Compiler Errors, 0 Compiler Warnings.**
- **294/294 DB SHA-256 đồng bộ `StreamingAssets`, 0 Missing Scripts trên 1,944 GameObjects, Build Linux64 `Succeeded`.**

## Đề xuất tiếp theo (Chờ chỉ thị của bạn)
1. **Chơi thử thực tế (Playtest tay trên bản Build `Builds/Linux/BoomBa.x86_64` hoặc Unity Play Mode)** để ghi nhận thêm cảm giác chơi/visual polish (nếu có) trước khi đóng băng bản Offline.
2. **Mở rộng PlayMode Integration Tests** (tự động hóa kiểm thử chạy trận thực tế PvP / Campaign / Boss / Đi Săn / Tinh Thạch).
3. **Khi bạn cho phép mở khóa Online:** Chuyển sang Giai đoạn 2 — Thiết kế & dựng lát cắt dọc **Online 1v1 Authoritative** (Auth/Profile → Room/Matchmaking → Sync Battle 2 máy thật → Lưu kho/thưởng server).
