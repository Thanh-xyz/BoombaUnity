# Báo Cáo Thực Thi `AUDIT_FIX_03`

**Gói:** `AUDIT_FIX_03` — Nhận diện Boss thật (`28/28` Spine), Hoàn tất 100% `SceneLoadingOverlay` & Chặn lỗi Kho/Ví  
**Ngày:** 2026-12-30  
**Trạng thái:** `DONE` (3/3 nhóm test PASS, Unity Console = **0 errors**)

---

## 1. Các thay đổi đã thực hiện (5 file C#)

### 1.1 Sửa nhận diện Boss thật trên `MonsterSpawner.cs` (`28/28` Spine Quái/Boss)
- **[MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs):**
  - Cập nhật header `[Header("28 Verified Spine 3.4.02 Monsters (monster/1..28)")]`.
  - Trước vòng lặp `stage.data_monster`, kiểm tra `hasExplicitBoss` theo `IsBossMonsterId(x.id)` và sửa L132 thành:
    `bool isBoss = IsBossMonsterId(rawId) || (isBossStage && !hasExplicitBoss && i == stage.data_monster.Length - 1);`
    → Chấm dứt lỗi biến con quái thường đầu tiên của các ải chia hết cho 10 (Stage 10, 70...) thành Boss.

### 1.2 Hoàn tất 100% chuyển scene qua `SceneLoadingOverlay.LoadScene(string)`
- **[LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):** Đổi `backToLoginButton` sang `SceneLoadingOverlay.LoadScene(GameSessionConfig.LoginSceneName)`.
- **[SettingsPopupController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/SettingsPopupController.cs):** Đổi `Logout()` sang `SceneLoadingOverlay.LoadScene(GameSessionConfig.LoginSceneName)`.
- **[GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs):** Đổi `RestartMatch()` từ `SceneManager.LoadScene(buildIndex)` sang `BoomBa.UI.SceneLoadingOverlay.LoadScene(SceneManager.GetActiveScene().name)`.
- Xác nhận qua `grep`: **0** lời gọi `SceneManager.LoadScene(...)` trực tiếp còn sót trong toàn bộ `Assets/_Project/Scripts/` (duy nhất `SceneLoadingOverlay.cs` gọi `LoadSceneAsync`).

### 1.3 Chặn gắn Battle Item khi tồn kho `== 0`
- **[UfoAndChooseEquipController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs):** Thêm guard `if (UfoManager.GetConsumeItemQty(itemId) <= 0)` trong `OnChooseConsumeItem(int itemId)`, hiện toast `"Vật phẩm đã hết! Hãy mua thêm ở Cửa hàng."` và không gắn vào ô `[Q]/[E]`.

### 1.4 Chặn giao dịch số âm trên `PlayerEconomy`
- **[PlayerEconomy.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/PlayerEconomy.cs):** Trong `TrySpendGold(int amount)` và `TrySpendGem(int amount)`, đổi `if (amount <= 0) return true;` thành `if (amount < 0) return false; if (amount == 0) return true;`.

---

## 2. Kết quả kiểm thử Play Mode

| Test | Kết quả | Chi tiết |
|---|---|---|
| **Test 1 — 28/28 Spine & Boss thật Stage 70** | **PASS** | `skels=28`, `nulls=0`, `bosses=1`, `normals=2`: `Monster_26 (Penguin1)` & `Monster_27 (Penguin2)` là quái thường, duy nhất `Boss_28 (Boss_earless_SkeletonData)` là Boss |
| **Test 2 — 100% `SceneLoadingOverlay`** | **PASS** | `SettingsPopupController.Logout()` → `overlayActive=True`; `GameManager.RestartMatch()` → `overlayActive=True` |
| **Test 3 — Guard tồn kho `0` & số âm** | **PASS** | Item `#47 (qty=0)` bị từ chối (`slot1After=0`, toast `"Vật phẩm đã hết! Hãy mua thêm ở Cửa hàng."`); `TrySpendGold(-100)=False`, `TrySpendGem(-10)=False`, `TrySpendGold(0)=True`, `TrySpendGem(0)=True` |
| **Unity Console Errors** | **PASS** | **0 errors** |

---

## 3. Ảnh xác minh

- Stage `70: Đại dương 10` (`Boss_28` `Boss_earless` + 2 quái thường `Penguin1/2`): [AUDIT_FIX_03_stage70_boss28.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/AUDIT_FIX_03_stage70_boss28.png)
- `PopupChooseEquip` chặn gắn `Thuốc giải x0` kèm toast thông báo: [AUDIT_FIX_03_choose_equip_zero_guard.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/AUDIT_FIX_03_choose_equip_zero_guard.png)
