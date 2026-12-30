# T-1001 — Worker 13 (worker13/gpt-6.3-astra) — audit_pack1_room_exploration_lobby_activity
- Exit: `0` | Duration: `864.8s` | ToolCalls: `6` | Retries: `1` | Tokens: `in=54733, out=3628`

Đã truy vết read-only, không sửa file và không gọi Unity MCP. **Lỗi đảo tên phòng không nằm ở `RoomTeamPanelController`**: hai điểm gọi trong `LobbySceneController` truyền đúng giá trị; cần kiểm tra ánh xạ nút trong scene hoặc builder dựng phòng.

## 1. Phòng Xếp hạng / Phòng Luyện tập

- `Assets/_Project/Scripts/UI/LobbySceneController.cs:207` gọi `OpenRoomTeamPanel(true)`; `:213` gọi `OpenRoomTeamPanel(false)`. Wrapper `:477–484` chuyển nguyên giá trị sang `roomTeamPanel.OpenRoom(isPractice)`.
- `Assets/_Project/Scripts/UI/RoomTeamPanelController.cs:101–109` lưu giá trị nhận được. `:187–191` đặt tiêu đề theo `IsPracticeMode`: `true` → “PHÒNG LUYỆN TẬP”, `false` → “PHÒNG ĐẤU XẾP HẠNG”.

**Nguyên nhân gốc có thể kết luận từ code:** nếu hai phòng đang hiện ngược, `IsPracticeMode` bị gán ngược trước khi refresh, hoặc nút trong scene/builder bị nối nhầm với hai nhánh `LobbySceneController.cs:207` và `:213`. Không có cơ sở để sửa phép chọn tiêu đề tại dòng 189.

- Builder gần nhất tìm thấy là `Assets/_Project/Scripts/Editor/ArenaAndRoomTeamBuilder.cs`; `:156` tạo tiêu đề mặc định “PHÒNG ĐẤU XẾP HẠNG”. Không tìm thấy `VS01ArenaRoomBuilder.cs` trong repo.
- Không thấy trong `RoomTeamPanelController` đoạn tạo/hiển thị Spine Bom và Pet cho slot phòng. Preview ở Sảnh trong `LobbySceneController.cs:873–915` là logic riêng; vì vậy thiếu Bom/Pet đi theo cần truy dấu binding/anchor ở scene hoặc builder, không phải dựa vào preview Sảnh.
- Nền khung không phủ hết: builder dùng ảnh `bgr_round_7` tại `ArenaAndRoomTeamBuilder.cs:62` và tạo nhiều panel bằng `CreateSliced`; cần đối chiếu kích thước RectTransform của từng panel với ảnh nền/border thực tế trong scene. Đường dẫn asset gốc tham chiếu: `Assets/BoomBaAssets/UI_Original/common/background/bgr_round_7.png`.

**Cách sửa chuẩn:** xác nhận hai nút trong scene gọi đúng `OpenRoomTeamPanel(true/false)`; nối lại tham chiếu Spine Bom/Pet và chỉnh anchor/kích thước khung theo layout gốc.

## 2. Thám hiểm: tên đảo, tiêu đề PvE, Rank

- **Tên “Sa Mạc” trùng đảo:** `Assets/_Project/Scripts/UI/RoomBossExplorationController.cs:68–72` đặt đảo 3 là “Sa Mạc”. Nhưng dropdown ở `Assets/_Project/Editor/UI13ExplorationRoomBossBuilder.cs:222` lại đặt “Sa Mạc” cho đảo 5, trong khi đảo 3 bị ghi “Nham Thạch”. Hai nguồn tên không đồng nhất khiến tên đảo trùng/sai khi chuyển giữa các view.
- **“CHIẾN DỊCH PvE …/30” hiện cả tab:** `Assets/_Project/Scripts/UI/CampaignPanelController.cs:205–210` gán `headerStarsText` mỗi lần `RefreshView()` mà không kiểm tra view/tab đang hiển thị. Khi controller dùng chung campaign và boss exploration, tiêu đề campaign vẫn được set ngoài tab Campaign.
- **Rank trong Thám hiểm:** builder tạo dropdown và dòng Rank tại `UI13ExplorationRoomBossBuilder.cs:218–227`, `:339–342`. Controller `RoomBossExplorationController.cs:316–346` tạo dữ liệu rank giả cố định; `:327` tính điểm theo index đảo. Đây là nguyên nhân Rank không phản ánh dữ liệu xếp hạng thật. Ngoài ra, ánh xạ island-to-monster ở `:74–80` cho thấy đảo 3 dùng IDs 13–15, đảo 4 dùng 10–12, đảo 5 dùng 7–9—không khớp trật tự đảo được đặt tên tại builder.

