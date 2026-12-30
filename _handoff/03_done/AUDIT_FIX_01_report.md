# Báo Cáo Thực Thi `AUDIT_FIX_01`

**Gói:** `AUDIT_FIX_01` — Sửa ATK Bom trong trận, Ngòi nổ `3.0s`, Import Spine Bom `53/54` & Sửa Wiring Âm thanh Gốc  
**Ngày:** 2026-12-30  
**Trạng thái:** `DONE` (4/4 nhóm test PASS, Unity Console = **0 errors**)

---

## 1. Các thay đổi đã thực hiện

### 1.1 Cộng ATK của Bom đang trang bị vào `UnitStats` & Mở clamp `1..69`
- **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs):** Trong `InitFromData()` (`if (isPlayer)`), cộng thêm `bombDb.GetTotalAtk(bombLv)` vào `bonusAtk` khớp 100% `UserCharacterModel.cs` gốc APK và chỉ số lực chiến ở Sảnh.
- **[GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs):** Mở rộng clamp `SelectedBombId` từ `1..25` lên **`1..69`** để mang trọn bộ 69/69 Bom (kể cả Bom `53/54`) vào trận.

### 1.2 Chuẩn hóa Ngòi nổ Bom `3.0s` & Bỏ hệ số tốc độ `1.25x` của `Superman`
- **[Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs):** Đổi `_fuseTime` mặc định và fallback trong `Initialize(...)` từ `2.5f` → **`3.0f`**.
- **[BombData.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/BombData.cs)** & **[BoomBaSceneBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/BoomBaSceneBuilder.cs):** Đổi `fuseTime = 3.0f`; `AuditFix1Builder` đã cập nhật cả 2 `BombData` asset (`Bomb_BiNgo.asset`, `Bomb_NguaVan.asset`) lên `3.0f`.
- **[PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs):** Bỏ `* (_stats.IsSuperman ? 1.25f : 1f)` khỏi `effectiveSpeed` (giữ nguyên `CircleCollider2D.radius = 0.28f` và `MaxSpeedUnits = 7.1f`).

### 1.3 Import đủ 2 bộ Spine Bom gốc còn thiếu (`Boom53` & `Boom54`)
- Đã copy **chỉ** `.png`, `.atlas.atlas` (→ `.atlas.txt`), `.json` (chuẩn hóa `"spine": "3.6.36"` → `"3.4.02"` và `"deform"` → `"ffd"`, **không copy `.meta`**) vào `Assets/BoomBaAssets/Spine/bomb/53/` và `54/`.
- Tạo URP 2D Material (`Universal Render Pipeline/2D/Sprite-Unlit-Default`), `AtlasAsset`, `SkeletonDataAsset` (`scale = 0.01f`) và upsert vào `FullEquipRosterCatalog.asset` → đủ **`69/69`** `bombSpines` sắp xếp theo `id`.

### 1.4 Sửa Wiring Âm thanh gốc (43/43 `.ogg`)
- **[UI04MinigamesBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI04MinigamesBuilder.cs):** Nối đúng `sm_spinning.ogg`, `sm_result.ogg` cho `LuckySpin` và `sm_bet.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `sm_cashout.ogg`, `button_click.ogg` cho `SlotMachine`.
- **[UI03ShopUpgradeBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI03ShopUpgradeBuilder.cs):** Đổi `UpgradePanelController.levelUpClip` sang `levelUp.ogg`.
- **[AudioManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/AudioManager.cs):** Bổ sung đủ 9 field `AudioClip` + 9 hàm `Play*()` (`alert`, `open_chest`, `levelUp`, `bombInvisible`, `anti_rada`, `steal_shield`, `crab_attack`, `popsicle_breaker`, `lens`).
- **[AuditFix1Builder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/AuditFix1Builder.cs):** Menu `BoomBa/Audit/Apply Audit Fix 01` đã import `Boom53/54`, cập nhật `BombData` (`3.0f`), wire âm thanh trực tiếp vào cả `LobbyScene.unity` và `BattleScene.unity`.

---

## 2. Kết quả kiểm thử Play Mode

| Test | Kết quả | Chi tiết |
|---|---|---|
| **Test 1 — Bomb ATK (`UnitStats`)** | **PASS** | Bom `53` Lv.1 vs Lv.5: `dbLv1=100`, `dbLv5=232` → `BaseAttackPower`: `230 → 362` (`delta = +132/132`) |
| **Test 2 — Ngòi nổ `3.0s` & `Superman`** | **PASS** | `placed=True`, `fuse=3.00`, `allBd3s=True`, `spdNormal=4.40 == spdSuper=4.40` (không còn tăng `1.25x`) |
| **Test 3 — Spine Bom `53` & `54`** | **PASS** | `clamp53=53`, `clamp69=69`, `totalSpines=69`, `Boom53_SkeletonData` & `Boom54_SkeletonData` hợp lệ, hiển thị sắc nét trên bục Preview `PopupEquip` với shader `URP 2D/Sprite-Unlit-Default` |
| **Test 4 — Wiring Âm thanh gốc** | **PASS** | `LobbyScene`: `LuckySpin (sm_spinning/sm_result)`, `SlotMachine (sm_bet/sm_spinning/sm_result/sm_cashout)`, `UpgradePanel (levelUp)`, `LuckyBox (open_chest)`; `BattleScene`: đủ 9/9 clip mới trên `AudioManager` |
| **Unity Console Errors** | **PASS** | **0 errors** |

---

## 3. Ảnh xác minh

- `PopupEquip` Tab `Bom` (Spine `Boom53` hiển thị sống động trên bục Preview, không lỗi material): [AUDIT_FIX_01_bombs_53_54.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/AUDIT_FIX_01_bombs_53_54.png)
- `BattleScene` (Bom `53` ngòi nổ `3.0s` & trạng thái `SUPERMAN` giữ nguyên tốc độ `4.4`): [AUDIT_FIX_01_battle_check.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/AUDIT_FIX_01_battle_check.png)
