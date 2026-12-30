# LOBBY_FIX_01 — Khôi Phục Đúng Bố Cục Thanh Đáy & Cột Trái/Phải Sảnh Chính Theo Ảnh Gốc `Hinh_1.png`

> **Quy trình:** Thực thi theo `game-replica-pipeline` (Soi trực tiếp `Screenshot from 2026-12-29 23-08-59.png` đối chiếu 1-1 với ảnh gốc `/home/thanh/Downloads/Hinh_1.png` + kiểm tra builder `UI01`/`VS02`/`VS03`/`VS04` + cổng QA độc lập).
>
> **Số file PNG mới cần copy:** **0**.
>
> **Phạm vi:** **1 Editor builder** (`LobbyHinh1FixBuilder.cs`) + **1 file runtime C#** (`LobbySceneController.cs`).

---

## Nguyên Nhân Gốc Đã Soi Trực Tiếp (`Screenshot 23-08-59.png` vs `Hinh_1.png`)

Trong ảnh gốc **`Hinh_1.png`**:
- **Thanh đáy trái:** CHỈ có **duy nhất `BottomChatBox`** (icon `CHAT` + 2 dòng chat `(TG)`/`(BH)`), nằm **cùng hàng ngang** với `BottomDock` bên phải (`Rương báu`, `Quay may mắn`, `Túi đồ`, `Nâng cấp`, nút tròn xanh `MenuToggleBtn`). **KHÔNG** có 5 nút rời phía dưới!
- **Cột trái (4 icon):** `VIP` → `Điểm danh` → **`Sự kiện`** → `Online Nhận quà`.
- **Cột phải (4 icon):** `Bảng xếp hạng` → `Cửa hàng` → **`Bang hội`** → `Nhiệm vụ`.

**Vì sao `Screenshot 23-08-59.png` bị chồng lấn:**
1. 3 builder `VS02`/`VS03`/`VS04` chèn **5 nút lẻ** (`VS02_BtnClan`, `VS03_BtnFriends`, `VS04_BtnEvent`, `VS04_BtnFirstRecharge`, `VS04_BtnQuickMenu` `"Trưởng Thành"`) xuống đúng vùng `(-435..-35, -295)` của `BottomChatBox`.
2. Sau đó `VISUAL_FIX_01` đẩy `BottomChatBox` lên `y = -225` để né 5 nút đó, khiến `BottomChatBox` **đè ngược lên chữ `Online Nhận quà` và mép dưới của 3 thẻ Spine `THÁM HIỂM / TRANG BỊ / HOẠT ĐỘNG`!**
3. Cột phải slot 3 `(575, -32)` đã dùng đúng icon **`clan.png`** (`UI01LobbyHinh1Builder.cs:472`) nhưng nhãn lại ghi nhầm **`"Hộp thư"`** thay vì **`"Bang hội"`** như `Hinh_1.png`.

---

## Bước 1 — Tạo Editor Builder `Assets/_Project/Editor/LobbyHinh1FixBuilder.cs`

Menu: `BoomBa/Fix/Apply Lobby Hinh1 Bottom Bar Fix 01`
1. Mở `Assets/_Project/Scenes/LobbyScene.unity`.
2. **Xóa sạch 5 nút lẻ sai bố cục `Hinh_1.png`** (tìm theo tên đệ quy trên toàn scene & `DestroyImmediate` nếu tồn tại):
   - `VS02_BtnClan`
   - `VS03_BtnFriends`
   - `VS04_BtnEvent`
   - `VS04_BtnFirstRecharge`
   - `VS04_BtnQuickMenu`
3. **Đưa `BottomChatBox` về đúng tọa độ gốc `Hinh_1.png` (`UI01LobbyHinh1Builder.cs:490`):**
   - `anchoredPosition = new Vector2(-335f, -285f)`
   - `sizeDelta = new Vector2(550f, 88f)`
   *(Nằm thẳng hàng ngang với `BottomDock` phải, không còn đè `Online Nhận quà` hay 3 thẻ Spine!)*
4. **Sửa nhãn Cột phải slot 3 `(575, -32)` (trên GameObject của `lobby.mailButton`, vốn đang dùng `clan.png`):**
   - Đổi `Text` con từ `"Hộp thư"` → **`"Bang hội"`**.
5. **Giữ trọn 100% tính năng trong `extraMenuDrawer` (nút tròn xanh `menuToggleButton` → `ToggleExtraMenu()`):**
   - **KHÔNG** ghi đè `menuToggleButton` sang `OpenQuickMenuPanel()` (để tránh mất `Cài Đặt`, `Chế Tạo`, `Thời Trang`, `Pet Ăn`, `Đăng Xuất` trong `extraMenuDrawer`!).
   - Bổ sung thêm 5 nút gọn vào `extraMenuDrawer` (nếu chưa tồn tại, đặt thành hàng nút rõ ràng với font trắng trên nền xanh đậm) và gán vào các field sẵn có của `LobbySceneController`:
     - **`Drawer_FriendsBtn`** (`"Bạn bè"`) → `lobby.friendsButton` (`OpenFriendsPanel`)
     - **`Drawer_MailBtn`** (`"Hộp thư"`) → mở `lobby.OpenMailPanel()` (gắn listener runtime trong `LobbySceneController` qua `drawerMailButton` hoặc trong `Start()`, vì `mailButton` giờ mở Bang hội)
     - **`Drawer_FirstRechargeBtn`** (`"Nạp đầu"`) → `lobby.firstRechargeButton` (`OpenFirstRechargePanel`)
     - **`Drawer_QuickMenuBtn`** (`"Trưởng thành"`) → `lobby.quickMenuButton` (`OpenQuickMenuPanel`)
     - **`Drawer_SlotMachineBtn`** (`"Slot Machine"`) → gắn listener mở `lobby.OpenSlotMachinePanel()` (vì `slotMachineButton` giờ mở Sự kiện)
