# LOOP11 W15 — Lobby Popups Offline QA

**Phạm vi:** Đọc tĩnh đúng 4 controller được chỉ định; offline-only. Không gọi Unity MCP, không sửa C#.

## Findings

### P1 — Lucky Box cho phép chọn `count` tùy ý nhưng tính sai giá

- **File:** `Assets/_Project/Scripts/UI/LuckyBoxPanelController.cs`
- **Dòng:** 71–75, 84–89 và 98–102, 111–117
- `OpenGoldBox(int count)` và `OpenGemBox(int count)` chỉ có giá riêng cho `count == 10`; mọi giá trị khác 1/10 bị tính như một lượt (`10,000 Gold` hoặc `50 Gem`) nhưng vòng lặp vẫn trao thưởng `count` lần. Ví dụ `count = 2` nhận 2 lượt thưởng với giá 1 lượt; `count = 0` hoặc số âm vẫn bị trừ tiền nhưng không nhận thưởng.
- **Tác động:** Có thể khai thác để nhận thưởng trùng/không tương xứng hoặc mất tiền không nhận thưởng nếu method bị gọi với tham số ngoài UI.
- **Kỳ vọng:** Chỉ chấp nhận `count` bằng 1 hoặc 10; giá và số lượt thưởng phải luôn khớp.

### P1 — Craft cho phép chế tạo ngoài dải tier hợp lệ

- **File:** `Assets/_Project/Scripts/UI/CraftPanelController.cs`
- **Dòng:** 87–96
- `CraftTier(int fromTier)` không kiểm tra `fromTier` trong dải 1–2. Nếu gọi với `fromTier = 3` và đủ nguyên liệu, code sẽ trừ 3 nguyên liệu Bậc 3 và tạo 1 nguyên liệu Bậc 4; các giá trị tier khác cũng được xử lý theo key PlayerPrefs tương ứng.
- **Tác động:** Tạo nguyên liệu ngoài hệ thống/UI dự kiến, làm sai inventory và có thể gây mất nguyên liệu.
- **Kỳ vọng:** Chỉ cho phép chuyển Bậc 1 → 2 và Bậc 2 → 3; từ chối mọi tier ngoài dải.

## P0/P2

- Không ghi nhận P0 từ static review trong 4 file.
- Không ghi nhận P2 độc lập đủ chắc chắn để báo cáo mà không có baseline APK hoặc dữ liệu runtime.
