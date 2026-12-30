# POLISH_FIX_01 — Đồng Bộ Kho Vật Phẩm (Shop ↔ Trang Bị ↔ Trận Đấu), Sửa Icon Shop, Nối Loading Screen & Khít Nền Viền Map

> **Quy trình:** Thực thi theo `game-replica-pipeline` (Rà toàn diện project + soi ảnh chụp mới nhất + cổng QA độc lập).
>
> **Số file PNG mới cần copy:** **0** (tất cả `consume_*.png` đã có sẵn tại `Assets/BoomBaAssets/UI_Original/consume/`).
>
> **Phạm vi:** **6 file runtime C#** + **1 Editor builder** (`PolishFix1Builder.cs`).

---

## Tóm Tắt 4 Lỗi Hệ Thống Phát Hiện Trong Lượt Rà Toàn Project

1. **Đứt mạch tồn kho vật phẩm `Shop ↔ PopupChooseEquip ↔ Battle`:**
   - `UfoManager.GetConsumeItemQty(itemId)` và `ShopAndSellPanelController.GetItemQty(id)` cùng dùng key `PlayerPrefs` `"BoomBa_ConsumeQty_"`, **nhưng** default khác nhau (`5` vs `0`), còn `BattleConsumableController.ReloadFromSession()` đang **bỏ qua tồn kho thật** (luôn hardcode `DefaultChargesPerSlot = 2`) và khi dùng `[Q]/[E]` trong trận **không hề trừ kho**!
2. **Icon vật phẩm trong Shop ánh xạ sai theo `id - 1`:**
   - `ShopAndSellPanelController.GetConsumeSprite(int id)` (L582–587) đang lấy `consumeIconSprites[Mathf.Clamp(id - 1, 0, len - 1)]` thay vì tra theo tên sprite `$"consume_{id}"`.
3. **5 điểm chuyển scene vẫn bỏ qua `SceneLoadingOverlay`:**
   - `BattleHUD.ReturnToLobby()` (L439), `BattleHUD.GoToNextCampaignStage(int nextStageId)` (L719), và `LoginSceneController.cs` (L101, L106, L146) đều gọi thẳng `SceneManager.LoadScene(...)`.
4. **Khe hở dọc giữa bàn cờ `13×13` và ảnh nền 2 bên (`bgr_1` / `bgr_2`):**
   - Trong `MAPFIX02_sea_1061_ysort_depth.png` (và `map_2700`), `MapSideLeft` / `MapSideRight` (`400×640 @ PPU 55 = 7.27×11.64`) thấp hơn bàn cờ `13×13`, tạo khe hở xanh/teal dọc hai bên.

---

## Bước 1 — Đồng Bộ Kho Vật Phẩm (`UfoManager.cs`, `ShopAndSellPanelController.cs`, `BattleConsumableController.cs`)

### 1.1 `Assets/_Project/Scripts/Core/UfoManager.cs`
- Sửa `GetConsumeItemQty(int itemId)`: chỉ mặc định `5` cho **11 vật phẩm trận đấu thật** (`itemId == 18 || (itemId >= 38 && itemId <= 47)`), còn các item khác mặc định `0`:
  ```csharp
  public static int GetConsumeItemQty(int itemId)
  {
      int defaultQty = (itemId == 18 || (itemId >= 38 && itemId <= 47)) ? 5 : 0;
      return Mathf.Max(0, PlayerPrefs.GetInt(KeyConsumeQtyPrefix + itemId, defaultQty));
  }

  public static void SetConsumeItemQty(int itemId, int qty)
  {
      PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, Mathf.Max(0, qty));
      PlayerPrefs.Save();
  }
  ```

### 1.2 `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs`
- Đổi `GetItemQty(int id)` và `SetItemQty(int id, int qty)` (L159–160) ủy quyền trực tiếp sang `UfoManager`:
  ```csharp
  public static int GetItemQty(int id) => UfoManager.GetConsumeItemQty(id);
  private static void SetItemQty(int id, int qty) => UfoManager.SetConsumeItemQty(id, qty);
  ```

### 1.3 `Assets/_Project/Scripts/Battle/BattleConsumableController.cs`
- Trong `ReloadFromSession()`: lấy số lượng từ kho thật (tối đa `5` mỗi trận):
  ```csharp
  int ownedQty = id > 0 ? UfoManager.GetConsumeItemQty(id) : 0;
  _charges[i] = Mathf.Min(5, ownedQty);
  ```
- Trong `TryUseSlot(int slotIdx)`: sau khi hiệu ứng vật phẩm kích hoạt thành công và trừ `_charges[slotIdx]`, gọi thêm:
  ```csharp
  UfoManager.TryConsumeItem(_itemIds[slotIdx]);
  ```

---

## Bước 2 — Sửa Icon Shop (`ShopAndSellPanelController.cs` + `PolishFix1Builder.cs`)

