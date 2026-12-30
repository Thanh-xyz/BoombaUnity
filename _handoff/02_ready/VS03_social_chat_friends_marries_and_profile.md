# VS03 — Tương Tác Xã Hội & Hồ Sơ Cá Nhân (Vertical Slice: UI YAML + Logic + Test)

> **Loại gói:** Vertical Slice #3 (**UI YAML gốc + Logic C# chuẩn gốc + Kiểm thử Play Mode chung 1 gói**).  
> **Mục tiêu:** Xây dựng trọn vẹn **Chat (`PopupChat`)**, **Bạn Bè & Kết Hôn (`FriendsPopup`, `PopupGiveAGift`, `PopupMarries`)**, và **Hồ Sơ Cá Nhân (`InfoPlayerCommon`, `PopupChangeAvatar`, `PopupChangeName`)** dựa 100% trên asset, tọa độ YAML, `item_marries.txt` và logic gốc APK 2018 — **không dữ liệu giả, không tặng quà / cầu hôn miễn phí**.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/VS03_report.md`.  
> **Nguồn chuẩn:**
> - YAML gốc: `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/chat/PopupChat.prefab`, `common/{FriendsPopup,PopupChangeName}.prefab`, `friends/ItemFriend.prefab`, `marries/{PopupMarries,PopupGiveAGift}.prefab`, `homescene/{InfoPlayerCommon,PopupChangeAvatar}.prefab`.
> - Logic gốc C# 2018: `PopupChat.cs`, `FriendController.cs`, `PopupMarries.cs`, `PopupGiveAGift.cs`, `InfoPlayerCommonController.cs`, `PopupChangeAvatarController.cs`, `PopupChangeName.cs`.
> - Database thật: `Assets/BoomBaAssets/Database/item_marries.txt` (6 quà tặng: `31 Iphone`, `32 Ipad`, `33 Macbook`, `34 Gấu bông`, `35 Nước hoa`, `36 Hoa`).

---

## 0. Kiểm tra tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Toàn bộ **123 unique sprites** đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`:
- **Chat:**
  - `UI_Original/chat/`: `chat_me.png`, `chat_other.png`, `chat_clan_notify.png`, `help.png`
  - `UI_Original/common/icon/loa.png`, `UI_Original/lobby_icons/chat.png`
  - `UI_Original/common/background/`: `bgr_round_7.png`, `bgr_content_21.png`, `bgr_content_22.png`
  - `UI_Original/common/tab/`: `tab_3_on.png`, `tab_3_off.png`
- **Bạn bè & Kết hôn:**
  - `UI_Original/friends/`: `bgr_cauhon.png`, `bgr_label.png`, `diamond_ring.png`, `gold_ring.png`, `marry.png`, `divorce.png`, `give_a_gift.png`, `option_on.png`, `option_off.png`, `relationship_btn.png`, `avatar_boy.png`
  - `UI_Original/homescene/btn_add_friend.png`
  - `UI_Original/common/button/`: `btn_report.png`, `btn_type1_1.png`, `btn_type1_3.png`, `btn_type1_5.png`, `btn_close_1.png`
  - `UI_Original/common/background/`: `bgr_round_1.png`, `bgr_content_1.png`, `bgr_content_3.png`, `bgr_content_16.png`
  - `UI_Original/common/tab/tab_3_2_on.png`, `UI_Original/common/notification.png`
- **Hồ sơ, Đổi Avatar & Đổi Tên:**
  - `UI_Original/useravatar/ico_avatar_0.png` .. `ico_avatar_32.png` (33 avatar)
  - `UI_Original/avataricon/`: `avatar_border.png`, `Title.png`
  - `UI_Original/roomscene/`: `bgr_info.png`, `bgr_title.png`
  - `UI_Original/setting/vip.png`
  - `UI_Original/common/other/bgr_lvl_2.png`
  - `UI_Original/common/progress/`: `progress_bar4.png`, `progress_bar5.png`
  - `UI_Original/common/background/`: `bgr_content_2.png`, `bgr_content_10.png`
  - `UI_Original/loginscene/`: `popup1.png`, `btn_1.png`
  - `UI_Original/common/titlerankname/Rank_1.png` .. `Rank_7.png`
  - `UI_Original/rank/rank_1.png` .. `rank_34.png`
  - `UI_Original/common/icon/`: `trophy.png`, `gem.png`
  - `UI_Original/equipscene/bgr_label.png`

---

## Phần A — Logic Cốt Lõi (`Assets/_Project/Scripts/Core/`)

