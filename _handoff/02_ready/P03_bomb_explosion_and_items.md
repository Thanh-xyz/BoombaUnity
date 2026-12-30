# P03 — Chuẩn hóa Bomb, Ngòi nổ, Tia nổ Spine VFX, Nổ dây chuyền & Power-up Items gốc

## 1. Phạm vi (5–15 phút, gọn sạch trên Unity `6000.0.85f2` URP 2D)
Nâng cấp hệ thống Bom, Nổ, Sát thương và Item trong `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/` để dùng **dữ liệu thật từ `character.txt` & `bomb.txt`**, **hiệu ứng nổ Spine gốc (`kim`, `moc`, `tho`, `thuy`)**, **icon Item thật cắt từ `img01.png`**, và **âm thanh `.ogg` gốc** — đúng theo quy tắc kiểm chứng từ APK Mono 2018.

> **Điều kiện tiên quyết:** Nên làm sau `P02` (hoặc độc lập nếu `GridManager.cs` đã biên dịch 0 errors).
> **Spec đã kiểm chứng:** `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P03_bomb_explosion_items_spec.md`

---

## 2. Đường dẫn ĐÃ KIỂM CHỨNG trên ổ cứng (TUYỆT ĐỐI KHÔNG BỊA)

### A. Database chỉ số (đã có sẵn trong `BoomBa`)
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Database/character.txt` (7+ hero, trường: `id, name, boom_min, boom_max, length_min, length_max, speed_min, speed_max, hp, atk, shp, satk, skill_name`)
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Database/bomb.txt` (6+ bomb, trường: `id, name, atk, sAtk, gold, rank, lock, type, price`)

### B. Spine Explosion VFX (4 nguyên tố, tất cả đều có animation tên `"animation"`)
- **Đã import sẵn trong `BoomBa`:** `/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/Spine/effect/explosive/thuy/` (`skeleton.atlas.txt`, `skeleton.json`, `skeleton.png`, `skeleton_Atlas.asset`, `skeleton_Material.mat`, `skeleton_SkeletonData.asset`)
- **Cần copy thêm 3 hệ còn lại** (chỉ copy `.png`, `.json`, `.atlas.atlas` đổi đuôi thành `.atlas.txt` — **KHÔNG copy `.meta`/`.asset`/`.mat`**):
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/explosive/kim/`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/explosive/moc/`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/explosive/tho/`

### C. Atlas Icon Item gốc (chỉ copy `img01.png`, **KHÔNG copy `.meta`/`.asset`**)
- Nguồn: `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/sprites/img01.png`
- Đích đề xuất: `Assets/BoomBaAssets/Items/img01.png`
- **Tọa độ pixel `m_Rect` Unity (gốc dưới-trái) đã xác minh trực tiếp từ `Item_*.prefab` → `img01_*.asset`:**
  - `Item_1` (`ITEM_BOMB`, +1 Bom): `x=7, y=815, w=52, h=50`
  - `Item_2` (`ITEM_FIRE`, +1 Lửa): `x=70, y=816, w=43, h=65`
  - `Item_3` (`ITEM_SHOES`, +1 Tốc độ): `x=7, y=748, w=52, h=58`
  - `Item_5` (`ITEM_GLOVES`, Ném bom): `x=233, y=814, w=55, h=46`
  - `Item_7` (`MAX_POWER`, Power Max): `x=121, y=813, w=46, h=67`
  - `Item_8` (`MAX_SHOES`, Speed Max): `x=64, y=748, w=52, h=56`
  - `Item_9` (`PUSH_BOMB`, Đá bom): `x=121, y=748, w=62, h=51`
  - `Item_13` (`SUPPERMAN`, Super Men): `x=199, y=748, w=51, h=51`
  - `Item_41` (`RESET_SKILL`, Hồi chiêu): `x=244, y=679, w=54, h=53`
  - `Item_42` (`MAX_BOMB`, Bomb Max): `x=314, y=674, w=52, h=55`
  *(Lưu ý: `Item_4.prefab` và `Item_6.prefab` không tồn tại trong `MetaBomb_Exported/.../prefabs/game/item/`; giữ sprite dự phòng hiện có cho `Heal`/`Shield`.)*

### D. Âm thanh `.ogg` (đã xác minh tồn tại 100% trong `BoomBa/Assets/BoomBaAssets/Sounds/`)
`DropBomb.ogg`, `ThrowBomb.ogg`, `explosive.ogg`, `ItemCollect.ogg`, `shield.ogg`, `cuuthuong.ogg`, `jump.ogg`, `powerup.ogg`, `cure.ogg`, `ReadyGo.ogg`, `win.ogg`, `lose.ogg`, `Battle_Grass_0.ogg`, `Battle_Ice.ogg`.

### E. Script hiện tại trong `BoomBa` sẽ cập nhật
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/Bomb.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BombManager.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/BlastEffect.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Bomb/PowerUpPickup.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Data/PowerUpData.cs`
- `/home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/AudioManager.cs` (sửa lỗi `PlayDropBomb()` đang phát nhầm `throwBombClip` ở dòng `72` + thêm `shieldClip`/`PlayShield()`)

