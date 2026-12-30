# AUDIT_FIX_01 — Sửa ATK Bom trong trận, Ngòi nổ 3.0s, Import Spine Bom 53/54 & Sửa Wiring Âm thanh Gốc

> **Nguồn:** Tổng hợp Audit Đợt 1 (`A1_spine_animations_and_vfx.md`, `A3_audio_sfx_and_database.md`, `B1_battle_movement_bomb_physics.md`, `B2_heroes_items_pets_ufos_stats.md`) từ 3 OpenCode workers (`worker13`, `worker14`, `worker15`), đã lọc bỏ 100% sai số tỉ lệ world scale (`0.55` vs `1.0`) và đối chiếu trực tiếp với code C# APK 2018.
> **Mục tiêu:** Sửa 4 nhóm lỗi thật có ảnh hưởng trực tiếp tới sát thương, nhịp trận đấu, bộ sưu tập 69/69 Bom và trải nghiệm âm thanh chuẩn game gốc.

---

## Phần 1 — Cộng ATK của Bom đang trang bị vào `UnitStats` trong trận

- **Bằng chứng APK gốc:** `ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/UserCharacterModel.cs:65-72, 110-116` cộng `addAtkBomb = bomb.getTotalAtk()` vào `TotalAddAtk`. Trong BoomBa, `LobbySceneController.cs:831` đã cộng `bombDb.GetTotalAtk(bombLv)` khi hiển thị tổng lực chiến ở Sảnh, nhưng `UnitStats.InitFromData()` lại bỏ sót.
- **File cần sửa:** `Assets/_Project/Scripts/Player/UnitStats.cs`
- **Chi tiết sửa (trong `InitFromData()`, khối `if (isPlayer)` khoảng dòng 171–186):**
  - Ngay sau khi cộng `GadgetManager`/`CosmeticBonusManager`/`UfoManager` và `petDb`, đọc Bom đang trang bị:
    ```csharp
    int bombId = Mathf.Max(1, GameSessionConfig.SelectedBombId);
    int bombLv = PlayerEconomy.GetBombLevel(bombId);
    BombDbEntry bombDb = GameDatabaseLoader.GetBombById(bombId);
    if (bombDb != null)
    {
        bonusAtk += bombDb.GetTotalAtk(bombLv);
    }
    ```
  - **Không** cộng lặp lại `addBoom/Speed/Length` từ Pet vì `PetModel.getAddPoint()` trong APK gốc chính là bảng nội tại `Lv.15/Lv.30` đã có sẵn tại `UnitStats.cs:196-249`.
  - Đồng thời sửa `Assets/_Project/Scripts/Core/GameSessionConfig.cs:111-115`: mở rộng `Mathf.Clamp(..., 1, 25)` của `SelectedBombId` lên `Mathf.Clamp(..., 1, 69)` để người chơi mang được toàn bộ 69/69 Bom (kể cả Bom 53/54) vào `BattleScene` và nhận đúng ATK tương ứng.

---

## Phần 2 — Chuẩn hóa Ngòi nổ Bom `3.0s` & Bỏ tăng tốc tự chế của `Superman`

- **Bằng chứng APK gốc:**
  - `ExportedUnityProject/.../Assembly-CSharp/BoomConfig.cs:23-27`: `public static float boomTimeWait = 3f;`.
  - `PlayerStatus.cs:19-23`: `SUPER_MEN = 9` không có hệ số `speed * 1.25f`.
