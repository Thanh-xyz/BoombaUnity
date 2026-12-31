# PACK_43 (M4-10) — Slot machine pay table

- Nạp symbol list và pay-table từ `Database/slot_machine.txt` qua `BoomBaAssetPaths.ResolveAssetPath`, với danh sách mặc định khi file không khả dụng.
- Thêm `EvaluatePayMultiplier(int, int, int)`: tra các nhóm 3 ký hiệu, 2 Kim cương và 1 Kim cương; `-1` thử mọi symbol và chọn kết quả trả thưởng cao nhất.
- Kết quả quay dùng hệ số trong bảng thay cho payout cứng; bộ ba UFO (id 2) trả jackpot hiện tại và reset pool về 5000.
- Kiểm tra biên dịch Unity chưa thực hiện trong chế độ offline.
