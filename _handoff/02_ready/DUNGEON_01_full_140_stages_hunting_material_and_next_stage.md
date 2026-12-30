# DUNGEON_01 — Mở Full 140 Ải Phó Bản Thật, Đi Săn / Tinh Thạch Vào Trận & Nút Ải Tiếp Theo

> **Loại gói:** Dungeon & Campaign Vertical Slice (**Mở khóa đủ 7 Đảo × 10 Ải Thường + 7 Đảo × 10 Ải Siêu Khó + Đi Săn + Tinh Thạch + Nút `Ải Tiếp Theo` + Play Mode Test chung 1 gói**).  
> **Mục tiêu:** Sửa triệt để tình trạng phó bản chỉ chạy 15 ải cứng / 2 map (`map_1`, `map_1011`) và Đi Săn/Tinh Thạch cộng thưởng ngay không vào trận:
> 1. **140/140 ải thật** từ `map.txt` (`1..70` Thường & `1001..1070` Siêu Khó) mỗi ải tải đúng **`map_{stageId}.json`** riêng và đội hình quái/Boss riêng!
> 2. **Đi Săn (`PopupHunting`, 5 cấp)** tải map vàng `map_2700..2704.json` vào trận thật, chỉ trao `80K..400K Gold` khi **thắng**.
> 3. **Tinh Thạch (`PopupMaterialAction`, 5 cấp)** vào trận thật có hiệu ứng **Độc định kỳ**, chỉ trao Gold + **3 nguyên liệu thật (`BoomBa_MatQty_{tier}`)** khi **thắng**.
> 4. **Nút `Ải Tiếp Theo`** trên `EndGame` (`BattleHUD.cs`) khi thắng ải phó bản.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/DUNGEON_01_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

- **140/140 file `map_*.json` đã có sẵn** trong `Assets/BoomBaAssets/Database/map/`:
  - 7 Đảo Thường (`1..70`): Đảo 1 (`1..10 Khu rừng`), Đảo 2 (`11..20 Bắc cực`), Đảo 3 (`21..30 Sa mạc`), Đảo 4 (`31..40 Bánh kẹo`), Đảo 5 (`41..50 Núi lửa`), Đảo 6 (`51..60 Thuyền chiến`), Đảo 7 (`61..70 Đại dương`).
  - 7 Đảo Siêu Khó (`1001..1070`): Rừng rậm → Đáy biển (`1001..1070`).
- **Map Đi Săn (Gold):** `map_2700.json` .. `map_2704.json` (đã xác minh tồn tại).
- **Quái/Boss Spine `3.4.02`:** 28/28 đã có trong `BoomBa`.

---

## Phần A — Mở Rộng `GameSessionConfig.cs`

Trong [GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs):
1. Mở rộng `CampaignUnlockedStage` từ `Mathf.Clamp(..., 1, 15)` → **`Mathf.Clamp(..., 1, 70)`** (giữ default `15` hoặc `10` để test mượt Đảo 1–2 ngay).
2. Thêm:
   ```csharp
   private const string KeySuperCampaignUnlocked = "BoomBa_SuperCampaignUnlocked";
   public static int SuperCampaignUnlockedStage
   {
       get => Mathf.Clamp(PlayerPrefs.GetInt(KeySuperCampaignUnlocked, 1001), 1001, 1070);
       set { PlayerPrefs.SetInt(KeySuperCampaignUnlocked, Mathf.Clamp(value, 1001, 1070)); PlayerPrefs.Save(); }
   }

   /// <summary>0 = None, 1 = Hunting (Đi Săn), 2 = Material (Tinh Thạch)</summary>
   public static int SelectedActivityType;
   public static int SelectedActivityLevel = 1; // 1..5
   ```
3. Cập nhật `SetStageStars(int stageId, int stars)`:
   - Nếu `stageId >= 1 && stageId <= 70`: khi `c > 0 && stageId >= CampaignUnlockedStage && stageId < 70` → `CampaignUnlockedStage = stageId + 1;`.
   - Nếu `stageId >= 1001 && stageId <= 1070`: khi `c > 0 && stageId >= SuperCampaignUnlockedStage && stageId < 1070` → `SuperCampaignUnlockedStage = stageId + 1;`.
4. Thêm helper:
   ```csharp
   public static int GetIslandTotalStars(int islandIdx, bool isSuper)
   {
       int baseId = (isSuper ? 1000 : 0) + Mathf.Clamp(islandIdx, 0, 6) * 10;
       int sum = 0;
       for (int i = 1; i <= 10; i++) sum += GetStageStars(baseId + i);
       return sum;
   }
   ```

