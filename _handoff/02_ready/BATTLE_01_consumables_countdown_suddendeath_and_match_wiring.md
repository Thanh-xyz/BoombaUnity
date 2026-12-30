# BATTLE_01 — Vật Phẩm Trong Trận, Intro Đếm Ngược, Sudden Death & Nối Đối Thủ PvP / Bang Chiến

> **Loại gói:** Battle Gameplay Vertical Slice #1 (**`BattleScene` — Logic + HUD + Play Mode Test chung 1 gói**).  
> **Mục tiêu:** Nâng cấp trực tiếp trải nghiệm trận đấu trong `Assets/_Project/Scenes/BattleScene.unity` với **4 nâng cấp cốt lõi**:
> 1. **2 ô Vật phẩm tiêu hao trong trận (`Q` / `E` + 2 nút tròn HUD)** nối thật từ `UfoManager.GetBattleItemSlot(0/1)`.
> 2. **Intro đếm ngược `3 - 2 - 1 - CHIẾN!`** khóa di chuyển & đồng hồ đầu trận.
> 3. **Sudden Death (30s cuối PvP):** rơi khối đá không phá hủy theo vòng xoắn ốc vào tâm bản đồ, nghiền nát đơn vị đứng đè ô.
> 4. **Nối thật Đối Thủ Ghép Trận (`MatchedOpponentName` / `MatchedOpponentHeroId`), Cổng Bang Chiến (`SelectedWarClanGateId`) & Kill Feed** vào `BattleScene`.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/BATTLE_01_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Tái sử dụng 100% sprite đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`:
- Khung tròn & viền nút: `effect/mask_round.png`, `common/border/round_border1.png`, `common/background/bgr_round_7.png`.
- Icon vật phẩm tiêu hao: tái sử dụng sprite `consumeItemSprites` từ `Assets/BoomBaAssets/UI_Original/` (hoặc `UfoAndChooseEquipController` / icon sẵn có trong project).
- Khối Sudden Death: dùng lại `hardWallSprite` của `GridManager` (tô màu đá đen-đỏ `#5A2A2A` để nổi bật khi rơi xuống).

---

## Phần A — 2 Ô Vật Phẩm Tiêu Hao Trong Trận

### A1. Tạo mới `Assets/_Project/Scripts/Battle/BattleConsumableController.cs`
Quản lý 2 ô vật phẩm mà người chơi đã trang bị ở `PopupChooseEquip` (`UfoManager.GetBattleItemSlot(0/1)`):
- Enum `BattleConsumableEffect`:
  - `SelfRescueNeedle = 0` (**Kim Đâm**): thoát ngay trạng thái `IsBurning` / bóng nước (**dùng được cả khi đang `IsBurning == true`!**).
  - `HealPotion = 1` (**Bình Máu**): hồi **`35% MaxHp`** bằng `_stats.Heal(int)`.
  - `ShieldScroll = 2` (**Bùa Khiên**): gọi `_stats.ApplyShieldBuff(0.85f, 5f)` + `_stats.isShielded = true`.
  - `SpeedBoots = 3` (**Giày Gió**): tăng tốc `1.35f` (hoặc gọi `ApplyInvisibilityMaxSpeed` / thêm helper `ApplySpeedBoost(float mult, float duration)` sạch trong `UnitStats` nếu muốn giữ nguyên hiển thị).
  - `BombPowerUp = 4` (**Thuốc Nổ**): gọi `_stats.ApplyTempMaxBombs(6f)` + `_stats.ApplyRadarMaxRange(6f)`.
  - `StealthCloak = 5` (**Áo Tàng Hình**): gọi `_stats.ApplyInvisibilityMaxSpeed(5f)`.
- Quy ước ánh xạ `itemId` (`1..18`) → `BattleConsumableEffect`: `(BattleConsumableEffect)((Mathf.Max(1, itemId) - 1) % 6)`.
- Mỗi ô trang bị có:
  - `int ItemId` (đọc từ `UfoManager.GetBattleItemSlot(slotIdx)`, nếu `<= 0` coi như ô trống).
  - `int ChargesRemaining` (mặc định **`2` lượt/trận** cho mỗi ô đang có đồ).
  - `float CooldownRemaining` / `CooldownTotal = 6f`.
