# P04 — Hệ thống 6 Nhân vật khởi đầu + 6 Kỹ năng riêng + 6 Pet & Kỹ năng Pet

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P04_heroes_skills_pets_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
Nâng cấp `BoomBa` từ 1 nhân vật (`Tí Lùn`) + 1 kỹ năng (`Bật nhảy`) + 1 Pet follower cơ bản thành hệ thống đầy đủ:
1. Đọc dữ liệu thật của **6 Nhân vật khởi đầu** (`character.txt`) và **6 Pet khởi đầu** (`pet.txt`), tính đúng chỉ số theo level (`HeroModel`/`PetModel`).
2. Hỗ trợ đủ **6 Kỹ năng riêng** (phím `Z` + nút Skill Hero trên HUD) kèm VFX Spine `3.4.02` & SFX gốc.
3. Hỗ trợ đủ **6 Pet khởi đầu** (đi theo, nhảy trễ `0.16f`, cưỡi `Pet6`, `Pet5` có animation `Skill_*`), **6 Kỹ năng Pet** (phím `X` + nút Skill Pet trên HUD) và passive Lv15/Lv30.
4. Thêm phím chuyển nhanh trong Play Mode (`F1..F6` đổi Hero `1..6`, `Shift+1..6` đổi Pet `1..6`) để kiểm thử trọn bộ trong 1 lần chạy.

---

## 2. Đường dẫn Asset & Dữ liệu đã kiểm chứng (Copy sạch, KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)

> **QUY TẮC BẮT BUỘC:** Mọi file `*.atlas.atlas` phải đổi tên thành **`*.atlas.txt`** khi copy vào `Assets/BoomBaAssets/Spine/`. Không copy `.meta`, `.asset`, `.mat`, `.prefab`, `.cs` từ `MetaBomb_Exported`.

### Database (từ `MetaBomb_Exported/.../pack/database/` → kiểm tra nếu đã có trong `Assets/BoomBaAssets/Database/` thì giữ nguyên)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/character.txt`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/pet.txt`

### Spine 6 Hero (`3.4.02`) — copy bổ sung thư mục `4, 5, 6` (nếu `1, 2, 3` đã có)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/1/Player1.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/2/Player2.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/3/Player3.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/4/Player4.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/5/Player5.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/6/Player6.{json,atlas.atlas,png}`

### Spine 6 Pet (`3.4.02`) — copy bổ sung thư mục `3, 4, 5, 6` (nếu `1, 2` đã có)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/1/Pet1.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/2/Pet2.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/3/Pet3.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/4/Pet4.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/5/Pet5.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/pet/6/Pet6.{json,atlas.atlas,png}`

### Spine VFX Skill (`3.4.02` — đã kiểm chứng version)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/buff_heal/skeleton.{json,atlas.atlas,png}` (anim: `Buff_Heal`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/buff_atk/skeleton.{json,atlas.atlas,png}` + **`skeleton2.png`** (anim: `Buff_Atk`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/game/shield/Shield.{json,atlas.atlas,png}` (anim: `animation`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/pet_penguin/SkillPet.{json,atlas.atlas,png}` (anim: `Active`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/turtle/skeleton.{json,atlas.atlas,png}` (anim: `Active`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/pet_chicken/skeleton.{json,atlas.atlas,png}` (anim: `Active`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/pet_chicken/egg/skeleton.{json,atlas.atlas,png}` (anim: `Active`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/pet_panda/skeleton.{json,atlas.atlas,png}` (anim: `Active`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/pet_panda/no/skeleton.{json,atlas.atlas,png}` (anim: `Active`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/banana/Pet.{json,atlas.atlas,png}` (anim: `Hit`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/pet_ngua/freeze2s/skeleton.{json,atlas.atlas,png}` (anim: `Idle`)
- *(TUYỆT ĐỐI KHÔNG copy `spine/effect/pet_ngua/freeze_aura`, `spine/skill/char08`, `spine/skill/skill1` vì là Spine `3.5.51`!)*

### Sprites & Icons
- Bẫy gấu: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/trap.png`
- Portraits Hero: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/hero/ico_chac_{1,11,21,31,41,51}.png`
- Icons Pet: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/pet/ico_pet_{1..6}.png`
- Icons Skill Hero: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/skill/skill_hero{1..6}_1.png`
- Icons Skill Pet: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/skill/skill_pet{1..6}_1.png`
- SFX đã có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`: `cure.ogg`, `shield.ogg`, `bear_trap.ogg`, `jump.ogg`, `amulet.ogg`, `rada.ogg`.

