# BATTLE_03 — Boss Đa Pha Có Cảnh Báo Đỏ (Telegraph) & AI Bot Nâng Cao

> **Loại gói:** Battle Gameplay Vertical Slice #3 (**`BattleScene` — Boss AI + Bot AI + Play Mode Test chung 1 gói**).  
> **Phụ thuộc:** Dùng API từ `BATTLE_01` (`BattleHUD.Instance`, `BattleHUD.PushKillFeed`, `GameManager.IsSuddenDeathActive`, `GameManager.TriggerSuddenDeathNow()` — **đã có sẵn trên disk**).  
> **Mục tiêu:** Hoàn thiện bộ 3 nâng cấp trận đấu (`BATTLE_01..03`) với:
> 1. **Boss Đa Pha (`IsEnraged` khi `HP <= 50%`) + Cảnh báo đỏ dưới chân (Telegraph)** trong `BossController.cs` (đăng ký `AddDangerCells` tạm thời và dọn sạch khi đánh xong hoặc Boss chết).
> 2. **AI Bot Nâng Cao** trong `BotController.cs` (chạy vào vùng an toàn 3×3 khi Sudden Death, tránh bẫy `Caltrops`/`Pits`, chủ động dùng `HeroSkillController`, tăng độ nhạy trong Đấu Trường / Bang Chiến Cao Cấp).  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/BATTLE_03_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

- Vùng cảnh báo đỏ dưới chân Boss (`Telegraph`): dùng lại sprite ô vuông trắng (hoặc `Sprite` tạo 1 lần bằng `Texture2D(1,1)` trắng trong runtime, tô đỏ bán trong suốt `#FF2A2A` alpha `0.42f`, nhấp nháy theo `Mathf.PingPong`).

---

## Phần A — Boss Đa Pha & Cảnh Báo Đỏ Telegraph (`BossController.cs`)

Trong [BossController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/BossController.cs):
1. **Pha Cuồng Nộ (`IsEnraged` khi `_currentHp <= maxHp * 0.5f`):**
   - Thêm property `public bool IsEnraged { get; private set; }`.
   - Trong `TakeDamage(int amount, int atkElement = 0)` (sau khi gọi `base.TakeDamage`): nếu `!_isDead && !IsEnraged && maxHp > 0 && _currentHp <= maxHp * 0.5f`, gọi `EnterEnrage()`:
     - `IsEnraged = true;`
     - `attackInterval = Mathf.Max(2.5f, attackInterval * 0.65f);`
     - `moveSpeed *= 1.25f;`
     - Tô màu đỏ cam bền vững cho `_spine`: trong `BossController.Update()` (sau `base.Update()`), khi `!_isDead && IsEnraged && _redFlashTimer <= 0f && _freezeTimer <= 0f`, gọi lại `SetSpineTint(new Color(1f, 0.55f, 0.45f, 1f))` (vì `MonsterController.Update()` reset tint về `Color.white` mỗi frame) — hoặc thêm `protected virtual Color GetBaseTint()` trong `MonsterController`. Gọi `FloatingText.Spawn(transform.position + Vector3.up * 0.7f, "CUỒNG NỘ!", new Color(1f, 0.25f, 0.15f, 1f));` + `BattleHUD.Instance?.PushKillFeed($"{bossDisplayName} ĐÃ CUỒNG NỘ!");`.
2. **Cảnh Báo Đỏ Dưới Chân (`Telegraph`) Trước Khi Ra Đòn:**
   - Thêm `private readonly List<GameObject> _telegraphObjects = new List<GameObject>();` và `private List<Vector2Int> _telegraphCells;`.
   - Trong `BossAttackRoutine()`:
     - Trước khi gọi `SpawnCrossExplosion(...)`, tính trước phạm vi nổ: `int range = IsEnraged ? 3 : 2;` và `var cells = GridManager.Instance.ComputeBlastCells(cell, range);`.
     - Hiển thị các ô vuông cảnh báo đỏ nhấp nháy tại `cells` trong **`0.55s`** (pha `IsEnraged` là **`0.42s`**) và gọi **`GridManager.Instance.AddDangerCells(cells)`** để AI Bot/Đồng đội kịp né!
     - Sau khi chờ xong: gọi `ClearTelegraph()` (hủy GameObject + `RemoveDangerCells`), rồi nếu `!_isDead` mới gọi `BombManager.Instance.SpawnCrossExplosion(cell, range, IsEnraged ? Mathf.RoundToInt(attackDamage * 1.25f) : attackDamage, hitMonsters: false);`.
   - Trong `Die()` và `OnDisable()`: **bắt buộc gọi `ClearTelegraph()`** để không bao giờ rò rỉ ô nguy hiểm ảo hoặc GameObject đỏ trên sàn!
3. **Helper Test:** `public void TriggerAttackNow()` (chỉ kích hoạt khi `!_isDead && !_lockMove`).

---

## Phần B — AI Bot Nâng Cao (`BotController.cs`)