6. **Xóa reference rác** (`clanButton`, `eventButton` nếu trỏ vào nút đã xóa → đặt `null`) và đảm bảo các field panel trên `LobbySceneController` được gán đủ (tìm bằng `FindFirstObjectByType<...>(FindObjectsInactive.Include)` nếu null):
   - `eventPanel` (`EventPopupController`)
   - `firstRechargePanel` (`FirstRechargePopupController`)
   - `quickMenuPanel` (`QuickMenuPopupController`)
   - `clanPanel` (`ClanPanelController`)
7. `EditorSceneManager.MarkSceneDirty(scene)` và `EditorSceneManager.SaveScene(scene)`.

---

## Bước 2 — Sửa Wiring Nút Trong `Assets/_Project/Scripts/UI/LobbySceneController.cs`

1. **Thêm 2 field public tùy chọn** (không phá reference cũ):
   ```csharp
   [Header("LOBBY_FIX_01 Extra Drawer Buttons")]
   public Button drawerMailButton;
   public Button drawerSlotMachineButton;
   ```
2. **Trong `Start()`:**
   - **`slotMachineButton` (Cột trái slot 3 `Sự kiện` tại `(-575, -32)`):**
     ```csharp
     if (slotMachineButton != null)
         slotMachineButton.onClick.AddListener(() =>
         {
             if (eventPanel != null) OpenEventPanel();
             else OpenSlotMachinePanel();
         });
     ```
   - **`mailButton` (Cột phải slot 3 `Bang hội` tại `(575, -32)` dùng icon `clan.png`):**
     ```csharp
     if (mailButton != null)
         mailButton.onClick.AddListener(() =>
         {
             if (clanPanel != null) OpenClanPanel();
             else OpenMailPanel();
         });
     ```
   - **Nối 2 nút trong `extraMenuDrawer`:**
     ```csharp
     if (drawerMailButton != null)
         drawerMailButton.onClick.AddListener(OpenMailPanel);
     if (drawerSlotMachineButton != null)
         drawerSlotMachineButton.onClick.AddListener(OpenSlotMachinePanel);
     ```
   - **Giữ nguyên `menuToggleButton.onClick.AddListener(ToggleExtraMenu);`** (L206–207).

---

## Checklist Xác Minh Bắt Buộc (4 Test + 2 Ảnh + 0 Error)

1. **Test 1 — Đã xóa sạch 5 nút lẻ đáy trái:** Không còn `VS02_BtnClan`, `VS03_BtnFriends`, `VS04_BtnEvent`, `VS04_BtnFirstRecharge`, `VS04_BtnQuickMenu` trong `LobbyScene.unity`.
2. **Test 2 — Tọa độ `BottomChatBox` khớp `Hinh_1.png`:** `anchoredPosition == (-335, -285)`, `sizeDelta == (550, 88)`, thẳng hàng với `BottomDock` và không chồng lên `OnlineRewardBtn` (`(-575, -145)`) hay các thẻ Spine.
3. **Test 3 — Đúng nhãn & không mất bất kỳ tính năng nào:**
   - Slot 3 phải (`mailButton`, icon `clan.png`) mang nhãn `"Bang hội"` và mở `clanPanel` (`OpenClanPanel()`).
   - Slot 3 trái (`slotMachineButton`, icon `event.png`) mang nhãn `"Sự kiện"` và mở `eventPanel` (`OpenEventPanel()`).
   - `menuToggleButton` (`MenuToggleBtn`) vẫn mở `extraMenuDrawer` với đủ nút cũ (`Cài Đặt`, `Chế Tạo`, `Thời Trang`, `Pet Ăn`, `Đăng Xuất`) + 5 nút mới (`Bạn bè`, `Hộp thư`, `Nạp đầu`, `Trưởng thành`, `Slot Machine`).
4. **Test 4 — Unity Console = 0 errors**.
5. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: Toàn màn hình `LobbyScene` khớp 100% `Hinh_1.png` (thanh đáy trái chỉ có `BottomChatBox`, thẳng hàng với `BottomDock` phải, thoáng sạch).
   - Ảnh 2: Bấm nút tròn xanh `MenuToggleBtn` mở `extraMenuDrawer` hiện gọn đầy đủ các tính năng phụ.
6. Ghi báo cáo vào `_handoff/03_done/LOBBY_FIX_01_report.md` và cập nhật `00_BOARD.md`.
