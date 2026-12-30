# Báo cáo hoàn thành ORIG_03 — Chuẩn Hóa 7/7 Kỹ Năng Nhân Vật Theo `character.txt` & Code Gốc 2018

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **4/4 PASS**

---

## 1. Các thay đổi đã thực hiện

- **[HeroSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/HeroSkillController.cs):**
  - **Sún Ngơ (`case 1` — Hồi máu):** Tính `sunHealAmt = Mathf.Max(1, Mathf.RoundToInt(_stats.MaxHp * 0.50f))` theo **50% máu tối đa của chính Sún Ngơ** rồi hồi cho toàn đội (`u.teamId == _stats.teamId`).
  - **Tiên cá (`case 6` — Thôi miên):** Thay hiệu ứng tức thời 1 frame bằng component **`MermaidHypnosisZone`** tồn tại thực tế **`5s`** (bán kính `2.5f` ô, vòng tròn tím bán trong suốt `Color(0.8f, 0.2f, 1f, 0.35f)`), mỗi kẻ địch/quái đi vào bị đánh đúng **1 lần duy nhất** (`HashSet<object> _hitTargets`) chịu `35% ATK` + `ApplyChaotic(5f)` (hoặc `ApplySlow(0.55f, 5f)` với quái).
- **[BearTrap.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BearTrap.cs):**
  - Đổi kiểm tra `unit.isPlayer == _owner.isPlayer` sang **`unit.teamId == _owner.teamId`** để không cắn nhầm đồng đội AI trong chế độ 2v2.
  - Bổ sung va chạm với **`MonsterController.AllMonsters`**: gây `30% ATK` tối đa **`30% m.maxHp`**, phát SFX & `Destroy(gameObject)`.
  - Cập nhật `UpdateVisibility()` hiển thị bẫy cho toàn đội `teamId == 0` hoặc khi có `HasRadar`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **Sún Ngơ hồi theo `MaxHp` bản thân** | **PASS** | `sunMaxHp=130`, đồng đội `MaxHp=2000` được hồi đúng `65 HP` (`50%` của Sún Ngơ, không phải `1000`). |
| 2 | **Bẫy gấu `teamId` & đánh quái** | **PASS** | Đồng đội `teamId=0` bước qua không kích hoạt (`allyTrig=False`); quái `Monster_3` (`maxHp=35`) bước qua kích hoạt (`monTrig=True`), chịu đúng `10 dmg` (`cap30=10`). |
| 3 | **Tiên cá vùng Thôi miên `5s`** | **PASS** | Sinh `MermaidHypnosisZone` (`rem=5.00s`), địch đi vào dính `IsChaotic=True`, chịu sát thương đúng 1 lần (`hp: 45 → 0 → 0`). |
| 4 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [ORIG03_mermaid_zone_5s.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG03_mermaid_zone_5s.png)
- [ORIG03_beartrap_monster.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ORIG03_beartrap_monster.png)
