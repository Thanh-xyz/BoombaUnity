# PET_VFX_EVO_01 — Import 9 Bộ Spine VFX Gốc Của Pet/Vật Phẩm & Nối Đủ 4 Dạng Tiến Hóa Pet (`300, 400, 600, 1100`)

> **Mục tiêu:**
> 1. Import đủ **9 bộ Spine VFX gốc** (11 `SkeletonDataAsset`) còn thiếu từ `MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/` vào `Assets/BoomBaAssets/Spine/effect/`.
> 2. Gắn đúng Spine VFX thật vào kỹ năng Pet (`PetSkillController.cs`: Pet 6, 7, 8, 9, 11) và vật phẩm (`BattleConsumableController.cs`: `#18 Bình cứu hỏa`, `#46 Tàng hình`).
> 3. Nối đủ **4 dạng Tiến hóa Pet** từ `pet.txt` (`300` Mái Mơ `lstFly`, `400` Gấu Tồ `lstBike`, `600` Ngựa Bảnh `lstFly`, `1100` Rồng HP `lstBike` — đã có sẵn trong `Assets/BoomBaAssets/Spine/pet/` & `FullEquipRosterCatalog.asset`!) vào `PetFollower.cs` và `PetSkillController.cs`.

---

## Phần 1 — Import 9 Bộ Spine VFX Gốc (`PetVfxEvo1Builder.cs`)

Nguồn: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/`  
Đích: `Assets/BoomBaAssets/Spine/effect/` (**TUYỆT ĐỐI KHÔNG** copy file `.meta` Unity 5.5 cũ.)

| # | Thư mục con (`src → dst`) | File chính | Spine gốc | Animation thật | Dùng cho |
|---|---|---|---|---|---|
| 1 | `fire` | `Pet.json`, `Pet.atlas.atlas`, `Pet.png`, `fire.png` | `3.4.02` | `Attack`, `Idle` | **Pet 8 (Lân Lửa)** `FireTrailPatch` |
| 2 | `pet_trau/feetaura` | `SkillPet.json`, `SkillPet.atlas.atlas`, `SkillPet.png` | `3.4.02` | `Active` | **Pet 7 (Trâu Chọi)** aura chân |
| 3 | `pet_trau/topaura` | `SkillPet.json`, `SkillPet.atlas.atlas`, `SkillPet.png` | `3.5.51` | `Active` | **Pet 7 (Trâu Chọi)** aura đầu |
| 4 | `pet_trau/hit` | `SkillPet.json`, `SkillPet.atlas.atlas`, `SkillPet.png` | `3.4.02` | `Hit` | **Pet 7 (Trâu Chọi)** va chạm |
| 5 | `buffalo_loop` | `SkillPet.json`, `SkillPet.atlas.atlas`, `SkillPet.png` | `3.5.51` | `Active` | **Pet 7** vòng buff |
| 6 | `pet_pikalong/refreshobs` | `skeleton.json`, `skeleton.atlas.atlas`, `skeleton.png` | `3.4.02` | `Attack`, `Idle` | **Pet 11 (Rồng HP)** reset CD đội |
| 7 | `unicorn_aura` | `skeleton.json`, `skeleton.atlas.atlas`, `skeleton.png` | `3.5.51` | `Idle` | **Pet 6 (Ngựa Bảnh)** aura |
| 8 | `binhcuuhoa` | `skeleton.json`, `skeleton.atlas.atlas`, `skeleton.png` | `3.5.51` | `animation` | **`#18 Bình cứu hỏa`** khi tự cứu |
| 9 | `invisible` | `Invis.json`, `Invis.atlas.atlas`, `Invis.png` | `3.4.02` | `Idle_Down`, `Idle_Right`, `Idle_Top`, `Run_Down`, `Run_Right`, `Run_Top` | **`#46` / Pet 9 (Tinh Linh)** tàng hình |
| 10 | `effect_up_pet` | `Up_pet.json`, `Up_pet.atlas.atlas`, `Up_pet.png` | `3.6.46` | `animation` | VFX nâng cấp Pet |
| 11 | `show_100x100` | `item_showing.json`, `item_showing.atlas.atlas`, `item_showing.png` | `3.4.02` | `Circle`, `Piece`, `Round` | VFX hiển thị ô |

**Quy tắc chuẩn hóa khi copy trong `Assets/_Project/Editor/PetVfxEvo1Builder.cs` (Menu: `BoomBa/Fix/Import Pet VFX & Wire Pet Evo 01`):**
1. Đổi đuôi `*.atlas.atlas` → `*.atlas.txt` để Unity Spine 3.4 nhận diện làm `TextAsset`.
2. Chuẩn hóa header JSON `"spine": "3.5.51"` / `"3.6.46"` → `"spine": "3.4.02"` (và đổi key `"deform"` → `"ffd"` nếu có trong file `3.5+/3.6+` như `effect_up_pet/Up_pet.json`, tái sử dụng logic sẵn có trong `Assets/_Project/Editor/SpineAssetImporterTool.cs`).
3. Sinh đủ bộ `*_Atlas.asset`, `*_Material.mat` (shader **`Universal Render Pipeline/2D/Sprite-Unlit-Default`**, fallback `Sprites/Default` đúng theo `SpineAssetImporterTool.cs:18-20` để tương thích Unity 6 URP 2D, **KHÔNG** dùng `Spine/Skeleton`), `*_SkeletonData.asset` cho cả 11 mục, kiểm tra không có `ParseException` hay lỗi Console.

