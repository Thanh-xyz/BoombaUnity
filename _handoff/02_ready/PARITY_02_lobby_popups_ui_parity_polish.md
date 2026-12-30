# PARITY_02 — Chuẩn Hóa UI 5 Popup Sảnh (`PopupGateBoss`, `PopupEvent`, `QuickMenu`, `PopupChat`, `PopupFirstRecharge`)

> **Loại gói:** Parity Audit & Polish #2 (**Phát hiện trực tiếp từ ảnh chụp thực tế `DUNGEON01`, `VS03`, `VS04`**).  
> **Mục tiêu:** Sửa dứt điểm **5 lỗi đè chữ / trắng nền / khó đọc** trên 5 popup của `LobbyScene.unity` để UI giống sạch sẽ như game gốc Boom Bá Online.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/PARITY_02_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Toàn bộ sprite cần dùng đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`:
- `common/background/bgr_content_2.png` & `common/background/bgr_content_17.png` (nền kem/nâu ấm thay hộp trắng tinh)
- `event/event_focus.png` (nền tab sự kiện sạch, không có chữ đỏ `"Đang làm"` in đè)

---

## Phần A — 5 Sửa Lỗi UI Chuẩn Gốc

### A1. `PopupGateBoss` (`CampaignPanelController.cs` + `RoomBossExplorationController.cs` + Builder)
*(Lỗi trong `DUNGEON01_island7_stages.png`)*
1. **Dời `monsterAvatarRow` (`ItemAvaMonster`) lên đúng khung `"Đối thủ:"`:**
   - Hiện tại 3 icon quái (`Sét`, `Nước`, `Cây`) bị tụt xuống dưới, **đè thẳng lên hàng icon phần thưởng `"Bạn có thể nhận:"`**.
   - Đặt lại `anchoredPosition` của `monsterAvatarRow` nằm gọn trong khung `"Đối thủ:"` ở phía trên (tách khỏi hàng reward ít nhất `30px`).
2. **Thay text cứng `"Boss01 + Quái Rừng (Khắc Hệ: Lửa +25% DMG)"` bằng dữ liệu thật của ải đang chọn:**
   - Trong `CampaignPanelController.RefreshView()` (hoặc callback sang `RoomBossExplorationController`): `RefreshView()` đã gọi `MonsterSpawner.GetStageData(_selectedStageId)`, nên hãy **tìm trực tiếp `Text` tĩnh trong `PopupGateBoss` ở `LobbyScene.unity`** chứa `"Boss01 + Quái Rừng"` và nối lại động theo tên ải/Boss thật của đảo đang mở!
3. **Bỏ nền trắng tinh ở cột trái & khung phải:**
   - Gán `Mask.showMaskGraphic = false` cho `Viewport` của ScrollView danh sách ải, và thay nền trắng tinh của khung `"Đối thủ:"` / `"Bạn có thể nhận:"` bằng `common/background/bgr_content_2.png` (hoặc `bgr_content_17.png` / màu kem `#F2E4C8`).

### A2. `PopupEvent` (`EventPopupController.cs` + Builder)
*(Lỗi trong `VS04_popup_event.png`)*
- Hiện tại 3 tab chưa chọn dùng sprite `event_doing.png` (có sẵn chữ **`"Đang làm"`** in trên ruy-băng đỏ) làm nền toàn tab, khiến chữ `"Đua Cấp Tân Thủ"`, `"Đua Cúp Đấu Trường"`, `"Điểm Danh 7 Ngày"` **đè trực tiếp lên chữ `"Đang làm"`**.
- Sửa: dùng `common/background/bgr_content_17.png` (hoặc `event_focus.png` hạ tối nhẹ `#A89A8A`) cho các tab chưa chọn, và `event_focus.png` sáng `#FFFFFF` cho tab đang chọn. *(Nếu muốn giữ huy hiệu `"Đang làm"`, thu nhỏ thành ribbon nhỏ ở góc trên trái không chạm chữ tiêu đề!)*

