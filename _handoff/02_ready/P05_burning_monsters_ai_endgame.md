# P05 — Trạng thái Cầu cứu (`BURNING`), Quái vật Spine `3.4.02`, Bot AI Goal-Driven & Thắng/Thua 3 Sao

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P05_burning_monsters_ai_endgame_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
Hoàn thiện vòng lặp gameplay trận đấu hoàn chỉnh trong `BoomBa`:
1. **Trạng thái `BURNING` / Cầu cứu (`HELP!!!`):** khi HP về 0 lần đầu (hoặc chế độ bật `enableRescueState`), nhân vật vào trạng thái bị bọc nước/choáng (`Stunned`, khóa di chuyển, ẩn Pet/thanh máu, hiện `"HELP!!!"` đếm ngược `5.0s`); nhấn `R` (hoặc đồng đội chạm vào) để cứu với `cuuthuong.ogg`, địch chạm vào hoặc hết giờ thì chết (`Die`).
2. **Quái vật Spine `3.4.02` (`monster/1..15`):** tạo `MonsterController` tuần tra ngang theo `OffMonster.cs`, nhận sát thương bom, animation `Idle/Run/Attack/Die`, đọc `data_monster` từ `map.txt` (có toggle bật chế độ PvE quái để test ngay trên `BattleScene`).
3. **Bot AI Goal-Driven (`Goal_Think.cs`):** nâng cấp `BotController.cs` theo đúng thứ tự 5 Evaluator (`Hide` > `Wait` > `Kill` > `Item` > `Explore`), kiểm tra chỗ trốn an toàn trước khi đặt bom (`Goal_PutBomb`), hủy truy đuổi khi mục tiêu thoát tầm nổ (`Goal_Kill`), tự kết liễu mục tiêu đang `BURNING`.
4. **Thắng / Thua / Hòa & 3 Sao Endgame:** delay `0.8s`, công thức sao Offline (`>=120s`: 3 sao, `60..119s`: 2 sao, `<60s`: 1 sao, thua/hòa: 0 sao), hiển thị Spine VFX `win`/`lose`/`draw` (`Start` → `Loop`).

---

## 2. Đường dẫn Asset & Dữ liệu đã kiểm chứng (Copy sạch, KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)

> [!CAUTION]
> **CẢNH BÁO PHIÊN BẢN SPINE:**
> CHỈ copy **`spine/monster/1..15`** (xuất từ Spine `3.4.02`).
> **TUYỆT ĐỐI KHÔNG copy `spine/monster/16..28`** vì là Spine `3.5.51`–`3.6.39`, sẽ lỗi runtime trong `BoomBa`!

### Spine 15 Quái vật hợp lệ (`3.4.02`) — ưu tiên copy `1, 2, 3, 6, 9, 12, 15` trước (hoặc cả `1..15`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/1/01_dinosaur.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/2/02.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/3/Boss01.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/4/skeleton.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/5/skeleton.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/6/boss_beast.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/7/skeleton.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/8/skeleton.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/9/03_golem.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/10/Boss_jelly2.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/11/Boss_Jelly3.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/12/Boss04_jelly.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/13/skeleton.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/14/skeleton.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/15/boss_dark.{json,atlas.atlas,png}`

*(Đổi mọi đuôi `.atlas.atlas` thành `.atlas.txt` khi copy vào `Assets/BoomBaAssets/Spine/monster/<id>/`.)*

### Spine Endgame VFX (`3.4.02`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/win/skeleton.{json,atlas.atlas,png}` (anims: `Start`, `Loop`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/lose/skeleton.{json,atlas.atlas,png}` (anims: `Start`, `Loop`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/draw/skeleton.{json,atlas.atlas,png}` (anims: `Start`, `Loop`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/stageclear/skeleton.{json,atlas.atlas,png}` (anim: `StageClear`)

