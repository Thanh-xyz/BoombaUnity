# PVP_FIX_02 — Sửa Tận Gốc 4 Lỗi Sai Game Gốc (`Pet 6..11 Tàng Hình`, `Bom Bé & Méo`, `Xóa Trượt Băng`, `Nổ Spine Đầy Ô`)

> **Loại gói:** High-Priority Authenticity Fix (**Dựa 100% trên kiểm tra trực tiếp file `.json`, `.prefab`, `.cs` gốc của Boom Bá Online**).  
> **Mục tiêu:** Sửa dứt điểm **4 lỗi gốc** mà người chơi vừa phát hiện khi vào trận thực tế:
> 1. **Pet 6, 7, 8, 10, 11 bị tàng hình** (vì ưu tiên sai `"Idle_Down"` thay vì `"Idle_Down_Pet"`).
> 2. **Bom bé hơn 1 ô & méo hình quả trứng** (do `Bomb.cs` L182 bóp méo X/Y không đều + scale `1.05` quá nhỏ).
> 3. **Map Băng bị trơn không đúng game gốc** (xóa hoàn toàn `isIceMap` / `Vector2.MoveTowards` tự chế ở `BATTLE_02`).
> 4. **Hiệu ứng nổ bị bọc ô vuông thô** (ẩn `SpriteRenderer` ô vuông khi có Spine VFX, phóng `SpineExplosion` lên `1.55f` để đầy kín ô giống `GameScene.cs` gốc).  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/PVP_FIX_02_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Chỉnh trực tiếp trên 4 script & 2 prefab hiện có:
- `Assets/_Project/Scripts/Player/PetFollower.cs` & `Assets/_Project/Prefabs/Pet_Companion.prefab`
- `Assets/_Project/Scripts/Bomb/Bomb.cs` & `Assets/_Project/Prefabs/Bomb.prefab`
- `Assets/_Project/Scripts/Player/PlayerController.cs`
- `Assets/_Project/Scripts/Bomb/BlastEffect.cs`

---

## Phần A — 4 Bản Vá Chuẩn Xác Theo Game Gốc

### Fix 1 — Sửa Tàng Hình Pet 6, 7, 8, 10, 11 (`PetFollower.cs` + `Pet_Companion.prefab`)
**Nguyên nhân gốc đã xác minh trong `Assets/BoomBaAssets/Spine/pet/6..11/*.json`:**
- `Pet 1, 2, 3, 4, 5, 9` chỉ có `Idle_Down`, `Run_Down`, `Idle_Right`, `Run_Right`, `Idle_Top`, `Run_Top`.
- **`Pet 6, 7, 8, 10, 11`** có **CẢ HAI** bộ animation: `Idle_Down` (ẩn toàn bộ slot!) VÀ **`Idle_Down_Pet`**, **`Run_Down_Pet`**, **`Idle_Right_Pet`**, **`Run_Right_Pet`**, **`Idle_Top_Pet`**, **`Run_Top_Pet`** (bộ hiển thị thật!).
- Hiện tại `PetFollower.PlayAnim(...)` đang tìm `FindAnimation(animName)` trước `animName + "_Pet"`, nên luôn phát nhầm `"Idle_Down"` làm Pet **biến mất hoàn toàn**!

**Cách sửa:**
1. Trong `PetFollower.cs` (`PlayAnim(string animName, bool loop)`): **đổi thứ tự ưu tiên — luôn tìm `animName + "_Pet"` TRƯỚC `animName`!**
   ```csharp
   var data = skeletonAnimation.skeleton.Data;
   var anim = data.FindAnimation(animName + "_Pet")
           ?? data.FindAnimation(animName)
           ?? data.FindAnimation("Idle_Down_Pet")
           ?? data.FindAnimation("Idle_Down")
           ?? data.FindAnimation("Idle")
           ?? (data.Animations.Count > 0 ? data.Animations.Items[0] : null);
   if (anim == null) return;
   if (_currentAnim == anim.Name) return;
   _currentAnim = anim.Name;
   skeletonAnimation.state.SetAnimation(0, anim, loop);
   ```
2. Trong `PetFollower.ApplyPetData(PetData data)`: gọi thêm `skeletonAnimation.state.ClearTracks();` và `skeletonAnimation.skeleton.SetToSetupPose();` trước `PlayAnim("Idle_Down", true);` để slot ẩn của Pet trước không dính sang Pet mới.
3. Trong `Pet_Companion.prefab` (qua `PvpBattleFix2Builder.cs`): đặt `SpineVisual` `localScale = new Vector3(1.15f, 1.15f, 1f)`, `localPosition = new Vector3(0f, -0.10f, 0f)`, `pmaVertexColors = false`.

### Fix 2 — Sửa Bom Bé & Méo Hình Quả Trứng (`Bomb.cs` + `Bomb.prefab`)
**Nguyên nhân gốc đã xác minh:**
- `Bomb.cs:L182`: đang bóp méo không đều `new Vector3(_baseScale.x * (1f + pulse), _baseScale.y * (1f - pulse * 0.75f), _baseScale.z)` khiến bom tròn bị méo như quả trứng!
- `Bomb.prefab`: `SpineVisual` scale `1.05f` (với `defaultScale = 0.01`) làm bom quá bé so với ô `1.0×1.0`.

