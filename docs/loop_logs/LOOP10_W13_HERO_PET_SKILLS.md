# LOOP10 / W13 — Hero & Pet Skill Audit (T-1001)

**Phạm vi:** đối chiếu offline-only giữa APK database và code hiện tại. Chỉ đọc; không sửa C# và không gọi Unity MCP.

**Quy ước:** `target: 0` trong database được ghi nhận là bản thân/địch tùy effect; kết luận target bên dưới dựa trên mô tả JSON và vòng lặp thực tế trong code. P0 = sai chức năng cốt lõi/blocker; P1 = sai gameplay rõ ràng; P2 = lệch nhỏ, mơ hồ hoặc cần xác nhận thêm.

## 1. Kết luận nhanh

| Mức | ID | Vấn đề |
|---|---|---|
| P1 | Pet 4 | Skill chỉ xóa bomb rồi hồi 20% MaxHP nếu có bomb; không tính/hấp thụ 20% sát thương bomb như dữ liệu gốc. |
| P1 | Pet 6 | Thiếu thời gian kích hoạt 2s; phạm vi code là `4.5` world units thay vì quy ước 4 ô được ghi trong APK. |
| P1 | Pet 7 | Thiếu thời gian kích hoạt 2s; phạm vi code là `3.5` world units thay vì 3 ô; slow hardcode 0.55 trong 4s thay vì dữ liệu chỉ nói “giảm 1 tốc độ”. |
| P1 | Pet 10 | Code chỉ đặt tối đa 5 bomb, bỏ qua phần “+ số bomb đang có”. |
| P2 | Hero 2 | Mô tả APK ghi 3s nhưng field `duration` ghi 4; code dùng 4s. Cần chốt nguồn chuẩn. |
| P2 | Hero 4 | APK có `value: [43, 30]`, trong khi mô tả nói 30% damage/cap 30%; controller chỉ spawn trap, damage/range thực tế nằm ngoài 4 file được yêu cầu audit. |
| P2 | Hero 5/7 | Một số tham số active (4 ô của Hero 5; effect/value/duration của Hero 7) không được truyền/giải thích trực tiếp trong controller; cần xác nhận ở implementation được gọi. |

## 2. Hero đối chiếu (character.txt)