---

## Phần 2 — Nối 4 Dạng Tiến Hóa Pet (`300, 400, 600, 1100`) Trong `PetFollower.cs`

1. Thêm 3 helper static chuẩn `pet.txt`:
   ```csharp
   public static int ResolveActivePetVisualId(int basePetId, int petLevel)
   {
       if (petLevel < 30) return basePetId;
       return basePetId switch
       {
           3 => 300,  // Mái Mơ tiến hóa (lstFly)
           4 => 400,  // Gấu Tồ tiến hóa (lstBike — chuyển từ Đi Theo sang Cưỡi!)
           6 => 600,  // Ngựa Bảnh tiến hóa (lstFly)
           11 => 1100,// Rồng HP tiến hóa (lstBike)
           _ => basePetId
       };
   }

   public static bool IsBikeVisualId(int visualId)
   {
       return visualId == 6 || visualId == 7 || visualId == 8 || visualId == 10 || visualId == 11
              || visualId == 400 || visualId == 1100;
   }

   public static bool IsFlyVisualId(int visualId)
   {
       return visualId == 300 || visualId == 600;
   }
   ```
2. Thêm field `private bool _isFlyMode;` và `private int _activeVisualId;`.
3. Thêm overload `public void ApplyPetData(PetData data, SkeletonDataAsset overrideSkeleton, int visualId)`:
   - Nếu `overrideSkeleton != null`, dùng `overrideSkeleton`; ngược lại dùng `data.skeletonDataAsset`.
   - `_activeVisualId = visualId > 0 ? visualId : data.id;`
   - `_isRidingMode = IsBikeVisualId(_activeVisualId);`
   - `_isFlyMode = IsFlyVisualId(_activeVisualId);`
   - Tắt/bật `_ySort.enabled = !_isRidingMode;` và gọi `SyncHeroRidingAnim();`.
4. Trong `ApplyPetData(PetData data)` hiện có: gọi lại `ApplyPetData(data, null, data.id);`.
5. Trong `Update()` nhánh Follower (khi `!_isRidingMode`): nếu `_isFlyMode == true` và `skeletonAnimation != null`, áp dụng dao động bay nhẹ:
   ```csharp
   float bobY = Mathf.Sin(Time.time * 4f) * 0.08f;
   skeletonAnimation.transform.localPosition = _baseVisualPos + new Vector3(0f, 0.18f + bobY, 0f);
   ```
   *(Khi `!_isFlyMode`, giữ nguyên `_baseVisualPos`.)*

---

## Phần 3 — Gắn VFX & Tiến Hóa Vào `PetSkillController.cs` & `BattleConsumableController.cs`

### 3.1 `Assets/_Project/Scripts/Player/PetSkillController.cs`
1. Thêm các field public để `PetVfxEvo1Builder` wire trong `BattleScene.unity`:
   ```csharp
   [Header("Evolution Catalog & Authentic Pet VFX (PET_VFX_EVO_01)")]
   public FullEquipRosterCatalog rosterCatalog;
   public SkeletonDataAsset vfxFirePet8;          // spine/effect/fire (Attack/Idle)
   public SkeletonDataAsset vfxBuffaloFeetAura;   // spine/effect/pet_trau/feetaura (Active)
   public SkeletonDataAsset vfxBuffaloHit;        // spine/effect/pet_trau/hit (Hit)
   public SkeletonDataAsset vfxDragonRefresh;     // spine/effect/pet_pikalong/refreshobs (Attack)
   public SkeletonDataAsset vfxUnicornAura;       // spine/effect/unicorn_aura (Idle)
   public SkeletonDataAsset vfxInvisible;         // spine/effect/invisible (Idle_Down)
   ```
2. Khi áp dụng pet cho `PetFollower` (trong `ApplyPet` / `Start`):
   ```csharp
   int petLv = (_ownerStats != null && _ownerStats.isPlayer) ? PlayerEconomy.GetPetLevel(found.id) : 1;
   int visualId = PetFollower.ResolveActivePetVisualId(found.id, petLv);
   SkeletonDataAsset evoSkel = (visualId != found.id && rosterCatalog != null)
       ? rosterCatalog.GetPetSkeleton(visualId)
       : null;
   petFollower.ApplyPetData(found, evoSkel, visualId);
   ```
