# PVP_FIX_01 — Sửa 8 Lỗi Trực Tiếp Trong Trận PvP (`Vật Lý`, `Bom Lệch`, `Nổ Đồng Thời`, `VFX Nổ`, `Pet`, `Map`, `Ghép Trận`)

> **Loại gói:** High-Priority Battle & PvP Hotfix (**Phát hiện trực tiếp từ playtest thực tế của user**).  
> **Mục tiêu:** Sửa dứt điểm toàn bộ **8 lỗi người chơi gặp ngay khi vào trận PvP**:
> 1. 2 người chơi chạm/đẩy nhau không đi xuyên được.
> 2. Bom đặt bị lệch xuống dưới ô lưới.
> 3. Bom nổ nối nhau bị trễ dây chuyền (chưa đồng thời).
> 4. Nổ thiếu hiệu ứng tia lửa chữ thập (chỉ còn vòng tròn xanh rời rạc).
> 5. Pet lỗi hiển thị / tàng hình / lệch tầng sorting.
> 6. Map bị ẩn chi tiết (`Water`, `Stone`/`Wood` thiếu sprite).
> 7. Phòng ghép trận PvP bị rò trạng thái từ PvE/Đi Săn/Tinh Thạch/Bang Chiến.
> 8. Nhãn rõ ràng cho 2 ô vật phẩm `[Q]` & `[E]` (và ẩn nếu ô trống).  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/PVP_FIX_01_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Toàn bộ prefab, sprite và VFX đã có sẵn trong `BoomBa`:
- `Assets/_Project/Prefabs/Bomb.prefab`, `BlastEffect.prefab`, `Pet_Companion.prefab`
- `Assets/_Project/Scenes/BattleScene.unity`

---

## Phần A — 8 Bản Vá Cụ Thể (Phẫu Thuật Chính Xác)

