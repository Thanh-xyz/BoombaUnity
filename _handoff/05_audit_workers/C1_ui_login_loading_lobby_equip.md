# Audit Report C1 (ui_login_loading_lobby_equip)
- Worker: `worker14/gpt-6.3-astra` | Exit: `0` | Duration: `430.3s` | ToolCalls: `6` | Retries: `1` | Tokens: `in=66855, out=3222`

Tôi sẽ chỉ đọc các nguồn đã nêu, không mở scene `.unity` hay gọi Unity MCP. Trước hết tôi kiểm tra handoff và các controller/asset dạng văn bản để chỉ báo những sai lệch còn hiện hữu.

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity ước tính: 78/100.** Đây là điểm cho phạm vi C1 theo bằng chứng văn bản đã kiểm tra; chưa thể xác nhận pixel-perfect mọi thành phần trong hai scene vì scene `.unity` không được mở theo yêu cầu.

**Đã khớp theo nguồn hiện tại và handoff:**
- Các luồng Login và xác nhận nhân vật đang gọi `SceneLoadingOverlay.LoadScene(...)`: `Assets/_Project/Scripts/UI/LoginSceneController.cs:101,106,146`.
- `SceneLoadingOverlay` tải bất đồng bộ, có thanh tiến độ và mẹo: `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs:256-279`.
- Các hạng mục LOBBY_FIX_01 đã ghi nhận hoàn tất: thanh chat `(-335,-285)`, kích thước `(550,88)`, nhãn slot “Bang hội”/“Sự kiện” và gom nút vào drawer; báo cáo ở `_handoff/03_done/LOBBY_FIX_01_report.md`.
- Các hạng mục EQUIP_FIX_01 đã ghi nhận hoàn tất: chữ “Đang dùng”, tương phản tab, preview Pet tiến hóa, chặn chọn đồ chưa sở hữu, giới hạn UFO/Skin và hiển thị số lượng item; báo cáo ở `_handoff/03_done/EQUIP_FIX_01_report.md`.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI (P0 / P1 / P2)

- **[P1] Một số đường rời màn vẫn tải scene trực tiếp, bỏ qua Loading** | Mảng: `Logic/UI`
  - **Game gốc:** luồng đăng nhập gốc đi qua `LoginScene.loadScene("GameSelectScene")` tại `.../Assembly-CSharp/LoginScene.cs:1004-1015`.
  - **BoomBa hiện tại:** nút quay về Login gọi `SceneManager.LoadScene(...)` ở `Assets/_Project/Scripts/UI/LobbySceneController.cs:219-224`; đăng xuất cũng gọi trực tiếp ở `Assets/_Project/Scripts/UI/SettingsPopupController.cs:142-147`. Ngoài phạm vi màn Sảnh nhưng ảnh hưởng cùng luồng UI, `GameManager.RestartMatch()` tải trực tiếp ở `Assets/_Project/Scripts/Core/GameManager.cs:489-500`.
  - **Cách sửa chuẩn gốc:** đổi các điểm điều hướng trên sang `SceneLoadingOverlay.LoadScene(...)`, đồng bộ với các luồng Login đã được nối.

- **[P1] Nâng cấp Trang phục dùng Gold thay vì mảnh trang phục theo logic gốc** | Mảng: `Logic`
  - **Game gốc:** `.../Assembly-CSharp/PopupEquipController.cs:862-891` nâng `AvatarModel` khi đủ fragment; lượng cần là `(level + 1) * 10 * rank` ở dòng 869, sau đó gọi `session.UpgradeClothes(...)` ở dòng 881.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/UI/EquipSubPopupsController.cs:258-267` tính giá bằng Gold `5000 + lv * 2500`; dòng 282-293 trừ Gold và tăng level cục bộ.
  - **Cách sửa chuẩn gốc:** dùng số mảnh theo cấp và rank, chỉ tăng cấp khi đủ mảnh; không thay cơ chế bằng Gold.

- **[P2] Có thể gắn vật phẩm trận đấu dù số lượng tồn kho bằng 0** | Mảng: `Logic/UI`
  - **Game gốc:** danh sách chọn lấy từ inventory ở `.../Assembly-CSharp/PopupChooseEquip.cs:82-87`; thao tác chọn kiểm tra slot trống và item đã dùng ở dòng 38-68.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs:359-371` đọc và hiện `qty`, nhưng vẫn gắn listener cho mọi item; `OnChooseConsumeItem()` ở dòng 402-426 không kiểm tra tồn kho trước khi gắn slot.
  - **Cách sửa chuẩn gốc:** chỉ cho chọn item có số lượng dương (hoặc vô hiệu hóa nút khi `qty == 0`), đồng thời giữ kiểm tra trùng item và slot đầy.

## 3. Asset gốc cần trích xuất thêm (nếu có — ghi đường dẫn nguồn đầy đủ)

Chưa xác nhận được asset cụ thể nào còn thiếu chỉ từ các file văn bản đã đọc. Hình tham chiếu `Hinh_1.png` hiện có tại `/home/thanh/Downloads/Hinh_1.png`; các báo cáo handoff cũng ghi nhận những đợt sửa LOBBY/EQUIP đã hoàn tất.
