# LOOP13 — W15 Clan / Mail / VIP Offline QA

## Phạm vi

Đã đọc:

- `Assets/_Project/Scripts/UI/ClanPanelController.cs`
- `Assets/_Project/Scripts/UI/MailPanelController.cs`

Chỉ đánh giá logic nhìn thấy trong hai file trên; không gọi Unity MCP và không sửa C#.

## Lỗi P2

### P2 — Nút nhận thư vẫn hiển thị/có thể bấm sau khi thư đã nhận hoặc không còn thư

- **File/dòng:** `Assets/_Project/Scripts/UI/MailPanelController.cs:26`, `:52`, `:96-108`
- `Initialize()` gắn `ClaimSelected()` nhưng không có đoạn nào cập nhật `claimSelectedButton.interactable`.
- `RefreshView()` chỉ đổi nhãn thư sang `[ĐÃ NHẬN]`; sau `ReadAndClaimMail()` thành công, `RefreshView()` được gọi nhưng nút nhận vẫn ở trạng thái tương tác.
- Khi thư bị xóa/không còn tồn tại, `_selectedMailId` không được reset; `RefreshSelectedBody()` hiển thị “Hộp thư trống” nhưng nút vẫn cho bấm và chỉ trả về `false`.
- Không thấy dấu hiệu nhận thưởng lặp trong file này vì việc chống nhận lặp được giao cho `MailManager.ReadAndClaimMail()`, nhưng UI tạo trạng thái sai và cho phép thao tác vô hiệu lặp lại.

## Kết quả các luồng khác

- **Tạo/rời/quyên góp Bang hội:** hai file không có luồng quyên góp; tạo/rời chỉ ủy quyền cho `ClanManager` (`ClanPanelController.cs:190-205`, `:261-266`). Không đủ bằng chứng từ phạm vi đã đọc để kết luận lỗi trừ tiền hoặc state kẹt trong manager.
- **Chiến bang (`WarClan`):** chỉ gọi `_lobby?.OpenWarClanMap()` tại `ClanPanelController.cs:114`; không có logic chi phí/thưởng trong hai file.
- **Nhận quà VIP (`VipPanelController`):** không xuất hiện trong hai file được chỉ định; không có lỗi P0/P1/P2 xác nhận được từ phạm vi này.
