# BATTLE_LOGIC_01 — Sửa Triệt Để Lỗi Chỉ Vào 1 Map & Chuẩn Hóa 3 Cơ Chế Trận Đấu Theo Logic Gốc APK (`BURNING`, `AUTO_BOOMB`, `RADAR`)

> **Mục tiêu:**
> 1. Sửa dứt điểm lỗi **"vẫn chỉ vào 1 map"** trên **mọi lối vào trận đấu** (Luyện tập, Phòng đội, Đấu trường, Chọn map, Chơi lại).
> 2. Chuẩn hóa 3 cơ chế trận đấu cốt lõi trích xuất trực tiếp từ source APK 2018 (`PlayerController.cs:setBurning`, `PlayerStatus.AUTO_BOOMB = 8`, `GameScene.cs:processRada` & `PlayerStatus.RADAR = 17`).
>
> **Số file PNG mới cần copy:** **0**.

---

## Nguồn Trích Xuất Từ APK Gốc (`Assembly-CSharp/`)

- `GameOfflineScene.cs` & `SearchArenaOverlay.cs`: Mỗi trận đấu mới (trừ khi người chơi chủ động chọn 1 map cụ thể) phải đổi map ngẫu nhiên qua 10 theme hợp lệ (không bị kẹt 1 map cố định).
- `PlayerController.cs:setBurning`: Khi có **Bình cứu hỏa (`#18`, `ItemUseModel.ITEM_REVIVAL`)** trong trận, kể cả **1v1 / PvE solo**, khi hết máu người chơi vẫn vào trạng thái **`BURNING` (`CHÁY XÉM`)** để tự cứu bằng `[Q]`/`[E]`, đồng thời đội địch trong **2v2** cũng có thể cứu đồng đội.
- `PlayerStatus.cs` (`AUTO_BOOMB = 8`, `CHAOTIC = 6`): Kỹ năng **Tiên cá** & vật phẩm **`#38 Bẫy tiên cá`** khớp `character.txt`/`item_consume.txt` ("đi vào thì ngẫu nhiên đặt bomb hoặc đi ngược") — trước đây chỉ có `IsChaotic` (đi ngược), **thiếu hẳn `AUTO_BOOMB`**.
- `PlayerStatus.cs` (`RADAR = 17`) & `GameScene.cs:processRada`: **`#45 Rada`** & **Pet 5 (Cánh cụt)** có công dụng thật là **hiển thị độ dài tia nổ của bom trên bàn cờ** trong `30s`, **không** phải ép `BombRange = MaxRangeCap`.

---

## Phần 1 — Sửa Triệt Để Lỗi Chỉ Vào 1 Map

### 1.1 `Assets/_Project/Scripts/Core/GameSessionConfig.cs`
Thêm cờ session (không lưu `PlayerPrefs`):
```csharp
/// <summary>True only when the player just picked a specific map manually for the upcoming battle.</summary>
public static bool UserManuallyPickedMap = false;
```

### 1.2 `Assets/_Project/Scripts/UI/RoomTeamPanelController.cs`
- Trong các hàm đổi/chọn map thủ công (đổi map `CuratedMapIds` & bấm random theo theme): đặt `GameSessionConfig.UserManuallyPickedMap = true;`.
- Trong nhánh fallback của `OnClickStart()` (khi `searchOverlay == null`):
  ```csharp
  if (!GameSessionConfig.UserManuallyPickedMap)
      GameSessionConfig.SelectedMapId = SearchArenaOverlay.PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
  GameSessionConfig.UserManuallyPickedMap = true;
  _lobby?.EnterBattle();
  ```

### 1.3 `Assets/_Project/Scripts/UI/MapSelectPanelController.cs`
- Trong hàm chọn map thủ công khi người chơi bấm vào thẻ map: đặt `GameSessionConfig.UserManuallyPickedMap = true;`.