| ID / skill | APK gốc | Code hiện tại | Đánh giá |
|---|---|---|---|
| **1 — Sún Ngơ / Hồi máu** | `character.txt:17-25`: hồi `50%` MaxHP của bản thân cho cả đội, CD `60s`, duration `0`, target `1`. | `HeroSkillController.cs:101-114`: tính `_stats.MaxHp * 0.50`, heal mọi unit cùng `teamId`, CD 60. | **MATCH** về CD, 50%, duration tức thời, target team. Dùng MaxHP của caster đúng mô tả. |
| **2 — Trẩu Tre / Lá chắn** | `character.txt:47-55`: giảm `95%`, mô tả `3s`, field `duration: 4`, CD `60s`, target team. | `HeroSkillController.cs:116-129`: `ApplyShieldBuff(0.95f, 4f)` cho cùng team, CD 60. `UnitStats.cs:293-298, 491-495` duy trì reduction theo timer. | **P2 — nguồn gốc không nhất quán:** code khớp field duration 4 nhưng lệch text description 3s. Nếu text là chuẩn thì code thừa 1s. |
| **3 — Mốc Xoăn / Cuồng bạo** | `character.txt:77-85`: +`50% damage`, duration `15s`, CD `30s`, target bản thân. | `HeroSkillController.cs:131-137`: `ApplyBerserkBuff(1.5f, 15f)`, CD 30. `UnitStats.cs:300-305, 497-501` reset multiplier sau timer. | **MATCH**. |
| **4 — Phệ Dô / Bẫy gấu** | `character.txt:107-114`: CD `10s`; mô tả 30% damage, cap tối đa 30% HP địch; data `id:1007`, `value:[43,30]`, duration 0, target 0. | `HeroSkillController.cs:139-149`: chỉ lấy cell hiện tại và gọi `BearTrap.Spawn(_stats, cell, bearTrapSprite)`, CD 10. | **P2 — chưa đủ bằng chứng trong phạm vi file:** controller không truyền 30%/cap 30%; cần audit `BearTrap` để xác nhận damage, target và phạm vi. `43` lệch với 30% trong description, cần giải nghĩa field. |
| **5 — Tí Lùn / Bật nhảy** | `character.txt:135-142`: nhảy qua vật cản tối đa `4 ô`, CD `15s`, duration 0, target 0. | `HeroSkillController.cs:151-157`: gọi `_player.ExecuteJumpSkill()` không truyền giới hạn 4 ô, CD 15. | **P2 — cần xác nhận:** CD đúng, nhưng 4 ô không được thể hiện tại call site; không thể chứng minh `ExecuteJumpSkill()` có enforce đúng cap từ 4 file audit. |
| **6 — Tiên cá / Thôi miên** | `character.txt:163-171`: vùng ảnh hưởng `5s`, damage `35%`, làm đối thủ rối loạn, CD `60s`, target địch. | `HeroSkillController.cs:159-164`: spawn zone radius `2.5f`, duration 5, CD 60. Zone `:225` tính 35% AttackPower; `:251-264` chỉ hit enemy unit một lần, 50% chaotic hoặc auto-bomb trong 5s; monster `:267-278` bị slow 5s. | **MATCH chính** về CD/duration/damage/địch. **P2:** database chỉ nói rối loạn, còn code chia ngẫu nhiên thành chaotic/auto-bomb cho unit và slow cho monster; cần xác nhận đó là mapping effect mong muốn. |
| **7 — Sóc / Tốc hành** | `character.txt:192-200`: lướt về phía trước, CD `15s`, data `id:1023`, `value:[35]`, target 0, duration 5. | `HeroSkillController.cs:166-173`: `ExecuteDashSkill(3, 0.3f)`, tức hardcode 3 ô trống/0.3s; CD 15. | **P2:** mô tả “lướt” và CD khớp, nhưng controller không dùng `value:[35]`/duration 5. Cần xác nhận effect 14 của APK là buff/di chuyển gì trước khi kết luận sai gameplay. |

## 3. Pet active skill đối chiếu (pet.txt)

