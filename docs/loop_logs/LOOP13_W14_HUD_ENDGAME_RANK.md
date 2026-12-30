# LOOP13 W14 — HUD / Endgame / Rank audit

Phạm vi: chỉ đọc `BattleHUD.cs` và `RankSystem.cs`; không chạy Unity.

## Lỗi

- **P1 — PvP hòa bị xử lý thành thua nếu dùng API này để ghi kết quả.** `RankSystem.RecordPvpResult(bool won)` chỉ phân biệt thắng/thua: mọi giá trị `false` đều trừ cúp theo `cur.lose`, tăng `PvpLosses` và reset chuỗi thắng. Không có nhánh hòa; do đó hòa PvP không thể được ghi nhận đúng qua API này. `Assets/_Project/Scripts/Core/RankSystem.cs:202-221`.
- **P2 — Nhận thưởng mốc hạng có cửa sổ mất thưởng khi gián đoạn.** `TryClaimRankMilestone` đánh dấu đã nhận và lưu PlayerPrefs trước khi cộng medal/gem. Nếu tiến trình dừng sau dòng 180 nhưng trước dòng 181/182, lần sau mốc đã bị khóa nhưng phần thưởng chưa được cấp. `Assets/_Project/Scripts/Core/RankSystem.cs:171-183`.

## Kết luận HUD

Trong phạm vi mã đã đọc, chưa xác nhận thêm lỗi P0/P1/P2 ở cập nhật HP/timer/kỹ năng, nút chơi lại/ải tiếp/thoát trận hoặc cách hiển thị thưởng PvE/PvP/Draw. `BattleHUD` đọc các khoản thưởng và delta cúp từ `GameManager` (dòng 658-686), nên không đánh giá được tính đúng của phép tính/cấp thưởng ở nguồn ngoài phạm vi.
