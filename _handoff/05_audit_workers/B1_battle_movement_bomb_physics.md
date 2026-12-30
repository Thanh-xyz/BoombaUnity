# Audit Report B1 (battle_movement_bomb_physics)
- Worker: `worker13/gpt-6.3-astra` | Exit: `0` | Duration: `684.1s` | ToolCalls: `14` | Retries: `1` | Tokens: `in=120701, out=9779`

Tôi sẽ chỉ đọc ba nguồn, ưu tiên quét trực tiếp các file logic hiện tại và mã gốc bằng script tổng hợp; sau đó kiểm tra asset/prefab liên quan và đối chiếu `_handoff` để loại lỗi đã sửa. Không gọi Unity MCP và không ghi file.

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity B1 hiện tại: 76/100**

Đây là điểm riêng cho phạm vi **Battle Movement / Input / Bomb / Explosion / Power-up / Rescue**, không phải điểm tổng thể toàn project.

### Đã khớp hoặc đã có implementation tương ứng

- **Đặt bom theo số bom đang hoạt động**
  - `BombManager.TryPlaceBombInternal()` giới hạn theo `owner.MaxBombs`.
  - Bằng chứng: `Assets/_Project/Scripts/Bomb/BombManager.cs:63-74`.

- **Nổ chữ thập, phạm vi theo ô, chặn bởi tường cứng và vật cản mềm**
  - `GridManager.ComputeBlastCells()` và `BombManager.SpawnCrossExplosion()` xử lý 4 hướng, dừng tại HardWall/Water và dừng sau SoftObstacle.
  - Bằng chứng:
    - `Assets/_Project/Scripts/Grid/GridManager.cs:668-775`
    - `Assets/_Project/Scripts/Bomb/BombManager.cs:134-185`.

- **Nổ dây chuyền đồng thời**
  - Project hiện tại đang để `chainDetonateDelay = 0f`, và gọi `otherBomb.DetonateNow()`.
  - Bằng chứng: `Assets/_Project/Scripts/Bomb/BombManager.cs:31-32, 170-175`.

- **Lửa linger và chống double-hit**
  - `activeDamageDuration = 0.28f`.
  - Dùng `HashSet<object> _sharedHitSet` để một unit không bị trừ máu lặp lại trong cùng đợt blast.
  - Bằng chứng: `Assets/_Project/Scripts/Bomb/BlastEffect.cs:11-24, 98-109, 144-174`.

- **Thiêu item rơi**
  - Pickup nằm trong `blastSet` sẽ bị gọi `BurnByExplosion()`, có grace period 0.6 giây sau khi spawn.
  - Bằng chứng:
    - `Assets/_Project/Scripts/Bomb/BombManager.cs:187-195`
    - `Assets/_Project/Scripts/Bomb/PowerUpPickup.cs:16-18, 36-42`.

- **PushBomb / Gloves / Superman**
  - Đã có enum, state và hành vi riêng.
  - Bằng chứng:
    - `Assets/_Project/Scripts/Player/UnitStats.cs:54-56, 731-745`
    - `Assets/_Project/Scripts/Player/PlayerController.cs:404-412, 509-517`
    - `Assets/_Project/Scripts/Bomb/Bomb.cs:233-264`.

- **Băng chuyền**
  - Player và bomb đều có logic bị đẩy theo hướng conveyor.
  - Bằng chứng:
    - `Assets/_Project/Scripts/Player/PlayerController.cs:414-430`
    - `Assets/_Project/Scripts/Bomb/Bomb.cs:118-169`
    - `Assets/_Project/Scripts/Grid/GridManager.cs:552-561`.

- **BURNING / HELP!!!**
  - Có trạng thái, countdown, đồng đội cứu, đối thủ execute và self-rescue qua battle consumable.
  - Bằng chứng:
    - `Assets/_Project/Scripts/Player/UnitStats.cs:612-680`
    - `Assets/_Project/Scripts/Player/PlayerController.cs:130-161, 260-272`.

---

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI

### - **[P0] Ngòi nổ mặc định ngắn hơn game gốc: 2.5s thay vì 3.0s** | Mảng: `Logic`

- **Game gốc:**
  - `BoomConfig.boomTimeWait = 3f`.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:23-27`

- **BoomBa hiện tại:**
  - Giá trị mặc định của bomb là `2.5f`.
  - `Bomb._fuseTime = 2.5f`.
  - `BombData.fuseTime = 2.5f`.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs:18, 51`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/BombData.cs:12`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/BoomBaSceneBuilder.cs:872`

- **Cách sửa chuẩn gốc:**
  - Đặt fuse mặc định thành `3.0f`.
  - Chỉ cho phép bomb data override giá trị này khi dữ liệu gốc có thông số riêng được xác nhận.

