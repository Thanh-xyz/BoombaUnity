# AUDIT_FIX_03 — Mở rộng đủ 28/28 Spine Quái/Boss, Sửa nhận diện Boss thật, Hoàn tất 100% Loading Screen & Chặn lỗi Kho/Ví

> **Nguồn:** Tổng hợp Audit Đợt 5 (`B3_pve_boss_monsters_campaign_ai.md`, `C1_ui_login_loading_lobby_equip.md`, `C3_ui_shop_lucky_clan_social_missions_economy.md`) từ 3 OpenCode workers (`worker13`, `worker14`, `worker15`), đã kiểm tra trực tiếp trên code hiện tại.
> **Mục tiêu:** Vá dứt điểm 4 lỗi thật cuối cùng trong đợt rà soát toàn diện 9/9 mảng của game Boom Bá Online.

---

## Phần 1 — Sửa nhận diện Boss thật ở `MonsterSpawner.cs` (hết biến quái thường đầu tiên thành Boss)

- **Bằng chứng:**
  - `BattleScene.unity:8008-8036` đã nối sẵn đủ `28/28` `monsterSkeletons` (`monster/1..28`), chỉ còn comment `[Header("15 Verified Spine 3.4.02 Monsters (monster/1..15)")]` cũ ở `MonsterSpawner.cs:36` và `IsBossMonsterId(int id)` ở L268 đã có đủ 7 Boss `{3, 6, 9, 12, 15, 25, 28}`.
  - **Lỗi thật tại `MonsterSpawner.cs:132`:** `bool isBoss = IsBossMonsterId(rawId) || (isBossStage && i == 0);` khiến ở các ải chia hết cho 10 (ví dụ Stage 10 `[1, 2, 3]`, Stage 70 `[26, 27, 28]`), con quái thường đầu tiên (`i == 0`) bị biến thành Boss thay vì chỉ có con Boss thật (`3` hoặc `28`)!
- **Cách sửa trong `Assets/_Project/Scripts/Monster/MonsterSpawner.cs`:**
  1. Cập nhật L36: `[Header("28 Verified Spine 3.4.02 Monsters (monster/1..28)")]`.
  2. Trước vòng lặp `for` (khoảng L125), kiểm tra nhanh trong `stage.data_monster` có phần tử nào thỏa `IsBossMonsterId(x.id)` không:
     ```csharp
     bool hasExplicitBoss = false;
     for (int k = 0; k < stage.data_monster.Length; k++)
         if (IsBossMonsterId(stage.data_monster[k].id)) { hasExplicitBoss = true; break; }
     ```
  3. Ở L132, đổi thành:
     ```csharp
     bool isBoss = IsBossMonsterId(rawId) || (isBossStage && !hasExplicitBoss && i == stage.data_monster.Length - 1);
     ```
  *(Không cần tạo Editor Builder dựng lại `monsterSkeletons` vì `BattleScene.unity` đã có đủ 28/28 phần tử non-null.)*

---

## Phần 2 — Nối nốt 3 điểm chuyển scene cuối cùng qua `SceneLoadingOverlay.LoadScene(string)`

- **Hiện trạng:** Còn đúng 3 chỗ gọi `SceneManager.LoadScene(...)` trực tiếp (nháy màn hình đen, bỏ qua màn Loading gốc):
  1. `Assets/_Project/Scripts/UI/LobbySceneController.cs:223`: `SceneManager.LoadScene(GameSessionConfig.LoginSceneName);` → đổi thành `SceneLoadingOverlay.LoadScene(GameSessionConfig.LoginSceneName);`.
  2. `Assets/_Project/Scripts/UI/SettingsPopupController.cs:146`: `SceneManager.LoadScene(GameSessionConfig.LoginSceneName);` → đổi thành `SceneLoadingOverlay.LoadScene(GameSessionConfig.LoginSceneName);` (giữ `Time.timeScale = 1f;` ở L145).
  3. `Assets/_Project/Scripts/Core/GameManager.cs:499`: đang là `SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);` (kiểu `int`). Vì `SceneLoadingOverlay.LoadScene(string sceneName)` chỉ nhận `string`, **bắt buộc đổi thành**:
     ```csharp
     BoomBa.UI.SceneLoadingOverlay.LoadScene(SceneManager.GetActiveScene().name);
     ```

---

## Phần 3 — Chặn gắn Battle Item khi tồn kho `== 0` (`UfoAndChooseEquipController.cs`)

- **Hiện trạng:** `Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs:402-426` (`OnChooseConsumeItem(int itemId)`) không kiểm tra số lượng tồn kho, cho phép gắn vật phẩm đã hết (`qty == 0`) vào ô `[Q]/[E]`.
- **Cách sửa trong `OnChooseConsumeItem(int itemId)`:**
  - Thêm guard ngay đầu hàm (sau `PlayClick()`):
    ```csharp
    int qty = UfoManager.GetConsumeItemQty(itemId);
    if (qty <= 0)
    {
        if (chooseToastTxt != null) chooseToastTxt.text = "Vật phẩm đã hết! Hãy mua thêm ở Cửa hàng.";
        return;
    }
    ```

---

## Phần 4 — Chặn giao dịch số âm ở `PlayerEconomy.TrySpendGold` & `TrySpendGem`

- **Hiện trạng:** `Assets/_Project/Scripts/Core/PlayerEconomy.cs:188-204` đang viết `if (amount <= 0) return true;` nên truyền số âm vẫn trả về `true`.
- **Cách sửa:**
  - Trong cả `TrySpendGold(int amount)` và `TrySpendGem(int amount)`:
    ```csharp
    if (amount < 0) return false;
    if (amount == 0) return true;
    ```

---

## Phần 5 — Kiểm thử Play Mode & Tiêu chí nghiệm thu (Bắt buộc)

1. `Unity Console = 0 errors` sau compile (gói thuần 5 file C#, không cần tạo Editor Builder mới).
2. **Test 1 (28/28 Spine Quái & Boss thật):**
   - Kiểm tra `MonsterSpawner.monsterSkeletons.Length == 28` (không có phần tử null).
   - Vào Stage `70` (hoặc Stage `10`): xác nhận quái `26/27` (hoặc `1/2`) spawn là quái thường, chỉ duy nhất Boss `28` (hoặc `3`) spawn là Boss với đúng Spine ID `28` (không bị kẹp về Spine `15`).
3. **Test 2 (100% Loading Screen):** Bấm `Chơi lại` trong trận (`GameManager.RestartMatch`) và bấm `Đăng xuất` (`SettingsPopupController.Logout`) → cả 2 đều hiện `SceneLoadingOverlay` mượt mà.
4. **Test 3 (Guard tồn kho & số âm):**
   - Set `UfoManager.SetConsumeItemQty(47, 0)` → bấm chọn item `#47` trong `PopupChooseEquip` bị từ chối với toast `"Vật phẩm đã hết!"`, không gắn vào ô `[Q]/[E]`.
   - `PlayerEconomy.TrySpendGold(-100)` và `PlayerEconomy.TrySpendGem(-10)` đều trả về `false`.
5. Chụp **2 ảnh xác minh** vào `_handoff/03_done/screenshots/` (`AUDIT_FIX_03_stage70_boss28.png` và `AUDIT_FIX_03_choose_equip_zero_guard.png`), ghi `_handoff/03_done/AUDIT_FIX_03_report.md`, cập nhật `_handoff/00_BOARD.md` thành `DONE`.
