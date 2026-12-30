# GAME_FEEL_01 — Chuẩn Hóa Cảm Giác Chơi Giống APK Gốc (Cua Góc 2 Phím, Bomb Buffer, Chống Kẹt Bom & Lửa Nổ Tồn Tại `0.28s`)

> **Mục tiêu:** Nâng cấp cảm giác điều khiển & chiến đấu sát nhất với APK gốc 2018 (`GameInput.cs`, `GameState.cs:577-589`, `Bomb.cs`, `Item.cs`):
> 1. **Cua góc 2 phím mượt như bản gốc:** Giữ `D + W` tự đi sang phải dọc tường và **rẽ lên ngay frame đầu tiên hở góc** (ưu tiên phím bấm gần nhất + fallback hướng phụ).
> 2. **Bomb Input Buffer `0.12s`:** Bấm `Space` sớm trước lúc hồi slot bom / lúc sắp đáp vẫn tự đặt bom mượt.
> 3. **Bom cứng lại an toàn cho MỌI unit:** Chỉ tắt `isTrigger` khi **tất cả** người chơi/bot sống đã bước ra ngoài bán kính `0.72f` (hết kẹt/đẩy bật đối thủ khi đánh cận chiến).
> 4. **Lửa nổ tồn tại sát thương `0.28s` & cháy vật phẩm rơi (`grace 0.6s`):** Đi lao vào tia lửa đang cháy vẫn dính sát thương **đúng 1 lần**; vật phẩm mới rớt được bảo vệ `0.6s`, sau đó bị bom sau thiêu cháy đúng chất Bomberman/Boom Bá.
>
> **Số file PNG mới cần copy:** **0** (chỉ sửa **5 file runtime C#**: `PlayerController.cs`, `Bomb.cs`, `PowerUpPickup.cs`, `BlastEffect.cs`, `BombManager.cs`).

---

## Bước 1 — `Assets/_Project/Scripts/Player/PlayerController.cs`

### 1.1 Thêm field theo dõi 2 phím & buffer bom
```csharp
private float _lastHorizPressTime;
private float _lastVertPressTime;
private Vector2 _secondaryInput;
private float _bombBufferTimer;
private const float BombBufferWindow = 0.12f;
```

### 1.2 Trong `Update()` — Ưu tiên phím mới bấm nhất (khớp `GameInput.cs`)
1. Cập nhật thời điểm bấm phím ngang/dọc:
   ```csharp
   if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D)
       || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
       _lastHorizPressTime = Time.unscaledTime;
   if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S)
       || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
       _lastVertPressTime = Time.unscaledTime;
   ```
2. Thay đoạn cũ `if (Mathf.Abs(h) > 0.01f && Mathf.Abs(v) > 0.01f) { if (Mathf.Abs(h) >= Mathf.Abs(v)) v = 0f; else h = 0f; }` bằng:
   ```csharp
   if (Mathf.Abs(h) > 0.01f && Mathf.Abs(v) > 0.01f)
   {
       if (_lastVertPressTime >= _lastHorizPressTime)
       {
           _rawInput = new Vector2(0f, Mathf.Sign(v));
           _secondaryInput = new Vector2(Mathf.Sign(h), 0f);
       }
       else
       {
           _rawInput = new Vector2(Mathf.Sign(h), 0f);
           _secondaryInput = new Vector2(0f, Mathf.Sign(v));
       }
   }
   else
   {
       _rawInput = new Vector2(h, v);
       _secondaryInput = Vector2.zero;
   }
   ```
   *(Lưu ý: giữ nguyên khối đảo dấu `if (_stats.IsChaotic)` phía trước khi gán `_rawInput` & `_secondaryInput`.)*
3. **Bomb Input Buffer `0.12s`:**
   - Thêm helper `private bool TryPlaceBombInternal()` chứa toàn bộ logic đặt bom hiện tại và trả về `true` nếu đặt/ném thành công, `false` nếu không.
   - Giữ `public void TryPlaceBomb() => TryPlaceBombInternal();` để không phá caller bên ngoài.
   - Trong `Update()`:
     ```csharp
     if (Input.GetKeyDown(KeyCode.Space))
         _bombBufferTimer = BombBufferWindow;
     if (_bombBufferTimer > 0f)
     {
         _bombBufferTimer = Mathf.Max(0f, _bombBufferTimer - Time.deltaTime);
         if (TryPlaceBombInternal())
             _bombBufferTimer = 0f;
     }
     ```
   - Dùng `_rawInput` để cập nhật `_facingDir`.

### 1.3 Trong `FixedUpdate()` — Fallback sang hướng phụ (`GameState.cs:583-589`)
- Tách logic căn lane & trượt góc thành helper:
  ```csharp
  private Vector2 ComputeCardinalVelocity(
      GridManager grid, Vector2 pos, Vector2Int currentCell,
      Vector2 inputDir, float effectiveSpeed, out bool canAdvance)
  ```
  - Trả về `canAdvance = true` nếu ô phía trước đi được (hoặc đang trượt góc sang ô trống `sideCell && diagCell`).
  - Trả về `canAdvance = false` nếu bị chặn hoàn toàn.
- Trong `FixedUpdate()`:
  ```csharp
  Vector2 desiredVel = ComputeCardinalVelocity(grid, pos, currentCell, _rawInput, effectiveSpeed, out bool canAdvance);
  if (!canAdvance && _secondaryInput.sqrMagnitude > 0.01f)
  {
      desiredVel = ComputeCardinalVelocity(grid, pos, currentCell, _secondaryInput, effectiveSpeed, out _);
  }
  _rb.linearVelocity = desiredVel + conveyorVel;
  PushAnimatorVelocity(desiredVel);
  ```

---

## Bước 2 — `Assets/_Project/Scripts/Bomb/Bomb.cs`

Thay khối kiểm tra cứng collider chỉ theo `_owner` (dòng ~173–180) bằng kiểm tra **tất cả unit sống** trong `UnitStats.AllUnits`:
```csharp
// GAME_FEEL_01: Keep bomb trigger until ALL living units step clear (> 0.72f)
if (_col != null && _col.isTrigger)
{
    bool anyUnitInside = false;
    var units = UnitStats.AllUnits;
    for (int i = 0; i < units.Count; i++)
    {
        var u = units[i];
        if (u == null || (!u.IsAlive && !u.IsBurning)) continue;
        if (Vector2.Distance(u.transform.position, transform.position) <= 0.72f)
        {
            anyUnitInside = true;
            break;
        }
    }
    if (!anyUnitInside)
    {
        _col.isTrigger = false;
    }
}
```

---

## Bước 3 — `Assets/_Project/Scripts/Bomb/PowerUpPickup.cs`

1. Thêm field `private float _spawnTime;`.
2. Trong `Initialize(PowerUpData data, Vector2Int cell)`: gán `_spawnTime = Time.time;`.
3. Thêm property & method:
   ```csharp
   public bool IsProtectedFromBlast => (Time.time - _spawnTime) < 0.6f;

   public void BurnByExplosion()
   {
       if (_collected) return;
       _collected = true;
       GridManager.Instance?.UnregisterPickup(this);
       Destroy(gameObject);
   }
   ```

---

## Bước 4 — `Assets/_Project/Scripts/Bomb/BlastEffect.cs` & `Assets/_Project/Scripts/Bomb/BombManager.cs`

*(Dùng `BlastEffect` làm **nguồn sát thương duy nhất** — tránh double-hit và giữ nguyên `hitMonsters`, `immuneUnit`, `immuneTeamId`, `atkElement`.)*

### 4.1 `Assets/_Project/Scripts/Bomb/BlastEffect.cs`
1. Đổi `public float activeDamageDuration = 0.22f;` → **`0.28f`**.
2. Thêm `using System.Collections.Generic;` ở đầu file và field `private HashSet<object> _sharedHitSet;`.
3. Thêm tham số optional cuối cùng cho `Initialize(...)`:
   ```csharp
   HashSet<object> sharedHitSet = null
   ```
   và gán `_sharedHitSet = sharedHitSet ?? new HashSet<object>();`.
4. Trong `CheckUnitHits()`:
   - Với mỗi `UnitStats unit` hợp lệ trên `_cell`:
     ```csharp
     if (_sharedHitSet != null && !_sharedHitSet.Add(unit)) continue;
     unit.TakeDamage(_damage);
     ```
   - Với mỗi `MonsterController monster` hợp lệ trên `_cell`:
     ```csharp
     if (_sharedHitSet != null && !_sharedHitSet.Add(monster)) continue;
     monster.TakeDamage(_damage, _atkElement);
     ```

### 4.2 `Assets/_Project/Scripts/Bomb/BombManager.cs`
Trong `SpawnCrossExplosion(Vector2Int origin, int range, int damage, int atkElement = 0, bool hitMonsters = true, UnitStats immuneUnit = null, int immuneTeamId = -1)`:
1. Tạo `var sharedHitSet = new HashSet<object>();` và `var blastSet = new HashSet<Vector2Int> { origin };`.
2. Thêm từng ô `cell` không bị chặn vào `blastSet` và truyền `sharedHitSet` vào mọi lời gọi `blast.Initialize(..., sharedHitSet)` trong lần nổ đó.
3. Sau khi spawn tia nổ, đốt các `PowerUpPickup` đã hết grace `0.6s` đang nằm trên `blastSet` (`grid.GetActivePickups()` trả về `IReadOnlyList<PowerUpPickup>`, duyệt ngược từ cuối về `0`):
   ```csharp
   var pickups = grid.GetActivePickups();
   for (int i = pickups.Count - 1; i >= 0; i--)
   {
       var p = pickups[i];
       if (p != null && !p.IsProtectedFromBlast && blastSet.Contains(grid.WorldToGrid(p.transform.position)))
       {
           p.BurnByExplosion();
       }
   }
   ```

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — Cua góc 2 phím (`PlayerController`):** Đang giữ phím ngang + mới bấm phím dọc → `_rawInput` là dọc, `_secondaryInput` là ngang; khi phía dọc bị tường chắn, nhân vật vẫn trượt mượt theo hướng ngang và tự rẽ dọc ngay khi hở góc.
2. **Test 2 — Bomb Input Buffer (`0.12s`):** Bấm `Space` khi vừa hết slot hoặc vừa sắp đặt được bom → tự đặt bom trong vòng `0.12s` và reset `_bombBufferTimer = 0f`.
3. **Test 3 — Multi-Unit Safe Solidification (`Bomb.cs`):** Đặt bom khi có unit khác đứng cùng ô (`<= 0.72f`) → `_col.isTrigger == true` kể cả khi owner đã bước đi; chỉ chuyển sang `false` khi tất cả unit sống đều cách `> 0.72f`.
4. **Test 4 — Active Blast Linger (`0.28s`, không double-hit):** Unit bước vào ô lửa sau `0.12s` vẫn nhận sát thương đúng **1 lần**; unit trúng ở frame 0 **không** bị dính thêm lần 2 trong `0.28s`.
5. **Test 5 — PowerUp Grace (`0.6s`) & Burn:** Vật phẩm vừa rơi (`< 0.6s`) sống sót qua tia nổ (`IsProtectedFromBlast == true`); vật phẩm đã lộ diện (`>= 0.6s`) bị bom kế tiếp thiêu cháy.
6. **Chụp 2 ảnh xác minh trong Play Mode** & đảm bảo **Unity Console = 0 errors**.
7. Ghi báo cáo vào `_handoff/03_done/GAME_FEEL_01_report.md` và cập nhật `00_BOARD.md`.
