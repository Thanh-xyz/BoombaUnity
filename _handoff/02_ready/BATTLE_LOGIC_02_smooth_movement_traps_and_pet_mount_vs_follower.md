# BATTLE_LOGIC_02 — Sửa Di Chuyển Khựng/Mắc Góc, Bẫy Có Tác Dụng Thật & Chuẩn Hóa 2 Loại Pet (Cưỡi vs Đi Theo)

> **Mục tiêu:** Sửa dứt điểm 3 lỗi trận đấu thực tế:
> 1. **Đi vào ô khác bị khựng/mắc góc:** thu gọn collider nhân vật (`0.28f`) & tường (`0.90f`) đúng tỉ lệ APK gốc (`BoomConfig.cs`: `0.15 / 0.55 = 0.273`), tăng lực đẩy băng chuyền (`2.4f`).
> 2. **Bẫy chưa có tác dụng rõ ràng:** `Caltrops` (chông 7 gai) kích hoạt ngay khi bước vào (bỏ timer chờ `1.0s` lỗi), `Pits` (hố) gây sát thương + trói `1.5s` + thông báo rõ, `Grass` ẩn thân có thông báo, áp dụng cho **cả Player lẫn Bot**.
> 3. **Pet có đúng 2 loại theo `pet.txt` gốc (`lstBike`):**
>    - **5 Pet Cưỡi (`isBike = true`, dưới chân Hero):** `Pet 6` (Ngựa Bảnh), `Pet 7` (Trâu Chọi), `Pet 8` (Lân Lửa), `Pet 10` (Heo Hớn), `Pet 11` (Rồng HP).
>    - **6 Pet Đi Theo (`isBike = false`, chạy sau Hero):** `Pet 1` (Cánh cụt), `Pet 2` (Rùa Ú Nu), `Pet 3` (Mái Mơ), `Pet 4` (Gấu Tồ cơ bản), `Pet 5` (Khỉ Khờ), `Pet 9` (Tinh Linh).
>
> **Số file PNG mới cần copy:** **0**.

---

## Phần 1 — Sửa Di Chuyển Mượt, Hết Khựng/Mắc Góc

### 1.1 `Assets/_Project/Scripts/Player/PlayerController.cs`
- Trong `Awake()`: thêm `if (_col != null) _col.radius = 0.28f;`.
- Trong `FixedUpdate()`:
  - Đổi `Vector2 conveyorVel = grid.GetConveyorDirection(currentCell) * 1.0f;` → **`* 2.4f`**.
  - Đặt mặc định `cornerSlideThreshold = 0.45f;` (trượt góc mượt hơn).

### 1.2 `Assets/_Project/Scripts/AI/BotController.cs`
- Trong `Awake()`: thêm `var col = GetComponent<CircleCollider2D>(); if (col != null) col.radius = 0.28f;`.

### 1.3 `Assets/_Project/Scripts/Grid/GridManager.cs`
- Trong `CreateColliderOnly(...)` (dòng `521`) và `CreateTileObject(...)` (dòng `543`):
  - Đổi `box.size = new Vector2(cellSize * 0.96f, cellSize * 0.96f);`
  - thành **`box.size = new Vector2(cellSize * 0.90f, cellSize * 0.90f);`**.

---

## Phần 2 — Bẫy Có Tác Dụng Thật Cho Cả Player & Bot

### 2.1 `Assets/_Project/Scripts/Player/PlayerController.cs`
- **Bắt buộc thêm `using BoomBa.UI;`** ở đầu file (để gọi `FloatingText.Spawn(...)`).
- Thay `_caltropsTickTimer` bằng `_caltropsCooldownTimer` và cập nhật khối `// P10 Special Terrains`:
1. **`Caltrops` (`type=9` — Chông 7 gai):**
   - Trước đây phải đứng trên ô chông liên tục `1.0s` mới mất máu (trong khi đi ngang qua chỉ mất `~0.22s` nên gần như không bao giờ kích hoạt!).
   - Sửa: kích hoạt **ngay khi bước vào** nếu `_caltropsCooldownTimer <= 0f`:
     ```csharp
     if (_caltropsCooldownTimer > 0f) _caltropsCooldownTimer -= Time.fixedDeltaTime;
     if (cellType == CellType.Caltrops && _caltropsCooldownTimer <= 0f)
     {
         _caltropsCooldownTimer = 0.9f;
         int dmg = Mathf.Max(10, Mathf.RoundToInt(_stats.MaxHp * 0.08f));
         _stats.ApplySlow(0.55f, 1.5f);
         AudioManager.Instance?.PlayCaltrops();
         FloatingText.Spawn(transform.position, "DÍNH CHÔNG!", new Color(1f, 0.35f, 0.25f, 1f));
         _stats.TakeDamage(dmg);
     }
     ```
