# Giao thức phối hợp 2 phiên (Research Factory ↔ Unity MCP Executor)

## 1. Cấu trúc hộp thư `_handoff/`
- `00_BOARD.md`: Bảng trạng thái tổng (`TODO` → `RESEARCHING` → `QA` → `READY` → `IN_PROGRESS` → `DONE` / `BLOCKED`).
- `01_specs/`: Bản phân tích kỹ thuật gốc đã kiểm chứng (có trích dẫn `file:line` từ APK 2018 & dữ liệu thật từ `MetaBomb_Exported`).
- `02_ready/`: Các file prompt `Pxx_*.md` **đã qua QA độc lập**, sẵn sàng cho phiên Unity thực thi.
- `03_done/`: Báo cáo bàn giao từ phiên Unity sau khi hoàn thành (`Pxx_report.md`).
- `04_feedback/`: Phiên Unity ghi lỗi/thiếu thông tin (nếu bị kẹt, kèm lỗi Console) để phiên Điều phối ra bản vá (`Pxx_blocker.md`).

## 2. Quy chuẩn điều phối Worker Antigravity (Bên Nghiên cứu)
Mỗi gói nhiệm vụ (`Pxx`) chạy qua quy trình 4 bước độc lập, **tác giả không bao giờ tự nghiệm thu**, và mỗi lần giao việc/kiểm duyệt lại đều mở phiên worker mới:

1. **Phân tích song song (chỉ đọc):**
   - `code-analyst`: Đọc mã nguồn C# Mono gốc tại `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`, trích xuất chính xác công thức, hằng số, luồng xử lý và **bắt buộc trích dẫn `file:line`**. Không rõ thì ghi `UNKNOWN`, tuyệt đối không bịa.
   - `asset-db-analyst`: Đọc trực tiếp dữ liệu tại `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/` và hiện trạng `/home/thanh/Documents/1.Projects/BoomBa/Assets/`, kiểm chứng đường dẫn thật, cấu trúc `pack/database/`, phiên bản và tên animation Spine.
2. **Tổng hợp spec & prompt nháp:**
   - Phiên Điều phối tổng hợp báo cáo từ 2 worker trên thành bản spec chuẩn lưu tại `01_specs/Pxx_spec.md` và soạn prompt thực thi nháp cho Unity `6000.0.85f2` (2D URP).
3. **Cổng QA độc lập:**
   - `qa-verifier` (phiên mới) tự kiểm tra trực tiếp trên ổ cứng: mọi đường dẫn tồn tại, mọi công thức khớp `file:line`, không copy `.meta`/script Unity 5.5 cũ, đã xử lý rủi ro Unity 6 2D URP (shader không bị hồng, `SortingGroup`, Input System, kiểm tra `0 errors` Console), phạm vi gọn chạy được trong 5–15 phút.
   - Chỉ khi `VERDICT: PASS`, prompt mới được ghi vào `02_ready/Pxx_*.md` và cập nhật trạng thái `READY` trong `00_BOARD.md`. Nếu `REJECT`, sửa lại và mở phiên `qa-verifier` mới kiểm tra lại.
4. **Hàng đợi chạy song song:**
   - Trong lúc phiên Unity `BoomBa` thực thi `Pxx`, phiên Điều phối chuẩn bị sẵn các gói tiếp theo (`Pxx+1`, `Pxx+2`) trong `02_ready/`.

## 3. Lệnh chuẩn cho Bên Thi công (Phiên `agy` trong project `BoomBa`)
Mỗi lần muốn chạy gói tiếp theo, chỉ cần gõ đúng 1 câu:

> `Đọc _handoff/00_BOARD.md và thực hiện file prompt Pxx tiếp theo trong _handoff/02_ready/. Sau khi xác nhận Unity Console = 0 errors và test Play Mode, ghi báo cáo ngắn gọn vào _handoff/03_done/Pxx_report.md rồi cập nhật trạng thái DONE trong _handoff/00_BOARD.md.`

Nếu gặp lỗi chặn không xử lý được, phiên Unity ghi chi tiết lỗi Console vào `_handoff/04_feedback/Pxx_blocker.md` và đổi trạng thái gói đó sang `BLOCKED` trong `00_BOARD.md`.