---

### - **[P0] Bán kính collider Player lớn hơn game gốc: 0.28 thay vì 0.15** | Mảng: `Logic`

- **Game gốc:**
  - `BoomConfig.PlayerCollider = 0.15f`.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:5-12`

- **BoomBa hiện tại:**
  - `CircleCollider2D.radius` bị gán cứng `0.28f`.
  - Bot cũng dùng `0.28f`.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs:57-63`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs:54-59`

- **Cách sửa chuẩn gốc:**
  - Đưa bán kính Player/Bot về `0.15f`.
  - Giữ kích thước visual độc lập với collider.
  - Kiểm tra lại khoảng cách cứu `0.85f` sau khi đổi collider để không làm sai vùng tiếp xúc.

---

### - **[P0] Công thức tốc độ hiện tại không còn là công thức APK: `speed / 10`** | Mảng: `Logic`

- **Game gốc:**
  - Tốc độ input được chuyển trực tiếp bằng:
    ```csharp
    BoomConfig.parseSpeed(speed) => speed / 10f
    ```
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:45-48`
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/GameState.cs:575-588`

- **BoomBa hiện tại:**
  - Tốc độ được đổi sang công thức mới:
    ```csharp
    2.6f + speedLevel * 0.45f
    ```
  - Sau đó còn nhân thêm `SpeedMultiplier`, `terrainSpeedMult` và Superman `1.25f`.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/GameDatabaseLoader.cs:65-73`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs:248-249`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs:423-430`

- **Cách sửa chuẩn gốc:**
  - Giữ stat speed theo đơn vị gốc và tính movement bằng `speed / 10f`.
  - Nếu cần đơn vị world Unity khác với APK, phải có một hệ số scale cố định được chứng minh bằng `BoomConfig.squareEdge = 0.55f`, không thay bằng công thức level mới tại runtime.

---

### - **[P1] Input hai phím / 12 hướng bị đổi thành movement cardinal có ưu tiên trục** | Mảng: `Logic`

- **Game gốc:**
  - APK định nghĩa 12 hướng, gồm cả các hướng chéo:
    - `RightUp`, `UpRight`, `UpLeft`, `LeftUp`, `LeftDown`, `DownLeft`, `DownRight`, `RightDown`.
  - Mỗi hướng chứa một chuỗi 1 hoặc 2 vector được xử lý tuần tự.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/GameInput.cs:7-88`
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/GameState.cs:554-588`

- **BoomBa hiện tại:**
  - Khi có cả horizontal và vertical input, code chỉ giữ một trục làm `_rawInput`; trục còn lại chỉ là `_secondaryInput` để thử khi trục chính bị chặn.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs:204-222, 424-431`

- **Cách sửa chuẩn gốc:**
  - Khôi phục bảng 12 hướng và xử lý tuần tự hai vector theo `GameInput.mapDirection`.
  - Không dùng logic “trục vừa bấm gần nhất” làm hành vi chính.

---

### - **[P1] Corner assist hiện tại không cùng thuật toán trượt góc của APK** | Mảng: `Logic`

- **Game gốc:**
  - APK kiểm tra:
    - ô đích `square2.walkAbles()`;
    - ô đối diện `oppSquare.walkAbles()`;
    - khoảng cách tới hai ô cạnh;
    - `DistanceToMove = 0.4f`;
    - rồi gọi `moveToSquare(...)`.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/GameState.cs:600-677`
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:35`

- **BoomBa hiện tại:**
  - Dùng heuristic khác:
    - `cornerSlideThreshold = 0.45f`;
    - `cornerSlideStrength = 1.25f`;
    - kiểm tra side cell + diagonal cell;
    - áp trực tiếp velocity theo `MoveSpeed`.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs:15-17, 434-497`

- **Cách sửa chuẩn gốc:**
  - Port lại điều kiện `getOppSquare`, `DistanceToMove` và `moveToSquare`.
  - Không dùng `sideCell + diagCell` với ngưỡng 0.45 làm thay thế trực tiếp.

---

### - **[P1] Cap stat bomb/range/speed đang vượt cap cứng của APK** | Mảng: `Logic`