### 1.4 `Assets/_Project/Scripts/UI/SearchArenaOverlay.cs`
- Trong `SearchRoutine`, thay:
  ```csharp
  // ORIG_01: Random PvP map across all 10 themes for Ranked / Arena (keep user-selected map in Practice)
  if (!GameSessionConfig.IsPracticeMode)
  {
      GameSessionConfig.SelectedMapId = PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
  }
  ```
  bằng:
  ```csharp
  // BATTLE_LOGIC_01: Randomize across all 10 themes in BOTH Practice and Ranked/Arena unless user just picked a map
  if (!GameSessionConfig.UserManuallyPickedMap)
  {
      GameSessionConfig.SelectedMapId = PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
      GameSessionConfig.UserManuallyPickedMap = true; // Prevent double-roll inside EnterBattle()
  }
  ```

### 1.5 `Assets/_Project/Scripts/UI/LobbySceneController.cs`
- Trong `EnterBattle()`:
  ```csharp
  public void EnterBattle()
  {
      PlayClick();
      bool isFreeBattle = GameSessionConfig.SelectedCampaignStageId <= 0
                          && GameSessionConfig.SelectedActivityType == 0
                          && GameSessionConfig.SelectedWarClanGateId <= 0;
      if (isFreeBattle && !GameSessionConfig.UserManuallyPickedMap)
      {
          GameSessionConfig.SelectedMapId = SearchArenaOverlay.PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
      }
      GameSessionConfig.UserManuallyPickedMap = false; // Always reset so the NEXT match rolls fresh
      GameSessionConfig.UseSessionInBattle = true;
      SceneManager.LoadScene(GameSessionConfig.BattleSceneName);
  }
  ```

### 1.6 `Assets/_Project/Scripts/Core/GameManager.cs`
- Trong `RestartMatch()`:
  ```csharp
  public void RestartMatch()
  {
      if (GameSessionConfig.UseSessionInBattle
          && GameSessionConfig.SelectedCampaignStageId <= 0
          && GameSessionConfig.SelectedActivityType == 0
          && GameSessionConfig.SelectedWarClanGateId <= 0)
      {
          GameSessionConfig.SelectedMapId = BoomBa.UI.SearchArenaOverlay.PickRandomPvpMapId(GameSessionConfig.SelectedMapId);
      }
      Time.timeScale = 1f;
      SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
  }
  ```

---

## Phần 2 — Chuẩn Hóa `BURNING` (`CHÁY XÉM`) Đúng APK Gốc

### 2.1 `Assets/_Project/Scripts/Battle/BattleConsumableController.cs`
Thêm method công khai:
```csharp
public bool HasSelfRescueCharge()
{
    for (int i = 0; i < SlotCount; i++)
    {
        if (_itemIds[i] > 0 && _charges[i] > 0 && GetEffectForItem(_itemIds[i]) == BattleConsumableEffect.SelfRescueNeedle)
            return true;
    }
    return false;
}
```

### 2.2 `Assets/_Project/Scripts/Player/UnitStats.cs`
Trong `TakeDamage(...)` (đoạn ~L613):
```csharp
bool hasSelfRescue = isPlayer
    && GetComponent<BoomBa.Battle.BattleConsumableController>()?.HasSelfRescueCharge() == true;
if (enableRescueState && !HasUsedRevival && !IsBurning && (hasAliveTeammate || hasSelfRescue))
{
    EnterBurning();
    return;
}
```
*(Cho phép người chơi 1v1 / PvE solo có mang Bình cứu hỏa `#18` vào trạng thái `BURNING` để tự cứu bằng `[Q]/[E]`, và bot trong 2v2 cũng vào được `BURNING`.)*

### 2.3 `Assets/_Project/Scripts/Core/GameManager.cs`
Tại chỗ gán `enableRescueState` trong `SpawnExtraBot` (dòng ~L217):
```csharp
st.enableRescueState = (teamId == 0 || GameSessionConfig.SelectedMode == 2);
```

---

## Phần 3 — Chuẩn Hóa `AUTO_BOOMB` (`PlayerStatus.AUTO_BOOMB = 8`)