**Cách sửa chuẩn:** thống nhất một bảng tên/ID đảo cho Campaign, dropdown Rank và monster mapping; chỉ cập nhật header PvE khi tab Campaign được chọn; thay dữ liệu mẫu Rank bằng nguồn dữ liệu rank đúng. Builder UI05 là World Boss lobby, không phải nguồn gây ba lỗi trên.

## 3. Hoạt động / asset khung

- `Assets/_Project/Editor/UI14ExplorationActivitiesBuilder.cs:50–62` lấy sprite dùng chung; `:96`, `:109`, `:139` dùng `bgr_round_7` làm khung PopupActivityHub, PopupHunting và PopupMaterialAction. `:99–101` dùng `action_1/2/3` làm nút hoạt động; `:113`, `:122`, `:143`, `:152` dùng `bgr_chat` cho các panel phụ.
- `:234–239` tạo Image thường, không tự đặt `Image.Type.Sliced`; helper `CreateSliced` ở `:226–231` mới đặt Sliced. `:289–295` chỉ load sprite theo path, không xác nhận asset tương ứng là đúng loại/nine-slice.
- `Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs:156–164`, `:203–220` tiếp tục dựng row và border bằng các sprite được inject; nếu sprite gốc sai hoặc không được slice đúng thì khung hàng cũng sai.

**Asset gốc được code tham chiếu trong MetaBomb_Exported:**
- Popup: `common/background/bgr_round_7.png`
- Hub: `actionscene/action_1.png`, `actionscene/action_2.png`, `actionscene/action_3.png`
- Panel phụ: `roomscene/bgr_chat.png`, `common/background/bgr_content_21.png`
- Hàng/item: `equipscene/bgr_item_lable.png`, `common/border/round_border1.png`, `effect/mask_round.png`, `common/item_gold.png`
- World Boss của UI05: `common/background/bgr_content_21.png`, `common/background/bgr_round_7.png` tại `Assets/_Project/Editor/UI05CampaignWorldBossBuilder.cs:255–264`.

**Cách sửa chuẩn:** đối chiếu đúng ảnh gốc các path trên với asset đang dùng trong project, giữ khung nền dạng Sliced/nine-slice, còn artwork/nút dùng Simple + preserve aspect phù hợp. `PopupWorldBoss` không được tạo trong UI14; hub chỉ điều hướng sang `lobby.OpenWorldBossPanel()` (`ExplorationActivitiesController.cs:79`), nên khung World Boss cần kiểm tra ở UI05.

## 4. Sảnh: nền/phần thừa, Túi đồ, submenu dưới

- `Assets/_Project/Editor/LobbyHinh1FixBuilder.cs:88–128` dựng `extraMenuDrawer` ở kích thước `304×336`, vị trí `(472,-66)`, tô nền xanh đậm, grid 2 cột × 5 nút. Nếu submenu bị dư nền/đè xuống dưới, các tọa độ và kích thước cố định này là điểm cần so với Hình_1; code không giới hạn/clamp drawer theo vùng an toàn màn hình.
- `Assets/_Project/Scripts/UI/LobbySceneController.cs:308–309` chỉ bật/tắt drawer, không tính lại vị trí theo viewport; `:287` và `:377` đóng drawer khi ẩn menu/đóng panel.
- “Túi đồ”: `Assets/_Project/Editor/UI01LobbyHinh1Builder.cs:158` tạo `BagIconBtn`; `:504` đặt icon `inventory.png` tại `(315,-282)` cỡ `58`, nhãn “Túi đồ”. Đây là điểm gốc cần so với ảnh layout Sảnh; `LobbyHinh1FixBuilder` không chỉnh nút này.
- `LobbyHinh1FixBuilder.cs:52–61` chỉnh BottomChatBox, `:65–75` đổi nhãn hai nút, có thể góp phần gây “phần thừa” nếu các vị trí đang không khớp layout thực tế.

**Cách sửa chuẩn:** căn lại drawer và BottomChatBox theo layout gốc, bảo đảm drawer không vượt canvas; kiểm tra vị trí/anchor icon Túi đồ đối chiếu Hình_1 và asset `UI_Original` trước khi đổi kích thước hoặc tọa độ.