2. **`Pits` (`type=15` — Hố lưới kim loại):**
   - Khi `cellType == CellType.Pits && _pitCooldownTimer <= 0f`:
     ```csharp
     _pitTrapTimer = 1.5f;
     _pitCooldownTimer = 3.5f;
     int dmg = Mathf.Max(12, Mathf.RoundToInt(_stats.MaxHp * 0.10f));
     AudioManager.Instance?.PlayDust();
     spineAnimator?.SetTint(new Color(0.65f, 0.65f, 0.72f, 1f));
     FloatingText.Spawn(transform.position, "SẬP HỐ! (1.5s)", new Color(1f, 0.65f, 0.2f, 1f));
     _rb.linearVelocity = Vector2.zero;
     _stats.TakeDamage(dmg);
     return;
     ```
   - Khi `_pitTrapTimer` đếm về `<= 0f`, khôi phục `spineAnimator?.SetTint(Color.white)` nếu `_stats.IsAlive && !_stats.IsFrozen && !_stats.IsChaotic && !_stats.IsAutoBomb && !_stats.IsInvisible && !_inGrass`.
3. **`Grass` (`type=8` — Bụi cỏ ẩn thân):**
   - Khi mới bước vào (`nowInGrass && !_inGrass`): gọi `FloatingText.Spawn(transform.position, "ẨN THÂN", new Color(0.45f, 1f, 0.55f, 1f));`.

### 2.2 `Assets/_Project/Scripts/AI/BotController.cs`
- **Bắt buộc thêm `using BoomBa.UI;`** ở đầu file (để gọi `FloatingText.Spawn(...)`).
- Thêm các biến `_caltropsCooldownTimer`, `_pitTrapTimer`, `_pitCooldownTimer`, `_inGrass` và áp dụng đủ 4 địa hình (`Caltrops`, `Pits`, `Grass`, `Conveyor * 2.4f`) **ngay trước đoạn early return `if (_currentPath.Count == 0)`** trong `FixedUpdate()` để **cả Bot địch & đồng đội** đều dính chông, sập hố, ẩn trong cỏ và bị băng chuyền đẩy kể cả khi đang đứng yên.

---

## Phần 3 — Chuẩn Hóa 2 Loại Pet (`Cưỡi` vs `Đi Theo`) Theo `pet.txt`

### 3.1 `Assets/_Project/Scripts/Player/PetFollower.cs`
1. Thêm helper static chuẩn `pet.txt` `lstBike`:
   ```csharp
   public static bool IsBaseBikePetId(int petId)
   {
       return petId == 6 || petId == 7 || petId == 8 || petId == 10 || petId == 11;
   }
   ```
2. Cache `private YSortRenderer _ySort;` và `private MeshRenderer _petMr;` trong `Awake()`.
3. Trong `ApplyPetData(PetData data)`:
   - Xác định đúng chế độ cưỡi hay đi theo:
     ```csharp
     _isRidingMode = data.id > 0 ? IsBaseBikePetId(data.id) : data.isBike;
     ```
     *(Lưu ý: kiểm tra đúng tên field ID trên `PetData` — nếu khác `data.id` thì dùng đúng tên field hiện có.)*
   - Khi `_isRidingMode == true`: tắt `_ySort.enabled = false`.
   - Khi `_isRidingMode == false`: bật `_ySort.enabled = true`.
   - Gọi `SyncHeroRidingAnim()` để đồng bộ `heroSpine.SetRidingPet(_isRidingMode)`.