- **Các file cần sửa:**
  1. `Assets/_Project/Scripts/Bomb/Bomb.cs` (L18 & L51):
     - Đổi `private float _fuseTime = 2.5f;` → `private float _fuseTime = 3.0f;`.
     - Trong `Initialize(...)`: `_fuseTime = (data != null && data.fuseTime > 0.2f) ? data.fuseTime : 3.0f;`.
  2. `Assets/_Project/Scripts/Data/BombData.cs` (L12):
     - Đổi `public float fuseTime = 2.5f;` → `public float fuseTime = 3.0f;`.
  3. `Assets/_Project/Editor/BoomBaSceneBuilder.cs` (L872):
     - Đổi giá trị `fuseTime = 2.5f` → `fuseTime = 3.0f` (nếu có).
  4. `Assets/_Project/Scripts/Player/PlayerController.cs` (L423):
     - Đổi:
       ```csharp
       float effectiveSpeed = _stats.MoveSpeed * _stats.SpeedMultiplier * terrainSpeedMult * (_stats.IsSuperman ? 1.25f : 1f);
       ```
       thành:
       ```csharp
       float effectiveSpeed = _stats.MoveSpeed * _stats.SpeedMultiplier * terrainSpeedMult;
       ```
  5. **Lưu ý giữ nguyên (KHÔNG sửa):** Giữ nguyên `CircleCollider2D.radius = 0.28f` (vì tỉ lệ `0.15 / 0.55 = 0.273` trên grid `1.0f`) và giữ `MaxSpeedUnits = 7.1f` (tỉ lệ `4.0 / 0.55 = 7.27` ô/giây).

---

## Phần 3 — Import đủ 2 bộ Spine Bom gốc còn thiếu (`Boom53` & `Boom54`)

- **Bằng chứng:** Trong `Assets/BoomBaAssets/FullEquipRosterCatalog.asset`, danh sách `bombIcons` (L792–795) đã có ID `53` và `54`, nhưng danh sách **`bombSpines` (L251–387)** đang nhảy từ `id: 52` sang `id: 55` (L354–357) — **chưa tồn tại entry 53 & 54** (và thư mục `Assets/BoomBaAssets/Spine/bomb/` mới có 67 bộ).
- **Đường dẫn nguồn gốc (CHỈ copy `.json`, `.atlas.atlas`, `.png` — TUYỆT ĐỐI KHÔNG copy `.meta` Unity 5.5):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/53/` (`Boom53.json`, `Boom53.atlas.atlas`, `Boom53.png`)
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/54/` (`Boom54.json`, `Boom54.atlas.atlas`, `Boom54.png`)
- **Đích trong `BoomBa`:**
  - `Assets/BoomBaAssets/Spine/bomb/53/` (`Boom53.json`, `Boom53.atlas.txt`, `Boom53.png` + `Boom53_Atlas.asset`, `Boom53_Material.mat`, `Boom53_SkeletonData.asset`)
  - `Assets/BoomBaAssets/Spine/bomb/54/` (`Boom54.json`, `Boom54.atlas.txt`, `Boom54.png` + `Boom54_Atlas.asset`, `Boom54_Material.mat`, `Boom54_SkeletonData.asset`)
- **Quy chuẩn Spine Unity 6 URP:**
  - Cả `Boom53.json` và `Boom54.json` gốc đều mang header `"spine": "3.6.36"` và có khối `"deform"` → **BẮT BUỘC** đổi `"spine": "3.6.36"` → `"spine": "3.4.02"` và đổi khóa `"deform"` → `"ffd"` trước khi import vào Spine 3.4 Runtime.
  - Material dùng shader `Universal Render Pipeline/2D/Sprite-Unlit-Default` (fallback `Sprites/Default`), `pmaVertexColors = false`.
  - **Upsert / Chèn mới vào `catalog.bombSpines`:** Trong `AuditFix1Builder.cs`, kiểm tra `catalog.bombSpines` (nếu chưa có `id == 53` / `id == 54` thì **thêm mới** entry `{ id = 53, skeleton = Boom53_SkeletonData }` và `{ id = 54, skeleton = Boom54_SkeletonData }`, rồi sort lại theo `id` tăng dần, gọi `EditorUtility.SetDirty(catalog)` & `AssetDatabase.SaveAssets()`).

---

## Phần 4 — Sửa Wiring Âm thanh gốc (43/43 `.ogg` đã có sẵn trong `Assets/BoomBaAssets/Sounds/`)

1. **`Assets/_Project/Editor/UI04MinigamesBuilder.cs`:**
   - L162–163 (`BuildPopupLuckySpin`):
     - `ctrl.spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_spinning.ogg");`
     - `ctrl.resultClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_result.ogg");`
   - L252–256 (`BuildPopupSlotMachine`):
     - `ctrl.betClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_bet.ogg");`
     - `ctrl.spinClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_spinning.ogg");`
     - `ctrl.resultClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_result.ogg");`
     - `ctrl.cashoutClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/sm_cashout.ogg");`
     - `ctrl.stopReelClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/button_click.ogg");`