| ID / skill | APK gốc | Code hiện tại | Đánh giá |
|---|---|---|---|
| **1 — Cánh cụt / Tinh mắt** | `pet.txt:17-36`: cả đội thấy độ dài bomb/vị trí trap; chủ nhân max bomb range; duration/CD `30s`; Lv15 speed +1, bomb đầu +1 (`:19-20,38-44`); Lv30 damage +20% (`:21-22,46-52`). | `PetSkillController.cs:120-132`: owner `ApplyRadarMaxRange`, teammate `ApplyRadarOnly`, duration 30/CD 30. `UnitStats.cs:216,233-237` áp passives. | **MATCH**. Lv15/Lv30 mapping đúng. |
| **2 — Rùa Ú Nu / Check Hàng** | `pet.txt:70-94`: cả đội thấy tàng hình, owner max bomb; duration 10s/CD 30s. Lv15 max bomb +2, Lv30 HP +20% (`:72-75,96-110`). | `PetSkillController.cs:134-146`: owner max bomb tạm thời, cả team reveal stealth 10s, CD 30. | **MATCH**. Lv15/Lv30 đúng tại `UnitStats.cs:217,238-240`. |
| **3 — Mái Mơ / Mưa trứng** | `pet.txt:128-142`: 10 trứng, damage 30%, cap 30% HP mục tiêu, CD 40s. Lv15 range đầu +2; Lv30 damage +10%, HP +10% (`:130-158`). | `PetSkillController.cs:148-164`: loop 10, random cell, `DamageEnemiesAtCell(..., 0.30f, 0.30f)`, CD 40. | **MATCH** về số lượng, damage/cap, CD và chỉ địch. Lv15/Lv30 đúng (`UnitStats.cs:218,240-243`). Phạm vi là toàn grid random theo code; APK không cho bán kính cụ thể. |
| **4 — Gấu Tồ / Bomb hóa lá** | `pet.txt:176-190`: biến bomb xung quanh thành lá, hấp thụ `20%` damage bomb thành máu, phạm vi `2 ô`, CD 30s. Lv15 speed +2; Lv30 damage +20% (`:178-206`). | `PetSkillController.cs:166-183`: tìm mọi bomb trong khoảng cách `2.5f`, `DisarmWithoutExploding()`, chỉ sau đó heal `20% MaxHp` một lần nếu `cleared > 0`; CD 30. | **P1:** không hấp thụ 20% sát thương thực tế của bomb; luôn heal cố định 20% MaxHP khi có ít nhất một bomb. Phạm vi cũng dùng world distance 2.5 thay vì explicit 2 ô. Passives mapping đúng (`UnitStats.cs:219,233-237`). |
| **5 — Khỉ Khờ / Chuối như ý** | `pet.txt:224-237`: đập theo hướng trước mặt, damage 40%, cap 40% HP, độ rộng 3 ô, CD 40s. Lv15 speed +1/bomb đầu +1; Lv30 HP +20% (`:226-254`). | `PetSkillController.cs:185-203`: duyệt `s=1..3` theo facing, damage/cap `0.40`, CD 40. | **MATCH** về hướng, 3 ô, damage/cap, CD và target địch. Passives đúng (`UnitStats.cs:220,238-240`). |
| **6 — Ngựa Bảnh / Đứng hình** | `pet.txt:271-285`: bất động đối thủ `2s`, phạm vi `4 ô`, CD `40s`, thời gian kích hoạt `2s`. Lv15 speed đầu/max +1; Lv30 damage +20% (`:273-301`). | `PetSkillController.cs:205-231`: áp freeze ngay lập tức; phạm vi `4.5f`; freeze 2s; CD 40. | **P1:** thiếu activation delay 2s. Phạm vi hardcode 4.5 world units chưa chứng minh tương đương 4 ô. Passives mapping đúng (`UnitStats.cs:221-223,235-237`). |
| **7 — Trâu Chọi / Trâu húc** | `pet.txt:319-333`: nổ quanh mình, damage 40%, cap 40% HP, giảm 1 tốc độ, phạm vi 3 ô, CD 35s, activation 2s. Lv15 bomb đầu +1/max speed +1; Lv30 HP +15%, damage +5% (`:321-349`). | `PetSkillController.cs:233-267`: áp damage/cap 40%, phạm vi `3.5f`, slow factor `0.55` trong 4s, chạy ngay, CD 35. | **P1:** thiếu activation delay 2s; radius không biểu đạt rõ 3 ô; “giảm 1 tốc độ” bị thay bằng giảm còn 55% trong 4s (không có duration/semantics này trong JSON). Passives đúng (`UnitStats.cs:224,244-247`). |
| **8 — Lân Lửa / Xả linh tinh** | `pet.txt:367-381`: tạo lửa mặt đất trong 10s, lửa damage 20%, cap 20% HP, CD 30s. Lv15 speed đầu/max +1; Lv30 damage +25% (`:369-397`). | `PetSkillController.cs:269-274`: coroutine 10s, patch life 10s, damage/cap 20%, CD 30. `:379-397,503-537` tick patch và bỏ qua cùng team. | **MATCH** về CD/duration/damage/cap/target. Passives đúng (`UnitStats.cs:222-223,236-238`). |
| **9 — Tinh Linh / Tàng hình** | `pet.txt:415-433`: cả đội max speed + tàng hình 8s, CD 20s. Lv15 speed đầu/max +1; Lv30 damage +20% (`:417-449`). | `PetSkillController.cs:276-291`: áp `ApplyInvisibilityMaxSpeed(8f)` cho cùng team, CD 20. | **MATCH**. Passives đúng (`UnitStats.cs:222-223,235-237`). |
| **10 — Heo Hớn / Rải bomb** | `pet.txt:467-481`: ném `5 quả bomb + số bomb đang có` về trước, CD 45s. Lv15 bomb đầu +1/max +1; Lv30 HP +15%, damage +5% (`:469-497`). | `PetSkillController.cs:293-314`: loop `s=1..5`, chỉ cố đặt 5 bomb; fallback đặt tại origin nếu không đặt được quả nào; CD 45. | **P1:** số lượng không khớp: code không cộng số bomb hiện có. Ngoài ra fallback tại origin không có trong mô tả APK. Passives đúng (`UnitStats.cs:225,244-247`). |
| **11 — Rồng HP / Thần tốc** | `pet.txt:515-529`: hồi/reset `100%` thời gian hồi chiêu, CD 30s, target team. Lv15 bomb đầu +2; Lv30 damage +15%, HP +5% (`:517-545`). | `PetSkillController.cs:316-331`: reset cooldown HeroSkillController cho mọi unit sống cùng team, CD 30. | **MATCH** nếu “thời gian hồi chiêu” được định nghĩa là hero skill CD. Passives đúng (`UnitStats.cs:226,249-252`). Không reset pet CD của đồng đội; database không nêu rõ có yêu cầu reset pet CD hay không. |