**Cách sửa:**
1. Trong [Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs#L178-L183): **bỏ hoàn toàn hiệu ứng bóp méo X/Y không đều**, giữ tròn đều 100%:
   ```csharp
   transform.localScale = _baseScale;
   ```
   *(Để animation `"Idle"` gốc của Spine tự phập phồng tự nhiên, vẫn giữ hiệu ứng nháy đỏ ở `0.5s` cuối trước khi nổ.)*
2. Trong `Bomb.prefab` (và trong `Bomb.Initialize` khi có `_spineAnim`): đặt `SpineVisual` `localScale = new Vector3(1.65f, 1.65f, 1f)` và `localPosition = new Vector3(0f, -0.32f, 0f)` (gốc tọa độ Spine của bom nằm ở đáy nên `-0.32f` giúp quả bom `1.65x` nằm cân giữa ô `1.0×1.0`, to đẹp chuẩn game gốc!).

### Fix 3 — Xóa Hoàn Toàn Chế Độ Trượt Băng Tự Chế (`PlayerController.cs`)
**Nguyên nhân gốc đã xác minh (`PlayerController.cs` L351–L419):**
- Game gốc Boom Bá Online **không hề có chế độ trượt băng** — đoạn `isIceMap` và `Vector2.MoveTowards(..., 7.5f / 18f)` là do gói `BATTLE_02` tự thêm.

**Cách sửa:**
- Xóa biến `isIceMap` và cả 2 chỗ gọi `Vector2.MoveTowards` trong `PlayerController.cs` (`L351–359` và `L418–420`).
- Trả về đúng điều khiển sắc nét trên **mọi bản đồ kể cả `Ice`**:
  - Khi `_rawInput.sqrMagnitude < 0.001f`: `_rb.linearVelocity = conveyorVel;`
  - Khi có input: `_rb.linearVelocity = desiredVel + conveyorVel;`

### Fix 4 — Hiệu Ứng Nổ Spine Đầy Ô, Bỏ Ô Vuông Thô (`BlastEffect.cs`)
**Nguyên nhân gốc (`GameScene.cs:L1407-1435` gốc):**
- Game gốc chỉ vẽ **Spine VFX `Explosive_{imgBomb}`** trên mỗi ô nổ, không lót ô vuông sprite thô ở dưới.

**Cách sửa:**
- Trong [BlastEffect.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BlastEffect.cs):
  - Khi `spineVfx != null`:
    - Đặt `SpineExplosion` scale **`new Vector3(1.55f, 1.55f, 1f)`** (đầy kín ô `1.0×1.0`, `sortingLayerName = "VFX"`, `sortingOrder = 105`).
    - **Ẩn `SpriteRenderer` ô vuông fallback** (`_sr.enabled = false;` — field thực tế trong `BlastEffect.cs` là `_sr`, không phải `oldSr`) để không còn viền vuông xanh thô như ảnh `PVPFIX01_simultaneous_chain_vfx.png`!
  - Khi `spineVfx == null`: mới bật `SpriteRenderer` fallback làm dự phòng.

### Editor Builder `Assets/_Project/Scripts/Editor/PvpBattleFix2Builder.cs`
- MenuItem: **`[MenuItem("BoomBa/Vertical Slices/Build PVP_FIX_02 Authentic Pet Bomb & No Ice Slide")]`** (idempotent).
- Cập nhật `Bomb.prefab` (`SpineVisual`: `pos=(0, -0.32, 0)`, `scale=(1.65, 1.65, 1)`) và `Pet_Companion.prefab` (`SpineVisual`: `pos=(0, -0.10, 0)`, `scale=(1.15, 1.15, 1)`), lưu prefab.

---

## Phần B — Kiểm Thử Tự Động Play Mode (`BattleScene.unity`) & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/PVP_FIX_02_report.md`:
1. **Test 1 — Đủ 11/11 Pet hiển thị đúng animation:** Lần lượt gọi `petSkill.SwitchPetById(1..11)` → xác nhận **`Pet 6, 7, 8, 10, 11` phát `"Idle_Down_Pet"`** (KHÔNG phải `"Idle_Down"`), `Pet 1..5, 9` phát `"Idle_Down"`, và tất cả có `SpineVisual.localScale.x >= 1.0f`.
2. **Test 2 — Bom to đầy ô & tròn đều:** Đặt 1 quả bom → xác nhận `SpineVisual.localScale == (1.65, 1.65, 1)` và trong lúc đếm ngòi `transform.localScale.x == transform.localScale.y` (không méo oval).
3. **Test 3 — Map Băng không còn trượt:** Load `map_11` (`"Ice"`), đặt vận tốc di chuyển rồi nhả phím → sau 1 bước `FixedUpdate`, `_rb.linearVelocity` về ngay `Vector2.zero`.
4. **Test 4 — Nổ Spine đầy ô & chuỗi nổ đồng thời:** Đặt 2 bom kề nhau, gọi `bomb1.DetonateNow()` → nổ đồng thời, `BlastEffect` có `spineVfx` mang `SpineExplosion` scale `1.55f` và fallback `SpriteRenderer.enabled == false`.
5. **Test 5 — `Unity Console = 0 errors`.**

Chụp **3 ảnh xác minh**:
- `PVPFIX02_pet6_and_fullsize_bomb.png` (Pet 6 + quả bom tròn to đầy ô)
- `PVPFIX02_spine_explosion_full_tile.png` (tia nổ Spine đầy ô, không còn viền vuông thô)
- `PVPFIX02_ice_map_crisp.png` (map Băng `map_11`)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/PVP_FIX_02_report.md`.