### Database & SFX
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/map.txt` (252 màn `gate_boss`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/element_monster.json` (28 quái, 5 hệ ngũ hành)
- SFX đã có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`: `cuuthuong.ogg`, `win.ogg`, `lose.ogg`, `clearStage.ogg`.

---

## 3. Thông số & Công thức chuẩn gốc
Xem đầy đủ trích dẫn `file:line` trong `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P05_burning_monsters_ai_endgame_spec.md`.

- **`BURNING`:** `lockMove = true`, animation `"Stunned"` (loop), ẩn `healthBar`/`mPet`. Khi cứu: `lockMove = false`, animation `"Idle_Down"`, phát `cuuthuong.ogg`. *(Default offline: `5.0s` đếm ngược, chạm `<= 0.85` unit để cứu/kết liễu, label `"HELP!!!"`)*
- **Bot AI 5 Evaluator (`Goal_Think.cs`):** *(thứ tự đăng ký trong `m_Evaluators`: `Hide, Wait, Kill, Explore, Item`; thứ tự ưu tiên điểm hiệu dụng: `Hide > Wait > Kill > Item > Explore`)*
  1. `Hide` (`1.0` khi ô nguy hiểm hoặc `Time.time - lastHideTime > 0.5f`, ngược lại `0.2`)
  2. `Wait` (`1.0` ngay sau khi đặt bom phá tường)
  3. `Kill` (`0.9` hết tường phá / `0.6` gần đối thủ)
  4. `Item` (`0.5` có item trong `2..10` bước)
  5. `Explore` (`0.3`)
- **Sao Endgame Offline (`GameOfflineScene.cs:147-177`):** delay `0.8s`; `Win` với `time >= 120s` → `3` sao, `60..119s` → `2` sao, `< 60s` → `1` sao; `Lose`/`Draw` → `0` sao.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. **`BURNING` / Cầu cứu:**
   - Cập nhật `Player/UnitStats.cs`: thêm `enableRescueState` (default `true` cho Player), `IsBurning`, `BurningTimer`, `rescueCountdown = 5.0f`, `Rescue()`, `ExecuteFromBurning()`.
   - Cập nhật `Player/SpineCharacterController.cs`: thêm `SetBurning(bool)` (phát `"Stunned"` loop `true` khi vào, `"Idle_Down"` khi thoát, `PlayDie()` khi chết).
   - Cập nhật `Player/PlayerController.cs`: khóa di chuyển & đặt bom khi `IsBurning`, ẩn/hiện `PetFollower`, hiển thị label `"HELP!!!"` (world-space Text/UI), hỗ trợ phím **`R`** tự hồi sinh test nhanh (1 lần/trận như `ITEM_REVIVAL`).
2. **Quái vật Spine `3.4.02`:**
   - Tạo `Assets/_Project/Scripts/Monster/MonsterController.cs`: tuần tra ngang trục X theo `OffMonster.cs` (gặp ô `!IsWalkable` thì đảo chiều), chạm cùng ô Player gây damage (hoặc kết liễu nếu đang `BURNING`), nhận sát thương bom, chạy `Idle/Run/Attack/Die` (`pmaVertexColors = false`).
   - Tạo `Assets/_Project/Scripts/Monster/MonsterSpawner.cs`: đọc `map.txt` (`gate_boss`) và `element_monster.json`, spawn quái `1..15` vào các ô trống hợp lệ (kèm toggle `spawnTestMonsters` và phím `M` để bật/tắt nhanh trong Play Mode).
3. **Bot AI Goal-Driven:**
   - Nâng cấp `Assets/_Project/Scripts/AI/BotController.cs` theo 5 Evaluator (`Hide` > `Wait` > `Kill` > `Item` > `Explore`), bổ sung:
     - Kiểm tra an toàn trước khi đặt bom (`Goal_PutBomb`: không đứng trên ô nguy hiểm, ô kề không nguy hiểm, có đường trốn).
     - Hủy mục tiêu nếu đối thủ thoát tầm nổ (`Goal_Kill`).
     - Ưu tiên chạy tới kết liễu đối thủ đang `IsBurning`.
4. **Thắng / Thua / Hòa & 3 Sao Endgame:**
   - Cập nhật `Assets/_Project/Scripts/Core/GameManager.cs`: thêm `MatchState.Draw`, delay `0.8f` trước khi phát `OnMatchEnded`, tính `StarCount` (`0..3`) theo `GameOfflineScene.cs:147-177`, hỗ trợ điều kiện thắng khi diệt hết Bot + Quái.
   - Cập nhật `Assets/_Project/Scripts/UI/BattleHUD.cs`: hiển thị **3 icon ngôi sao** (vàng/xám), hỗ trợ `Draw`, và gắn `SkeletonGraphic`/`SkeletonAnimation` phát VFX `win`/`lose`/`draw` (`Start` → `Loop`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- **KHÔNG** import `spine/monster/16..28` (Spine `3.5.51`–`3.6.39`).
- Mọi `SkeletonAnimation` / `SkeletonGraphic` mới **bắt buộc** `pmaVertexColors = false` và shader URP 2D (không hồng shader).
- Không sửa hỏng `GridManager.cs` (`P02`) hoặc `BombManager.cs` (`P03`).

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors` (không có lỗi parse Spine version hay thiếu atlas).
- [ ] Test **`BURNING` / Cầu cứu:** cho Player mất hết HP → vào `"Stunned"`, hiện `"HELP!!!"`, không di chuyển được; nhấn **`R`** → hồi sinh về `"Idle_Down"` và phát `cuuthuong.ogg`; hết `5s` không cứu → `"Die"` và chuyển sang màn Lose.
- [ ] Test **Quái vật Spine `3.4.02`:** bật `MonsterSpawner` (hoặc nhấn **`M`**), quái tuần tra mượt, đổi chiều khi đụng tường, không hồng shader, bị bom nổ chết (`Die`).
- [ ] Test **Bot AI:** bot né vùng nổ ưu tiên cao nhất, đặt bom phá tường chỉ khi có đường trốn, đi ăn item gần đó và truy đuổi Player khi gần.
- [ ] Test **Endgame:** kiểm tra `Win` (hiện 1–3 sao theo thời gian + VFX `win` `Start`→`Loop`), `Lose` (0 sao + VFX `lose`), `Draw` (khi hết giờ bằng máu).
- [ ] Chụp ảnh xác nhận lưu tại `Assets/Screenshots/p05_endgame_monster.png`.
- [ ] Ghi báo cáo ngắn gọn vào `_handoff/03_done/P05_report.md` và cập nhật `P05 = DONE` trong `_handoff/00_BOARD.md`.
