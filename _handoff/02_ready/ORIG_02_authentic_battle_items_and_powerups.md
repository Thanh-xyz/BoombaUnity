# ORIG_02 — Chuẩn Hóa 11 Vật Phẩm Tiêu Hao Trong Trận Theo `item_consume.txt` Gốc

> **Loại gói:** Gói nhỏ #2 / 4 (bám sát 100% `Assets/BoomBaAssets/Database/item_consume.txt` & `ItemUseModel.cs` gốc 2018).  
> **Mục tiêu:** Thay ánh xạ tự chế `(itemId - 1) % 6` ở `BattleConsumableController` bằng đúng **11 vật phẩm trận đấu thật** (`id: 18, 38..47`) của Boom Bá Online, kèm `CureDebuffs()` & `DisarmWithoutExploding()` sạch sẽ không rò rỉ bom.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/ORIG_02_report.md`.

---

## 0. Tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Chỉnh trực tiếp trên `UfoManager.cs`, `UnitStats.cs`, `Bomb.cs`, `BombManager.cs`, `BattleConsumableController.cs`, `UfoAndChooseEquipController.cs`, và `BattleHUD.cs`.

---

## Phần A — 11 Vật Phẩm Trận Đấu Chuẩn `item_consume.txt`

| `itemId` | Tên gốc (`item_consume.txt`) | Hiệu ứng chuẩn gốc |
|---|---|---|
| **`18`** | **Bình cứu hỏa** | Hồi sinh ngay khi đang bị cháy xém (`IsBurning == true` → `_stats.Rescue()`). |
| **`38`** | **Bẫy tiên cá** | Đặt bẫy rối loạn/thôi miên tại ô hiện tại (`ApplyChaotic(5f)` khi địch dẫm vào). |
| **`39`** | **Lá chắn** | Bất tử / giảm `95%` sát thương trong **`3s`** (`ApplyShieldBuff(0.95f, 3f)` + `isShielded = true`). |
| **`40`** | **Giày nhảy** | Nhảy qua vật cản tối đa **4 ô** (`PlayerController.ExecuteJumpSkill()`). |
| **`41`** | **Giày lướt** | Lướt về phía trước **3 ô** (`PlayerController.ExecuteDashSkill(3, 0.3f)`). |
| **`42`** | **Đóng băng** | Đóng băng địch & quái trong phạm vi **4 ô** (`ApplyFreeze(2f)`). |
| **`43`** | **Thấu kính** | Nhìn thấy tàng hình trong **10s** (`ApplyRevealStealth(10f)`). |
| **`44`** | **Ăn bomb** | Biến/hóa giải bom trong phạm vi **2 ô** bằng `Bomb.DisarmWithoutExploding()` và hồi **`20%`** lượng máu tối đa (hoặc `+20%` mỗi quả bom dọn được, cap `MaxHp`). |
| **`45`** | **Rada** | Nhìn thấy độ dài bom & bẫy + Max Range trong **30s** (`ApplyRadarMaxRange(30f)`). |
| **`46`** | **Tàng hình** | Bản thân tàng hình + tăng tốc trong **8s** (`ApplyInvisibilityMaxSpeed(8f)`). |
| **`47`** | **Thuốc giải** | **Xóa ngay** hiệu ứng `IsChaotic`, `IsFrozen`, làm chậm (`CureDebuffs()`) — **dùng được cả khi đang bị đóng băng / rối loạn!** |

---

## Phần B — Các Thay Đổi Cụ Thể

### B1. `UnitStats.cs`
- Thêm property `public bool CanSeeInvisible { get; private set; }` + timer `_revealTimer`.
- Thêm `public void ApplyRevealStealth(float duration)` (bật `CanSeeInvisible = true` trong `duration` giây).
- Thêm `public void CureDebuffs()` — xóa `_chaoticTimer = 0f; IsChaotic = false; _frozenTimer = 0f; IsFrozen = false; _slowTimer = 0f; SpeedMultiplier = 1f; SetTint(Color.white);`.

### B2. `Bomb.cs` & `BombManager.cs`
- Trong `BombManager.cs`: thêm helper `public void NotifyBombDisarmed(Bomb bomb)` gọi `HandleBombExploded(bomb)` để giảm `_activeCountByOwner` cleanly.
- Trong `Bomb.cs`: thêm `public void DisarmWithoutExploding()` — nếu `_exploded` return; đặt `_exploded = true`, `UnregisterBomb`, `RemoveDangerCells`, `BombManager.Instance?.NotifyBombDisarmed(this)`, `Destroy(gameObject)`.

### B3. `UfoManager.cs`
- Cập nhật giá trị mặc định trong `GetBattleItemSlot(int slotIdx)`:
  - `slotIdx == 0` → mặc định **`18`** (`Bình cứu hỏa`).
  - `slotIdx == 1` → mặc định **`39`** (`Lá chắn`).

### B4. `BattleConsumableController.cs`
- Thay mapping `(itemId - 1) % 6` bằng bảng **11 ID thật `{18, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47}`**.
- **Tương thích `BattleHUD.cs:L364-L377`:** nếu thay đổi/mở rộng `enum BattleConsumableEffect`, **bắt buộc cập nhật `switch` trong `BattleHUD.cs:L364-L377`** (hoặc giữ nguyên 6 enum cũ + bổ sung các enum mới và thêm nhánh mặc định trong `BattleHUD.cs`) để không lỗi compile!
- Cho phép **`18` (`Bình cứu hỏa`)** dùng khi `IsBurning == true`, và **`47` (`Thuốc giải`)** dùng cả khi `IsFrozen == true || IsChaotic == true`.
- Với `44` (`Ăn bomb`): dùng **`Bomb.DisarmWithoutExploding()`** (không gọi `Destroy` thô!) để `GridManager` và `BombManager` không bị rò số lượng bom.

### B5. `UfoAndChooseEquipController.cs`
- Trong `RefreshChooseEquipView()`: hiển thị đúng danh sách **11 vật phẩm trận đấu thật (`18, 38..47`)** kèm tên tiếng Việt chuẩn `item_consume.txt` để người chơi chọn đúng item vào 2 ô `[Q]`/`[E]`. **Lưu ý bounds-check `consumeItemSprites` ở `L309, L322`:** không truy cập thẳng `consumeItemSprites[itemId - 1]` (vì `37..46` có thể vượt `Length`); hãy dùng modulo an toàn `(idx) % consumeItemSprites.Length`.

---

## Phần C — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 4 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/ORIG_02_report.md`:
1. **Test 1 — `18` Bình cứu hỏa:** Đặt Slot 0 = `18`, cho Player `EnterBurning()`, gọi `TryUseSlot(0)` → `IsBurning == false`, charges giảm `1`.
2. **Test 2 — `47` Thuốc giải:** Đặt Slot 1 = `47`, gọi `playerStats.ApplyFreeze(5f)` & `ApplyChaotic(5f)`, gọi `TryUseSlot(1)` → cả `IsFrozen == false` và `IsChaotic == false`.
3. **Test 3 — `44` Ăn bomb không rò bom:** Đặt 1 bom cạnh Player, dùng `44` → `GridManager.HasBombAt(cell) == false` VÀ `BombManager.GetActiveBombCount(playerStats) == 0`.
4. **Test 4 — `39` Lá chắn & `42` Đóng băng:** Dùng `39` → `isShielded == true` & `ShieldReduction >= 0.95f`; dùng `42` gần địch/quái → địch bị `IsFrozen == true`.

Chụp **2 ảnh xác minh**:
- `ORIG02_choose_equip_11_items.png` (`PopupChooseEquip` hiện đủ 11 item trận thật)
- `ORIG02_battle_items_hud.png` (2 ô `[Q]` Bình cứu hỏa / `[E]` Lá chắn)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 4/4 test PASS, 2 ảnh đã chụp, viết báo cáo `_handoff/03_done/ORIG_02_report.md`.
