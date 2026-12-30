# LOOP12 W15 — Upgrade / Mission QA

Phạm vi: đọc offline 4 controller được chỉ định; không sửa C# và không gọi Unity MCP.

## Lỗi

- **P2 — PetFood có thể trừ trái cây nhưng cộng EXP cho sai Pet.** `PetFoodPanelController.cs:164-171` cộng lượng cho ăn vào state pending mà không lưu `petId`; đến `ConfirmFeed()` tại `:180-192` lại đọc `SelectedPetId` hiện tại rồi trừ trái cây và ghi EXP cho Pet đó. Nếu đổi Pet sau khi xếp trái cây nhưng trước khi xác nhận, toàn bộ thức ăn đã xếp sẽ được áp dụng cho Pet mới.

## Kết quả các luồng còn lại

- Không thấy lỗi logic xác định trong thao tác nâng cấp Hero/Bom/Pet/Gadget tại `UpgradePanelController.cs`; lượt Bom thất bại vẫn trả trạng thái `paid` riêng và tiêu Bùa chỉ khi lượt nâng cấp được trả phí.
- Không thấy lỗi xác định về nhận lặp/thưởng hoặc giới hạn trong `MissionPanelController.cs` và `DailyRewardPanelController.cs`; hai controller chuyển quyền kiểm tra/ghi nhận claim cho manager/economy.
- PetFood kiểm tra tồn kho khi xếp, trừ theo số lượng đã xếp khi xác nhận, và giới hạn cấp 30 trong mô phỏng.
