# LOOP11 — Worker 14 APK Mechanics Audit

Phạm vi: chỉ đối chiếu `character.txt`, `BearTrap.cs` và phần `ExecuteJumpSkill`/`ExecuteDashSkill` trong `PlayerController.cs`.

## Kết luận

- **Hero 4 — Bẫy gấu: PASS (P2 — không phát hiện lỗi)**
  - Dữ liệu: `character.txt:107-114` mô tả damage 30% và cap tối đa 30% HP đối thủ.
  - Mã người: `BearTrap.cs:63-69` tính `rawDmg = _baseAtk * 0.30f`, cap bằng `unit.MaxHp * 0.30f`, rồi clamp damage vào cap.
  - Mã quái: `BearTrap.cs:84-90` áp dụng cùng quy tắc với `m.maxHp * 0.30f`.
  - Đánh giá: đúng 30% attack làm damage và không vượt quá 30% HP mục tiêu (có floor tối thiểu 1 damage).

- **Hero 5 — Bật nhảy: PASS (P2 — không phát hiện lỗi)**
  - Dữ liệu: `character.txt:135-142` yêu cầu nhảy qua vật cản tối đa 4 ô.
  - Mã: `PlayerController.cs:20` đặt `maxJumpDistance = 4`; `PlayerController.cs:613-621` chỉ xét khoảng cách từ 4 giảm xuống 1 và chọn ô walkable đầu tiên.
  - Đánh giá: giới hạn tối đa là 4 ô; không có đường thực thi nào trong hàm này chọn quá 4 ô.

- **Hero 7 — Tốc hành: P1 — cần xác minh/sửa ngữ nghĩa duration**
  - Dữ liệu: `character.txt:192-200` mô tả “Lướt về phía trước”, nhưng entry skill có `duration: 5`.
  - Mã: `PlayerController.cs:561-579` nhận `maxTiles, duration`, tìm ô đích theo số ô rồi truyền `duration` vào coroutine; `PlayerController.cs:582-601` dùng chính giá trị đó làm thời gian nội suy từ ô bắt đầu đến ô đích (`while (elapsed < duration)`).
  - Rủi ro: nếu `duration: 5` của dữ liệu là thời lượng hiệu ứng 5 giây, hiện tại nó trở thành **5 giây để hoàn tất cú lướt**, khiến dash chậm bất thường. Hàm cũng không tự ràng buộc `duration` về 5 giây hay phân biệt “thời lượng hiệu ứng” với “thời gian di chuyển”.
  - Kết luận audit: cơ chế có lướt theo hướng và số ô được truyền vào, nhưng mapping duration 5s chưa chứng minh đúng với ý nghĩa gameplay của Hero 7 trong phạm vi 3 file này.

## Mức ưu tiên

- **P0:** Không phát hiện.
- **P1:** Hero 7 — làm rõ và thống nhất semantics của `duration` tại `PlayerController.cs:561-601` với dữ liệu `character.txt:192-200`.
- **P2:** Hero 4 và Hero 5 — không phát hiện sai lệch trong các giới hạn được kiểm tra.
