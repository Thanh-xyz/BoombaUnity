# T-701 — Worker 13 (worker13/gpt-6.3-astra) — deep_scan_bomb_player_bot_pet_edgecases
- Exit: `0` | Duration: `200.9s` | ToolCalls: `5` | Retries: `0` | Tokens: `in=38368, out=1744`

Tôi sẽ chỉ đọc đúng 5 file được chỉ định, tập trung vào các symbol/cleanup path nêu trong yêu cầu; không sửa file, không gọi UnityMCP và không mở scene.

## Kết quả T-701 — Bug thật

### [P1] | `Assets/_Project/Scripts/AI/BotController.cs:111-120`
**Root Cause:** `IsAutoBomb` gọi trực tiếp `BombManager.Instance.TryPlaceBomb(_stats, currentCell)` mỗi `0.55s`, không qua `TrySafePlaceBomb()` và không kiểm tra đường thoát.

**Ảnh hưởng:** Bot có thể tự đặt bom trong ngõ cụt, sát tường hoặc khi toàn bộ ô thoát nằm trong blast range, dẫn tới tự chết. Có thể lặp lại liên tục trong trạng thái `AutoBomb`.

**Cách sửa:** Dùng cùng cơ chế safety như `TrySafePlaceBomb()`. Nếu không tìm được ô thoát an toàn thì không đặt bom; đồng thời cập nhật `_standingOnBombCell`, `_bombCooldownTimer` và path sau khi đặt thành công.

---

### [P1] | `Assets/_Project/Scripts/AI/BotController.cs:254-256`
**Root Cause:** Khi `IsChaotic`, bot đảo ngược velocity bằng `vel = -vel`, nhưng `_currentPath` vẫn giữ path được tính cho hướng bình thường.

**Ảnh hưởng:** Bot đi ngược khỏi waypoint, có thể chạy vào tường hoặc liên tục không bao giờ đạt ô đích để dequeue path. Trong trạng thái chaotic, bot dễ bị kẹt lâu dài.

**Cách sửa:** Khi chaotic, đảo hướng trong bước lập path/goal thay vì đảo velocity sau khi đã chọn waypoint; hoặc clear/rebuild path theo hướng thực tế của bot.

---

### [P1] | `Assets/_Project/Scripts/AI/BotController.cs:456-463`, `:539-545`
**Root Cause:** `TrySafePlaceBomb()` chỉ loại `hypotheticalBlast` khỏi **goal predicate**, nhưng BFS vẫn cho phép đi xuyên qua các ô thuộc blast giả định vì `allowDangerStep: true`.

**Ảnh hưởng:** Bot có thể chọn escape path đi qua blast range rồi mới tới ô an toàn. Với đường hẹp hoặc tốc độ thấp, bot vẫn đứng trong vùng nổ khi bom phát nổ và tự sát dù hàm được thiết kế để đặt bom an toàn.

**Cách sửa:** Loại `hypotheticalBlast` khỏi mọi bước BFS trung gian, không chỉ ô đích. Chỉ cho phép path gồm các ô không thuộc blast giả định và không nguy hiểm hiện hữu.

---

### [P1] | `Assets/_Project/Scripts/Bomb/Bomb.cs:246-264`, `:267-299`
**Root Cause:** `ThrowInDirection()` chỉ kiểm tra `IsWalkable()` cho ô đáp, không kiểm tra `IsOccupiedByUnitOrMonster()` như logic conveyor ở `:129` và `:146`.

**Ảnh hưởng:** Gloves có thể ném bom đáp trực tiếp lên ô đang có player, bot hoặc monster. Bom được `RegisterBomb()` tại ô bị chiếm, gây chồng vị trí, kẹt collider và hành vi sát thương/di chuyển không nhất quán.

**Cách sửa:** Khi chọn `landing`, loại cả ô đang bị unit/monster chiếm. Trong lúc bay, nếu ô đáp mới bị chiếm thì chọn landing hợp lệ khác hoặc hủy cú ném.

---