---

## Phần B — `CampaignPanelController.cs` (7 Đảo × 10 Ải Thật, Thường & Siêu Khó)

Trong [CampaignPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/CampaignPanelController.cs):
1. Thêm `private int _currentIslandIndex = 0;` và helper:
   - `private static int GetBaseStageId(int islandIdx, bool isSuper) => (isSuper ? 1000 : 0) + Mathf.Clamp(islandIdx, 0, 6) * 10;`
   - `private static bool IsStageUnlocked(int stageId) => (stageId >= 1001) ? (stageId <= GameSessionConfig.SuperCampaignUnlockedStage) : (stageId <= GameSessionConfig.CampaignUnlockedStage);`
2. Trong `Initialize(...)`: khi bấm `stageButtons[i]` (`i = 0..14`), tính **`int stageId = GetBaseStageId(_currentIslandIndex, GameSessionConfig.IsSuperBossMode) + i + 1;`** (không hardcode `i + 1` nữa!).
3. Trong `OpenGatePopupForIsland(int islandIdx)`:
   - `_currentIslandIndex = Mathf.Clamp(islandIdx, 0, 6);`
   - `_selectedStageId = GetBaseStageId(_currentIslandIndex, GameSessionConfig.IsSuperBossMode) + 1;`
   - Gọi `RefreshView()`.
4. Trong `SelectStage(int stageId)`: **bỏ clamp `(1, 15)`** — chấp nhận cả `1..70` và `1001..1070`.
5. Trong `RefreshView()`:
   - Với `i = 0..stageButtons.Length - 1`:
     - Nếu `useExactYamlLayout && i >= 10`: **`stageButtons[i].gameObject.SetActive(false); continue;`** (mỗi đảo gốc có đúng **10 ải**, ải thứ 10 là Boss Đảo!).
     - Tính `int st = GetBaseStageId(_currentIslandIndex, GameSessionConfig.IsSuperBossMode) + i + 1;`.
     - Hiển thị tên ải thật từ `MonsterSpawner.GetStageData(st)?.name`, nhãn `BOSS` khi `st % 10 == 0`, trạng thái khóa từ `IsStageUnlocked(st)` và sao từ `GameSessionConfig.GetStageStars(st)`.
   - Cập nhật `selectedStageInfoText`: hiển thị `"{stData?.name ?? $"Ải {_selectedStageId}"} ({(GameSessionConfig.IsSuperBossMode ? "Siêu Khó" : "Thường")})"`.
6. Trong `StartCampaignStage(int stageId)`:
   - Kiểm tra `IsStageUnlocked(stageId)` (thay cho `> CampaignUnlockedStage`).
   - Đặt **`GameSessionConfig.SelectedActivityType = 0;`**, **`GameSessionConfig.SelectedCampaignStageId = stageId;`**, **`GameSessionConfig.SelectedMode = 1;`**, **`GameSessionConfig.SelectedMapId = stageId;`** (tải đúng file `map_{stageId}.json` riêng của từng ải!).
7. Trong `QuickSweep(int times)`: dùng thưởng thật từ `MonsterSpawner.GetStageData(_selectedStageId)` (fallback `1200 Gold / 60 EXP`).

---

## Phần C — `ExplorationActivitiesController.cs` (Đi Săn & Tinh Thạch Vào Trận Thật)

Trong [ExplorationActivitiesController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs):
1. Lưu lượt còn lại theo ngày qua `PlayerPrefs` (`BoomBa_HuntAttempts_{yyyyMMdd}`, `BoomBa_MatAttempts_{yyyyMMdd}`, mặc định `3`).
2. **Nút `"Tham gia"` trong `PopupHunting` (cấp `lv = 1..5`):**
   - Kiểm tra `attempts > 0`, trừ 1 lượt (KHÔNG cộng `PlayerEconomy.AddGold` ngay tại popup!).
   - Đặt:
     ```csharp
     GameSessionConfig.SelectedActivityType = 1;
     GameSessionConfig.SelectedActivityLevel = lv;
     GameSessionConfig.SelectedCampaignStageId = 0;
     GameSessionConfig.SelectedMode = 1;
     GameSessionConfig.SelectedMapId = 2700 + (lv - 1); // map_2700..2704.json (Gold theme)
     lobby?.EnterBattle();
     ```
