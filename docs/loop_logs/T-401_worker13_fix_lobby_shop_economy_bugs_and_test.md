# T-401 — Worker 13 (worker13/gpt-6.3-astra) — fix_lobby_shop_economy_bugs_and_test
- Exit: `0` | Duration: `485.2s` | ToolCalls: `8` | Retries: `0` | Tokens: `in=33939, out=2370`

Tôi sẽ đọc toàn bộ ba file trong phạm vi trước, sau đó sửa đúng các mục T-401 và chạy kiểm tra khả thi mà không gọi Unity MCP.

Đã thêm cooldown reward và chặn mua trùng Bom. Tôi đang rà lại các callback mua vật phẩm duy nhất và kiểm tra diff để bảo đảm Gadget thực sự chỉ mở modal số lượng 1, đồng thời không có thay đổi ngoài ba file được phép.

Đã sửa T-401 trong ba file được phép:

- `LobbySceneController.cs`: thêm cooldown reward 300 giây qua `BoomBa_OnlineRewardNextUtc`, hai helper public static và thông báo thời gian còn lại khi nhận quá sớm.
- `ShopAndSellPanelController.cs`: chặn mua Bom đã sở hữu trước khi trừ tiền; giới hạn mua Bom, Hero, Pet và Gadget ở số lượng 1. Gadget kiểm tra ô trống trước khi thu Gold và trang bị vào ô trống đầu tiên.
- `BoomBaRegressionTests.cs`: thêm Unit Test #11 `LobbyOnlineReward_EnforcesCooldownAfterClaim`, khôi phục PlayerPrefs trong `finally`.

`git diff --check` thành công. Chưa chạy được biên dịch Unity hoặc Unit Test vì yêu cầu không gọi Unity MCP. Git cũng đang báo các thay đổi sẵn có ngoài phạm vi ở `ProjectSettings/ProjectSettings.asset`, `_handoff/` và `docs/`; tôi không sửa chúng.