2. **`Assets/_Project/Editor/UI03ShopUpgradeBuilder.cs`:**
   - L249 (`BuildPopupUpgradeBoom`):
     - `ctrl.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");` (thay vì `GetGold.ogg`).
3. **`Assets/_Project/Scripts/Core/AudioManager.cs`:**
   - Bổ sung các field `AudioClip` + hàm `Play*()` cho những clip gốc đã tồn tại trong `Assets/BoomBaAssets/Sounds/`:
     - `alertClip` (`alert.ogg`) → `PlayAlert()`
     - `openChestClip` (`open_chest.ogg`) → `PlayOpenChest()`
     - `levelUpClip` (`levelUp.ogg`) → `PlayLevelUp()`
     - `bombInvisibleClip` (`bombInvisible.ogg`) → `PlayBombInvisible()`
     - `antiRadarClip` (`anti_rada.ogg`) → `PlayAntiRadar()`
     - `stealShieldClip` (`steal_shield.ogg`) → `PlayStealShield()`
     - `crabAttackClip` (`crab_attack.ogg`) → `PlayCrabAttack()`
     - `popsicleBreakerClip` (`popsicle_breaker.ogg`) → `PlayPopsicleBreaker()`
     - `lensClip` (`lens.ogg`) → `PlayLens()`
4. **Tạo Editor Builder `Assets/_Project/Editor/AuditFix1Builder.cs` (Menu `BoomBa/Audit/Apply Audit Fix 01`):**
   - Import & build Spine `Boom53`/`Boom54` + wire vào `FullEquipRosterCatalog.asset`.
   - Tìm mọi `BombData` `.asset` trong `Assets/_Project/Data/` có `fuseTime < 2.9f` và cập nhật thành `3.0f`.
   - Mở `LobbyScene.unity`: cập nhật trực tiếp các AudioClip đúng cho `LuckySpinPanelController` (`sm_spinning.ogg`, `sm_result.ogg`), `SlotMachinePanelController` (`sm_bet.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `sm_cashout.ogg`), `UpgradePanelController` (`levelUp.ogg`), và `LuckyBoxPanelController` (`open_chest.ogg` nếu có field AudioClip), rồi Save `LobbyScene.unity`.
   - Mở `BattleScene.unity`: gán đủ toàn bộ clip gốc (bao gồm 9 clip mới ở mục 3) vào `AudioManager`, rồi Save `BattleScene.unity`.

---

## Phần 5 — Kiểm thử Play Mode & Tiêu chí nghiệm thu (Bắt buộc)

1. `Unity Console = 0 errors` sau compile và chạy `BoomBa/Audit/Apply Audit Fix 01`.
2. **Test 1 (Bomb ATK):** Vào `BattleScene` với Bom cấp 1 vs Bom cấp 5 → kiểm tra `UnitStats.BaseAttackPower` tăng đúng bằng `bombDb.GetTotalAtk(bombLv)`.
3. **Test 2 (Fuse 3.0s & Superman):** Đặt bom và xác nhận ngòi nổ nổ sau ~`3.0s` (không còn `2.5s`), kích hoạt `Superman` không bị tăng tốc `1.25x`.
4. **Test 3 (Bom 53 & 54):** Mở `PopupEquip` → Tab `Bom` → chọn Bom `53` và `54` → hiển thị Spine sống động trên bục Preview, không lỗi material tím/trắng.
5. **Test 4 (Audio Wiring):** Kiểm tra trong `LobbyScene` & `BattleScene` các clip `sm_bet`, `sm_spinning`, `sm_result`, `sm_cashout`, `levelUp`, `alert`, `open_chest` đã được gán đúng `AudioClip` (không còn `GetGold`/`button_click` nhầm chỗ).
6. Chụp **2 ảnh xác minh** vào `_handoff/03_done/screenshots/` (`AUDIT_FIX_01_bombs_53_54.png` và `AUDIT_FIX_01_battle_check.png`) và ghi báo cáo vào `_handoff/03_done/AUDIT_FIX_01_report.md`, cập nhật `_handoff/00_BOARD.md` thành `DONE`.
