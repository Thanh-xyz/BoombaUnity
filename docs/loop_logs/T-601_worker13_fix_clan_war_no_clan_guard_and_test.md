# T-601 — Worker 13 (worker13/gpt-6.3-astra) — fix_clan_war_no_clan_guard_and_test
- Exit: `0` | Duration: `140.9s` | ToolCalls: `6` | Retries: `0` | Tokens: `in=19487, out=1149`

Tôi sẽ kiểm tra đúng chữ ký, các key PlayerPrefs và cấu trúc test hiện tại trước, rồi chỉ sửa hai file trong phạm vi.

Đã sửa `BUG-014` và thêm Unit Test #13.

- `ClanManager.RecordWarClanBattle(...)` giờ `return` ngay khi `!HasClan`, trước mọi thay đổi điểm cổng, EXP, Gold, huy chương hoặc PlayerPrefs.
- Thêm test `ClanManager_RecordWarClanBattle_BlockedWhenNoClan`, kiểm tra Gold và điểm cổng không đổi, đồng thời khôi phục trạng thái PlayerPrefs trong `finally`.
- Chữ ký thật không có tham số `out`; test gọi với `(gateId, won)`.
- `git diff --check` thành công. Chưa chạy Unity Editor tests.