### A3. `QuickMenu` (`QuickMenuPopupController.cs` + Builder)
*(Lỗi trong `VS04_quick_menu.png`)*
1. **Cột trái hiển thị đủ 9/9 danh mục (không bị cắt mục #9 `"Cúp"`):**
   - Giảm chiều cao mỗi nút danh mục xuống `40px` (spacing `4px`), hoặc bọc trong `ScrollRect` có `Mask.showMaskGraphic = false` để thấy rõ đủ `Vàng → Cúp`.
2. **Độ tương phản chữ tab đang chọn:**
   - Tab active (`"Vàng"`) hiện dùng chữ vàng tối trên nền xanh lá đậm rất khó đọc → đổi màu chữ tab active sang **trắng sáng `#FFFFFF`** kèm `Outline` đen (`1.4f, -1.4f`).

### A4. `PopupChat` (`ChatPopupController.cs`)
*(Lỗi trong `VS03_chat_popup.png`)*
- Bubble tin nhắn của người chơi (`chat_me.png`) có nền kem rất sáng nhưng chữ đang màu trắng nên khó đọc và bị dính sát avatar bên phải.
- Sửa màu chữ nội dung `Me` bubble sang **nâu đậm `#3A2410`** (giống game gốc, bỏ hoặc làm mờ outline trắng), và thêm `right padding >= 18px` để chữ không bao giờ chạm avatar.

### A5. `PopupFirstRecharge` (`FirstRechargePopupController.cs` + Builder)
*(Lỗi trong `VS04_first_recharge.png`)*
- Dời checkbox `"Không thông báo hôm nay"` sang phải thêm `+70px` (ra khỏi cụm kim cương xanh dưới chân chú Gà).
- Thêm nền pill mờ `new Color(0f, 0f, 0f, 0.55f)` sau dòng chữ `"Không thông báo hôm nay"` để đọc rõ 100%.

### A6. Editor Builder `Assets/_Project/Scripts/Editor/LobbyParityPolishBuilder.cs`
- MenuItem: **`[MenuItem("BoomBa/Vertical Slices/Build PARITY_02 Lobby Popups UI Polish")]`** (idempotent).
- Thực hiện toàn bộ chỉnh sửa scene trên `Assets/_Project/Scenes/LobbyScene.unity` cho 5 popup ở trên rồi lưu scene (`EditorSceneManager.SaveScene`).

---

## Phần B — Kiểm Thử Tự Động Play Mode (`LobbyScene.unity`) & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/PARITY_02_report.md`:
1. **Test 1 — `PopupGateBoss` không đè & đúng tên Boss:** Mở Đảo 7 (`Đáy biển 1`), xác nhận `monsterAvatarRow` không chồng lên khung phần thưởng (kiểm tra `y`/rect không giao nhau) và text đối thủ không chứa cứng `"Boss01"` / `"Quái Rừng"`.
2. **Test 2 — `PopupEvent` tab sạch sẽ:** Mở `PopupEvent`, xác nhận các tab chưa chọn không dùng `event_doing.png` làm nền toàn chữ.
3. **Test 3 — `QuickMenu` đủ 9 danh mục & chữ rõ:** Mở `QuickMenu`, xác nhận tất cả **9 nút danh mục (`#1..#9`)** nằm trong viewport (hoặc cuộn được tới `"Cúp"`) và chữ tab active có màu trắng sáng đọc rõ.
4. **Test 4 — `PopupChat` bubble `Me` dễ đọc:** Gửi 1 tin nhắn ở kênh Thế giới, xác nhận bubble `Me` có màu chữ tối (`r < 0.35f, g < 0.25f`).
5. **Test 5 — `PopupFirstRecharge` toggle sạch sẽ:** Mở `PopupFirstRecharge`, xác nhận toggle `"Không thông báo hôm nay"` có nền tối mờ và không đè lên góc trái cụm kim cương xanh.

Chụp **4 ảnh xác minh**:
- `PARITY02_gate_boss_clean.png`
- `PARITY02_event_clean.png`
- `PARITY02_quick_menu_clean.png`
- `PARITY02_chat_clean.png`

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 4 ảnh đã chụp, viết báo cáo `_handoff/03_done/PARITY_02_report.md`.