- **Game gốc:**
  - `maxBomb = 5`
  - `maxSpeed = 4f`
  - `maxFireLength = 4.05f`
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:17-25`

- **BoomBa hiện tại:**
  - Default cap:
    - `MaxBombsCap = 8`
    - `MaxRangeCap = 7`
    - `MaxSpeedUnits = 7.1f`
  - Một số hero DB còn được dùng để nâng cap vượt các giá trị này.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs:38-41`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs:188-194, 246-249`

- **Cách sửa chuẩn gốc:**
  - Chốt cap gameplay B1 theo APK:
    - bomb tối đa `5`;
    - speed tối đa `4.0`;
    - fire length tối đa `4.05`.
  - Nếu MetaBomb database có progression riêng, phải tách rõ “stat UI/progression” khỏi cap runtime APK, không để DB mới ghi đè mechanic gốc.

---

### - **[P1] Superman đang có multiplier tốc độ không có bằng chứng trong mã APK** | Mảng: `Logic`

- **Game gốc:**
  - APK xác định Superman là status `PlayerStatus.SUPER_MEN = 9`.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/PlayerStatus.cs:19-23`
  - Trong các file C# APK được đối chiếu không có công thức `speed * 1.25f` cho Superman.

- **BoomBa hiện tại:**
  - Superman nhân tốc độ thêm `1.25f`.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs:423-424`

- **Cách sửa chuẩn gốc:**
  - Không tự nhân tốc độ nếu chưa có công thức từ database/server.
  - Giữ Superman là status miễn nhiễm/khả năng tương ứng theo logic gốc đã xác minh, tách khỏi movement speed.

---

### - **[P1] Current project thêm Sudden Death xoắn ốc nhưng không có bằng chứng trong APK C# 2018/MetaBomb đã đối chiếu** | Mảng: `Logic`

- **Game gốc:**
  - Không tìm thấy class, method hoặc constant nào về:
    - `SuddenDeath`;
    - spiral drop;
    - rơi đá 30 giây cuối;
    - center safe zone.
  - Mã gốc có `Square.TYPE_*` cho map terrain/conveyor, nhưng không có sudden-death state:
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/Square.cs:11-35`

- **BoomBa hiện tại:**
  - Tự kích hoạt khi còn 30 giây.
  - Rơi block mỗi 0.45 giây theo spiral và giữ vùng an toàn 3×3.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs:271-289`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs:780-876`

- **Cách sửa chuẩn gốc:**
  - Nếu mục tiêu là parity APK 2018: tắt Sudden Death khỏi battle runtime.
  - Chỉ giữ feature này ở mode mở rộng riêng nếu có design/spec mới ngoài APK.

---

### - **[P1] Explosion VFX hiện tại không dùng trực tiếp bộ prefab effect gốc MetaBomb** | Mảng: `Asset/Extract`

- **Game gốc:**
  - MetaBomb có bộ effect gốc:
    - `effect_0.asset` đến `effect_34.asset`;
    - `Eff_fire.prefab`;
    - `Fire.prefab`;
    - `Eff_Fireball.prefab`;
    - `Fireball.prefab`;
    - `Ef_Poison.prefab`.
  - Thư mục nguồn:
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/sprites/effect/`

- **BoomBa hiện tại:**
  - Blast được tạo bằng `BlastEffect` prefab, fallback SpriteRenderer hoặc Spine VFX động.
  - Không có thư mục prefab effect tương ứng trong `Assets/BoomBaAssets`.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BlastEffect.cs:42-96`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs:116-204`

- **Cách sửa chuẩn gốc:**
  - Trích xuất/import đúng prefab/sprite effect MetaBomb, sau đó map theo:
    - center;
    - arm;
    - end;
    - element;
    - fire linger.
  - Không dùng procedural fallback làm asset chính nếu yêu cầu là parity đồ họa gốc.

---

### - **[P2] Grace period 0.6s bảo vệ item mới rơi chưa có bằng chứng từ APK** | Mảng: `Logic`

- **Game gốc:**
  - `Item.isCollect()` chỉ xác nhận item còn active và player cùng map cell.
  - Đường dẫn:
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/Item.cs:52-61`
  - `GameState.removeItem()` chỉ loại item khi nhận event từ server.
  - Đường dẫn:
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/GameState.cs:826-834`

- **BoomBa hiện tại:**
  - Pickup được miễn thiêu trong 0.6 giây:
    ```csharp
    IsProtectedFromBlast => (Time.time - _spawnTime) < 0.6f
    ```
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/PowerUpPickup.cs:16-18`

- **Cách sửa chuẩn gốc:**
  - Bỏ grace period nếu không có dữ liệu server/MetaBomb chứng minh.
  - Item phải bị xử lý theo cell blast ngay khi blast đi qua, hoặc theo event authoritative tương đương APK.

---

### - **[P2] Item/pickup hiện tại dùng khoảng cách 0.55 thay cho kiểm tra cùng cell của APK** | Mảng: `Logic`

