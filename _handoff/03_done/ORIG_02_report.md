# Báo cáo hoàn thành ORIG_02 — Chuẩn Hóa 11 Vật Phẩm Tiêu Hao Trong Trận Theo `item_consume.txt` Gốc

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **4/4 PASS**

---

## 1. Các thay đổi đã thực hiện

- **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs):**
  - Thêm `CanSeeInvisible` + `_revealTimer` + `ApplyRevealStealth(float duration)` (vật phẩm `43` Thấu kính).
  - Thêm `CureDebuffs()` xóa ngay `IsChaotic`, `IsFrozen`, làm chậm và khôi phục màu sắc bình thường (vật phẩm `47` Thuốc giải).
- **[Bomb.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs) & [BombManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs):**
  - Thêm `BombManager.NotifyBombDisarmed(Bomb)` và `Bomb.DisarmWithoutExploding()` giúp tháo bom sạch sẽ (gỡ khỏi `GridManager`, xóa danger cells, giảm `_activeCountByOwner`, không gây nổ, không rò bộ đếm bom).
- **[UfoManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/UfoManager.cs):**
  - Cập nhật mặc định 2 ô vật phẩm trận đấu: Slot 0 = **`18`** (*Bình cứu hỏa*), Slot 1 = **`39`** (*Lá chắn*).
- **[BattleConsumableController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Battle/BattleConsumableController.cs):**
  - Thay `(itemId - 1) % 6` bằng đủ **11 vật phẩm trận đấu chuẩn `item_consume.txt`** (`18, 38..47`): Bình cứu hỏa, Bẫy tiên cá (`MermaidConsumeTrap`), Lá chắn (`0.95f, 3s`), Giày nhảy, Giày lướt, Đóng băng (4 ô), Thấu kính (`10s`), Ăn bomb (`DisarmWithoutExploding` + hồi 20% MaxHp), Rada (`30s`), Tàng hình (`8s`), Thuốc giải (`CureDebuffs`, dùng được khi đang bị đóng băng/rối loạn).
- **[BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs) & [UfoAndChooseEquipController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs):**
  - Cập nhật nhãn ngắn 11 vật phẩm trên `BattleHUD` và hiển thị đủ 11 vật phẩm trận thật có bounds-check `consumeItemSprites` an toàn trên `PopupChooseEquip`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **`18` Bình cứu hỏa** | **PASS** | `wasBurning=True`, `TryUseSlot(0)=True`, `nowBurning=False`, `charges: 2 → 1`. |
| 2 | **`47` Thuốc giải** | **PASS** | `before=(IsFrozen=True, IsChaotic=True)`, `TryUseSlot(1)=True`, `after=(False, False)`. |
| 3 | **`44` Ăn bomb không rò bom** | **PASS** | `placed=True`, `active: 1 → 0`, `hasBombAfter=False`. |
| 4 | **`39` Lá chắn & `42` Đóng băng** | **PASS** | `isShielded=True`, `ShieldReduction=0.95`; `Bot_TrauTre` bị `IsFrozen=True`. |
| 5 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [ORIG02_choose_equip_11_items.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG02_choose_equip_11_items.png)
- [ORIG02_battle_items_hud.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG02_battle_items_hud.png)