---

## 3. Thông số & Công thức chuẩn gốc
Xem đầy đủ bảng chỉ số, passive Lv15/Lv30 và công thức `HeroModel`/`PetModel` trong `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P04_heroes_skills_pets_spec.md`.

Tóm tắt 6 kỹ năng Hero (`Z`):
1. **Sún Ngơ (`id=1`) — Hồi máu (`CD 60s`):** hồi `50%` MaxHP cho cả đội, VFX `buff_heal` (`Buff_Heal`), SFX `cure.ogg`.
2. **Trẩu Tre (`id=2`) — Lá chắn (`CD 60s`):** giảm `95%` damage nhận vào trong `4s` (JSON `duration=4`), VFX `Shield` (`animation`), SFX `shield.ogg`.
3. **Mốc Xoăn (`id=3`) — Cuồng bạo (`CD 30s`):** tăng `+50%` AttackPower trong `15s`, VFX `buff_atk` (`Buff_Atk`).
4. **Phệ Dô (`id=4`) — Bẫy gấu (`CD 10s`):** đặt `trap.png` tại ô hiện tại (`30%` ATK, trần `30%` MaxHP đối thủ, ẩn với địch trừ khi địch có Radar), SFX `bear_trap.ogg`.
5. **Tí Lùn (`id=5`) — Bật nhảy (`CD 15s`):** nhảy tối đa `4` ô, parabol Bézier (`height=1f, time=0.5f`), Pet nhảy trễ `0.16f`, SFX `jump.ogg`.
6. **Tiên cá (`id=6`) — Thôi miên (`CD 60s`):** vùng ảnh hưởng `5s`, gây `35%` ATK + trạng thái `CHAOTIC` (tô `Color.blue`, đảo phím di chuyển 180°), SFX `amulet.ogg`.

Tóm tắt 6 kỹ năng Pet (`X`):
1. **Cánh cụt (`Pet1`) — Tinh mắt (`CD 30s, 30s`):** thấy bẫy ẩn & tầm nổ bom, tối đa độ dài bom trong 30s, SFX `rada.ogg`.
2. **Rùa Ú Nu (`Pet2`) — Check Hàng (`CD 30s, 10s`):** thấy tàng hình, tối đa số lượng bom trong 10s.
3. **Mái Mơ (`Pet3`) — Mưa trứng (`CD 40s`):** thả 10 quả trứng ngẫu nhiên quanh sân (30% ATK, tối đa 30% HP mục tiêu).
4. **Gấu Tồ (`Pet4`) — Bomb hóa lá (`CD 30s`):** xóa bom địch trong phạm vi `2` ô và hồi `20%` damage bom thành HP.
5. **Khỉ Khờ (`Pet5`) — Chuối như ý (`CD 40s`):** phát anim `Skill_Down/Right/Top` (chuyển sorting layer `"Effect"` trong lúc đánh), đập hướng trước mặt rộng `3` ô (40% ATK, tối đa 40% HP mục tiêu), VFX `banana`.
6. **Ngựa Bảnh (`Pet6`) — Đứng Hình (`CD 40s, 2s`):** bất động đối thủ phạm vi `4` ô trong `2s`, VFX `freeze2s` (`Idle`); hỗ trợ chế độ cưỡi `isBike` (`Idle_*_Pet` / `Run_*_Pet`).

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
> Giữ nguyên các script `P01`/`P02`/`P03` đang chạy tốt, chỉ mở rộng có kiểm soát:

1. **Data (`Assets/_Project/Scripts/Data/`):**
   - Tạo `PetData.cs` (`ScriptableObject` theo `PetModel.cs`: `id`, `petName`, `hp/sHp/atk/sAtk`, `isBike`, `isFly`, `skillName1`, `skillCooldown`, `skillDuration`, `lv15Bonuses`, `lv30Bonuses`, `icon`, `skillIcon`, `skeletonDataAsset`).
   - Tạo `HeroDatabaseLoader.cs`: đọc `character.txt` & `pet.txt` từ `Assets/BoomBaAssets/Database/` (xử lý UTF-8 BOM + JSON trộn `int`/`string`).
   - Mở rộng `CharacterData.cs`: thêm `heroId`, `skillId`, `skillDuration`, `skillValue`, `boomMin/Max`, `lengthMin/Max`, `speedMin/Max`, `skeletonDataAsset`.