### A1. Mở rộng `GameSessionConfig.cs`
Thêm vào [GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs):
```csharp
private const string KeyAvatarIconId = "BoomBa_AvatarIconId";

public static int SelectedAvatarIconId
{
    get => Mathf.Clamp(PlayerPrefs.GetInt(KeyAvatarIconId, 0), 0, 32);
    set { PlayerPrefs.SetInt(KeyAvatarIconId, Mathf.Clamp(value, 0, 32)); PlayerPrefs.Save(); }
}
```

### A2. Tạo mới `Assets/_Project/Scripts/Core/SocialManager.cs`
1. **Chat (`ChatChannel`: `World = 0`, `Clan = 1`, `Room = 2`, `System = 3`):**
   - Model `ChatMessageEntry`: `string senderName`, `int avatarId`, `string text`, `bool isMe`, `string timestamp`.
   - Khởi tạo sẵn vài tin nhắn chào mừng ở kênh Thế giới & Bang hội.
   - `public static int SpeakerCount` (`Loa`, mặc định `3`, persisted `PlayerPrefs`).
   - `public static event Action<ChatChannel> OnChatUpdated;`
   - `public static bool SendChat(ChatChannel channel, string text)` — từ chối chuỗi rỗng/khoảng trắng; cắt tối đa 120 ký tự; thêm tin nhắn của người chơi và gọi `OnChatUpdated?.Invoke(channel)`.
2. **Bạn bè (`MaxFriends = 100`):**
   - Model `FriendEntry`: `int id`, `string name`, `int avatarId`, `int level`, `int rankId`, `int trophy`, `int intimacy`, `bool isOnline`, `bool isSpouse`.
   - Khởi tạo mặc định (lưu bền vững `PlayerPrefs` JSON):
     - **4 bạn bè** (`BôngXinh`, `HỏaLong`, `TíLùnMaster`, `SúnNgơPro`)
     - **3 lời mời kết bạn** (`IncomingRequests`: `LôiĐế`, `BăngTâm`, `GàConVN`)
     - **4 người chơi gợi ý/tìm kiếm** (`BãoCát`, `ĐộcVương`, `KimCương99`, `BomberPro`)
   - API:
     - `public static List<FriendEntry> GetFriends()`
     - `public static List<FriendEntry> GetIncomingRequests()`
     - `public static List<FriendEntry> SearchUsers(string query)`
     - `public static FriendEntry GetFriendById(int id)`
     - `public static bool AcceptFriendRequest(int id)` (giảm request, thêm vào danh sách bạn)
     - `public static bool RejectFriendRequest(int id)`
     - `public static bool AddFriendFromSearch(int id)` (thêm trực tiếp vào bạn bè khi offline)
     - `public static bool RemoveFriend(int id)` (nếu là vợ/chồng thì gọi `Divorce()`)
3. **Tặng quà (`item_marries.txt`) & Kết hôn (`PopupMarries`):**
   - Parse `Assets/BoomBaAssets/Database/item_marries.txt` (bọc `{"items":...}` cho Unity `JsonUtility`) → 6 `MarryGiftEntry { int id; string name; int value; int rank; }`:
     - `36 Hoa` (`value=1, rank=1`) → `100 Gold`
     - `34 Gấu bông` (`value=5, rank=1`) → `500 Gold`
     - `35 Nước hoa` (`value=10, rank=2`) → `1,000 Gold`
     - `31 Iphone` (`value=50, rank=3`) → `50 Gem`
     - `32 Ipad` (`value=100, rank=4`) → `100 Gem`
     - `33 Macbook` (`value=500, rank=5`) → `500 Gem`
   - `public static IReadOnlyList<MarryGiftEntry> GetMarryGifts()`
   - `public static bool IsGiftGoldCost(MarryGiftEntry g)` → `g.rank <= 2`
   - `public static int GetGiftCost(MarryGiftEntry g)` → `g.rank <= 2 ? g.value * 100 : g.value`
   - `public static bool TrySendGift(int friendId, int giftId, out string msg)` — trừ thật bằng `PlayerEconomy.TrySpendGold`/`TrySpendGem`, tăng `friend.intimacy += gift.value`.
   - `public static int SpouseFriendId` & `public static int SpouseRingType` (`-1` = chưa kết hôn, `0` = Nhẫn Vàng, `1` = Nhẫn Kim Cương).
   - `public static bool TryProposeMarriage(int friendId, int ringOption, string proposalMsg, out string msg)`:
     - `ringOption == 0` (Nhẫn Vàng): **`1,000 Gem`**.
     - `ringOption == 1` (Nhẫn Kim Cương): **`10,000 Gem`**.
     - Yêu cầu: `proposalMsg` không rỗng, chưa kết hôn (`SpouseFriendId <= 0`), `friend.intimacy >= 10`, đủ Gem (`PlayerEconomy.TrySpendGem(cost)`). Thành công: gán `SpouseFriendId = friendId`, `SpouseRingType = ringOption`, `friend.isSpouse = true`, `friend.intimacy += 50`.
   - `public static void Divorce()` — xóa trạng thái kết hôn cleanly.