### 3.1 `Assets/_Project/Scripts/Player/UnitStats.cs`
1. Thêm field:
   ```csharp
   public bool IsAutoBomb;                               // Tiên cá / Bẫy tiên cá = auto place bombs
   private float _autoBombTimer;
   ```
2. Thêm method:
   ```csharp
   public void ApplyAutoBomb(float duration)
   {
       IsAutoBomb = true;
       _autoBombTimer = Mathf.Max(_autoBombTimer, duration);
       SetTint(new Color(0.82f, 0.55f, 1f, 1f));
       FloatingText.Spawn(transform.position, "TỰ ĐẶT BOM!", Color.cyan);
   }
   ```
3. Trong `Update()`: tick giảm `_autoBombTimer`; khi về `0f` đặt `IsAutoBomb = false;` và trả tint về `Color.white` nếu `IsAlive && _hitFlashTimer <= 0f && !IsFrozen && !IsChaotic`.
4. Trong `CureDebuffs()` (`#47 Thuốc giải`, L349–359) **và cả 2 chỗ chết thực tế** (không có hàm `Die()`):
   - `TakeDamage()` (L618–622, nhánh `CurrentHp <= 0` không vào `BURNING`, trước `OnDied?.Invoke(this)`)
   - `ExecuteFromBurning()` (L644–654, trước `OnDied?.Invoke(this)`)
   → đặt `IsAutoBomb = false; _autoBombTimer = 0f;`.
5. Trong nhánh khôi phục sau hit-flash ở `Update()` (dòng ~L574): đổi `if (IsChaotic)` thành `if (IsChaotic || IsAutoBomb)`.

### 3.2 `Assets/_Project/Scripts/Player/PlayerController.cs` & `Assets/_Project/Scripts/AI/BotController.cs`
- Thêm `private float _autoBombPlaceTimer;`
- Trong `Update()`: khi `_stats != null && _stats.IsAlive && !_stats.IsBurning && !_stats.IsFrozen && _stats.IsAutoBomb`:
  - Giảm `_autoBombPlaceTimer -= Time.deltaTime;`
  - Khi `_autoBombPlaceTimer <= 0f`: đặt `_autoBombPlaceTimer = 0.55f;` rồi gọi `TryPlaceBomb();` (trên `PlayerController`) hoặc `if (BombManager.Instance != null && GridManager.Instance != null) BombManager.Instance.TryPlaceBomb(_stats, GridManager.Instance.WorldToGrid(transform.position));` (trên `BotController`).

### 3.3 `Assets/_Project/Scripts/Player/HeroSkillController.cs` (`MermaidHypnosisZone.CheckHits`) & `Assets/_Project/Scripts/Battle/BattleConsumableController.cs` (`MermaidConsumeTrap` `#38`)
- Khi trúng kẻ địch, đổi từ chỉ gọi `ApplyChaotic(5f)` sang random 50/50 chuẩn gốc (`target` ở `MermaidHypnosisZone.CheckHits` L254, `u` ở `MermaidConsumeTrap` L310):
  ```csharp
  if (UnityEngine.Random.value < 0.5f) target.ApplyChaotic(5f);
  else target.ApplyAutoBomb(5f);
  ```
  *(Dùng tên biến `u` tương ứng trong `MermaidConsumeTrap`.)*

---

## Phần 4 — Chuẩn Hóa `RADAR` (`PlayerStatus.RADAR = 17` / `GameScene.cs:processRada`)

### 4.1 `Assets/_Project/Scripts/Player/UnitStats.cs`
Trong `ApplyRadarMaxRange(float duration)` (giữ nguyên tên hàm để tương thích mọi nơi đang gọi):
- **KHÔNG** ghi đè `BombRange = MaxRangeCap` nữa.
- Chỉ bật cờ Radar đúng công dụng gốc (hiện độ dài tia nổ của bom):
  ```csharp
  public void ApplyRadarMaxRange(float duration)
  {
      HasRadar = true;
      _radarTimer = Mathf.Max(_radarTimer, duration);
      FloatingText.Spawn(transform.position, "RADA 30s!", Color.cyan);
      OnStatsChanged?.Invoke(this);
  }
  ```
