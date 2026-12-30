# Báo cáo hoàn thành GAME_FEEL_01 — Chuẩn Hóa Cảm Giác Chơi Giống APK Gốc

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **5/5 PASS**

---

## 1. Các thay đổi đã thực hiện (5 file runtime C# + `BlastEffect.prefab`)

1. **[PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs):**
   - **Cua góc 2 phím:** Theo dõi `_lastHorizPressTime` / `_lastVertPressTime` để ưu tiên trục phím mới bấm nhất (`_rawInput`), giữ trục còn lại làm hướng phụ (`_secondaryInput`). Tách helper `ComputeCardinalVelocity(..., out bool canAdvance)` để khi hướng chính bị chặn tường, tự fallback mượt sang `_secondaryInput` và rẽ ngay frame đầu tiên hở góc. Cập nhật `_facingDir` theo `_rawInput`.
   - **Bomb Input Buffer `0.12s`:** Bấm `Space` lưu `_bombBufferTimer = 0.12f`; tách `TryPlaceBombInternal()` trả `bool` để khi đặt/ném thành công tự reset buffer về `0f`.
2. **[Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs):**
   - **Chống kẹt bom cho MỌI unit:** Chỉ tắt `_col.isTrigger = false` khi **tất cả** unit còn sống hoặc đang cháy xém trong `UnitStats.AllUnits` đã rời xa tâm bom `> 0.72f`.
3. **[PowerUpPickup.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/PowerUpPickup.cs):**
   - Lưu `_spawnTime = Time.time` trong `Initialize(...)`, thêm `IsProtectedFromBlast => (Time.time - _spawnTime) < 0.6f` và `BurnByExplosion()`.
4. **[BlastEffect.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BlastEffect.cs) & [BlastEffect.prefab](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Prefabs/BlastEffect.prefab):**
   - Tăng `activeDamageDuration` từ `0.22f` lên **`0.28f`** (cả trong C# lẫn giá trị serialized trong `BlastEffect.prefab`).
   - Thêm tham số optional `HashSet<object> sharedHitSet = null` vào `Initialize(...)` và guard cả `UnitStats` lẫn `MonsterController` bằng `_sharedHitSet.Add(...)` để chống double-hit.
5. **[BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs):**
   - Dùng chung `sharedHitSet` và `blastSet` cho mỗi lần `SpawnCrossExplosion(...)`, truyền `sharedHitSet` xuống mọi đoạn tia nổ.
   - Sau khi spawn tia nổ, duyệt ngược `grid.GetActivePickups()` và gọi `BurnByExplosion()` với các `PowerUpPickup` đã hết grace `0.6s` nằm trong `blastSet`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Cua góc 2 phím (`ComputeCardinalVelocity`)** | **PASS** | Ô `(1, 1)`: hướng `(0, -1)` bị chặn (`canAdv=False`) → fallback sang `(1, 0)` (`canAdv=True`, `vel=(4.40, 0.00)`). |
| 2 | **Bomb Input Buffer (`0.12s`)** | **PASS** | `_bombBufferTimer=0.12f` → đặt bom (`active: 0 → 1`) và reset `bufAfter=0.00`. |
| 3 | **Multi-Unit Safe Solidification (`> 0.72f`)** | **PASS** | Unit khác đứng `0.2f` (owner cách `2.2f`): `isTrigger=True`; khi unit rời `1.5f`: `isTrigger=False`. |
| 4 | **Active Blast Linger (`0.28s`, không double-hit)** | **PASS** | `activeDur=0.28`, `UnitA` trúng `50` (re-check vẫn `50`), `UnitB` vào ở `t=0.12s` trúng đúng `50`. |
| 5 | **PowerUp Grace (`0.6s`) & Burn** | **PASS** | Vật phẩm mới (`<0.6s`): `IsProtectedFromBlast=True, alive=True`; vật phẩm cũ (`>=0.6s`): `IsProtectedFromBlast=False, burned=True`. |
| 6 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [GAMEFEEL01_multiunit_bomb_and_cornering.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/GAMEFEEL01_multiunit_bomb_and_cornering.png) (sao lưu tại [_handoff/03_done/screenshots/GAMEFEEL01_multiunit_bomb_and_cornering.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/GAMEFEEL01_multiunit_bomb_and_cornering.png))
- [GAMEFEEL01_blast_linger_and_powerup_grace.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/GAMEFEEL01_blast_linger_and_powerup_grace.png) (sao lưu tại [_handoff/03_done/screenshots/GAMEFEEL01_blast_linger_and_powerup_grace.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/GAMEFEEL01_blast_linger_and_powerup_grace.png))
