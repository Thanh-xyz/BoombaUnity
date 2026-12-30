# WAITING_FIX_01 — Sửa Toàn Bộ Lỗi Màn Chờ (Phòng Đấu, Tìm Trận & Màn Loading Gốc Boom Bá)

> **Quy trình:** Thực thi theo `game-replica-pipeline` (Soi trực tiếp 3 ảnh chụp `VS01_room_team.png`, `VS01_arena_and_search.png`, `p17_loading_fixed.png` + audit code thật + cổng QA độc lập).
>
> **Số file PNG mới cần copy:** **0** (`scene/background.png`, `loginscene/logo.png`, `loading/bomb/Boom01-Idle_0..7.png` đều đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`).
>
> **Phạm vi:** **4 file runtime C#** + **1 file Editor builder** (`WaitingScreenFix1Builder.cs`).

---

## Tóm Tắt Các Lỗi Đã Soi Trực Tiếp Từ Ảnh & Code

1. **`VS01_room_team.png` — Chữ mờ trên thẻ phải kem, map lỗi trong `CuratedMapIds` & rò trang phục Hero khác:**
   - Các nhãn `"Tỉ lệ thắng:"`, `"Chuỗi thắng:"`, `"Map 1 — Rừng Cỏ"` đang để **chữ trắng trên nền kem sáng** nên rất khó đọc.
   - `CuratedMapIds` (L124) đang chứa cả map test lỗi **`10001`, `9000`** và map PvE (`1, 1011..1051`).
   - `OpenRoom(...)` chưa reset `GameSessionConfig.UserManuallyPickedMap = false;`.
   - `PHÒNG ĐẤU XẾP HẠNG` (random 10 theme) vẫn hiện nút `<`/`>`.
   - `ResolvePlayerHeroAvatarId()` (L277) thêm kiểm tra defense-in-depth `skin.characterId == GameSessionConfig.SelectedHeroId` *(bổ trợ cho `CosmeticBonusManager.GetActiveSkin()` đã lọc sẵn)*.
2. **`VS01_arena_and_search.png` — Cắt chữ tìm trận:**
   - `"Đang tìm đối thủ Đấu Trường..."` bị cắt cụt thành **`"Đang tìm đối thủ Đấu"`**.
3. **`p17_loading_fixed.png` — Màn Loading thiếu logo gốc, thiếu `%` & chưa được `EnterBattle()` gọi:**
   - Giữ nền xanh hình thoi sạch `Assets/BoomBaAssets/UI_Original/scene/background.png` *(lưu ý: `loading/loadingscene/bgr.png` là mask tia sáng đen-trắng và `loading/loading.png` là spritesheet spinner 8 frame — **KHÔNG** dùng làm ảnh nền toàn màn hình!)*.
   - Thiếu logo gốc **`loginscene/logo.png`**, thiếu nhãn `%`, và `LobbySceneController.EnterBattle()` đang gọi thẳng `SceneManager.LoadScene(...)` (L744) bỏ qua hoàn toàn `SceneLoadingOverlay`!

---

## Bước 1 — Sửa `Assets/_Project/Scripts/UI/RoomTeamPanelController.cs`

1. **Làm sạch `CuratedMapIds` (L124)** — 10 map đại diện đủ 10 theme (`grass, ice, desert, candy, volcano, boat, sea, angcovat, gold1, gold`), bỏ hẳn `10001`, `9000` *(ghi chú: `map_1061` theme `sea` có `monsters` do toàn bộ 21 map `sea` gốc đều là map PvE; `MonsterSpawner` chỉ spawn quái ở chế độ PvE)*:
   ```csharp
   private static readonly int[] CuratedMapIds = { 2000, 2100, 2200, 2300, 2400, 2500, 1061, 2600, 2700, 3000 };
   ```
2. **Reset cờ chọn map thủ công khi mở phòng mới (`OpenRoom`, L101–108):**
   ```csharp
   GameSessionConfig.UserManuallyPickedMap = false;
   ```
3. **Ẩn nút `<`/`>` khi ở chế độ Xếp hạng & tăng tương phản chữ (`RefreshView()`):**
   ```csharp
   if (mapPrevButton != null) mapPrevButton.gameObject.SetActive(practice);
   if (mapNextButton != null) mapNextButton.gameObject.SetActive(practice);
   if (mapNameText != null) mapNameText.color = new Color(0.28f, 0.14f, 0.04f, 1f);
   ```
4. **Defense-in-depth `ResolvePlayerHeroAvatarId()` (L277):**
   ```csharp
   private int ResolvePlayerHeroAvatarId()
   {
       var skin = CosmeticBonusManager.GetActiveSkin();
       if (skin != null && skin.id > 0 && skin.characterId == GameSessionConfig.SelectedHeroId)
           return skin.id;
       return ResolveDefaultHeroAvatarId(GameSessionConfig.SelectedHeroId);
   }
   ```

---

## Bước 2 — Sửa `Assets/_Project/Scripts/UI/SearchArenaOverlay.cs`

Trong `StartSearch(...)` (sau khi tìm `statusText`):
```csharp
if (statusText != null)
{
    statusText.horizontalOverflow = HorizontalWrapMode.Wrap;
    statusText.verticalOverflow = VerticalWrapMode.Overflow;
    statusText.fontSize = 18;
    if (statusText.rectTransform.sizeDelta.x < 300f)
        statusText.rectTransform.sizeDelta = new Vector2(310f, 54f);
    statusText.text = isArena ? "Đang tìm đối thủ Đấu Trường..." : "Đang tìm đối thủ...";
}
```

---

## Bước 3 — Sửa `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs` & `LobbySceneController.cs`

### 3.1 `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs`
1. **Giữ đúng ảnh nền toàn màn hình sạch `scene/background.png`** trong `LoadLoadingBackgroundSprite()` *(**KHÔNG** dùng `loading/loadingscene/bgr.png` vì là mask tia sáng đen-trắng, và **KHÔNG** dùng `loading/loading.png` vì là spritesheet spinner 8 frame!)*:
   ```csharp
   string[] candidates =
   {
       Path.Combine(Application.dataPath, "BoomBaAssets", "UI_Original", "scene", "background.png")
   };
   ```
2. **Thêm helper load logo `loginscene/logo.png` & tạo UI logo + phần trăm `_percentText` trong `BuildOverlayUI()`:**
   - Field `private Text _percentText;`.
   - `LoadingLogo`: child của `_overlayRoot`, `anchoredPosition = new Vector2(0f, 145f)`, `sizeDelta = new Vector2(420f, 180f)`, `preserveAspect = true`.
   - `PercentText`: child của `barBg`, `anchoredPosition = Vector2.zero`, `sizeDelta = new Vector2(120f, 28f)`, `fontSize = 18`, `FontStyle.Bold`, `Color.white`, `Outline` đen, text `"0%"`.
3. **Trong `LoadRoutine(string sceneName)`:**
   - Duy trì hiển thị tối thiểu `0.45f` giây (`float minDisplay = 0.45f; float elapsed = 0f;`) để người chơi kịp thấy màn Loading, bom xoay & mẹo game gốc.
   - Cập nhật đồng bộ `_progressFill.fillAmount = p;` và `_percentText.text = $"{Mathf.RoundToInt(p * 100f)}%";`.

### 3.2 `Assets/_Project/Scripts/UI/LobbySceneController.cs`
Trong `EnterBattle()`:
- Đổi `SceneManager.LoadScene(GameSessionConfig.BattleSceneName);` thành:
  ```csharp
  SceneLoadingOverlay.LoadScene(GameSessionConfig.BattleSceneName);
  ```

---

## Bước 4 — Tạo Editor Builder `Assets/_Project/Editor/WaitingScreenFix1Builder.cs`

Menu: `BoomBa/Fix/Apply Waiting Screen Fix 01`
1. Mở `Assets/_Project/Scenes/LobbyScene.unity`.
2. Tìm `VS01_PanelSearchArena` → `StatusText`:
   - `sizeDelta = new Vector2(310f, 54f)`
   - `anchoredPosition = new Vector2(46f, 22f)`
   - `fontSize = 18`, `horizontalOverflow = HorizontalWrapMode.Wrap`, `verticalOverflow = VerticalWrapMode.Overflow`
3. Tìm `VS01_RoomTeamPanel` (tìm theo tên child đệ quy):
   - Đặt màu nâu đậm `new Color(0.28f, 0.14f, 0.04f, 1f)` cho `LblWR`, `LblStreak`, `MapName`.
   - Đặt màu xanh đậm `new Color(0.08f, 0.36f, 0.62f, 1f)` cho `ValWR` và màu cam đậm `new Color(0.76f, 0.40f, 0.02f, 1f)` cho `ValStreak`.
4. Đánh dấu dirty & lưu `LobbyScene.unity`.

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — `RoomTeamPanel` (Xếp hạng vs Luyện tập):** Mở `OpenRoom(false)` → ẩn `mapPrevButton`/`mapNextButton`, reset `UserManuallyPickedMap == false`, chữ `LblWR`/`LblStreak`/`MapName` màu nâu đậm dễ đọc; mở `OpenRoom(true)` → hiện `<`/`>`, `CuratedMapIds` không chứa `10001` hay `9000`.
2. **Test 2 — Chống rò Skin:** Khi trang bị Skin của Hero 1 rồi chuyển sang Hero 2, `ResolvePlayerHeroAvatarId()` trả về avatar mặc định của Hero 2 (`11`), **không** trả về Skin của Hero 1.
3. **Test 3 — `SearchArenaOverlay` không cắt chữ:** Gọi `StartSearch(..., isArena: true)` → `statusText.text == "Đang tìm đối thủ Đấu Trường..."`, `sizeDelta.x >= 300f`, `horizontalOverflow == Wrap`.
4. **Test 4 — `SceneLoadingOverlay` đúng art gốc:** `LoadLoadingBackgroundSprite()` nạp được `scene/background.png` (không dùng `loadingscene/bgr.png` mask đen hay `loading.png` spinner), có `LoadingLogo` (`logo.png`), có `PercentText` (`"0%".."100%"`), có `LoadingBombAnim` & `TipText`.
5. **Test 5 — Unity Console = 0 errors**.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: `RoomTeamPanel` (Xếp hạng hoặc Luyện tập) rõ chữ trên thẻ kem phải + `SearchArenaOverlay` hiển thị đầy đủ `"Đang tìm đối thủ Đấu Trường..."`.
   - Ảnh 2: `SceneLoadingOverlay` hiển thị đầy đủ nền xanh sạch `scene/background.png` + logo `BOOM BÁ ONLINE` (`logo.png`) + bom xoay + thanh tiến trình `%` + mẹo tiếng Việt.
7. Ghi báo cáo vào `_handoff/03_done/WAITING_FIX_01_report.md` và cập nhật `00_BOARD.md`.