- Khi `_radarTimer` hết hạn trong `Update()`: chỉ đặt `HasRadar = false;` (bỏ phần khôi phục `_savedRangeBeforeRadar` vào `BombRange`, đồng thời xóa luôn field `_savedRangeBeforeRadar` ở `UnitStats.cs:99` để tránh warning CS0414).

### 4.2 `Assets/_Project/Scripts/Bomb/Bomb.cs`
1. Thêm property: `public int Range => _range;`.
2. Thêm hiển thị vùng nổ Radar khi người chơi local bật `HasRadar`:
   - `private readonly List<GameObject> _radarTiles = new List<GameObject>();`
   - `private bool _radarShown;`
   - `private Vector2Int _lastRadarCell;`
   - `private static Sprite _radarTileSprite;`
   - Trong `Update()` (khi `!_exploded`): kiểm tra có `UnitStats` với `isPlayer && HasRadar` trong `UnitStats.AllUnits`.
     - Nếu `true` và (`!_radarShown || _lastRadarCell != _cell`): gọi `RefreshRadarPreview()`.
     - Nếu `false` và `_radarShown`: gọi `ClearRadarPreview()`.
   - `RefreshRadarPreview()` lấy `GridManager.Instance.ComputeBlastCells(_cell, _range)`, tạo các quad trắng 16×16 (`sortingLayerName = "Ground"`, `sortingOrder = 6`, `color = new Color(1f, 0.25f, 0.15f, 0.35f)`, `localScale = Vector3.one * 0.92f`) đặt làm con của `transform` tại đúng `GridToWorld(c)`.
   - Gọi `ClearRadarPreview()` trong `Explode()`, `DisarmWithoutExploding()` (nếu có) và `OnDestroy()`.

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — Đổi map thật trên MỌI lối vào:** Gọi `LobbySceneController.EnterBattle()` (hoặc `SearchArenaOverlay.PickRandomPvpMapId`) và `GameManager.RestartMatch()` 5 lần liên tiếp trong PvP / Luyện tập → thu được ít nhất 3 `mapId` khác nhau; khi đặt `UserManuallyPickedMap = true` và `SelectedMapId = 2211` thì giữ đúng `2211` rồi tự reset cờ về `false`.
2. **Test 2 — `BURNING` 1v1 tự cứu với `#18`:** Player solo (không có đồng đội sống) mang Bình cứu hỏa `#18` nhận sát thương trí mạng → vào `IsBurning == true` thay vì chết ngay; dùng `[Q]`/`[E]` cứu thành công.
3. **Test 3 — `AUTO_BOOMB` & `#47 Thuốc giải`:** Gọi `ApplyAutoBomb(5f)` lên player/bot → `IsAutoBomb == true` và tự đặt ít nhất 1 quả bom trong vòng `1.0s`; gọi `CureDebuffs()` → `IsAutoBomb == false`.
4. **Test 4 — `RADAR` chuẩn gốc:** Gọi `ApplyRadarMaxRange(30f)` khi `BombRange == 2` → `HasRadar == true` và `BombRange` **vẫn bằng `2`**; trên bàn cờ có bom đang đặt xuất hiện các tile cảnh báo `_radarTiles` (`Ground`, `sortingOrder = 6`), tự biến mất khi bom nổ hoặc hết Radar.
5. **Test 5 — Unity Console = 0 errors**, không có lỗi null ref khi đổi scene.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: Hai lần vào trận / Chơi lại liên tiếp ra 2 map khác nhau (hoặc 1 map có `RADAR` hiển thị tia nổ chữ thập đỏ cam rõ ràng trên sàn).
   - Ảnh 2: Trạng thái `BURNING` (`CHÁY XÉM`) trong trận 1v1 hoặc `RADAR` tia nổ chữ thập đỏ cam rõ ràng.
7. Ghi báo cáo vào `_handoff/03_done/BATTLE_LOGIC_01_report.md` và cập nhật `00_BOARD.md`.