4. **Đổi tên & Đổi Avatar:**
   - `public static bool TryChangeName(string newName, out string msg)` — trim, yêu cầu `2..16` ký tự, cập nhật `GameSessionConfig.PlayerName`.
   - `public static void SetAvatarIcon(int avatarId)` — cập nhật `GameSessionConfig.SelectedAvatarIconId`.

---

## Phần B — Giao Diện Chuẩn YAML Gốc (`Assets/_Project/Scripts/UI/` + Editor Builder)

### B1. `ChatPopupController.cs` (chuẩn `PopupChat.prefab` — `1030×600`)
- Khung `bgr_round_7.png`, nút đóng `btn_close_1.png`, 4 tab `tab_3_on/off.png` (`Thế giới`, `Bang hội`, `Phòng`, `Hệ thống`).
- `ScrollView` (`bgr_content_21.png`) sinh bubble `ItemChat`:
  - `Me`: `chat_me.png` căn phải, tên + `ico_avatar_{id}.png` + `avatar_border.png`.
  - `Other`: `chat_other.png` căn trái, tên + avatar.
- Thanh `Input` đáy: `Loa` (`loa.png` + số lượng), `InputField` (`bgr_content_22.png`), nút `Gửi` (`btn_1.png`), kèm 3 nút câu chat nhanh.
- Nối trực tiếp từ nút **`CHAT`** ở dock đáy `LobbyScene`.

### B2. `FriendsAndMarryController.cs` (chuẩn `FriendsPopup.prefab` `960×584` + `PopupGiveAGift.prefab` + `PopupMarries.prefab` `660×510`)
- **`FriendsPopup`**:
  - Khung `bgr_round_1.png` + `bgr_content_1.png` + `btn_close_1.png`.
  - 3 tab (`tab_3_2_on.png`): **`Bạn bè`**, **`Lời mời`** (chấm đỏ `notification.png` khi có request), **`Thêm bạn`**.
  - Hiển thị giới hạn `"{count}/100"`.
  - Hàng `ItemFriend`: avatar tròn, tên, cấp, biểu tượng rank, điểm thân mật, nút `Xem` (mở `InfoPlayerCommon`), `Tặng quà` (mở `PopupGiveAGift`), `Xóa` (hoặc `Đồng ý`/`Từ chối` ở tab Lời mời).
  - Tab Thêm bạn: `InputField` (`bgr_content_3.png`) + nút `Tìm` (`btn_type1_1.png`) + nút `Kết bạn`.
- **`PopupGiveAGift`**: hiện đủ **6 quà** từ `item_marries.txt` kèm giá thật (`Gold`/`Gem`) và `+value Thân mật`.
- **`PopupMarries`** (`660×510`, `bgr_content_16.png`): `InputMsg` (`bgr_cauhon.png`), `RingGold` (`gold_ring.png`, `1000 Gem`, `option_on/off.png`) vs `RingDiamond` (`diamond_ring.png`, `10000 Gem`), nút `Gửi` (`btn_type1_1.png`) & `Hủy` (`btn_1.png`).

### B3. `PlayerProfileController.cs` (chuẩn `InfoPlayerCommon.prefab` `950×600` + `PopupChangeAvatar.prefab` `770×550` + `PopupChangeName.prefab` `550×350`)
- **`InfoPlayerCommon`**: dùng chung cho **Hồ sơ bản thân** (bấm Avatar góc trên trái Lobby) VÀ **Hồ sơ bạn bè**:
  - Trái (`Info`, `421×425`, `bgr_info.png`): Avatar + `avatar_border.png` (bấm khi xem bản thân → mở `PopupChangeAvatar`), Tên + nút `Đổi tên` (chỉ khi bản thân → mở `PopupChangeName`), ID, `vip.png`, `Level` + thanh EXP (`progress_bar4/5.png`, `bgr_lvl_2.png`), `SkeletonGraphic` Hero.
  - Phải (`PanelRank`, `355×393`, `bgr_content_10.png`): `Rank_{tier}.png`, `rank_{id}.png`, `Trophy`, `Số trận thắng`, `Chuỗi thắng`, `Bang hội` (đọc an toàn từ `PlayerPrefs.GetInt("BoomBa_Clan_Has", 0) == 1 ? PlayerPrefs.GetString("BoomBa_Clan_Name", "Chưa có") : "Chưa có"` để không phụ thuộc cứng vào thứ tự chạy `VS02`).
  - Khi xem Bạn bè: hiện điểm `Thân mật`, nút `Tặng quà` (`give_a_gift.png`), `Cầu hôn` (`marry.png`), `Ly hôn` (`divorce.png`).