---

## 3. Thông số & Logic gốc bắt buộc tuân thủ (từ APK Mono 2018)

1. **Đặt bom & Đi xuyên bom (`Player.cs:77-96`, `Square.cs:60-63`, `GameState.cs:620-690`):**
   - Snap đúng tâm ô, chặn đặt đè cùng ô (`HasBombAt(cell)`), giới hạn `active < MaxBombs`.
   - `CircleCollider2D` đặt `isTrigger = true` lúc mới đặt (`Bomb.cs:82`) và đổi sang `false` khi chủ bom rời xa ô (`> 0.78f`, `Bomb.cs:103`).
2. **Ngòi nổ & Nổ dây chuyền:**
   - Ngòi nổ mặc định `2.5f`–`3.0f` (`BoomConfig.boomTimeWait = 3f`, `BoomConfig.cs:25`; `OffBomb.cs:17-22` là `1.5f`). `BombData.cs:12` **đã có sẵn** field `public float fuseTime = 2.5f;` (không cần thêm field mới).
   - **Nổ dây chuyền có độ trễ ngắn** (`chainDelay = 0.06f`, remake tuning — bản client gốc để server gửi từng sự kiện nổ) thay vì `DetonateNow()` đệ quy cùng frame, tránh stack overflow và nhìn rõ chuỗi nổ liên hoàn!
3. **Lan tia nổ chữ thập (`Square.cs:152-155`, `GameScene.cs:1671-1748`):**
   - Chặn ngay khi gặp `HardWall (5)` hoặc `Water (7)` (`explosiveAble() == false`).
   - Cho đi qua `Empty (0)`, `Grass (8)`, `Caltrops (9)`, `Pits (15)`, `Conveyor (16..19)`.
   - Khi gặp `SoftObstacle (4)`: hiển thị tia tại ô đó, phá ô mềm (chuyển `type = 0`, roll rơi Item) rồi `break` nhánh đó.
4. **HP, Sát thương, Quy đổi Speed & Phản hồi trúng đòn (`HeroModel.cs:43-51`, `BombModel.cs:56-59`, `PlayerController.cs:190-198`):**
   - Công thức: `Hero.getTotalAtk(lv) = atk + max(0, (lv-1)*sAtk)` (`HeroModel.cs:43-46`), `Hero.getTotalHp(lv) = hp + max(0, (lv-1)*sHp)` (`HeroModel.cs:48-51`), `Bomb.getTotalAtk(lv) = atk + max(0, (lv-1)*sAtk)` (`BombModel.cs:56-59`).
   - Đọc `boom_min/max`, `length_min/max`, `speed_min/max` từ `character.txt` làm giới hạn cap trong `UnitStats.ApplyPowerUp()` thay vì hardcode `8 / 7 / 7.5f` (`UnitStats.cs:161,165,169`).
   - **Quy đổi `speed_min/max` (`4..10` trong `character.txt`) → `UnitStats.MoveSpeed` (`cellSize = 1f`):** dùng công thức remake `moveSpeedUnits = 2.6f + speedLevel * 0.45f` (ví dụ: `4 → 4.4 u/s`, `5 → 4.85 u/s`, `9 → 6.65 u/s`, `10 → 7.1 u/s`, bước tăng `+0.45f` mỗi `+1 Speed`). Không dùng trực tiếp `10.0 u/s` hoặc `s / 10f = 1.0 u/s`!
   - Trúng đòn: nháy **đỏ `Color.red` trong `0.5f` giây** (`PlayerController.cs:190-198`), hiện **floating text `"-<dmg>"`** màu `#AA0000` (hồi máu `"+<val>"` màu `#33CC33`), giữ `invulnerableDuration = 0.6f` (remake safety tuning; hiện tại `UnitStats.cs:49` là `1.0f`).
   - Chuẩn bị sẵn hook `isShielded` (chặn 1 lần sát thương, phát `shield.ogg`).
5. **Tác dụng Item (`Item.cs:3-45`):**
   - `ExtraBomb` (`Item_1`), `ExtraFire` (`Item_2`), `ExtraSpeed` (`Item_3`), `MaxPower` (`Item_7` → đặt `BombRange = maxLength`), `MaxSpeed` (`Item_8` → đặt `MoveSpeed = maxSpeed`), `MaxBomb` (`Item_42` → đặt `MaxBombs = maxBombs`), `Shield` (chặn 1 hit), `Heal` (hồi máu), cộng **floating popup text** ngắn khi nhặt.

---

## 4. Danh sách file cần tạo / cập nhật

