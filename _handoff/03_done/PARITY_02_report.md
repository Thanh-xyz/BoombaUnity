# Báo Cáo Hoàn Thành — PARITY_02 (Chuẩn Hóa UI 5 Popup Sảnh Giống Game Gốc)

- **Ngày hoàn thành:** 2026-12-29
- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, 5/5 kịch bản Play Mode `PASS`, đủ 4 ảnh xác minh)
- **Scene chỉnh sửa:** `Assets/_Project/Scenes/LobbyScene.unity`

---

## 1. 5 Lỗi Đã Sửa Dứt Điểm

1. **`PopupGateBoss`** ([CampaignPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/CampaignPanelController.cs) + [LobbyParityPolishBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Editor/LobbyParityPolishBuilder.cs)):
   - Dời `monsterAvatarRow` lên đúng khung `"Đối thủ:"` (`y = +52`), tách hoàn toàn khỏi hàng phần thưởng `"Bạn có thể nhận:"`.
   - Nối text đối thủ tĩnh `"Boss01 + Quái Rừng"` vào `campaignPanel.opponentInfoText` và cập nhật động theo `MonsterSpawner.GetStageData(_selectedStageId)`.
   - Tắt nền trắng gắt (`Mask.showMaskGraphic = false`) và đổi hộp nền sang kem ấm `bgr_content_2.png` (`#F2E4C8`).
2. **`PopupEvent`** ([EventPopupController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/EventPopupController.cs)):
   - Thay `event_doing.png` (chứa chữ đỏ `"Đang làm"` in đè lên tiêu đề tab) bằng `bgr_content_17.png` hạ sắc nhẹ cho 3 tab chưa chọn; tab đang chọn dùng `event_focus.png` sáng sạch.
3. **`QuickMenu`** ([QuickMenuPopupController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/QuickMenuPopupController.cs)):
   - Thu gọn chiều cao nút danh mục (`40px`, spacing `4px`) để cột trái hiển thị đủ **9/9 danh mục** (`Vàng → Cúp`).
   - Đổi chữ tab đang chọn sang trắng sáng `#FFFFFF` kèm viền đen `Outline(1.4f, -1.4f)` trên nền xanh đậm.
4. **`PopupChat`** ([ChatPopupController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ChatPopupController.cs)):
   - Đổi màu chữ tin nhắn bubble `Me` sang **nâu đậm `#3A2410`** (không outline trắng) và thêm padding phải `-22px` tránh chạm avatar.
5. **`PopupFirstRecharge`** ([LobbyParityPolishBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Editor/LobbyParityPolishBuilder.cs)):
   - Dời checkbox `"Không thông báo hôm nay"` sang phải (`x = -200`), ra khỏi cụm kim cương xanh, và thêm nền pill tối mờ `0.55f` để đọc rõ 100%.

---

## 2. Kết Quả Kiểm Thử Play Mode (5/5 PASS)

| Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|
| **Test 1 — `PopupGateBoss` không đè & đúng tên Boss** | **PASS** | Đảo 7 Siêu Khó → `opponentInfoText == "Đội hình Đáy biển 1 (2 quái)..."`, `monsterAvatarRow.y = 52`. |
| **Test 2 — `PopupEvent` tab sạch sẽ** | **PASS** | 3 tab chưa chọn không dùng `event_doing.png` (`noEventDoingOverlap=True`). |
| **Test 3 — `QuickMenu` đủ 9 danh mục & chữ rõ** | **PASS** | `cats=9` (đủ `Vàng → Cúp`), chữ tab active màu trắng sáng (`whiteActive=True`). |
| **Test 4 — `PopupChat` bubble `Me` dễ đọc** | **PASS** | Tin nhắn gửi ở kênh Thế giới dùng màu chữ nâu đậm (`darkBrown=True`, `#3A2410`). |
| **Test 5 — `PopupFirstRecharge` toggle sạch sẽ** | **PASS** | Toggle nằm tại `x=-200` kèm `PARITY02_TogglePill` nền tối mờ. |

- **Unity Console:** `0 errors`.

---

## 3. Ảnh Xác Minh

- [PARITY02_gate_boss_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/PARITY02_gate_boss_clean.png)
- [PARITY02_event_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/PARITY02_event_clean.png)
- [PARITY02_quick_menu_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/PARITY02_quick_menu_clean.png)
- [PARITY02_chat_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/PARITY02_chat_clean.png)
