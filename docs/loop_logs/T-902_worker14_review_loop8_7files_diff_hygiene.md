# T-902 — Worker 14 (worker14/gpt-6.3-astra) — review_loop8_7files_diff_hygiene
- Exit: `0` | Duration: `146.4s` | ToolCalls: `2` | Retries: `0` | Tokens: `in=12339, out=515`

**T-902 — rà soát nhanh (7 file):**

- `FireTrailPatch._activePatches` được dọn trong `OnDestroy`, và `TryResetExisting` cũng loại entry đã thành Unity-null; chưa thấy rò rỉ tĩnh rõ ràng khi object/scene bị hủy.
- **Edge case:** dictionary chỉ khóa theo `Vector2Int`, không theo scene/grid. Nếu patch còn sống khi chuyển scene hoặc nhiều grid cùng hoạt động, cell trùng có thể reset nhầm patch. Cần bảo đảm patch bị hủy khi scene đổi.
- **Edge case:** gọi `Initialize` lần nữa trên cùng patch với cell khác sẽ để entry cũ trỏ tới patch đó; hiện chưa thấy luồng gọi lại, nhưng nên gỡ key cũ nếu có thể tái sử dụng component.
- `BotController`: `forbiddenMidCells` được kiểm tra trước `IsWalkable`; không thấy nguy cơ null mới vì có kiểm tra null.
- `PetFollower`: coroutine jump được dừng khi thay pet và tham chiếu được xóa khi hoàn tất; không thấy null-ref mới rõ ràng.
- `Bomb`, `BattleConsumableController`, `GameManager`, `BossController`: thay đổi chủ yếu thêm gọi audio có `?.`; chưa thấy null-ref mới từ diff.
- **Kết luận:** chưa thấy lỗi null-ref chắc chắn trong các thay đổi; điểm cần lưu ý nhất là phạm vi khóa cell của static dictionary trong `FireTrailPatch`.