### Fix 1 — 2 Player / Bot Không Chạm & Đẩy Nhau (`UnitStats.cs`)
Trong [UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs#L105-L120) (`OnEnable`):
- Khi 1 `UnitStats` được enable, lấy `Collider2D myCol = GetComponent<Collider2D>();`.
- Nếu `myCol != null`, duyệt tất cả `UnitStats` khác trong `AllUnits`, lấy `otherCol = other.GetComponent<Collider2D>()`, gọi **`Physics2D.IgnoreCollision(myCol, otherCol, true);`**.
- Kết quả: 2 người chơi / Bot đi xuyên qua nhau mượt mà giống Boom Online / Boom Bá gốc, nhưng vẫn va chạm tường & bom đã cứng.

### Fix 2 — Sửa Lệch Vị Trí Bom (`Bomb.prefab` + `Bomb.cs`)
*(Đã xác minh `Bomb.prefab` hiện có child Spine offset **`y = -0.32f`**, scale **`1.35f`** làm bom tụt hẳn xuống dưới ô lưới!)*
- Trong `PvpBattleFixBuilder.cs` (sửa prefab `Assets/_Project/Prefabs/Bomb.prefab`): đặt `localPosition = new Vector3(0f, -0.06f, 0f)` và `localScale = new Vector3(1.05f, 1.05f, 1f)` cho child Spine/visual của `Bomb`.
- Trong [Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs#L48-L65) (`Initialize`): đảm bảo root `transform.position = GridManager.Instance.GridToWorld(cell)` và clamp child Spine `localPosition = new Vector3(0f, -0.06f, 0f)` để **mọi quả bom luôn nằm chính giữa tâm ô**.

### Fix 3 — Bom Nổ Nối Nhau Đồng Thời (`BombManager.cs`)
Trong [BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs#L31-L162):
- Đổi mặc định `public float chainDetonateDelay = 0f;` (và cập nhật giá trị serialize trong `BattleScene.unity` về `0`).
- Trong `SpawnCrossExplosion(...)`, khi tia nổ chạm `Bomb otherBomb = grid.GetBombAt(cell);`:
  ```csharp
  if (otherBomb != null)
  {
      if (chainDetonateDelay <= 0.001f) otherBomb.DetonateNow();
      else otherBomb.ScheduleChainDetonate(chainDetonateDelay);
  }
  ```
- **An toàn đệ quy:** `Bomb.Explode()` đã gán `_exploded = true` **ngay dòng đầu tiên** trước khi gọi `SpawnCrossExplosion`, nên chuỗi nổ nối nhau hoàn toàn **đồng thời trong cùng 1 frame** mà không bao giờ lặp vô hạn!

### Fix 4 — Khôi Phục Hiệu Ứng Tia Nổ Chữ Thập Đầy Đủ (`BlastEffect.cs` + `BombManager.cs`)
*(Nguyên nhân: `BlastEffect.cs:41-42` đang **tắt `oldSr.enabled = false`** hễ có `spineVfx != null`, khiến tia lửa chữ thập biến mất, chỉ còn mấy vòng xanh nhỏ rời rạc!)*
- Trong [BlastEffect.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BlastEffect.cs#L28-L88):
  - **LUÔN BẬT** `SpriteRenderer` tia nổ (`blastCenterSprite` / `blastArmSprite` / `blastEndSprite`) trên layer `"VFX"`, `sortingOrder = 100`, scale đầy ô kèm hiệu ứng pop-in & fade-out mượt (`_sr.enabled = true`, `if (sprite != null) _sr.sprite = sprite`).
  - Xoay riêng tia lửa theo tham số `float angleZ = 0f` truyền vào `Initialize(...)` (tạo child sprite hoặc xoay trực tiếp `BlastEffect` khi không xoay `SpineExplosion`).
  - Nếu `spineVfx != null`: đặt thêm `SpineExplosion` làm layer phụ phía trên (`sortingOrder = 105`, scale `1.15f`, góc `Quaternion.identity`), **KHÔNG tắt `SpriteRenderer` tia lửa!**
- Trong [BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs#L168-L176): truyền `angleZ` vào `blast.Initialize(...)`.

### Fix 5 — Sửa Hiển Thị Pet Trong Trận (`PetFollower.cs` + `Pet_Companion.prefab`)
- Trong [PetFollower.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PetFollower.cs#L31-L65):
  - Gắn `YSortRenderer` (nếu chưa có) tham chiếu tới `MeshRenderer` của `skeletonAnimation` trên sorting layer `"Characters"` để Pet không bao giờ chìm sau tường/sàn sai thứ tự.
  - Sửa `PlayAnim(string animName, bool loop)` có **chuỗi fallback an toàn** khi animation không tồn tại (đặc biệt với các Pet tiến hóa `100, 400, 1100` chỉ có `*_Pet`):
    `animName` → `animName + "_Pet"` → `"Idle_Down_Pet"` → `"Idle_Down"` → `"Idle"` → animation đầu tiên trong `SkeletonData.Animations`.
  - Ép `skeletonAnimation.pmaVertexColors = false;`.
- Trong `PvpBattleFixBuilder.cs` (sửa `Assets/_Project/Prefabs/Pet_Companion.prefab`): đặt child Spine `localPosition = new Vector3(0f, -0.10f, 0f)` và `localScale = new Vector3(0.95f, 0.95f, 1f)`.

### Fix 6 — Sửa Map Bị Ẩn Chi Tiết (`GridManager.cs`)
Trong [GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs#L145-L185):
- Khi `theme != null`: nếu `theme.GetTile("Stone", b.imgId)` trả `null` thì **fallback `hardWallSprite`**; nếu `theme.GetTile("Wood", b.imgId)` trả `null` thì **fallback `softBushSprite1`** (không bao giờ còn tường/hộp tàng hình!).
- Với `CellType.Water` (`type == 7`): thay vì `CreateColliderOnly`, **spawn tile nước bán trong suốt** (`GetOrCreateFallbackSquareSprite()`, màu `new Color(0.17f, 0.55f, 0.90f, 0.65f)`, layer `"Ground"`, `sortingOrder = 1`) để người chơi luôn thấy rõ vùng nước không đi qua được.

### Fix 7 — Sửa Lỗi Phòng Ghép Trận PvP (`SearchArenaOverlay.cs` + `RoomTeamPanelController.cs`)
Trong [SearchArenaOverlay.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SearchArenaOverlay.cs#L65-L92):
- Trước khi gọi `lobby?.EnterBattle()`, **luôn reset sạch toàn bộ cờ chế độ cũ**:
  ```csharp
  GameSessionConfig.SelectedCampaignStageId = 0;
  GameSessionConfig.SelectedActivityType = 0;
  GameSessionConfig.SelectedWarClanGateId = 0;
  GameSessionConfig.IsSuperBossMode = false;
  ```
  *(Tránh rò trạng thái Đi Săn / Tinh Thạch Độc / Chiến Dịch làm tắt Bot PvP hoặc dính sát thương độc trong trận PvP!)*
- Với `GameSessionConfig.IsPracticeMode == true`: rút ngắn thời gian tìm trận còn `0.4f` giây cho mượt.

### Fix 8 — Ghi Chú Rõ Ràng Cho 2 Nút `[Q]` & `[E]` (`BattleHUD.cs`)
- Trong `BattleHUD.UpdateConsumableSlots()`: lấy tên hiệu ứng bằng **`consumables.GetEffectName(consumables.GetEffectForItem(consumables.GetItemId(i)))`** (`GetEffectName` nhận `BattleConsumableEffect`, không phải `int`), hiển thị nhãn ngắn dưới mỗi nút (`"Kim [Q]"`, `"Máu [E]"`, `"Khiên"`, `"Giày"`, `"Bom"`, `"Ẩn"`), và **ẩn nút** nếu ô đó chưa trang bị (`consumables.GetItemId(i) <= 0`).

> **Lưu ý khi thực thi (từ QA):**
> - `UnitStats.OnEnable()`: luôn guard `if (other == null || other == this) continue;` và `if (otherCol != null)`.
> - `BlastEffect.Update()`: bỏ điều kiện `if (!_usingSpine)` để pop-in/fade-out tia nổ `_sr` vẫn chạy mượt khi có `spineVfx`.
> - `Pet_Companion.prefab`: đã có sẵn `SortingGroup` + `YSortRenderer` (`targetSortingGroup` đã nối) — dùng lại, **không** gắn trùng component.
> - `RoomTeamPanelController.OnClickStart()`: reset cùng 4 cờ trạng thái ở nhánh fallback khi `searchOverlay == null`.

### Editor Builder `Assets/_Project/Scripts/Editor/PvpBattleFixBuilder.cs`
- MenuItem: **`[MenuItem("BoomBa/Vertical Slices/Build PVP_FIX_01 Battle Physics VFX & Map Fixes")]`** (idempotent).
- Sửa `Bomb.prefab` (căn giữa Spine `y = -0.06f, scale = 1.05f`), `Pet_Companion.prefab` (`y = -0.10f, scale = 0.95f`), set `BombManager.chainDetonateDelay = 0f` trong `BattleScene.unity`, và lưu prefab + scene.

---

## Phần B — Kiểm Thử Tự Động Play Mode (`BattleScene.unity`) & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/PVP_FIX_01_report.md`:
1. **Test 1 — 2 Player đi xuyên nhau:** Trong Play Mode, xác nhận `Physics2D.GetIgnoreCollision(playerCol, botCol) == true`.
2. **Test 2 — Bom nằm chính giữa ô:** Đặt 1 quả bom → xác nhận child Spine `|localPosition.y| <= 0.10f` và root trùng `GridToWorld(cell)`.
3. **Test 3 — Bom nổ nối nhau đồng thời & đủ VFX chữ thập:** Đặt 3 bom liên tiếp, gọi `bomb1.DetonateNow()` → cả 3 bom **đã nổ ngay trong cùng frame** (hoặc hết sạch `HasBombAt`), và `BlastEffect` giữ `SpriteRenderer.enabled == true` đồng thời với Spine VFX.
4. **Test 4 — Pet hiển thị chuẩn:** Xác nhận `PetFollower` có `YSortRenderer`, `skeletonAnimation.pmaVertexColors == false`, và đang phát animation hợp lệ không rỗng.
5. **Test 5 — Ghép trận sạch & Map đủ chi tiết:** Đặt thử `SelectedActivityType = 2`, `SelectedCampaignStageId = 5` rồi gọi `SearchArenaOverlay` vào PvP → xác nhận cả 2 được reset về `0`. Load `map_1002.json` → có `Water` tile hiển thị rõ (không `CreateColliderOnly` tàng hình).

Chụp **3 ảnh xác minh**:
- `PVPFIX01_centered_bomb_and_pet.png`
- `PVPFIX01_simultaneous_chain_vfx.png`
- `PVPFIX01_map_details_visible.png`

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/PVP_FIX_01_report.md`.
