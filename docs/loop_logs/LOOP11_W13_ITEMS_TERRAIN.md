# LOOP11 W13 — Items & Terrain (Bug Hunter)

Đối chiếu tĩnh với `item_consume.txt` (IDs 18, 38–47) và `item_gadget.txt`; không chạy Unity.

## Lỗi xác nhận

- **P2 — `Assets/_Project/Scripts/Battle/BattleConsumableController.cs:189-195`**: Khi Unit thiếu `PlayerController`, consumable **Giày nhảy (40)** và **Giày lướt (41)** bỏ qua lệnh thực thi (`if (_playerController != null ...)`) nhưng vẫn đi tiếp để trừ charge/cooldown và báo đã dùng ở dòng 222–229. Người chơi mất vật phẩm mà không nhận hiệu ứng. Nên từ chối sử dụng nếu component cần thiết không có.
- **P2 — `Assets/_Project/Scripts/Battle/BattleConsumableController.cs:91-107`**: ID không thuộc 11 battle item đều bị gán thành `SelfRescueNeedle`; `TryUseSlot` không xác thực ID trước khi dispatch. Nếu slot session chứa ID không hợp lệ/không phải battle item (database có các ID khác), có thể kích hoạt nhầm bình cứu hỏa và tiêu hao vật phẩm đó. Nên từ chối ID ngoài danh sách hợp lệ thay vì fallback sang hiệu ứng thật.

## Đối chiếu nhanh

- 11 battle item trong database khớp danh sách `18, 38–47` tại `BattleConsumableController.cs:34`; tên/ID trong switch khớp database.
- `PowerUpPickup.cs` nhận `PowerUpData`, áp dụng cho unit còn sống và không nhảy; không thấy lỗi xác nhận chỉ từ file này. `GridManager.cs:401-436` có mapping item map sang power-up, nhưng không đọc các data asset ngoài phạm vi nên chưa kết luận sai lệch bảng 11 power-up.
- `GridManager.cs:479-495` nhận mã địa hình map cho tường, bụi cây (soft obstacle), nước, cỏ, Caltrops, Pit và 4 hướng băng chuyền; Caltrops/Pit/băng chuyền được đánh dấu đi được tại `:750-760`. Không có bằng chứng trong dữ liệu item/equip đã đọc để xác nhận mã Băng, Bùn hoặc Cổng dịch chuyển; không ghi thành bug suy đoán.