- **`PopupChangeAvatar`** (`770×550`, `bgr_round_1.png`): lưới **33 `ico_avatar_0..32.png`**; chọn là lưu `SelectedAvatarIconId` và cập nhật ngay Avatar trên Lobby.
- **`PopupChangeName`** (`550×350`, `loginscene/popup1.png`): tên hiện tại, `InputField` (`bgr_content_2.png`), nút `Đổi tên` (`btn_1.png`).

### B4. Cập nhật `LobbySceneController.cs` & Editor Builder `SocialAndProfileBuilder.cs`
- Thêm vào [LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):
  - `public Button chatDockButton;`, `public Button friendsButton;`, `public Button profileAvatarButton;`
  - `public Sprite[] userAvatarSprites;` (33 icon `ico_avatar_0..32.png`)
  - `public ChatPopupController chatPopup;`, `public FriendsAndMarryController friendsPanel;`, `public PlayerProfileController profilePanel;`
  - `OpenChatPopup()`, `OpenFriendsPanel()`, `OpenMyProfile()`, và ẩn tất cả trong `CloseAllSubPanels()`.
  - Trong `RefreshAll()`: nếu `userAvatarSprites` đủ, cập nhật `avatarPortraitImage.sprite` theo `GameSessionConfig.SelectedAvatarIconId` (thay vì luôn dùng portrait hero).
- Tạo `Assets/_Project/Scripts/Editor/SocialAndProfileBuilder.cs` với MenuItem **`[MenuItem("BoomBa/Vertical Slices/Build VS03 Social & Profile")]`** (idempotent): dựng đủ 7 popup trong `LobbyScene.unity`, gắn sprite, nối nút `CHAT`, `Bạn bè`, và `Avatar` góc trên trái, rồi lưu scene.

---

## Phần C — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 5 kịch bản trong Play Mode (`LobbyScene`), ghi kết quả vào `_handoff/03_done/VS03_report.md`:
1. **Test 1 — Chat:** Mở `PopupChat` từ nút `CHAT`, gửi chuỗi rỗng (bị chặn), gửi `"Hello BoomBa!"` ở kênh Thế giới → xuất hiện đúng tin nhắn của mình.
2. **Test 2 — Bạn Bè:** Mở `FriendsPopup`, chấp nhận 1 lời mời kết bạn (`AcceptFriendRequest`) → số bạn `+1`, số lời mời `-1`; tìm kiếm & xóa bạn hoạt động sạch.
3. **Test 3 — Tặng Quà & Kết Hôn Thật (`item_marries.txt`):** Xác nhận load đủ **6 quà**. Tặng `"Hoa"` (trừ đúng `100 Gold`, `intimacy +1`) và `"Nước hoa"` (trừ đúng `1,000 Gold`, `intimacy +10`). Cầu hôn khi thiếu Gem trả `false` (vì Gem khởi tạo mặc định là `500`); sau đó cấp tạm `PlayerEconomy.AddGem(1000)` để test cầu hôn Nhẫn Vàng trừ đúng **`1,000 Gem`**, `SpouseFriendId` cập nhật & `intimacy +50`. Gọi `Divorce()` reset sạch.
4. **Test 4 — Đổi Avatar:** Mở `PopupChangeAvatar`, chọn `ico_avatar_5` → `SelectedAvatarIconId == 5`, `LobbySceneController.RefreshAll()` cập nhật đúng avatar góc trên trái.
5. **Test 5 — Đổi Tên & Hồ Sơ:** `TryChangeName("")` trả `false`; `TryChangeName("ProBomber")` cập nhật `GameSessionConfig.PlayerName` và UI Lobby.

Chụp **3 ảnh xác minh**:
- `VS03_chat_popup.png` (`PopupChat` kênh Thế giới)
- `VS03_friends_and_marries.png` (`FriendsPopup` + `PopupMarries`)
- `VS03_profile_and_avatar.png` (`InfoPlayerCommon` + `PopupChangeAvatar`)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/VS03_report.md`.
