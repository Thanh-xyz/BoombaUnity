# Báo Cáo Hoàn Thành — VS03 (Tương Tác Xã Hội & Hồ Sơ Cá Nhân)

- **Ngày hoàn thành:** 2026-12-29
- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, 5/5 kịch bản Play Mode `PASS`, đủ 3 ảnh xác minh)
- **Scene chỉnh sửa:** `Assets/_Project/Scenes/LobbyScene.unity`

---

## 1. Phần A — Logic Cốt Lõi (`Assets/_Project/Scripts/Core/`)

1. **[GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs)**
   - Bổ sung `SelectedAvatarIconId` (`0..32`, lưu bền vững qua `BoomBa_AvatarIconId`).

2. **[SocialManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/SocialManager.cs)** (tạo mới)
   - **Chat 4 kênh** (`World`, `Clan`, `Room`, `System`), `SpeakerCount` (`Loa`, mặc định `3`), `OnChatUpdated`, `SendChat(channel, text)` (chặn chuỗi rỗng, cắt tối đa 120 ký tự).
   - **Bạn bè (`MaxFriends = 100`)**: 4 bạn mặc định, 3 lời mời kết bạn, 4 người chơi gợi ý/tìm kiếm; lưu bền vững bằng JSON trong `PlayerPrefs`; hỗ trợ `AcceptFriendRequest`, `RejectFriendRequest`, `SearchUsers`, `AddFriendFromSearch`, `RemoveFriend` (tự động `Divorce()` nếu xóa vợ/chồng).
   - **Tặng quà (`item_marries.txt`)**: parse đủ **6 quà** (`36 Hoa: 100G/+1`, `34 Gấu bông: 500G/+5`, `35 Nước hoa: 1,000G/+10`, `31 Iphone: 50 Gem/+50`, `32 Ipad: 100 Gem/+100`, `33 Macbook: 500 Gem/+500`), trừ thật `Gold`/`Gem` qua `PlayerEconomy`.
   - **Kết hôn & Ly hôn**: `TryProposeMarriage` (Nhẫn Vàng `1,000 Gem` / Nhẫn Kim Cương `10,000 Gem`, kiểm tra lời cầu hôn không rỗng, chưa kết hôn, `intimacy >= 10`, trừ thật Gem, cộng `+50` Thân mật) và `Divorce()`.
   - **Đổi tên & Avatar**: `TryChangeName` (`2..16` ký tự) và `SetAvatarIcon(0..32)`.

---

## 2. Phần B — Giao Diện Chuẩn YAML Gốc & Editor Builder

1. **[ChatPopupController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ChatPopupController.cs)** — `PopupChat` (`1030×600`): 4 tab kênh, bubble trái/phải (`chat_me.png`/`chat_other.png`) kèm avatar + viền, 3 câu chat nhanh, `Loa`, `InputField` & nút `GỬI`.
2. **[FriendsAndMarryController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/FriendsAndMarryController.cs)** — `FriendsPopup` (`960×584`, 3 tab `Bạn bè / Lời mời / Thêm bạn` + chấm đỏ + `count/100`), `PopupGiveAGift` (6 quà `item_marries.txt`), `PopupMarries` (`660×510`, Nhẫn Vàng `1,000 Gem` vs Nhẫn Kim Cương `10,000 Gem`).
3. **[PlayerProfileController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/PlayerProfileController.cs)** — `InfoPlayerCommon` (`950×600`, dùng chung cho bản thân & bạn bè, đọc tên Bang an toàn từ `PlayerPrefs`, có Hero Spine, nút Tặng quà/Cầu hôn/Ly hôn khi xem bạn), `PopupChangeAvatar` (`770×550`, lưới 33 avatar `ico_avatar_0..32`), `PopupChangeName` (`550×350`).
4. **[LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs)** & **[SocialAndProfileBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Editor/SocialAndProfileBuilder.cs)**:
   - MenuItem `BoomBa/Vertical Slices/Build VS03 Social & Profile` (idempotent), nối nút `CHAT`, nút `Bạn Bè`, và click Avatar góc trên trái Lobby → mở Hồ Sơ; cập nhật `avatarPortraitImage` theo `SelectedAvatarIconId`.

---

## 3. Kết Quả Kiểm Thử Play Mode (5/5 PASS)

| Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|
| **Test 1 — Chat** | **PASS** | Mở `PopupChat` (`open=True`), gửi chuỗi rỗng bị chặn (`emptyBlocked=True`), gửi `"Hello BoomBa!"` ở kênh Thế giới xuất hiện đúng tin nhắn `isMe=True`. |
| **Test 2 — Bạn Bè** | **PASS** | `AcceptFriendRequest` tăng số bạn `+1` & giảm lời mời `-1`; `SearchUsers("BãoCát")` tìm đúng; `RemoveFriend` xóa sạch. |
| **Test 3 — Tặng Quà & Kết Hôn Thật** | **PASS** | Load đủ **6 quà** từ `item_marries.txt`; tặng `Hoa` + `Nước hoa` trừ đúng `1,100 Gold` & tăng `+11` Thân mật; cầu hôn khi có `500 Gem` bị chặn (`poorFail=True`); sau khi có đủ Gem cầu hôn Nhẫn Vàng trừ đúng **`1,000 Gem`**, `SpouseFriendId` cập nhật & `+50` Thân mật; `Divorce()` reset sạch. |
| **Test 4 — Đổi Avatar** | **PASS** | Chọn `ico_avatar_5` → `SelectedAvatarIconId == 5`, `LobbySceneController.RefreshAll()` cập nhật đúng sprite avatar góc trên trái. |
| **Test 5 — Đổi Tên & Hồ Sơ** | **PASS** | `TryChangeName("")` trả `False`; `TryChangeName("ProBomber")` cập nhật `GameSessionConfig.PlayerName` và `lobby.playerNameText == "ProBomber"`. |

- **Unity Console:** `0 errors`.

---

## 4. Ảnh Xác Minh

- [VS03_chat_popup.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VS03_chat_popup.png)
- [VS03_friends_and_marries.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VS03_friends_and_marries.png)
- [VS03_profile_and_avatar.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VS03_profile_and_avatar.png)
