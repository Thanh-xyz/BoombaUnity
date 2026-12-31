# MB2 W15 — PACK_10 + PACK_12 ChooseEquip

## Thay đổi

- Thêm `EnsureInitialized()` có cờ idempotent để đăng ký listener đúng một lần; `OpenChooseEquip()` gọi hàm này trước khi mở popup. Lần mở đầu từ Phòng Đội/Boss vẫn nhận listener Close, Backdrop và hai slot.
- Grid ChooseEquip chỉ hiển thị item ID `38..47`; không hiển thị Bình cứu hỏa ID `18`.
- Xác thực ID khi chọn, loại bỏ slot cũ không hợp lệ và xóa slot 2 nếu hai slot đang trùng ID.
- Tên item trên grid và toast lấy từ `BattleConsumableController.GetAuthenticItemName()`.
- `RoomTeamPanelController.OnClickEquipItems()` đã dùng `FindObjectsInactive.Include` trước khi gọi `OpenChooseEquip()`, nên tìm được controller đang inactive.

## Kiểm tra

- Đã đọc cả hai controller trước khi sửa; không gọi Unity MCP.
- `git diff --check` thành công.
- Không chạy được compile Unity trong phiên offline này; cần xác nhận compilation trong Unity Editor.