3. **Nút `"Tham gia"` trong `PopupMaterialAction` (cấp `lv = 1..5`):**
   - Kiểm tra `attempts > 0`, trừ 1 lượt (KHÔNG cộng Gold ngay tại popup!).
   - Đặt:
     ```csharp
     GameSessionConfig.SelectedActivityType = 2;
     GameSessionConfig.SelectedActivityLevel = lv;
     GameSessionConfig.SelectedCampaignStageId = 0;
     GameSessionConfig.SelectedMode = 1;
     GameSessionConfig.SelectedMapId = 1000 + lv * 10; // map_1010..1050.json
     lobby?.EnterBattle();
     ```

---

## Phần D — `MonsterSpawner.cs`, `GameManager.cs` & `BattleHUD.cs`

### D1. `MonsterSpawner.cs`
Trong [MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs):
1. Trong `Start()`:
   - Chấp nhận đủ **140 ải**:
     ```csharp
     else if ((campStage >= 1 && campStage <= 70) || (campStage >= 1001 && campStage <= 1070))
         SpawnStageFromMapTxt(campStage);
     else if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedActivityType == 1)
         SpawnHuntingWave(GameSessionConfig.SelectedActivityLevel);
     else if (GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedActivityType == 2)
         SpawnMaterialWave(GameSessionConfig.SelectedActivityLevel);
     ```
2. Trong `SpawnStageFromMapTxt(int stageId)`:
   - Xác định Boss đảo: `bool isBossStage = (stageId % 10 == 0);`.
   - **Kiểm tra/wire đủ 28 entry trong `monsterSkeletons` ở `BattleScene.unity`** (`monster/1..28`, đã có sẵn trên disk). Giữ `int rawId = m.id;` trước khi clamp `mId = Mathf.Clamp(rawId, 1, monsterSkeletons.Length);` để **Boss `25` / `28`** không bị mất cờ Boss.
   - **Cân bằng HP/ATK chơi được (Playable Scaling):** vì `map.txt` gốc ở Đảo 7 có HP tới `5,000,000` (cho đồ cộng server), hãy quy đổi mượt:
     - `int island = ((stageId >= 1000 ? stageId - 1000 : stageId) - 1) / 10;` (`0..6`)
     - `bool isBoss = IsBossMonsterId(rawId) || (isBossStage && i == 0);` *(trên `map.txt`, Boss nằm ở `i == 0` với các ải `60, 1010..1070`, không dùng `Length - 1`)*
     - `int scaledHp = Mathf.RoundToInt((isBoss ? (240 + island * 220) : (60 + island * 45)) * superMult);`
     - `int scaledAtk = Mathf.RoundToInt((isBoss ? (20 + island * 6) : (12 + island * 4)) * superMult);`
3. Thêm `SpawnHuntingWave(int lv)` (`2 + lv` quái vàng + 1 Boss nhỏ) và `SpawnMaterialWave(int lv)` (`2 + lv` quái độc + 1 Boss nhỏ).

### D2. `GameManager.cs`
Trong [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs):
1. Cập nhật `isPurePve`:
   ```csharp
   bool isPurePve = GameSessionConfig.UseSessionInBattle &&
       (GameSessionConfig.SelectedCampaignStageId > 0 || GameSessionConfig.SelectedMode == 1 || GameSessionConfig.SelectedActivityType > 0);
   ```
2. Trong `Update()`: khi `GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedActivityType == 2` (Tinh Thạch Độc) và `!IsCountdownActive`, cứ mỗi `4.0f` giây gây sát thương độc nhẹ `2 + GameSessionConfig.SelectedActivityLevel` lên `playerStats` kèm **`BoomBa.UI.FloatingText.Spawn(..., "ĐỘC!", new Color(0.49f, 0.92f, 0.24f, 1f))`** *(ghi đầy đủ namespace `BoomBa.UI` hoặc thêm `using BoomBa.UI;` vì `GameManager.cs` chưa có directive này)*.
3. Trong `FinalizeEndMatch`:
   - Mở điều kiện phó bản thành `((campStage >= 1 && campStage <= 70) || (campStage >= 1001 && campStage <= 1070))`.
   - Thêm xử lý thưởng khi thắng hoạt động:
     - `SelectedActivityType == 1` (Đi Săn): thắng nhận `{80000, 120000, 180000, 260000, 400000}[lv-1]` Gold (`Lose` nhận `0` thưởng đặc biệt); reset `SelectedActivityType = 0`.
     - `SelectedActivityType == 2` (Tinh Thạch): thắng nhận `lv * 15000` Gold + cộng **`+3` nguyên liệu thật** vào `PlayerPrefs` **`BoomBa_MatQty_{tier}`** (khớp đúng `CraftPanelController.KeyMatPrefix = "BoomBa_MatQty_"`, với `tier = Mathf.Clamp((lv + 1) / 2, 1, 3)`); reset `SelectedActivityType = 0`.