Trong [BotController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs):
1. **Tự Chạy Vào Vùng An Toàn Tâm 3×3 Khi Sudden Death:**
   - Trong `ArbitrateGoals(Vector2Int currentCell, GridManager grid)`:
     - Nếu `!inDanger && GameManager.Instance != null && GameManager.Instance.IsSuddenDeathActive`:
       - Tính `Vector2Int center = new Vector2Int(grid.width / 2, grid.height / 2);`.
       - Nếu Bot đang ở ngoài vùng 3×3 (`Mathf.Abs(currentCell.x - center.x) > 1 || Mathf.Abs(currentCell.y - center.y) > 1`), ưu tiên tìm đường về vùng an toàn 3×3 trước `Explore`/`Item` (vẫn xếp sau `Hide` nếu ô hiện tại đang dính tia bom).
2. **Né Bẫy `Caltrops` & `Pits` Khi Tìm Đường (`FindPathToCondition`):**
   - Thêm tham số tùy chọn `bool avoidTraps = true` vào `FindPathToCondition(...)` (giữ tương thích ngược toàn bộ lời gọi cũ).
   - Khi `avoidTraps == true`, bỏ qua các ô `CellType.Caltrops` và `CellType.Pits` (trừ khi `goalPredicate(next)` là `true`). Nếu không tìm thấy đường tránh bẫy, tự fallback gọi lại với `avoidTraps: false` để Bot không bao giờ bị kẹt đứng im.
3. **Chủ Động Dùng `HeroSkillController`:**
   - Cache `private HeroSkillController _heroSkill;` trong `Awake()`.
   - Trong `Update()` (khi đang `MatchState.Playing` và không countdown): tính trực tiếp `bool inDanger = grid.IsCellDangerous(currentCell);` và `var target = FindNearestEnemy(grid);` (không tham chiếu biến local từ `ArbitrateGoals`), sau đó nếu `_heroSkill != null && _heroSkill.IsReady && !_stats.isZombie`, và (`inDanger` hoặc `target != null && Vector2.Distance(transform.position, target.transform.position) <= 3.2f && !_stats.IsBurning`), gọi `_heroSkill.TryActivateSkill()`. *(Lưu ý: `HeroSkillController` các `case 5/7/default` cần `PlayerController`, nên với Bot không có `PlayerController` hãy chỉ kích hoạt cho hero `{1, 2, 3, 4, 6}` hoặc bỏ qua an toàn khi trả `false`.)*
4. **Độ Nhạy Cao Hơn Ở Đấu Trường / Bang Chiến Cao Cấp:**
   - Trong `Start()`: nếu `GameSessionConfig.UseSessionInBattle && (GameSessionConfig.IsArenaMatch || (GameSessionConfig.SelectedWarClanGateId > 0 && GameSessionConfig.IsWarClanSuperMode))`, giảm `decisionInterval = 0.14f` và `bombCooldown = 1.9f`.

---

## Phần C — Kiểm Thử Tự Động Play Mode (`BattleScene.unity`) & Ảnh Xác Minh

Thực hiện 5 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/BATTLE_03_report.md`:
1. **Test 1 — Boss Cuồng Nộ (`IsEnraged`):** Spawn 1 Boss (`maxHp = 1000`), gây `600` sát thương (`TakeDamage(600)`) → xác nhận `IsEnraged == true`, `attackInterval` giảm đúng `×0.65`, `moveSpeed` tăng `×1.25`.
2. **Test 2 — Telegraph Đỏ & Dọn Sạch:** Gọi `boss.TriggerAttackNow()` → ngay sau 1 frame xác nhận có ô cảnh báo đỏ hiển thị và `GridManager.IsCellDangerous(cell) == true`; chờ đòn đánh kết thúc (hoặc gọi `Kill`/die giữa chừng) → xác nhận tất cả GameObject telegraph bị xóa sạch và danger cell được gỡ hết.
3. **Test 3 — Bot Tránh Bẫy `Caltrops`/`Pits`:** Trên bản đồ `map_10001`, gọi đường đi của Bot đi ngang vùng có chông → xác nhận `FindPathToCondition(..., avoidTraps: true)` ưu tiên vòng qua ô an toàn thay vì giẫm lên `Caltrops` khi có đường vòng.
4. **Test 4 — Bot Chạy Vào Tâm Khi Sudden Death:** Kích hoạt `GameManager.Instance.TriggerSuddenDeathNow()` khi Bot ở rìa bản đồ → trong vài khung cập nhật, Bot chọn đường hướng về vùng 3×3 quanh `(width/2, height/2)`.
5. **Test 5 — Bot Dùng `HeroSkillController`:** Gán cho Bot 1 Hero ID thuộc nhóm **`{1, 2, 3, 4, 6}`** (không dùng `5`/`7` vì cần `PlayerController`), xác nhận khi `IsReady == true` và ở gần mục tiêu hoặc `inDanger`, Bot chủ động gọi `TryActivateSkill()` (cooldown bắt đầu `> 0f`).

Chụp **2 ảnh xác minh**:
- `BATTLE03_boss_telegraph.png` (Boss đang hiện chữ thập cảnh báo đỏ dưới chân)
- `BATTLE03_boss_enraged.png` (Boss ở pha Cuồng Nộ `HP <= 50%`)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 2 ảnh đã chụp, viết báo cáo `_handoff/03_done/BATTLE_03_report.md`.
