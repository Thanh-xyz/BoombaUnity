# Audit Report W04 (battle_movement_bomb_physics)
- Model: `duduplus/gpt-6.3-astra` | Exit: `0` | Duration: `393.1s`

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Ước tính: 60% cho W04.** Các hệ thống lõi đã hiện diện trong BoomBa: di chuyển theo lưới, cua hai phím, corner assist, đặt/giới hạn bom, nổ dây chuyền, đẩy/ném bom, conveyor, `BURNING`/cứu đồng đội và Sudden Death. Đây là điểm hiện diện chức năng, chưa đủ bằng chứng để xác nhận mọi thông số khớp APK.

**Chuẩn gốc có thể xác nhận:** APK dùng tốc độ input `speed / 10` trong `GameState.cs:575`, giới hạn bom và tránh đặt trùng ô trong `Player.cs:78-98`; dữ liệu nổ bom được nhận qua `GameState.cs:268-310, 936-966`. BoomBa có triển khai tương ứng ở `PlayerController.cs:404-431, 500-524`, `BombManager.cs:63-100` và `Bomb.cs:321-358`.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI (P0 / P1 / P2)

- **[P1] | Logic — fuse mặc định lệch:** APK khai báo `BoomConfig.boomTimeWait = 3f` (`/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:25`). BoomBa fallback sang **2.5s** khi `BombData.fuseTime` không hợp lệ (`Assets/_Project/Scripts/Bomb/Bomb.cs:45-51`). **Cách sửa chuẩn gốc:** fallback về 3 giây; chỉ dùng fuse khác khi có dữ liệu gốc xác nhận cho loại bom tương ứng.

- **[P1] | Logic — sát thương bom dùng công thức ước lượng cục bộ:** BoomBa tự tính damage từ `AttackPower * 0.35`, cộng bonus `12%` ở `Bomb.cs:382-396`. Luồng APK nhận trạng thái nổ và độ dài từng hướng từ `ProtoBoom`/server (`GameState.cs:268-299, 936-942`); ở các đoạn đã kiểm tra không có công thức damage client tương ứng. **Cách sửa chuẩn gốc:** lấy damage từ dữ liệu/quy tắc gốc đã xác minh; không coi công thức hiện tại là parity APK nếu chưa có nguồn xác nhận.

- **[P2] | Logic — conveyor dùng vận tốc player cố định trong khi bom đi theo từng ô:** BoomBa đẩy player theo vector conveyor nhân `2.4` liên tục (`PlayerController.cs:414-430`), còn bom trượt `2.6` và cooldown `0.55s` (`Bomb.cs:118-136`). APK thể hiện movement theo tốc độ input và ô đi được (`GameState.cs:575-618`), nhưng chứng cứ hiện có không xác định vận tốc conveyor gốc để kết luận các trị số BoomBa sai. **Chưa đủ bằng chứng để ghi nhận là sai lệch chắc chắn** — cần giữ nguyên kết luận này ở trạng thái chưa xác minh, không xếp thành lỗi.

## 3. Asset gốc cần trích xuất thêm (nếu có — ghi đường dẫn nguồn đầy đủ)

**Chưa xác nhận được asset cụ thể nào còn thiếu** từ phạm vi kiểm tra W04. Các sai lệch có bằng chứng ở trên thuộc logic/code, không chứng minh thiếu asset nguồn.