### D3. `BattleHUD.cs` (Nút **`Ải Tiếp Theo`** ở `EndGame`)
Trong [BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs):
- Thêm `public Button nextStageButton;`.
- Trong `HandleMatchEnded(MatchState state)`:
  - Kiểm tra `int campStage = GameSessionConfig.UseSessionInBattle ? GameSessionConfig.SelectedCampaignStageId : 0;`
  - `bool hasNextStage = (state == MatchState.Win) && ((campStage >= 1 && campStage < 70) || (campStage >= 1001 && campStage < 1070));`
  - Nếu `nextStageButton == null && hasNextStage && restartButton != null`: tự clone 1 nút `"Ải Tiếp Theo"`, **bắt buộc gọi `nextStageButton.onClick.RemoveAllListeners();`** (tránh dính listener `RestartMatch` cũ), và đặt lệch ngang sang cạnh `restartButton` để không đè lên nhau.
  - Bật/tắt `nextStageButton` theo `hasNextStage`. Khi bấm: trừ `5` thể lực (nếu đủ), gán `SelectedCampaignStageId = campStage + 1`, `SelectedMapId = campStage + 1`, `SelectedActivityType = 0`, `Time.timeScale = 1f`, và reload `BattleScene`.
- Trong `ReturnToLobby()`: reset thêm `GameSessionConfig.SelectedActivityType = 0;` để rời trận Đi Săn/Tinh Thạch giữa chừng không bị rò trạng thái sang trận sau.

*(Dọn thêm nhỏ ở `RoomBossExplorationController.cs`: hoán đổi `IslandNames[2]` `"Nham Thạch"` ↔ `IslandNames[4]` `"Sa Mạc"` để khớp đúng `map.txt`.)*

---

## Phần E — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/DUNGEON_01_report.md`:
1. **Test 1 — 7 Đảo × 10 Ải Thường & Siêu Khó (`CampaignPanelController`):** Bấm Đảo 1 (`1..10`), Đảo 3 (`21..30`), Đảo 7 (`61..70`) ở chế độ Thường và Đảo 1 (`1001..1010`), Đảo 7 (`1061..1070`) ở chế độ Siêu Khó → mỗi đảo hiện đúng **10 ải thật** từ `map.txt`, tên đúng (VD: `Sa mạc 1`, `Đại dương 10`, `Đáy biển 10`).
2. **Test 2 — Vào Trận Đúng Map Riêng:** Vào trận Ải 21 (`Sa mạc 1`) & Ải 60 (`Thuyền chiến 10` Boss 25) → `GridManager` tải đúng `map_21.json` & `map_60.json` (`mapId == 21`, `mapId == 60`), `MonsterSpawner` spawn đúng quái/Boss của ải đó.
3. **Test 3 — Nút `Ải Tiếp Theo` (`EndGame`):** Thắng Ải 1 → `SetStageStars(1, 3)` mở Ải 2 (`CampaignUnlockedStage`), `EndGame` hiện **`nextStageButton`**. Bấm nút → `SelectedCampaignStageId == 2` & `SelectedMapId == 2`.
4. **Test 4 — Đi Săn (`PopupHunting`) Vào Trận Thật:** Bấm `"Tham gia"` cấp 1 → không cộng Gold ngay tại popup, set `SelectedActivityType == 1`, `SelectedMapId == 2700`. Vào `BattleScene` và thắng trận → cộng đúng `80,000 Gold`.
5. **Test 5 — Tinh Thạch (`PopupMaterialAction`) Vào Trận Thật:** Bấm `"Tham gia"` cấp 1 → set `SelectedActivityType == 2`, `SelectedMapId == 1010`. Thắng trận → cộng đúng `15,000 Gold` + **`+3`** vào `BoomBa_MatQty_1`.

Chụp **3 ảnh xác minh**:
- `DUNGEON01_island7_stages.png` (Popup 10 ải Đảo 7 Đại dương)
- `DUNGEON01_stage60_boss25.png` (Trận Ải 60 `map_60.json` + Boss 25)
- `DUNGEON01_endgame_next_stage.png` (EndGame Win có nút `Ải Tiếp Theo`)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/DUNGEON_01_report.md`.