1. **Copy 3 Spine Explosion VFX** (`kim`, `moc`, `tho`) vào `Assets/BoomBaAssets/Spine/effect/explosive/<element>/`, đổi đuôi `.atlas.atlas` → `.atlas.txt`, tạo `AtlasAsset` + `Material` (dùng **shader URP 2D tương thích, `pmaVertexColors = false`, không bị màu hồng!**) + `SkeletonDataAsset`.
2. **Copy & cắt `img01.png`** → `Assets/BoomBaAssets/Items/img01.png`, tạo Editor utility hoặc config slicer cắt đúng 10 rect đã xác minh ở mục 2.C (`PPU = 55`, `Filter Mode = Bilinear`, `Compression = None`, `Generate Mip Maps = false`).
3. **Tạo `Assets/_Project/Scripts/Data/GameDatabaseLoader.cs`:**
   - Đọc `character.txt` và `bomb.txt` từ `Assets/BoomBaAssets/Database/` (strip UTF-8 BOM nếu có).
   - **⚠️ CẢNH BÁO JSON QUAN TRỌNG:** Cả `character.txt` và `bomb.txt` là **top-level JSON array `[...]`**, và `character.txt` **trộn lẫn số nguyên không ngoặc kép** (Hero 1, 4: `"id": 1`) **với số nguyên bọc chuỗi** (Hero 2, 3, 5, 6, 7: `"id": "2"`). **KHÔNG gọi thẳng `JsonUtility.FromJson`** — phải dùng `Regex.Replace` gỡ ngoặc kép quanh giá trị số + bọc `{"items": ...}` trước khi `JsonUtility.FromJson`, hoặc parse bằng parser JSON hỗ trợ kiểu linh hoạt (`Newtonsoft.Json` nếu có package).
   - Cung cấp API tra cứu `boom_min/max`, `length_min/max`, `speed_min/max` (đã quy đổi bằng `2.6f + speedLevel * 0.45f`), `hp/shp`, `atk/satk` cho `UnitStats`.
4. **Tạo `Assets/_Project/Scripts/UI/FloatingText.cs`:** chữ nổi nhẹ nhàng cho `"-<dmg>"`, `"+<heal>"`, `"+1 Bom"`, `"Power Max"`, `"Speed Max"`, `"Bomb Max"`.
5. **Cập nhật script hiện có:**
   - `AudioManager.cs`: sửa `PlayDropBomb()` (dòng `72`) để phát thẳng `dropBombClip` (tách riêng `PlayThrowBomb()` cho `throwBombClip`), thêm `public AudioClip shieldClip;` và `public void PlayShield() => PlaySfx(shieldClip);`.
   - `PowerUpData.cs` & `PowerUpPickup.cs`: thêm `MaxPower`, `MaxSpeed`, `MaxBomb`, `Shield`, gắn sprite thật từ `img01.png`.
   - `UnitStats.cs`: dùng cap từ `GameDatabaseLoader` (`character.txt`), nháy đỏ `0.5f`, `isShielded`, `FloatingText`, phát đúng `ItemCollect.ogg` / `powerup.ogg` / `shield.ogg` / `cure.ogg`.
   - `Bomb.cs` & `BombManager.cs`: thêm `ScheduleChainDetonate(0.06f)`, phát `DropBomb.ogg` / `explosive.ogg`, chặn tia ở `Water` (nếu `P02` đã thêm `CellType.Water`), gọi Spine VFX nổ (ưu tiên `thuy` đã import sẵn hoặc theo hệ bom `bomb.txt`).
   - `BlastEffect.cs`: hỗ trợ phát `SkeletonAnimation` (animation `"animation"`, `loop = false`, tự hủy sau khi chạy xong) **song song** fallback sprite segment nếu prefab không gắn Spine.

> **Lưu ý Unity 6 URP 2D:** Mọi `SkeletonAnimation` của VFX nổ phải set `pmaVertexColors = false` và dùng Material có shader tương thích URP 2D (giống `skeleton_Material.mat` của `thuy` nếu không bị hồng), set `SortingLayerName = "VFX"`.

---

## 5. Tiêu chí nghiệm thu (Acceptance Criteria)
1. `Unity Console = 0 errors` sau `refresh_unity`.
2. Play Mode: đặt bom nghe đúng `DropBomb.ogg`, nổ phát `explosive.ogg` + hiện VFX Spine nổ sắc nét không hồng shader.
3. Nổ dây chuyền giữa 2–3 bom đặt gần nhau kích hoạt mượt theo chuỗi (`0.06f` delay, không treo/lặp vô hạn).
4. Phá khối mềm rơi icon Item thật (cắt sạch từ `img01.png`), nhặt hiện floating text đúng loại (`+1 Bom`, `+1 Lửa`, `Power Max`...) và cộng/cap đúng theo `character.txt`.
5. Trúng bom nháy đỏ `0.5f` + hiện `"-<dmg>"` + không chết vô lý do 1 vụ nổ đa tia hit lặp.

---

## 6. Bàn giao bắt buộc
- Lưu báo cáo ngắn gọn vào `/home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/P03_report.md` (file đã tạo/sửa, xác nhận `Console = 0 errors`, kết quả test Play Mode).
- Cập nhật dòng `P03` thành `DONE` trong `/home/thanh/Documents/1.Projects/BoomBa/_handoff/00_BOARD.md`.
- Nếu gặp lỗi chặn, ghi vào `/home/thanh/Documents/1.Projects/BoomBa/_handoff/04_feedback/P03_blocker.md` và đặt trạng thái `BLOCKED`.
