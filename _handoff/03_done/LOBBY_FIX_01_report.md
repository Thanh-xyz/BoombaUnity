# Báo cáo hoàn thành LOBBY_FIX_01 — Khôi Phục Đúng Bố Cục Thanh Đáy & Cột Trái/Phải Theo Ảnh Gốc `Hinh_1.png`

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **4/4 PASS**

---

## 1. Các thay đổi đã thực hiện (1 file runtime C# + 1 Editor Builder)

1. **[LobbyHinh1FixBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/LobbyHinh1FixBuilder.cs):**
   - Đã chạy menu `BoomBa/Fix/Apply Lobby Hinh1 Bottom Bar Fix 01` trên `LobbyScene.unity`.
   - **Xóa sạch 5 nút lẻ sai bố cục `Hinh_1.png`:** `VS02_BtnClan`, `VS03_BtnFriends`, `VS04_BtnEvent`, `VS04_BtnFirstRecharge`, `VS04_BtnQuickMenu`.
   - **Đưa `BottomChatBox` về đúng tọa độ gốc `Hinh_1.png`:** `anchoredPosition = (-335, -285)`, `sizeDelta = (550, 88)` — nằm thẳng hàng ngang với `BottomDock` bên phải, không còn đè `Online Nhận quà` hay 3 thẻ Spine.
   - **Sửa đúng nhãn 2 cột:** Cột phải slot 3 (`clan.png`) → **`"Bang hội"`**; Cột trái slot 3 → **`"Sự kiện"`**.
   - **Giữ trọn 100% tính năng trong `extraMenuDrawer` (nút tròn xanh `MenuToggleBtn`):** Mở rộng drawer (`304×336`, lưới 2 cột `134×54`, nền xanh đậm `alpha 0.96`), thêm đủ 5 nút mới (`Drawer_FriendsBtn` *"Bạn bè"*, `Drawer_MailBtn` *"Hộp thư"*, `Drawer_FirstRechargeBtn` *"Nạp đầu"*, `Drawer_QuickMenuBtn` *"Trưởng thành"*, `Drawer_SlotMachineBtn` *"Slot Machine"*) cùng 5 nút cũ (`Cài Đặt`, `Chế Tạo`, `Thời Trang`, `Pet Ăn`, `Đăng Xuất` — tổng **10 nút**).
2. **[LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):**
   - Thêm 2 field `drawerMailButton` & `drawerSlotMachineButton`.
   - Nối `slotMachineButton` (Cột trái slot 3) mở `eventPanel`, `mailButton` (Cột phải slot 3) mở `clanPanel`, `drawerMailButton` mở `mailPanel`, `drawerSlotMachineButton` mở `slotMachinePanel`.
   - Giữ nguyên `menuToggleButton` gọi `ToggleExtraMenu()`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Xóa sạch 5 nút lẻ đáy trái** | **PASS** | `stillFound=0/5`. |
| 2 | **Tọa độ `BottomChatBox` chuẩn `Hinh_1.png`** | **PASS** | `pos=(-335.00, -285.00)`, `size=(550.00, 88.00)`. |
| 3 | **Nhãn, wiring & `extraMenuDrawer`** | **PASS** | `mailLbl='Bang hội'(clan=True)`, `slotLbl='Sự kiện'(event=True)`, `drawerOpen=True`, `foundNew=5/5`, `totalBtns=10`. |
| 4 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [LOBBYFIX01_hinh1_clean_lobby.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/LOBBYFIX01_hinh1_clean_lobby.png) (sao lưu tại [_handoff/03_done/screenshots/LOBBYFIX01_hinh1_clean_lobby.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/LOBBYFIX01_hinh1_clean_lobby.png))
- [LOBBYFIX01_extra_menu_drawer.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/LOBBYFIX01_extra_menu_drawer.png) (sao lưu tại [_handoff/03_done/screenshots/LOBBYFIX01_extra_menu_drawer.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/LOBBYFIX01_extra_menu_drawer.png))
