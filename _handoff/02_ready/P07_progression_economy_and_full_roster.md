# P07 — Tiến trình Kinh tế (`Gold/Gem/EXP`), Nâng cấp (`Hero/Bom/Pet`), Quà 7 ngày & Mở rộng Đội hình (`3.4.02`)

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P07_progression_economy_roster_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
Biến `BoomBa` từ bản đấu đơn lẻ thành game có **chiều sâu tiến trình & giữ chân người chơi**:
1. **Hệ thống Kinh tế (`PlayerEconomy`):** lưu `Gold`, `Gem`, `UserLevel/EXP`, level riêng của từng `Hero / Bomb / Pet` và quà **Đăng nhập 7 ngày** (`login_7_days.json`) qua `PlayerPrefs`.
2. **Nâng cấp thật theo công thức gốc (`BombConstant.cs` & `upgrade_bomb.json`):** nâng cấp Hero, Bom (`+sAtk/lv`), Pet (`+sHp/+sAtk/lv`) ngay trong `LobbyScene` kèm VFX Spine `levelup` / `bomb_upgrade` và SFX `levelUp.ogg` / `GetGold.ogg`.
3. **Thưởng sau trận:** thắng/thua trong `BattleScene` cộng `Gold` & `EXP` thật (từ `map.txt` hoặc thưởng PvP) và hiển thị trên `EndGamePanel`.
4. **Mở rộng đội hình chuẩn Spine `3.4.02`:** thêm **Hero `7` (Sóc — Tốc hành)**, **Pets `7..11` (Trâu Chọi, Lân Lửa, Tinh Linh, Heo Hớn, Rồng HP)** và **Bombs `9..15`**.

---

## 2. Đường dẫn Asset đã kiểm chứng (Copy sạch, KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`, đổi `.atlas.atlas` → `.atlas.txt`)