### 2.1 `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs`
- Thêm `private Dictionary<string, Sprite> _consumeIconMap;`.
- Trong `GetConsumeSprite(int id)` (L582–587, đổi sang `public Sprite GetConsumeSprite(int id)` để test gọi trực tiếp được):
  - Khởi tạo lười `_consumeIconMap` từ `consumeIconSprites` (`sp.name` → `sp`).
  - Tìm `$"consume_{id}"` trong `_consumeIconMap` **trước**; chỉ fallback về `consumeIconSprites[Mathf.Clamp(id - 1, ...)]` khi không có.

### 2.2 Tạo `Assets/_Project/Editor/PolishFix1Builder.cs`
Menu: `BoomBa/Fix/Apply Polish Fix 01`
- Quét toàn bộ `Assets/BoomBaAssets/UI_Original/consume/consume_*.png`, nạp thành `Sprite[]` (sắp xếp theo tên), gán vào `ShopAndSellPanelController.consumeIconSprites` trong `Assets/_Project/Scenes/LobbyScene.unity`, rồi đánh dấu dirty & lưu scene.

---

## Bước 3 — Nối Đủ 5 Điểm Chuyển Scene Qua `SceneLoadingOverlay`

- `Assets/_Project/Scripts/UI/BattleHUD.cs`:
  - `ReturnToLobby()` (L439): `SceneManager.LoadScene(GameSessionConfig.LobbySceneName)` → **`SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName)`**.
  - `GoToNextCampaignStage(int nextStageId)` (L719): `SceneManager.LoadScene(GameSessionConfig.BattleSceneName)` → **`SceneLoadingOverlay.LoadScene(GameSessionConfig.BattleSceneName)`**.
- `Assets/_Project/Scripts/UI/LoginSceneController.cs` (L101, L106, L146):
  - `SceneManager.LoadScene(GameSessionConfig.LobbySceneName)` → **`SceneLoadingOverlay.LoadScene(GameSessionConfig.LobbySceneName)`**.

---

## Bước 4 — Khít Nền Viền 2 Bên Map Trong `Assets/_Project/Scripts/Grid/GridManager.cs`

Trong `SpawnThemeBackdrop(MapThemeCatalog.ThemeEntry theme)`:
- Tính scale đồng nhất để chiều cao `MapSideLeft`/`MapSideRight` luôn phủ kín chiều cao bàn cờ `boardH = height * cellSize`:
  ```csharp
  float boardH = height * cellSize;
  if (left != null)
  {
      var leftGo = new GameObject("MapSideLeft");
      leftGo.transform.SetParent(_groundContainer, false);
      float scale = Mathf.Max(1f, boardH / Mathf.Max(0.01f, left.bounds.size.y));
      leftGo.transform.localScale = new Vector3(scale, scale, 1f);
      float leftHalfW = left.bounds.extents.x * scale;
      leftGo.transform.position = new Vector3(-(halfBoardW + leftHalfW - 0.05f), 0f, 0f);
      var sr = leftGo.AddComponent<SpriteRenderer>();
      sr.sprite = left;
      sr.sortingLayerName = "Ground";
      sr.sortingOrder = -20;
  }
  // Làm tương tự cho MapSideRight ở +(halfBoardW + rightHalfW - 0.05f)
  ```

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — Đồng bộ kho Shop ↔ Trang bị ↔ Battle:** Mua thêm `+1` vật phẩm `#18` ở Shop → `UfoManager.GetConsumeItemQty(18)` tăng `+1` khớp ngay với `PopupChooseEquip`; vào trận `BattleConsumableController.ReloadFromSession()` nạp đúng `Min(5, ownedQty)`; dùng `[Q]`/`[E]` thành công làm `UfoManager.GetConsumeItemQty(id)` giảm đúng `-1`.
2. **Test 2 — Default tồn kho sạch:** 11 item chiến đấu (`18, 38..47`) mặc định `5`; các item không phải battle mặc định `0` khi chưa có key `PlayerPrefs`.
3. **Test 3 — Icon Shop đúng tên `consume_{id}`:** `ShopAndSellPanelController.GetConsumeSprite(18)` trả về sprite tên `"consume_18"`, `GetConsumeSprite(39)` trả về `"consume_39"`.
4. **Test 4 — Khít nền 2 bên (`map_1061`, `map_2700`):** `MapSideLeft`/`MapSideRight` có chiều cao `>= height * cellSize` và mép trong áp sát bàn cờ (`overlap ≈ 0.05`).
5. **Test 5 — Unity Console = 0 errors**.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: Shop tab `Vật phẩm` hiện đúng icon `consume_{id}.png` & số lượng khớp kho thật.
   - Ảnh 2: `BattleScene` `map_1061` (`Sea`) hoặc `map_2700` (`Gold1`) nền 2 bên áp sát bàn cờ không còn khe hở dọc.
7. Ghi báo cáo vào `_handoff/03_done/POLISH_FIX_01_report.md` và cập nhật `00_BOARD.md`.
