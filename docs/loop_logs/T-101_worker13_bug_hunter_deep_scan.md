# T-101 — Worker 13 (worker13/gpt-6.3-astra) — bug_hunter_deep_scan
- Exit: `0` | Duration: `626.1s` | ToolCalls: `10` | Retries: `0` | Tokens: `in=72405, out=2116`

Mình sẽ rà soát tĩnh các file trọng tâm và lần theo luồng gọi liên quan, chỉ ghi nhận lỗi có thể chứng minh từ code hiện tại; không sửa file hay truy cập Unity.

## Kết quả rà soát vòng 1

Phát hiện **2 bug có thể tái hiện từ luồng code hiện tại**:

- **[P1] | File: `Assets/_Project/Scripts/Player/UnitStats.cs:416–420, 556–568` | Nguyên nhân gốc:** `ApplySlow` và `ApplySpeedBoost` cùng ghi vào `SpeedMultiplier`, nhưng khi một hiệu ứng hết hạn, code chỉ reset hệ số nếu timer của hiệu ứng kia cũng đã hết. Nếu bị slow rồi nhận speed boost ngắn hơn, khi boost hết trong lúc slow còn hiệu lực, hệ số boost không được gỡ; nếu nhận slow trong lúc boost còn hiệu lực, hệ số slow cũng có thể bị giữ lại sau khi slow hết. | **Ảnh hưởng thực tế:** tốc độ di chuyển sai với các hiệu ứng còn hiệu lực; có thể chạy nhanh hơn dự kiến khi đang bị slow, hoặc chậm hơn dự kiến khi vẫn còn boost. | **Cách sửa đề xuất:** không dùng một `SpeedMultiplier` chung làm trạng thái hiệu ứng. Tách hệ số slow và boost, rồi tính hệ số di chuyển hiệu lực từ các timer; khi từng hiệu ứng hết hạn, chỉ loại bỏ hệ số tương ứng.

- **[P1] | File: `Assets/_Project/Scripts/UI/BattleHUD.cs:753–762` | Nguyên nhân gốc:** `GoToNextCampaignStage` gọi `PlayerEconomy.TrySpendStamina(5)` nhưng bỏ qua kết quả `false`, rồi vẫn cập nhật stage và tải màn battle. Hàm chi stamina trả về `false` khi stamina dưới mức yêu cầu (`Assets/_Project/Scripts/Core/PlayerEconomy.cs:244–252`). | **Ảnh hưởng thực tế:** người chơi có thể sang ải tiếp theo khi không đủ stamina; stamina không bị trừ nhưng lượt chơi vẫn bắt đầu. | **Cách sửa đề xuất:** kiểm tra kết quả `TrySpendStamina(5)` trước khi đổi session hoặc tải battle; nếu thất bại thì dừng chuyển ải và thông báo thiếu stamina.

Đây là kết quả rà soát tĩnh source C#; không sửa file và không chạy Unity.
