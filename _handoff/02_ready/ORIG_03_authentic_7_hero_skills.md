# ORIG_03 — Chuẩn Hóa 7/7 Kỹ Năng Nhân Vật Theo `character.txt` & Code Gốc 2018

> **Loại gói:** Gói nhỏ #3 / 4 (đối chiếu 100% `Assets/BoomBaAssets/Database/character.txt`).  
> **Mục tiêu:** Sửa dứt điểm các sai lệch còn lại trong **`HeroSkillController.cs`** và **`BearTrap.cs`** để đủ **7/7 nhân vật khởi đầu** hoạt động chuẩn y hệt game gốc.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/ORIG_03_report.md`.

---

## 0. Đối Chiếu Chuẩn `character.txt` (7 Hero)

| ID | Tên | Kỹ năng | CD | Mô tả gốc (`character.txt`) | Sai lệch hiện tại cần sửa |
|---|---|---|---|---|---|
| `1` | **Sún Ngơ** | Hồi máu | `60s` | Hồi **50% máu tối đa của BẢN THÂN** cho cả đội | Đang hồi `50%` theo `u.MaxHp` của từng đồng đội → đổi sang `_stats.MaxHp * 0.50f`! |
| `2` | **Trẩu Tre** | Lá chắn | `60s` | Giảm **95%** dmg trong **4s** (`data[0].duration=4`) cho cả đội | Đúng — giữ nguyên. |
| `3` | **Mốc Xoăn** | Cuồng bạo | `30s` | Tăng **50% damage** trong **15s** | Đúng — giữ nguyên. |
| `4` | **Phệ Dô** | Bẫy gấu | `10s` | `30%` sát thương, tối đa **`30%` máu đối thủ** | **`BearTrap.cs:L57`** đang check `unit.isPlayer == _owner.isPlayer` (cắn nhầm đồng đội 2v2!) và **chưa trúng `MonsterController`**! |
| `5` | **Tí Lùn** | Bật nhảy | `15s` | Nhảy qua vật cản tối đa **4 ô** | Đúng — giữ nguyên. |
| `6` | **Tiên cá** | Thôi miên | `60s` | **Tạo 1 vùng ảnh hưởng tồn tại 5s**, gây `35%` dmg & rối loạn | Hiện chỉ đánh tức thời 1 frame rồi tắt → thêm **`MermaidHypnosisZone`** tồn tại thật **5s** dưới đất! |
| `7` | **Sóc** | Tốc hành | `15s` | Lướt về phía trước | Đúng — giữ nguyên. |

---

## Phần A — Các Bản Vá Cụ Thể

### A1. `HeroSkillController.cs`
1. **`case 1` (`Sún Ngơ` — Hồi máu):**
   - Tính `int healAmt = Mathf.Max(1, Mathf.RoundToInt(_stats.MaxHp * 0.50f));` (dùng **máu tối đa của bản thân Sún Ngơ**, không dùng `u.MaxHp`).
   - Hồi `u.Heal(healAmt)` cho mọi đồng đội còn sống (`u.teamId == _stats.teamId`).
2. **`case 6` (`Tiên cá` — Thôi miên, vùng 5s):**
   - Tạo component nội bộ `MermaidHypnosisZone` (tồn tại `duration = 5f`, bán kính `2.5f` ô, vẽ vòng tròn tím bán trong suốt `Color(0.8f, 0.2f, 1f, 0.35f)` bằng `Texture2D` nhỏ).
   - Mỗi frame trong `5s`, kiểm tra địch (`u.teamId != _owner.teamId`) và quái (`MonsterController.AllMonsters`) đi vào vùng `<= 2.5f` → mỗi mục tiêu bị đánh **1 lần duy nhất mỗi vùng** (`HashSet<object> _hitTargets`): gây `35% _owner.AttackPower` + `ApplyChaotic(5f)` (hoặc `m.ApplySlow(0.55f, 5f)` với quái).
   - Tự `Destroy(gameObject)` sau `5f`.

### A2. `BearTrap.cs`
Trong [BearTrap.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BearTrap.cs#L53-L92):
1. Đổi `if (_owner != null && unit.isPlayer == _owner.isPlayer) continue;` → **`if (_owner != null && unit.teamId == _owner.teamId) continue;`** (để không cắn đồng đội Bot ở chế độ 2v2!).
2. Kiểm tra thêm `MonsterController.AllMonsters` tại ô `_cell` → gây `30% _baseAtk` (cap `30% m.maxHp`), phát SFX & `Destroy(gameObject)`.
3. Trong `UpdateVisibility()`: cũng hiện bẫy cho đồng đội cùng `teamId` hoặc khi có `HasRadar`.

---

## Phần B — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 4 kịch bản Play Mode, ghi báo cáo vào `_handoff/03_done/ORIG_03_report.md`:
1. **Test 1 — Sún Ngơ hồi theo `MaxHp` bản thân:** Cho đồng đội có `MaxHp` khác Sún Ngơ, bật skill `1` → lượng hồi đúng `50%` của Sún Ngơ.
2. **Test 2 — Bẫy gấu `teamId` & đánh quái:** Đặt `BearTrap` bởi team 0 → đồng đội team 0 bước qua không nổ bẫy; quái bước qua nổ bẫy gây đúng `<= 30% maxHp`.
3. **Test 3 — Tiên cá vùng Thôi miên 5s:** Bật skill `6` → sinh `MermaidHypnosisZone`, địch đi vào ở giây thứ 1 bị dính `IsChaotic == true` & mất `35% ATK` (không bị trừ HP lặp frame sau).
4. **Test 4 — `Unity Console = 0 errors`.**

Chụp **2 ảnh xác minh**:
- `ORIG03_mermaid_zone_5s.png` (vùng thôi miên tím tồn tại 5s dưới chân Tiên cá)
- `ORIG03_beartrap_monster.png` (bẫy gấu Phệ Dô kích hoạt trên quái)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 4/4 test PASS, 2 ảnh đã chụp, viết báo cáo `_handoff/03_done/ORIG_03_report.md`.