## 4. Audit passives Lv15/Lv30 (UnitStats.cs)

`UnitStats.cs:207-255` đọc level pet và áp passives cho player. Mapping đối chiếu đủ 11 pet:

- **Lv15:** Pet 1 `speed+1, bomb+1`; 2 `max bomb+2`; 3 `range+2`; 4 `speed+2`; 5 `speed+1, bomb+1`; 6/8/9 `speed+1, max speed+1`; 7 `bomb+1, max speed+1`; 10 `bomb+1, max bomb+1`; 11 `bomb+2`. Khớp các block `pet.txt` tương ứng.
- **Lv30:** Pet 1/4/6/9 damage +20%; 2/5 HP +20%; 3 HP +10% + damage +10%; 7/10 HP +15% + damage +5%; 8 damage +25%; 11 HP +5% + damage +15%. Khớp `pet.txt`.

Không phát hiện mismatch trực tiếp ở mapping passives. Các passives được áp trong `InitFromData()` rồi clamp bomb/range tại `UnitStats.cs:257-260`; đây là behavior implementation cần lưu ý khi test các passive tăng chỉ số.

## 5. File/line cần ưu tiên kiểm tra tiếp

1. `Assets/_Project/Scripts/Player/PetSkillController.cs:166-183` — Pet 4: thay heal cố định bằng cơ chế hấp thụ damage bomb nếu gameplay yêu cầu đúng APK.
2. `Assets/_Project/Scripts/Player/PetSkillController.cs:205-231` — Pet 6: bổ sung/đối chiếu activation 2s và quy đổi phạm vi 4 ô.
3. `Assets/_Project/Scripts/Player/PetSkillController.cs:233-267` — Pet 7: bổ sung activation 2s, xác định “giảm 1 tốc độ” và quy đổi 3 ô.
4. `Assets/_Project/Scripts/Player/PetSkillController.cs:293-314` — Pet 10: tính số bomb mục tiêu là `5 + số bomb đang có`, theo giới hạn bomb/gameplay thực tế.
5. `Assets/_Project/Scripts/Player/HeroSkillController.cs:139-157` và implementation `BearTrap`/`ExecuteJumpSkill()` — cần audit ngoài phạm vi 4 file T-1001 để đóng các mục P2.

