# T-801 — Worker 13 (worker13/gpt-6.3-astra) — fix_bomb_throw_radar_and_bot_escape_bfs
- Exit: `0` | Duration: `731.9s` | ToolCalls: `11` | Retries: `0` | Tokens: `in=25589, out=1711`

Tôi sẽ chỉ đọc và chỉnh đúng hai file được phép, sau đó kiểm tra `git diff --check` và các dấu hiệu lỗi C# bằng công cụ offline hiện có.

Đã xác định nguyên nhân: BFS hiện chỉ loại ô nổ ở điều kiện đích, nên vẫn có thể đi xuyên qua ô nổ ở giữa đường. Tôi sẽ thêm tham số tùy chọn cho BFS để chỉ áp dụng ràng buộc này trong luồng đặt bom, giữ nguyên các caller khác.

Kiểm tra thêm cho thấy chỉ gọi `ClearRadarPreview()` vẫn có thể khiến `Update()` vẽ lại preview cũ trong lúc coroutine đang bay. Tôi bổ sung chặn preview khi `_isThrowing`, để BUG-018 được xử lý triệt để đúng hành vi yêu cầu.

Đã sửa BUG-015 và BUG-018 trong đúng 2 file:

- `Assets/_Project/Scripts/Bomb/Bomb.cs`
  - `ThrowInDirection()` loại các ô đang có unit/monster khỏi lựa chọn điểm đáp.
  - Xóa radar preview ngay khi bom bắt đầu bay.
  - Không cho radar vẽ lại trong lúc bom đang bay.
  - Reset `_lastRadarCell` sau khi bom đáp để radar vẽ lại đúng vị trí mới.

- `Assets/_Project/Scripts/AI/BotController.cs`
  - Thêm `forbiddenMidCells` tùy chọn cho BFS.
  - Luồng `TrySafePlaceBomb()` truyền `hypotheticalBlast`, khiến các bước trung gian không đi qua vùng nổ.
  - Các caller BFS hiện hữu không bị thay đổi hành vi.

Kiểm tra:

- `git diff --check`: **PASS**
- Diff chỉ gồm đúng 2 file được phép.
- Không có compiler C# (`dotnet`, `csc`, `mcs`, `msbuild`) trong môi trường offline để chạy build Unity trực tiếp; thay đổi đã được kiểm tra cú pháp và đối chiếu đầy đủ theo cấu trúc C# hiện hữu.
