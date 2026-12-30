# LOOP12 — Worker 14: Campaign & Activities audit

## P1 — Càn quét ải khóa vẫn được phép nhận thưởng
- `Assets/_Project/Scripts/UI/CampaignPanelController.cs:184-220` (`QuickSweep`): chỉ kiểm tra đủ 3 sao, vé và thể lực; không gọi `IsStageUnlocked(_selectedStageId)`. `SelectStage` tại dòng 131-137 chấp nhận mọi ID trong dải, kể cả ải chưa mở. Vì vậy có thể chọn ải khóa đã có 3 sao (ví dụ dữ liệu sao còn lưu) rồi quét để nhận vàng/EXP.

## P1 — Càn quét bỏ qua giới hạn lượt `times_atk`
- `Assets/_Project/Scripts/UI/CampaignPanelController.cs:193-220`: sweep tiêu vé/thể lực và cấp thưởng theo số lần, nhưng không kiểm tra `GetStageMaxAttempts`/`GetStageAttemptsToday` và không tăng lượt đã dùng. Người chơi có thể quét vượt giới hạn lượt ngày của ải; UI vẫn hiển thị lượt cũ tại dòng 299-303.

Không ghi nhận lỗi P0/P2 có thể xác nhận từ ba file được yêu cầu.
