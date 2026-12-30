# PVE_DATA_01 — Chuẩn hóa HP/ATK Quái, Thể lực (`energy`) & Lượt đánh (`times_atk`) PvE theo `map.txt` gốc

> **Nguồn:** Báo cáo [tien-do-boomba-2026-12-30.md](file:///home/thanh/Documents/1.Projects/boombaonline/reports/tien-do-boomba-2026-12-30.md) (Mục D) & Audit `B3_pve_boss_monsters_campaign_ai.md`.
> **Mục tiêu:** Để 140 ải Chiến dịch (70 Thường `1..70` + 70 Siêu Khó `1001..1070`) sử dụng đúng thông số thật từ `Assets/BoomBaAssets/Database/map.txt` thay vì con số cứng `60/12`, `5 stamina`, `3 lượt/ngày`.

---

## Phần 1 — Mở rộng `GateBossStageJson` & Dùng `m.hp` / `m.atk` thật trong `MonsterSpawner.cs`

- **Bằng chứng từ `Assets/BoomBaAssets/Database/map.txt`:**
  - `id=1`: `energy=1`, `times_atk=-1` (không giới hạn lượt), `data_monster=[{id:1, hp:80, atk:13}]`
  - `id=10`: `energy=1`, `times_atk=-1`, `data_monster=[{id:1, hp:189, atk:35}, {id:2, hp:189, atk:35}, {id:3, hp:1000, atk:150}]`
  - `id=1001` (Siêu Khó): `energy=5`, `times_atk=3` (tối đa 3 lượt/ngày), `data_monster=[{id:1, hp:160, atk:27}]`
- **File cần sửa:** `Assets/_Project/Scripts/Monster/MonsterSpawner.cs`
  1. Trong `GateBossStageJson` (L13–21), bổ sung 2 trường:
     ```csharp
     public int energy = 1;
     public int times_atk = -1;
     ```
     *(Lưu ý: `LoadCampaignStages()` đã có regex bỏ ngoặc kép số nguyên `(-?\d+)`, nên `"times_atk":"-1"` và `"energy":"1"` sẽ parse thẳng thành `int` chuẩn xác!)*
  2. Trong `SpawnStageFromMapTxt(int stageId)` (L125–145):
     - Dùng trực tiếp `m.hp` và `m.atk` từ `map.txt` khi `m.hp > 0` / `m.atk > 0`, **KHÔNG nhân thêm `superMult`** khi đọc từ DB vì `map.txt` của các ải Siêu Khó `1001..1070` đã có sẵn HP/ATK Siêu Khó rồi:
       ```csharp
       int scaledHp = m.hp > 0
           ? m.hp
           : Mathf.RoundToInt((isBoss ? (240 + island * 220) : (60 + island * 45)) * superMult);
       int scaledAtk = m.atk > 0
           ? m.atk
           : Mathf.RoundToInt((isBoss ? (20 + island * 6) : (12 + island * 4)) * superMult);
       ```

---

## Phần 2 — Đọc đúng `energy` & `times_atk` từ `map.txt` trong `CampaignPanelController.cs`

- **File cần sửa:** `Assets/_Project/Scripts/UI/CampaignPanelController.cs`
  1. Thêm 2 helper tĩnh/private gọn gàng:
     ```csharp
     public static int GetStageEnergyCost(int stageId)
     {
         var st = MonsterSpawner.GetStageData(stageId);
         if (st != null && st.energy > 0) return st.energy;
         return stageId >= 1001 ? 5 : 1;
     }

     public static int GetStageMaxAttempts(int stageId)
     {
         var st = MonsterSpawner.GetStageData(stageId);
         if (st != null) return st.times_atk; // -1 = unlimited
         return stageId >= 1001 ? 3 : -1;
     }
     ```
  2. Sửa `QuickSweep(int times)` (L152–188):
     - Đổi `int staminaNeed = times * 5;` → `int staminaNeed = times * GetStageEnergyCost(_selectedStageId);`.
  3. Sửa `RefreshView()` (L266–271):
     - `int maxAttempts = GetStageMaxAttempts(_selectedStageId);`
     - `selectedStageAttemptsText.text = maxAttempts < 0 ? $"Đã đánh {GetStageAttemptsToday(_selectedStageId)} lần (Không giới hạn)" : $"Đã đánh {GetStageAttemptsToday(_selectedStageId)}/{maxAttempts} lần";`
     - `staminaCostText.text = GetStageEnergyCost(_selectedStageId).ToString();`
  4. Sửa `StartCampaignStage(int stageId)` (L274–298):
     - Kiểm tra lượt đánh theo DB:
       ```csharp
       int maxAttempts = GetStageMaxAttempts(stageId);
       if (maxAttempts > 0 && GetStageAttemptsToday(stageId) >= maxAttempts)
       {
           if (gateFeedbackText != null)
               gateFeedbackText.text = $"Ải {stageId} đã hết {maxAttempts}/{maxAttempts} lượt đánh hôm nay!";
           return;
       }
       int energyCost = GetStageEnergyCost(stageId);
       if (!PlayerEconomy.TrySpendStamina(energyCost))
       {
           if (gateFeedbackText != null)
               gateFeedbackText.text = $"Không đủ Thể lực (cần {energyCost}, hiện có {PlayerEconomy.Stamina})!";
           return;
       }
       ```

---

## Phần 3 — Kiểm thử Play Mode & Tiêu chí nghiệm thu (Bắt buộc)

1. `Unity Console = 0 errors` sau compile (gói thuần 2 file C#).
2. **Test 1 (Ải Thường `1`):** Mở `PopupGateBoss` chọn Ải `1` → `staminaCostText == "1"`, hiển thị `Không giới hạn`, vào trận spawn Quái 1 có đúng `MaxHp == 80`, `ATK == 13`.
3. **Test 2 (Ải Boss `10`):** Vào Ải `10` → Quái 1 & 2 có `HP == 189, ATK == 35`, Boss 3 có `HP == 1000, ATK == 150`.
4. **Test 3 (Ải Siêu Khó `1001`):** Chuyển chế độ `Siêu Khó` chọn Ải `1001` → `staminaCostText == "5"`, hiển thị `0/3 lần`, vào trận spawn Quái 1 có `MaxHp == 160`, `ATK == 27`.
5. Chụp **2 ảnh xác minh** vào `_handoff/03_done/screenshots/` (`PVE_DATA_01_gate_energy_attempts.png` và `PVE_DATA_01_stage1_hp80.png`), ghi `_handoff/03_done/PVE_DATA_01_report.md`, cập nhật `_handoff/00_BOARD.md` thành `DONE`.