2. **Gameplay (`Assets/_Project/Scripts/Player/` & `Assets/_Project/Scripts/Bomb/`):**
   - Tạo `HeroSkillController.cs`: thực thi cả 6 kỹ năng Hero theo `heroId` (phím `Z`), quản lý cooldown, buff `Shield` (giảm 95% dmg), `Berserk` (+50% ATK), `Chaotic` (đảo input 180° + `Color.blue`), và spawn `BearTrap` (`trap.png`).
   - Tạo `BearTrap.cs`: ẩn với địch (trừ khi có Radar từ `Pet1`), kích nổ khi kẻ địch bước vào ô.
   - Tạo `PetSkillController.cs` + nâng cấp `PetFollower.cs`: hỗ trợ nạp `PetData` (`Pet1..6`), nhảy theo trễ `0.16f`, animation `Skill_*` cho `Pet5`, chế độ cưỡi `isBike` cho `Pet6`, phím `X` kích hoạt skill Pet và passive Lv15/Lv30.
   - Cập nhật `PlayerController.cs`: gọi `HeroSkillController.TryActivateSkill()` khi bấm `Z` (fallback Jump nếu là `id=5`), hỗ trợ đảo input khi `IsChaotic`, chuyển nhanh Hero (`F1..F6`) và Pet (`Shift+1..6`).
   - Cập nhật `UnitStats.cs`: thêm `ShieldReduction`, `DamageMultiplier`, `IsChaotic`, `IsFrozen`, `HasRadar`, `Heal(int)`.
3. **UI (`Assets/_Project/Scripts/UI/BattleHUD.cs`):**
   - Gắn `skillIcon` động khi đổi Hero, thêm nút **Skill Pet** (`X`) kèm overlay cooldown & `petSkillIcon`.
4. **Editor Tool (`Assets/_Project/Editor/HeroPetCatalogBuilder.cs`):**
   - Menu **`BoomBa/P04/Build Hero & Pet Assets`**: tự động tạo 6 `CharacterData` (`Assets/_Project/Data/Heroes/Hero_{1..6}.asset`), 6 `PetData` (`Assets/_Project/Data/Pets/Pet_{1..6}.asset`), và ép material Spine dùng shader URP 2D tương thích + `pmaVertexColors = false`.

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Mọi `SkeletonAnimation` mới (Hero `1..6`, Pet `1..6`, VFX skill) **bắt buộc** đặt `pmaVertexColors = false` và dùng material URP 2D (`Universal Render Pipeline/2D/Sprite-Unlit-Default` hoặc Spine URP 2D shader), kiểm tra **không bị màu hồng**.
- Kiểm tra `buff_atk` có đủ **2 PNG** (`skeleton.png` và `skeleton2.png`) khi import atlas.
- Không import bất kỳ Spine `3.5.51` hay `3.6.x` nào vào project.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] Menu `BoomBa/P04/Build Hero & Pet Assets` chạy sạch, tạo đủ `Hero_1..6.asset` & `Pet_1..6.asset`.
- [ ] `Unity Console = 0 errors` (không có lỗi parse JSON `character.txt` hay lỗi Spine atlas/material).
- [ ] Test **F1..F6** + phím **`Z`** trong Play Mode: cả 6 Hero đổi đúng model Spine `3.4.02`, không bị hồng shader, 6 skill hoạt động đúng (Heal hồi HP + VFX, Shield giảm dmg + VFX, Berserk +50% ATK + VFX, BearTrap đặt bẫy `trap.png`, Jump 4 ô Bézier, Hypnotize đổi màu xanh + đảo phím).
- [ ] Test **Shift+1..6** + phím **`X`** trong Play Mode: cả 6 Pet đổi đúng model Spine, `Pet5` chạy `Skill_*`, `Pet6` cưỡi đồng bộ `*_Pet`, HUD hiển thị đúng icon & cooldown.
- [ ] Chụp ảnh xác nhận lưu tại `Assets/Screenshots/p04_heroes_pets.png`.
- [ ] Ghi báo cáo ngắn gọn vào `_handoff/03_done/P04_report.md` và cập nhật `P04 = DONE` trong `_handoff/00_BOARD.md`.