- API public:
  - `public void ReloadFromSession()` — đọc lại `UfoManager.GetBattleItemSlot(0/1)` & reset lượt/cooldown.
  - `public BattleConsumableEffect GetEffectForItem(int itemId)`
  - `public string GetEffectName(BattleConsumableEffect effect)`
  - `public int GetCharges(int slotIdx)`
  - `public float GetCooldownRemaining(int slotIdx)`
  - `public bool TryUseSlot(int slotIdx)`:
    - Kiểm tra `slotIdx` hợp lệ (`0..1`), `ItemId > 0`, `ChargesRemaining > 0`, `CooldownRemaining <= 0f`, và `GameManager.Instance` không trong `IsCountdownActive` & đang `MatchState.Playing`.
    - Nếu là `SelfRescueNeedle`: **chỉ cho phép khi `_stats.IsBurning == true`**, gọi **`_stats.Rescue()`** ngay lập tức!
    - Các loại khác: yêu cầu `_stats.IsAlive && !_stats.IsBurning`.
    - Trừ `ChargesRemaining--`, đặt `CooldownRemaining = 6f`, gọi `FloatingText.Spawn(...)` & `BattleHUD.Instance?.PushKillFeed(...)` (hoặc event `OnSlotUsed`).

### A2. Nối phím tắt `Q` / `E` trong `PlayerController.cs`
Trong [PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs):
- Thêm reference `public BoomBa.Battle.BattleConsumableController consumables;` (auto `GetComponent` trong `Awake()`).
- **Trước khối `if (_stats.IsBurning)`** (hoặc bên trong nó) kiểm tra:
  ```csharp
  if (consumables != null)
  {
      if (Input.GetKeyDown(KeyCode.Q)) consumables.TryUseSlot(0);
      if (Input.GetKeyDown(KeyCode.E)) consumables.TryUseSlot(1);
  }
  ```
  để **Kim Đâm (`SelfRescueNeedle`) bấm `Q`/`E` cứu được ngay cả khi đang bị nhốt `IsBurning`**.
- **Chặn di chuyển khi Intro Countdown đang chạy:** trong cả `Update()` và `FixedUpdate()`, nếu `GameManager.Instance != null && GameManager.Instance.IsCountdownActive`, gán `_rawInput = Vector2.zero` / `_rb.linearVelocity = Vector2.zero` và `return`.

