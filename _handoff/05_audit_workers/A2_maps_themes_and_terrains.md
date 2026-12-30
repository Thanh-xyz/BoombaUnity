# Audit Report A2 (maps_themes_and_terrains)
- Worker: `worker13/gpt-6.3-astra` | Exit: `0` | Duration: `790.3s` | ToolCalls: `6` | Retries: `6` | Tokens: `in=64906, out=2996`

Tôi sẽ rà soát trực tiếp các báo cáo bàn giao, script map hiện tại và mã/asset gốc trong một lượt đọc tổng hợp; chỉ ghi nhận sai lệch còn thấy được trong project hiện tại.

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity ước tính: 86%** cho phạm vi map, 10 theme và terrain. Đây là đánh giá tĩnh từ mã và asset đã đọc; không phải xác nhận runtime trong Unity.

Đã kiểm chứng được trong project hiện tại:

- Đã có catalog 10 theme và loader map: `Assets/_Project/Scripts/Data/MapArchiveCatalog.cs:22`, `Assets/_Project/Scripts/Grid/GridManager.cs:125–147`.
- Đã có render lớp `obj_item` qua tile `Background` (`GridManager.cs:149–167`), map asset `map_1.json` hiện tại khớp dữ liệu gốc MetaBomb, và có spawn `items[]` (`GridManager.cs:324–340`).
- Có ánh xạ cell terrain cho Water, Grass, Caltrops, Pits và 4 hướng Conveyor (`GridManager.cs:387–403`); có logic bổ sung viền và spawn fallback (`:279–322`).
- Stone/Wood được render trên Sorting Layer `Characters` với Y-sort (`:184–208`). Backdrop có tạo `MapSideLeft`/`MapSideRight` và overlap `0.05` (`:433–478`).
- Báo cáo bàn giao ghi 267 map, 259 sạch, 8 map có cảnh báo, 108 PvP (`_handoff/MAP_AUDIT_REPORT.md:4–7`). Phần này là thống kê audit, không tự chứng minh mọi map đã đúng hình ảnh/runtime.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI (P0 / P1 / P2)

- **[P1] `items[]` dùng công thức modulo thay vì ánh xạ `itemId` gốc** | Mảng: `Logic`
  - **Game gốc:** MetaBomb `Assets/Resources/pack/database/map/map_1.json` có item đặt sẵn với `itemId: 7` và `itemId: 8`; schema gốc trong APK `Assets/Scripts/Assembly-CSharp/ItemMap.cs:6–12` giữ `itemId` như trường riêng.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Grid/GridManager.cs:334` chọn `powerUpTable[Mathf.Abs(it.itemId - 1) % powerUpTable.Length]`. Bảng được dựng ở `Assets/_Project/Editor/BoomBaSceneBuilder.cs:157` là mảng 4 loại (`puBomb`, `puFire`, `puSpeed`, `puHeal`). Với bảng này, `itemId 7` và `8` lần lượt bị đổi thành chỉ số `2` và `3`; logic không tra cứu theo ID item gốc.
  - **Cách sửa chuẩn gốc:** Ánh xạ `itemId` từ JSON sang dữ liệu power-up theo ID/enum gốc rõ ràng; không lấy modulo theo thứ tự phần tử trong bảng.

- **[P2] Có thể thiếu tile `Background_*` cho một số map có lớp `obj_item`; loader hiện âm thầm bỏ qua tile không tìm thấy** | Mảng: `Asset`
  - **Game gốc:** MetaBomb có prefab nền theo theme, ví dụ `Assets/Resources/prefabs/game/map/grass/Background_1.prefab` và `.../sea/Background_1.prefab`; map JSON cung cấp `obj_item[].imgId`.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Grid/GridManager.cs:159–165` chỉ tạo tile nếu `theme.GetTile("Background", o.imgId)` khác `null`; không có fallback cho tile nền thiếu. Report ghi 32.758 tile trên 265/267 map (`:149`), nhưng không có bằng chứng trong file code đã đọc rằng mọi ID của cả 10 theme đều được kiểm tra/đủ asset trong catalog.
  - **Cách sửa chuẩn gốc:** Kiểm kê `obj_item.imgId` theo theme với danh sách tile được gán trong `MapThemeCatalog.asset`; bổ sung tile gốc còn thiếu hoặc báo lỗi rõ khi ID không resolve được.

**Không ghi nhận lỗi còn tồn tại đã chứng minh được** đối với khóa biên 48 ô, Y-sort tường/nhân vật hoặc backdrop hai bên: mã hiện tại có các phần triển khai tương ứng. Tám map trong audit report có cảnh báo chủ yếu về dữ liệu nguồn (spawn, viền, lớp sàn); báo cáo mô tả fallback trong `GridManager`, nên chưa đủ căn cứ để gọi toàn bộ chúng là lỗi runtime còn tồn tại.

## 3. Asset gốc cần trích xuất thêm (nếu có — ghi đường dẫn nguồn đầy đủ)

- Chưa xác định được asset cụ thể nào chắc chắn thiếu từ bằng chứng hiện có. Cần đối chiếu danh sách `Background_*` theo `imgId` và theme trong catalog hiện tại với prefab nguồn tại:
  `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/game/map/`
- Đã thấy asset bẫy gốc `nail.png` và `Pit.png` trong nguồn APK, đồng thời có bản tương ứng trong BoomBa; không yêu cầu trích xuất lại theo trạng thái file đã kiểm tra.
