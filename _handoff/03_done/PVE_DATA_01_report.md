# Báo Cáo Thực Thi `PVE_DATA_01`

**Gói:** `PVE_DATA_01` — Chuẩn hóa HP/ATK Quái, Thể lực (`energy`) & Lượt đánh (`times_atk`) PvE theo `map.txt` gốc  
**Ngày:** 2026-12-30  
**Trạng thái:** `DONE` (3/3 nhóm test PASS, Unity Console = **0 errors**)

---

## 1. Các thay đổi đã thực hiện (2 file C#)

- **[MonsterSpawner.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Monster/MonsterSpawner.cs):**
  - Mở rộng `GateBossStageJson` thêm `public int energy = 1;` và `public int times_atk = -1;`.
  - Trong `SpawnStageFromMapTxt(int stageId)`: ưu tiên dùng trực tiếp `m.hp` và `m.atk` thật từ `map.txt` (không nhân thêm `superMult` khi DB đã có số liệu gốc), chỉ fallback công thức cũ khi `m.hp <= 0` / `m.atk <= 0`.
- **[CampaignPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/CampaignPanelController.cs):**
  - Thêm `GetStageEnergyCost(int stageId)` và `GetStageMaxAttempts(int stageId)` đọc từ `MonsterSpawner.GetStageData(stageId)`.
  - Sửa `QuickSweep(int times)`: dùng `times * GetStageEnergyCost(_selectedStageId)` thay cho `times * 5`.
  - Sửa `RefreshView()`: hiển thị `Không giới hạn` khi `times_atk < 0` hoặc `/{maxAttempts} lần` khi `times_atk > 0`, và `staminaCostText.text = GetStageEnergyCost(_selectedStageId).ToString()`.
  - Sửa `StartCampaignStage(int stageId)`: kiểm tra giới hạn lượt đánh theo `GetStageMaxAttempts(stageId)` và trừ đúng `GetStageEnergyCost(stageId)` thể lực.

---

## 2. Kết quả kiểm thử Play Mode

| Test | Kết quả | Chi tiết |
|---|---|---|
| **Test 1 — Ải Thường `1`** | **PASS** | `PopupGateBoss`: `cost=1`, `'Đã đánh 0 lần (Không giới hạn)'`; trong trận spawn Quái 1 `HP=80, ATK=13` |
| **Test 2 — Ải Boss `10`** | **PASS** | Trong trận spawn đủ `M(189/35)`, `M(189/35)`, `B(1000/150)` |
| **Test 3 — Ải Siêu Khó `1001`** | **PASS** | `PopupGateBoss`: `cost=5`, `'Đã đánh 0/3 lần'`; trong trận spawn Quái 1 `HP=160, ATK=27` |
| **Unity Console Errors** | **PASS** | **0 errors** |

---

## 3. Ảnh xác minh

- `PopupGateBoss` Ải `1` (`Tốn thể lực: 1`): [PVE_DATA_01_gate_energy_attempts.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/PVE_DATA_01_gate_energy_attempts.png)
- `BattleScene` Ải `1` (Quái 1 `80 HP / 13 ATK`): [PVE_DATA_01_stage1_hp80.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/PVE_DATA_01_stage1_hp80.png)