- **Game gốc:**
  - Item được collect khi:
    ```csharp
    MapData.getBlock(item.pos).equals(MapData.getBlock(player.position))
    ```
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/Item.cs:52-59`

- **BoomBa hiện tại:**
  - Pickup bằng Euclidean distance:
    ```csharp
    if (dist <= 0.55f)
    ```
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/PowerUpPickup.cs:52-65`

- **Cách sửa chuẩn gốc:**
  - Đổi sang `GridManager.WorldToGrid(unit.transform.position) == _cell`.
  - Không dùng khoảng cách liên tục để quyết định collect.

---

### - **[P2] Logic player-player collision đang bị tắt cưỡng bức; APK không có bằng chứng tương đương để kết luận pass-through là chuẩn** | Mảng: `Logic`

- **Game gốc:**
  - Movement server kiểm tra `Square.walkAbles()` và bomb trong cell.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/Square.cs:60-68`
    - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/GameState.cs:607-677`
  - Không có flag C# gốc tương đương `Physics2D.IgnoreCollision` cho toàn bộ player.

- **BoomBa hiện tại:**
  - Tất cả collider unit được ignore lẫn nhau khi enable.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs:110-128`

- **Cách sửa chuẩn gốc:**
  - Không coi pass-through là đã đúng chỉ vì tránh đẩy nhau.
  - Cần map lại behavior server theo cell: xác định player-player có chặn movement hay chỉ chồng sprite trong APK, sau đó bỏ hoặc giữ `IgnoreCollision` theo kết quả đó.

---

### - **[P2] Map border collider hiện tại dùng BoxCollider2D 0.90 cell, không khớp trực tiếp với `PlayerCollider = 0.15` và hệ tọa độ `squareEdge = 0.55` của APK** | Mảng: `Logic`

- **Game gốc:**
  - Cell size `0.55f`.
  - Player collider `0.15f`.
  - Đường dẫn:  
    `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/BoomConfig.cs:5-12`

- **BoomBa hiện tại:**
  - Collider map có size `cellSize * 0.90f`.
  - Đường dẫn:
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs:579-586`
    - `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs:608-612`

- **Cách sửa chuẩn gốc:**
  - Chuẩn hóa `cellSize = 0.55f`.
  - Đặt kích thước wall collider theo khoảng hở thực tế của APK, đồng bộ với PlayerCollider `0.15f`, thay vì dùng chung `0.90 cell` cho mọi wall.

---

## 3. Asset gốc cần trích xuất thêm

Các asset dưới đây vẫn cần được import nếu mục tiêu là parity asset trực tiếp với MetaBomb 2.6.3:

1. **Explosion / fire prefab và sprite gốc**
   - Nguồn đầy đủ:
     `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/sprites/effect/`
   - Các asset quan trọng:
     - `effect_0.asset` … `effect_34.asset`
     - `Eff_fire.prefab`
     - `Fire.prefab`
     - `Eff_Fireball.prefab`
     - `Fireball.prefab`
     - `Ef_Poison.prefab`

2. **Bomb loading animation gốc**
   - Nguồn đầy đủ:
     `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/loading/bomb/`
   - Gồm:
     - `Boom01-Idle_0.png`
     - `Boom01-Idle_1.png`
     - `Boom01-Idle_2.png`
     - `Boom01-Idle_3.png`
     - `Boom01-Idle_4.png`
     - `Boom01-Idle_5.png`
     - `Boom01-Idle_6.png`
     - `Boom01-Idle_7.png`

   - BoomBa hiện đã có đủ 8 PNG tương ứng tại:
     `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/UI_Original/loading/bomb/`
   - Phần còn thiếu là các Sprite asset/import mapping gốc tương ứng, nếu cần giữ đúng slicing/metadata của MetaBomb.

3. **67 icon bomb gốc**
   - Nguồn:
     `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/bomb/`
   - BoomBa hiện đã có đủ 67 PNG tại:
     `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/UI_Original/bomb_icons/`
   - Không xem đây là thiếu PNG; vấn đề còn lại là mapping asset/prefab/VFX bomb runtime và cap/stat logic.

4. **Database gốc dùng để kiểm chứng stat runtime**
   - Nguồn:
     `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/`
   - Ưu tiên đối chiếu:
     - `character.txt`
     - `pet.txt`
     - `item.txt`
     - `item_consume.txt`
     - các file map/terrain liên quan.

**Kết luận ngắn:** BoomBa hiện đã có phần lớn khung mechanic B1, nhưng vẫn còn các sai lệch gameplay có tác động trực tiếp: **fuse 2.5s, collider 0.28, công thức speed mới, input chéo khác APK, corner assist khác thuật toán, cap stat vượt gốc**, cùng với **Sudden Death là mechanic không được tìm thấy trong APK/MetaBomb đối chiếu**.