### [P1] | `Assets/_Project/Scripts/Bomb/Bomb.cs:246-264`, `:416-463`
**Root Cause:** Khi bom đang ném, routine gỡ danger cells ở `:272-273` nhưng không gọi `ClearRadarPreview()`. `_cell` vẫn là ô cũ cho tới khi bom đáp, nên `UpdateRadarPreview()` không refresh vì `_lastRadarCell == _cell`.

**Ảnh hưởng:** Nếu player có RADAR, các tile radar cũ vẫn tồn tại trong suốt lúc bom bay. Vì tile là child của bomb (`:451-453`), chúng di chuyển theo bom và tạo vùng radar “trôi” sai vị trí. Đây là stale preview, đặc biệt dễ thấy khi ném bom nhiều ô.

**Cách sửa:** Khi bắt đầu throw, clear radar hoặc chuyển preview sang landing cell. Khi bom đáp, refresh radar theo `_cell` mới.

---

### [P2] | `Assets/_Project/Scripts/Player/PetFollower.cs:227-251`, `:283-294`
**Root Cause:** Chế độ mount `return` trước đoạn reset visual position dành cho follower/fly. Khi pet fly/follower chuyển sang mount, offset bay cuối cùng trong `skeletonAnimation.transform.localPosition` không được reset về `_baseVisualPos`.

**Ảnh hưởng:** Pet mount có thể giữ offset bob/độ cao của fly mode, bị lệch khỏi chân hero sau khi đổi pet hoặc tiến hóa.

**Cách sửa:** Trong `ApplyPetData()` khi đổi mode, luôn reset `skeletonAnimation.transform.localPosition = _baseVisualPos`; hoặc thực hiện reset trước nhánh `return` của riding mode.

---

### [P2] | `Assets/_Project/Scripts/Player/PetFollower.cs:161-186`, `:115-150`
**Root Cause:** `TriggerDelayedJump()` tạo coroutine không có token/version để hủy. Nếu đổi pet hoặc đổi mount/follower trong thời gian jump coroutine còn chạy, coroutine cũ vẫn tiếp tục di chuyển cùng `PetFollower`.

**Ảnh hưởng:** Pet mới có thể bị kéo tới landing position của jump trước đó, gây teleport/lệch vị trí sau đổi pet giữa chừng.

**Cách sửa:** Lưu `Coroutine _jumpRoutine` và stop coroutine khi `ApplyPetData()` đổi pet/mode; hoặc dùng generation ID để coroutine cũ tự thoát khi không còn hợp lệ.

---

### [P1] | `Assets/_Project/Scripts/Player/PetSkillController.cs:365-381`, `:454-492`
**Root Cause:** `FireTrailRoutine()` và `FireTrailPatch.Update()` không kiểm tra `GameManager.Instance.State` hoặc trạng thái kết thúc trận. Patch chỉ tự hủy khi hết `_remaining`.

**Ảnh hưởng:** Khi trận chuyển sang end/result state nhưng scene/unit chưa bị destroy ngay, các FireTrailPatch còn lại tiếp tục tick damage trong tối đa 10 giây. Các patch hiện hữu cũng không được dọn ngay khi trận kết thúc.

**Cách sửa:** Trong `FireTrailRoutine()` và `FireTrailPatch.Update()`, dừng khi match không còn `Playing`. Đồng thời thêm cleanup tập trung khi trận kết thúc để destroy toàn bộ patch đang tồn tại.

---

### [P2] | `Assets/_Project/Scripts/Player/PetSkillController.cs:365-389`
**Root Cause:** Mỗi tick của FireTrail tạo một `GameObject` mới, không kiểm tra patch đã tồn tại tại cùng cell. Patch cũ có lifetime 10 giây trong khi routine tạo patch mỗi `0.65s`.

**Ảnh hưởng:** Khi pet đứng hoặc quay lại cùng ô, nhiều patch cùng cell chồng lên nhau và cùng gây damage mỗi tick, khiến sát thương thực tế có thể bị nhân nhiều lần ngoài ý muốn.

**Cách sửa:** Duy trì registry theo `Vector2Int cell`, tái sử dụng/reset lifetime patch tại cell hoặc giới hạn một patch active trên mỗi cell.