3. Kích hoạt Spine VFX thật bằng `SpineCharacterController.SpawnSpineVfx(...)` tại đúng các skill:
   - **Pet 6 (Ngựa Bảnh):** spawn `vfxUnicornAura` (`"Idle"`, `scale: 0.9f`, `fallbackLifetime: 1.5f`).
   - **Pet 7 (Trâu Chọi):** spawn `vfxBuffaloFeetAura` (`"Active"`, `scale: 0.9f`, `fallbackLifetime: 2.0f`) dưới chân & `vfxBuffaloHit` (`"Hit"`, `scale: 0.85f`, `fallbackLifetime: 0.9f`) khi gây sát thương.
   - **Pet 8 (Lân Lửa):** trong `FireTrailPatch.Initialize(...)` thêm tham số optional `SkeletonDataAsset fireVfx = null`; nếu khác `null`, **tạo trực tiếp child `SkeletonAnimation` loop** (`skeletonDataAsset = fireVfx; pmaVertexColors = false; Initialize(false); state.SetAnimation(0, "Attack", true);`, `localScale = Vector3.one * 0.85f`, `MeshRenderer.sortingLayerName = "Ground"`, `sortingOrder = 5`) để lửa cháy xuyên suốt `10f` và tự hủy cùng `FireTrailPatch` *(không dùng `SpawnSpineVfx` vì hàm đó hardcode `loop = false` và clamp `life <= 4f`)*.
   - **Pet 9 (Tinh Linh):** spawn `vfxInvisible` (`"Idle_Down"`, `scale: 0.95f`, `fallbackLifetime: 1.4f`).
   - **Pet 11 (Rồng HP):** spawn `vfxDragonRefresh` (`"Attack"`, `scale: 0.95f`, `fallbackLifetime: 1.2f`).

### 3.2 `Assets/_Project/Scripts/Battle/BattleConsumableController.cs`
1. Thêm 2 field public:
   ```csharp
   [Header("Authentic Consumable Spine VFX (PET_VFX_EVO_01)")]
   public SkeletonDataAsset vfxFireExtinguisher; // spine/effect/binhcuuhoa (animation)
   public SkeletonDataAsset vfxInvisible;        // spine/effect/invisible (Idle_Down)
   ```
   *(Thêm `using Spine.Unity;` ở đầu file nếu chưa có.)*
2. Khi dùng `#18 Bình cứu hỏa` (`SelfRescueNeedle`) cứu thành công: spawn `vfxFireExtinguisher` (`"animation"`, `scale: 1.0f`, `fallbackLifetime: 1.2f`).
3. Khi dùng `#46 Tàng hình` (`StealthCloak`): spawn `vfxInvisible` (`"Idle_Down"`, `scale: 0.95f`, `fallbackLifetime: 1.4f`).

### 3.3 `PetVfxEvo1Builder.cs` — Wire vào `BattleScene.unity`
Sau khi import xong 11 `SkeletonDataAsset`, mở `Assets/_Project/Scenes/BattleScene.unity`:
- Tìm `PetSkillController` (trên `Player`) và gán `rosterCatalog` (`Assets/BoomBaAssets/FullEquipRosterCatalog.asset`) cùng 6 `SkeletonDataAsset` VFX trên.
- Tìm `BattleConsumableController` (trên `Player`) và gán `vfxFireExtinguisher` & `vfxInvisible`.
- Lưu `BattleScene.unity` và `AssetDatabase.SaveAssets()`.

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — Đủ 11/11 `SkeletonDataAsset` Spine VFX mới:** Tất cả 11 file asset trong `Assets/BoomBaAssets/Spine/effect/{fire, pet_trau/feetaura, pet_trau/topaura, pet_trau/hit, buffalo_loop, pet_pikalong/refreshobs, unicorn_aura, binhcuuhoa, invisible, effect_up_pet, show_100x100}` đều load khác `null` và `GetSkeletonData(true) != null` (không lỗi parse Spine 3.4).
2. **Test 2 — `ResolveActivePetVisualId`, `IsBikeVisualId`, `IsFlyVisualId`:**
   - `ResolveActivePetVisualId(4, 1) == 4` (`IsBike == false`) vs `ResolveActivePetVisualId(4, 30) == 400` (`IsBike == true`).
   - `ResolveActivePetVisualId(3, 30) == 300` (`IsFly == true`), `ResolveActivePetVisualId(6, 30) == 600` (`IsFly == true`), `ResolveActivePetVisualId(11, 30) == 1100` (`IsBike == true`).
3. **Test 3 — Đổi hình dạng Tiến hóa thật trên `PetFollower`:** Gọi `ApplyPetData(pet4, rosterCatalog.GetPetSkeleton(400), 400)` → `skeletonDataAsset.name` chứa `Pet400`, `_isRidingMode == true`, `_ySort.enabled == false`.
4. **Test 4 — Wiring VFX trên `BattleScene.unity`:** Tất cả 6 field VFX trên `PetSkillController` và 2 field VFX trên `BattleConsumableController` đều khác `null`.
5. **Test 5 — Unity Console = 0 errors**.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: **Pet tiến hóa** (ví dụ `Pet 400` Gấu Tồ tiến hóa cưỡi dưới chân Hero hoặc `Pet 600` Ngựa Bảnh bay).
   - Ảnh 2: **Spine VFX thật** trong trận (ví dụ `Pet 8` `fire` trail hoặc `#18 binhcuuhoa` / `Pet 11 refreshobs`).
7. Ghi báo cáo vào `_handoff/03_done/PET_VFX_EVO_01_report.md` và cập nhật `00_BOARD.md`.