4. Trong `Start()`: gọi lại `SyncHeroRidingAnim()` (đảm bảo hoạt động cả khi `target` được gán sau `ApplyPetData`).
5. Trong `Update()` nhánh `if (_isRidingMode)`:
   - Đặt vị trí ngay dưới chân Hero: `transform.position = target.position + new Vector3(0f, -0.10f, 0f);`.
   - Đồng bộ `sortingOrder` để **Hero luôn vẽ đè lên trên Pet cưỡi**:
     ```csharp
     if (_petMr != null && target != null)
     {
         var heroSpine = target.GetComponent<SpineCharacterController>();
         var heroMr = heroSpine != null && heroSpine.skeletonAnimation != null
             ? heroSpine.skeletonAnimation.GetComponent<MeshRenderer>()
             : target.GetComponentInChildren<MeshRenderer>();
         if (heroMr != null)
         {
             _petMr.sortingLayerName = heroMr.sortingLayerName;
             _petMr.sortingOrder = heroMr.sortingOrder - 2;
         }
     }
     ```

### 3.2 Tạo Editor script `Assets/_Project/Editor/BattleLogic2Builder.cs`
Menu: `BoomBa/Fix/Apply Battle Logic 02`
1. Duyệt toàn bộ `Assets/_Project/Data/Pets/Pet_*.asset`: đặt `isBike = true` cho đúng `{6, 7, 8, 10, 11}` và `isBike = false` cho `{1, 2, 3, 4, 5, 9}` (sửa sai cũ: trước đây `Pet_4` bị `isBike=1`, còn `Pet_7, 8, 10, 11` bị `isBike=0`!).
2. Đặt `CircleCollider2D.radius = 0.28f` trên `Assets/_Project/Prefabs/Player_TiLun.prefab`, `Assets/_Project/Prefabs/Bot_TrauTre.prefab`, và object `Player` trong `Assets/_Project/Scenes/BattleScene.unity`.
3. `AssetDatabase.SaveAssets()` & lưu `BattleScene.unity`.

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — `Pet_1..11.asset` & `IsBaseBikePetId`:** Đúng 5 Pet `{6, 7, 8, 10, 11}` có `isBike == true` (cưỡi dưới chân, `sortingOrder = heroOrder - 2`, `_ySort.enabled == false`); đúng 6 Pet `{1, 2, 3, 4, 5, 9}` có `isBike == false` (đi theo sau, `_ySort.enabled == true`).
2. **Test 2 — Smooth Movement:** `CircleCollider2D.radius == 0.28f` trên cả Player & Bot; tường `GridManager` có `box.size == (0.90, 0.90)`.
3. **Test 3 — `Caltrops` (`type=9`):** Bước vào ô chông trên `map_2211` → mất máu **ngay lập tức** (`>=10`), bị làm chậm (`SpeedMultiplier < 1f`), hiện `FloatingText "DÍNH CHÔNG!"`.
4. **Test 4 — `Pits` (`type=15`):** Bước vào ô hố trên `map_2211` → mất máu (`>=12`), bị trói đứng yên `1.5s`, hiện `FloatingText "SẬP HỐ! (1.5s)"`, hết `1.5s` di chuyển & màu trở lại bình thường.
5. **Test 5 — Unity Console = 0 errors**.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: **Pet Cưỡi** (ví dụ `Pet 6` Ngựa Bảnh hoặc `Pet 11` Rồng HP) nằm ngay dưới chân Hero, Hero hiển thị rõ bên trên.
   - Ảnh 2: **Pet Đi Theo** (ví dụ `Pet 4` Gấu Tồ hoặc `Pet 1` Cánh cụt) đi sau Hero + nhân vật kích hoạt bẫy `Caltrops`/`Pits` trên `map_2211` hiện chữ `DÍNH CHÔNG!` / `SẬP HỐ!`.
7. Ghi báo cáo vào `_handoff/03_done/BATTLE_LOGIC_02_report.md` và cập nhật `00_BOARD.md`.
