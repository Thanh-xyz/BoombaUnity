# T-1003A — Worker 14 (worker14/gpt-6.3-astra) — audit_pack3_gridsnap_bush_conveyor_caltrops
- Exit: `0` | Duration: `625.8s` | ToolCalls: `9` | Retries: `1` | Tokens: `in=20154, out=1798`

## 1. Nhân vật dừng giữa hai ô

- **File:Line:** `Assets/_Project/Scripts/Player/PlayerController.cs:416–420`
- **Nguyên nhân:** Khi `_rawInput` bằng 0, `FixedUpdate()` chỉ đặt vận tốc thành `conveyorVel` rồi return. Nếu không ở băng chuyền, vận tốc bằng 0 nên nhân vật đứng nguyên tại vị trí lệch tâm.
- **Sửa gọn:** Khi vừa nhả phím, chụp đích `target = grid.GridToWorld(grid.WorldToGrid(_rb.position))`, rồi snap mượt trong `FixedUpdate()` bằng vận tốc kéo về đích (`Vector2.MoveTowards` hoặc điều khiển vận tốc theo sai số). Khi vào ngưỡng nhỏ thì đặt chính xác `_rb.position = target` và dừng. Khóa hướng di chuyển mới trong lúc snap hoặc cho input mới hủy snap; tránh snap về ô sai nếu nhân vật đang bị băng chuyền đẩy.

## 2. Dính damage sát bụi cây

- **File:Line:**  
  - `Assets/_Project/Scripts/Grid/GridManager.cs:798–815`  
  - `Assets/_Project/Scripts/Bomb/BombManager.cs:155–183`  
  - `Assets/_Project/Scripts/Bomb/BlastEffect.cs:144–161`
- **Nguyên nhân chính xác:** `ComputeBlastCells()` **thêm ô `SoftObstacle` vào vùng nổ rồi mới dừng tia** (`result.Add(next)` tại dòng 811, dừng tại 812). `SpawnCrossExplosion()` cũng spawn `BlastEffect` ở ô bụi đó trước khi phá bụi và break (dòng 167–182). `BlastEffect` không kiểm tra `OverlapCircle` hay collider: nó gây damage khi `WorldToGrid(unit.transform.position) == _cell`. Vì vậy, nhân vật chỉ dính damage nếu vị trí tâm đã bị quy về **cùng ô với bụi**. Đứng sát mép nhìn như ở ô bên cạnh không đồng nghĩa tâm còn thuộc ô bên cạnh; `WorldToGrid()` dùng `RoundToInt` (`GridManager.cs:676–680`), nên qua ranh giữa hai tâm là đã thành ô bụi.
- **Sửa gọn:** Giữ quy tắc “ô bụi bị nổ nhưng chắn tia phía sau”, đồng thời thống nhất việc hit theo ô. Nếu thiết kế yêu cầu hit theo khoảng cách/collider, thay cell equality bằng kiểm tra hình dạng blast nhỏ quanh tâm ô, với bán kính nhỏ hơn khoảng cách tới ô kế bên; không dùng collider bụi làm vùng damage.

## 3. Băng chuyền: cơ chế và animation

- **Kích thước ảnh:** `Assets/BoomBaAssets/MapThemes/move/move1.png` là **275×165 px**, đúng lưới **5 cột × 3 hàng = 15 frame 55×55**.
- **File:Line:**  
  - `Assets/_Project/Editor/MapThemeAtlasSlicer.cs:57–83`  
  - `Assets/_Project/Scripts/Grid/GridManager.cs:262–273, 444–459, 590–601`  
  - `Assets/_Project/Scripts/Player/PlayerController.cs:414–430`  
  - `Assets/_Project/Scripts/Bomb/Bomb.cs:118–139, 141–170`
- **Nguyên nhân/thiếu sót:** Slicer chỉ cắt `Move_0` ở rect `(0,110,55,55)` và gán một sprite tĩnh vào catalog; không tạo/cấp chuỗi frame cho animation. Hướng được mã hóa qua xoay sprite tĩnh. Player nhận thêm lực `direction * 2.4f` mỗi tick, kể cả khi đang có input; bomb thì trượt một ô mỗi lần, tốc độ `2.6f` và cooldown `0.55s`. Hai hành vi có nhịp/cảm giác khác nhau.
- **Hướng hiện tại:** `ConveyorLeft → Vector2.left`, `Right → right`, `Up → up`, `Down → down` (`GridManager.cs:590–600`). Sprite angle lần lượt `180°`, `0°`, `90°`, `270°` (`450–459`); hướng logic này nhất quán nếu frame gốc thực sự chỉ sang phải.
- **Sửa gọn:** Slicer cắt đủ 15 frame 55×55, đưa frame list vào catalog và thêm component animation lặp trên tile conveyor (frame-rate cấu hình được); xoay toàn bộ animation theo hướng ô thay vì chỉ gán một sprite. Chọn rõ một cơ chế lực dùng chung cho player/bomb—lực liên tục hoặc dịch chuyển từng ô—để tránh player bị cộng lực băng chuyền với input khiến lệch tâm.

## 4. Bom trên gai không nổ

- **File:Line:**  
  - `Assets/_Project/Scripts/Bomb/BombManager.cs:63–100`  
  - `Assets/_Project/Scripts/Bomb/Bomb.cs:118–170, 228–231`
- **Nguyên nhân:** `TryPlaceBombInternal()` xác nhận ô walkable, khởi tạo/register bom rồi trả về; không kiểm tra `CellType.Caltrops`. Trong lúc trượt, `Bomb.Update()` cập nhật `_cell` khi tới ô mới nhưng cũng không kiểm tra loại ô sau khi cập nhật. Do đó bom đặt lên hoặc trượt vào gai vẫn chờ fuse.
- **Sửa gọn:** Sau `bomb.Initialize(...)`, nếu `grid.GetCellType(cell) == CellType.Caltrops` thì gọi `bomb.DetonateNow()`. Trong nhánh bomb trượt, ngay sau khi gán `_cell = nextCell` và register ô mới, kiểm tra gai rồi gọi `DetonateNow()` và thoát xử lý tick. `DetonateNow()` đã có guard `_exploded` (`Bomb.cs:228–231`) để tránh nổ lặp.