- **Database:**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/upgrade_bomb.json`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/login_7_days.json`
- **Hero `7` (`Sóc`, `3.4.02`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/7/Player7.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/hero/ico_chac_84.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/skill/skill_hero7_1.png`
- **Pets `7..11` (`3.4.02`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/{7..11}/Pet{7..11}.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/pet/ico_pet_{7..11}.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/skill/skill_pet{7..11}_1.png`
- **Bombs `9..15` (`3.4.02`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/{9..15}/Boom{9..15}.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/bomb/ico_bomb_{9..15}.png`
- **Spine VFX (`3.4.02`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/levelup/skeleton.{json,atlas.atlas,png}` (anim: `LevelUp`)
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/bomb_upgrade/bomb_upgrade.{json,atlas.atlas,png}` (anim: `Upgrade`)
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/open_card/cardopen.{json,atlas.atlas,png}` (anim: `Start`)
- **SFX (đã có trong `BoomBa/Assets/BoomBaAssets/Sounds/`):** `levelUp.ogg`, `GetGold.ogg`, `open_chest.ogg`.

*(TUYỆT ĐỐI KHÔNG copy `hero/51+`, `bomb/53+`, hoặc `pet/{100,300,400,600,1100}` vì là Spine `3.5–3.6`!)*

---

## 3. Công thức chuẩn gốc (chi tiết tại `01_specs/P07_progression_economy_roster_spec.md`)
- `ExpHeroUpLevel(lvl) = Round(120 * 1.23^lvl)` | `ExpUserUpLevel(lvl) = Round(120 * 1.24^lvl)` | `ExpPetUpLevel(nextLvl) = Round(500 * 1.4^(nextLvl - 1))`
- `BombAtk(lvl) = atk + Max(0, lvl - 1) * sAtk`
- Vàng nâng Bom đọc từ `upgrade_bomb.json` (Lv2 = `25,000`, Lv3 = `37,500`, ...)

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. **Economy (`Assets/_Project/Scripts/Core/PlayerEconomy.cs`):**
   - Khởi tạo người chơi mới với `100,000 Gold`, `500 Gem`, `UserLv = 1`, `Exp = 0`.
   - Lưu/tải `Gold`, `Gem`, `UserLv/Exp`, `HeroLv_<id>`, `BombLv_<id>`, `PetLv_<id>`, `DailyClaimedCount`, `LastDailyClaimDate` qua `PlayerPrefs`.
   - Hàm `AddGold`, `TrySpendGold`, `AddUserExp`, `TryUpgradeHero/Bomb/Pet`, `CanClaimDailyReward`, `ClaimDailyReward(dayIndex)`.
2. **Mở rộng Skills (`HeroSkillController.cs`, `PetSkillController.cs`):**
   - Thêm **Hero `7` (Sóc — Tốc hành):** lướt thẳng `0.3f` (`dash` qua `2..3` ô trống) + CD `15s`.
   - Thêm **Pets `7..11`:** `Pet7` (nổ 3 ô + slow), `Pet8` (đám lửa 10s), `Pet9` (tàng hình + max tốc 8s), `Pet10` (rải bom phía trước), `Pet11` (reset cooldown Hero!).
   - Áp dụng cấp độ `HeroLv/BombLv/PetLv` từ `PlayerEconomy` vào chỉ số thực tế trong `BattleScene`.
3. **UI Sảnh (`UpgradePanelController.cs`, `DailyRewardPanelController.cs`, cập nhật `LobbySceneController.cs` & `EquipPanelController.cs`):**
   - Thanh tài nguyên trên cùng: **`Gold`**, **`Gem`**, **`Lv & EXP`**.
   - **Popup Nâng Cấp:** chọn Hero / Bom / Pet đang trang bị → hiện chỉ số `Lv hiện tại → Lv tiếp`, chi phí `Gold` (từ `upgrade_bomb.json` / `BombConstant`), nút **NÂNG CẤP** phát Spine VFX `levelup` / `bomb_upgrade` + `levelUp.ogg`.
   - **Popup Quà 7 Ngày:** đọc `login_7_days.json`, nhận quà + phát `open_card` VFX + `GetGold.ogg` / `open_chest.ogg`.
   - Mở rộng `EquipPanelController` hiển thị đủ **7 Hero**, **15 Bom**, **11 Pet**.
4. **Thưởng cuối trận (`GameManager.cs`, `BattleHUD.cs`):**
   - Cộng `Gold` & `EXP` thật khi kết thúc trận (`Win`: `1000 Gold / 100 EXP` hoặc lấy từ `map.txt`; `Lose`: `200 Gold / 30 EXP`) và hiển thị dòng thưởng trên `EndGamePanel`.
5. **Editor Tool (`Assets/_Project/Editor/P07RosterUpgradeBuilder.cs`):**
   - Menu **`BoomBa/P07/Build Expanded Roster & Upgrade UI`**: tạo asset `Hero_7`, `Pet_7..11`, `Boom_9..15` (`pmaVertexColors = false`, URP 2D shader), dựng panel Nâng cấp & Quà 7 ngày vào `LobbyScene.unity`.

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Mọi Spine mới (`Player7`, `Pet7..11`, `Boom9..15`, `levelup`, `bomb_upgrade`, `open_card`) **bắt buộc** `pmaVertexColors = false` và shader URP 2D (không hồng shader).
- Giữ nguyên tương thích `P02`–`P06`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] Menu `BoomBa/P07/Build Expanded Roster & Upgrade UI` chạy sạch, `Unity Console = 0 errors`.
- [ ] `LobbyScene`: hiển thị đúng `Gold`, `Gem`, `Lv/EXP`; mở **Quà 7 ngày** nhận ngày 1 (`+50,000 Gold`, VFX `open_card`).
- [ ] Mở **Trang bị**: chọn được **Hero `7` Sóc**, **Pet `11` Rồng HP**, **Bom `15`** (tất cả preview `valid = True`, không hồng shader).
- [ ] Mở **Nâng cấp**: nâng cấp **Bom `1` lên Lv2** (trừ `25,000 Gold`, ATK tăng `100 → 125`, phát VFX `bomb_upgrade` + `levelUp.ogg`).
- [ ] Vào `BattleScene` thắng 1 trận → xác nhận `Gold` & `EXP` tăng đúng trên `EndGamePanel` và giữ nguyên khi quay về `LobbyScene`.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p07_upgrade_daily.png`.
- [ ] Ghi báo cáo ngắn gọn vào `_handoff/03_done/P07_report.md` và cập nhật `P07 = DONE` trong `_handoff/00_BOARD.md`.