### A3. Chặn AI Bot khi Intro Countdown đang chạy (`BotController.cs`)
Trong [BotController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs#L73-L115):
- Trong cả `Update()` và `FixedUpdate()`, thêm điều kiện `|| (GameManager.Instance != null && GameManager.Instance.IsCountdownActive)` vào lệnh kiểm tra dừng.

*(Các hàm đã xác minh **có sẵn** trong `UnitStats.cs`: `Rescue()`, `Heal(int)`, `ApplyShieldBuff(float, float)`, `ApplyTempMaxBombs(float)`, `ApplyRadarMaxRange(float)`, `ApplyInvisibilityMaxSpeed(float)`, `TakeDamage(int)`, `isShielded`.)*

---

## Phần B — Intro Đếm Ngược, Sudden Death & Nối Đối Thủ / Bang Chiến

### B1. Mở rộng `GridManager.cs` — Rơi khối đá Sudden Death theo vòng xoắn ốc
Trong [GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs):
1. **Map Bang Chiến (`SelectedWarClanGateId`):**
   - Trong `Awake()/Start()` trước khi gọi `LoadMapById(mapId, overrideMapJson)`: nếu `GameSessionConfig.UseSessionInBattle && GameSessionConfig.SelectedWarClanGateId > 0`, chọn `mapId` xác định theo cổng (`1..11` map vào 10 map trong `MapSelectPanelController.FeaturedMaps`).
2. **Sudden Death Spiral:**
   - Thêm danh sách `private readonly List<Vector2Int> _suddenDeathSpiral = new List<Vector2Int>();` và `private int _suddenDeathIndex;`.
   - `BuildSuddenDeathSpiral()`: duyệt xoắn ốc theo chiều kim đồng hồ từ ngoài vào trong (`x ∈ [1..width-2]`, `y ∈ [1..height-2]`), bỏ qua vùng an toàn 3×3 ở tâm (`Mathf.Abs(x - width/2) <= 1 && Mathf.Abs(y - height/2) <= 1`).
   - `public bool DropNextSuddenDeathBlock()` → lấy ô kế tiếp chưa phải `HardWall` trong `_suddenDeathSpiral`, gọi `DropSuddenDeathBlock(cell)`.
   - `public bool DropSuddenDeathBlock(Vector2Int cell)`:
     - Nếu ngoài biên hoặc đã là `HardWall` → trả `false`.
     - Phá obstacle/pickup/bomb đang nằm ở `cell` (gọi `Destroy` nếu cần & unregister bomb).
     - Đặt `_cells[cell.x, cell.y] = CellType.HardWall`.
     - Spawn `GameObject` khối đá `hardWallSprite` tô màu `#5A2A2A` (`sortingOrder` chuẩn như tường).
     - Gây sát thương nghiền nát **`999`** lên mọi `UnitStats` (và `MonsterController` nếu có) đang đứng trong khoảng `<= 0.45f * cellSize` quanh `GridToWorld(cell)`.
     - Gọi `CameraShake.Instance?.Shake(0.12f, 0.06f)` nhẹ nếu có.

### B2. Mở rộng `GameManager.cs`
Trong [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs):
1. **Intro Countdown (`3 - 2 - 1 - CHIẾN!`):**
   - `public bool enableIntroCountdown = true;`
   - `public bool IsCountdownActive { get; private set; }`
   - `public float CountdownRemaining { get; private set; }`
   - `public event Action<string> OnCountdownTick;`
   - `public void SkipIntroCountdown()` — kết thúc đếm ngược ngay lập tức (`IsCountdownActive = false`, `CountdownRemaining = 0f`, `OnCountdownTick?.Invoke("")`).
   - Trong `Start()`: nếu `enableIntroCountdown`, chạy coroutine `IntroCountdownRoutine()`: `"3"` (0.6s) → `"2"` (0.6s) → `"1"` (0.6s) → `"CHIẾN!"` (0.4s) → `""` (`IsCountdownActive = false`).
   - Trong `Update()`: **không trừ `TimeRemaining`** khi `IsCountdownActive == true`.
2. **Sudden Death (`30s` cuối PvP):**
   - `public bool IsSuddenDeathActive { get; private set; }`
   - `public int SuddenDeathBlocksDropped { get; private set; }`
   - `public event Action OnSuddenDeathStarted;`
   - `public void TriggerSuddenDeathNow()` — bật Sudden Death ngay (và rơi 1 khối đá đầu tiên ngay lập tức để kiểm thử deterministic).
   - Trong `Update()`: ở chế độ PvP (`campStage == 0 && SelectedMode != 1`), khi `!IsSuddenDeathActive && TimeRemaining <= 30f` → gọi `TriggerSuddenDeathNow()`. Khi đang active, cứ mỗi `0.45f` giây gọi `GridManager.Instance.DropNextSuddenDeathBlock()` và tăng `SuddenDeathBlocksDropped`.
3. **Nối Đối Thủ Ghép Trận & Bang Chiến Cao Cấp:**
   - Trong `Start()`, khi `GameSessionConfig.UseSessionInBattle && !isPurePve && botStats != null`:
     - Nếu `GameSessionConfig.MatchedOpponentHeroId >= 1 && <= 7`: load `Hero` tương ứng (từ `FullEquipRosterCatalog` hoặc `GameDatabaseLoader`) áp cho `botStats` nếu có reference.
     - Nếu `GameSessionConfig.SelectedWarClanGateId > 0 && GameSessionConfig.IsWarClanSuperMode`: tăng HP bot địch `×1.35f` (qua helper hoặc `UnitStats`).
     - Truyền `GameSessionConfig.MatchedOpponentName` sang `BattleHUD` (khi không rỗng).

---

## Phần C — Cập Nhật `BattleHUD.cs` & Editor Builder

### C1. Mở rộng `BattleHUD.cs`
Trong [BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs):
- **Singleton tiện ích:** thêm `public static BattleHUD Instance { get; private set; }` (gán trong `Awake()`, xóa về `null` trong `OnDestroy()` nếu `Instance == this`) để `BattleConsumableController` gọi `BattleHUD.Instance?.PushKillFeed(...)` an toàn không lỗi compile.
- **2 ô Vật phẩm tiêu hao:**
  - `public BoomBa.Battle.BattleConsumableController consumables;`
  - `public Button[] itemButtons;` (2 nút `Slot 1 [Q]`, `Slot 2 [E]`)
  - `public Image[] itemIcons;`
  - `public Image[] itemCooldownOverlays;`
  - `public Text[] itemChargeTexts;`
  - Wire `onClick` gọi `consumables.TryUseSlot(i)`; cập nhật số lượt & `fillAmount` cooldown mỗi frame trong `Update()`.
- **Intro Countdown & Kill Feed / Sudden Death:**
  - `public Text countdownBannerText;` — lắng nghe `GameManager.Instance.OnCountdownTick`, ẩn khi chuỗi rỗng.
  - `public GameObject killFeedPanel;` & `public Text killFeedText;`
  - `public Text botNameText;` — hiển thị `GameSessionConfig.MatchedOpponentName` khi không rỗng.
  - `public void PushKillFeed(string message)` — hiện thông báo ở giữa phía trên trong `2.6s`.
  - Lắng nghe `GameManager.Instance.OnSuddenDeathStarted` để tự gọi `PushKillFeed("SUDDEN DEATH! Đá rơi thu hẹp bản đồ!")`.

### C2. Editor Builder `Assets/_Project/Scripts/Editor/BattlePolishBuilder.cs`
- MenuItem: **`[MenuItem("BoomBa/Vertical Slices/Build BATTLE_01 Battle Polish")]`** (idempotent — xóa đối tượng cũ cùng tên trước khi dựng lại).
- Gắn `BattleConsumableController` lên Player trong `BattleScene.unity`, nối vào `PlayerController.consumables` và `BattleHUD.consumables`.
- Dựng 2 nút tròn `[Q]` & `[E]` cạnh cụm nút `Bomb / Z / X` góc dưới phải (không đè lên nút sẵn có), `CountdownBanner` giữa màn hình (`fontSize = 84`, viền đen rõ nét), `KillFeedPanel` giữa phía trên, và `botNameText` cạnh khung HP đối thủ.
- Lưu `Assets/_Project/Scenes/BattleScene.unity`.

---

## Phần D — Kiểm Thử Tự Động Play Mode (`BattleScene.unity`) & Ảnh Xác Minh

Thực hiện đầy đủ 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/BATTLE_01_report.md`:
1. **Test 1 — Intro Countdown:** Mở `BattleScene` Play Mode → xác nhận `GameManager.Instance.IsCountdownActive == true` và `TimeRemaining` không bị trừ trong khi đếm ngược. Gọi `SkipIntroCountdown()` → `IsCountdownActive == false` và trận bắt đầu đếm giờ bình thường.
2. **Test 2 — 2 Ô Vật Phẩm (`Q`/`E` & Kim Đâm):** Sau khi `SkipIntroCountdown()`, set `UfoManager.SetBattleItemSlot(0, 1)` (`SelfRescueNeedle`) & `UfoManager.SetBattleItemSlot(1, 2)` (`HealPotion`), gọi `consumables.ReloadFromSession()`. Cho player vào `EnterBurning()` → `TryUseSlot(0)` cứu sống ngay (`IsBurning == false`, charges `2 → 1`, hồi 40% MaxHp). **Lưu ý:** `Rescue()` bật `_invulnTimer = 1.2f`, nên chờ `> 1.2s` (hoặc reset trước khi test) rồi mới gọi `TakeDamage(...)` để giảm HP xuống `<= 30%`, sau đó `TryUseSlot(1)` hồi đúng `+35% MaxHp` (`charges 2 → 1`, cooldown `> 0f`).
3. **Test 3 — Sudden Death Spiral:** Gọi `GameManager.Instance.TriggerSuddenDeathNow()` → `IsSuddenDeathActive == true`, `SuddenDeathBlocksDropped >= 1`, ô đá vừa rơi có `GridManager.Instance.GetCellType(cell) == CellType.HardWall`. Kiểm tra đặt 1 unit (không `isShielded` / không invulnerable) đứng trên ô mục tiêu và gọi `DropSuddenDeathBlock(cell)` gây sát thương nghiền nát.
4. **Test 4 — Nối Đối Thủ Ghép Trận:** Đặt `GameSessionConfig.UseSessionInBattle = true`, `MatchedOpponentName = "VuaBom_VN"`, `MatchedOpponentHeroId = 3` → xác nhận `BattleHUD.botNameText` hiển thị `"VuaBom_VN"`.
5. **Test 5 — Kill Feed:** Gọi `BattleHUD.PushKillFeed("Bạn đã hạ gục VuaBom_VN!")` → `killFeedPanel.activeSelf == true` và `killFeedText.text` khớp chuỗi.

Chụp **3 ảnh xác minh**:
- `BATTLE01_countdown_hud.png` (`3 - 2 - 1 - CHIẾN!` giữa màn hình)
- `BATTLE01_consumables_slots.png` (2 nút tròn `[Q]` & `[E]` kèm số lượt)
- `BATTLE01_sudden_death.png` (khối đá tối Sudden Death rơi trên bản đồ + banner cảnh báo)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/BATTLE_01_report.md`.
