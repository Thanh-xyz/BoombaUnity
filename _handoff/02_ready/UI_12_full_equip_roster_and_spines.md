# UI_12 (TRANG BỊ — PHẦN 5: TRỌN BỘ ROSTER & SPINE `3.4.02` CHO TOÀN BỘ 7 TAB TRANG BỊ) — Mở Đủ 7 Hero, 114 Trang Phục, 67 Bom, 11 Pet + 5 Dạng Tiến Hóa, 18 Danh Hiệu Spine & 5 UFO

> **Nguồn đối chiếu gốc đã kiểm chứng 100% từ APK (`MetaBomb_Exported`):**
> - Database gốc: `character.txt` (7 Hero), `set_avatar.txt` (114 Trang phục), `bomb.txt` (67 Bom), `pet.txt` (11 Pet + 4 dạng tiến hóa `300/400/600/1100` + `100`), `Symbol.txt` (18 Danh hiệu), `Ufo.txt` (5 Thú cưỡi UFO), `item_gadget.txt` (24 Phụ kiện).
> - Spine gốc: `Resources/pack/spine/{hero (117), pet (16), bomb (67/69 tương thích 3.4), danhhieu (18), ufo (5)}`.
> - Icon PNG gốc: `Resources/pack/{hero (114), avatar (114), bomb (67), pet (26), skill (51), danh_hieu (18), gadget (24), ufo (5)}`.
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ copy PNG sạch, JSON/Atlas Spine đã patch `3.4.02`, và database `.txt`/`.json`.

---

## 1. Quy Tắc Patch Spine `3.4.02` Tự Động (Bắt Buộc — Đã Kiểm Chứng Từng File Trên `MetaBomb_Exported`)
Khi viết C# Editor importer (`UI12FullEquipRosterImporter.cs`) copy Spine từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/` sang `Assets/BoomBaAssets/Spine/`:
1. **Patch JSON tự động trước khi tạo `SkeletonDataAsset`:**
   - **Dùng Regex** thay **mọi** phiên bản `"spine"\s*:\s*"[^"]+"` (bao gồm `3.5.51`, `3.6.36`, `3.6.37`, `3.6.38`, `3.6.43`, `3.6.45`, `3.6.46`, `3.6.52`, `3.6.53`, ...) → **`"spine": "3.4.02"`**.
   - **Bắt buộc đổi key `"deform"` → `"ffd"`** (đã xác minh có `17` file ở `hero/`, `6` file ở `pet/`, `4` file ở `bomb/`, `2` file ở `danhhieu/` dùng `"deform"`).
   - **Chỉ copy 3 file sạch mỗi thư mục** (`*.json`, `*.atlas.atlas` → **đổi tên thành `*.atlas.txt`**, `*.png`; tuyệt đối bỏ qua `.meta`/`.asset`/`.mat`), tạo Material URP 2D `Universal Render Pipeline/2D/Sprite-Unlit-Default` & `pmaVertexColors = false`.
2. **Ngoại lệ duy nhất đã kiểm chứng:**
   - `spine/bomb/53` và `spine/bomb/54` chứa `transform`/`path` constraint (không tương thích Spine 3.4) → **KHÔNG import 2 thư mục Spine `53, 54`**; trong runtime map fallback hiển thị `Boom1` (nhưng vẫn giữ đúng icon PNG `ico_bomb_53.png` / `ico_bomb_54.png` và chỉ số từ `bomb.txt`!).
   - Toàn bộ **117/117 `hero`**, **16/16 `pet`**, **67/69 `bomb`**, **18/18 `danhhieu`**, và **5/5 `ufo`** đều có **`transform = False, path = False`**, nhập sạch 100% với 0 lỗi!

---

## 2. Đầy Đủ 7 Tab Trang Bị — Mapping Data, Icon & Spine Thật

### Tab 1 — `Nhân vật` (`character.txt` — 7 Hero gốc)
| ID | Tên Hero | `avatarId` mặc định | HP | ATK | Giá | Kỹ năng (`skill_hero{id}_1.png`) | Spine (`Assets/BoomBaAssets/Spine/hero/{avatarId}/`) |
|---:|---|---:|---:|---:|---:|---|---|
| 1 | **Sún Ngơ** | `1` | 65 | 55 | 300 | Hồi máu | `Player1` (`Idle_Down`, `Run_Down`, ...) |
| 2 | **Trẩu Tre** | `11` | 45 | 75 | 1200 | Lá chắn | `Player11` |
| 3 | **Mốc Xoăn** | `21` | 60 | 60 | 300 | Cuồng bạo | `Player21` |
| 4 | **Phệ Dô** | `31` | 80 | 40 | 1200 | Bẫy gấu | `Player31` |
| 5 | **Tí Lùn** | `41` | 55 | 65 | 1200 | Bật nhảy | `Player41` |
| 6 | **Tiên cá** | `51` | 55 | 65 | 1200 | Thôi miên | `Player51` |
| 7 | **Sóc** | `84` | 65 | 55 | 1200 | Tốc hành | `Player84` |

### Tab 2 — `Bom` (`bomb.txt` — Đủ 67 Bom gốc)
- Copy đủ **67 PNG** từ `MetaBomb_Exported/.../Resources/pack/bomb/ico_bomb_*.png` → `Assets/BoomBaAssets/UI_Original/bomb_icons/` (hiện mới có 25/67).
- Import đủ **67 Spine Bom tương thích `3.4.02`** (`1..52, 55..63, 65..68, 1000, 1001` — lưu ý APK gốc không có ID `64` và bỏ `53, 54`) → `Assets/BoomBaAssets/Spine/bomb/{id}/` (anim `Idle` / `Idle_shop`).
- Nạp toàn bộ 67 Bom từ `bomb.txt` vào `EquipPanel` Tab 2 (nhóm Đã sở hữu lên trên `ItemEquipBarrier`, Chưa sở hữu bên dưới — bấm xem trước vẫn hiện Spine Bom thật trên bục `bgr_char`).

### Tab 3 — `Thú cưng` (`pet.txt` — Đủ 11 Pet + 5 Dạng Tiến Hóa + Đủ 33 Skill)
- Copy đủ **26 PNG** từ `MetaBomb_Exported/.../Resources/pack/pet/ico_pet_*.png` → `Assets/BoomBaAssets/UI_Original/pet_icons/` (gồm cả `ico_pet_300/400/600/1100.png` cho dạng tiến hóa!).
- Copy đủ **51 PNG kỹ năng** từ `MetaBomb_Exported/.../Resources/pack/skill/*.png` → `Assets/BoomBaAssets/UI_Original/pet_skills/` để **cả 11 Pet đều hiện đủ 3 icon kỹ năng `Lv1 / Lv15 / Lv30`**!
- Import đủ **16 Spine Pet (`1..11, 100, 300, 400, 600, 1100`)** → `Assets/BoomBaAssets/Spine/pet/{id}/`.
  - **Lưu ý cực kỳ quan trọng về Animation Pet tiến hóa/cưỡi (`100, 400, 1100` / `lstBike`):** trong file gốc `Pet100/400/1100.json`, clip `"Idle_Down"` ẩn toàn bộ slot (`attachment = null`) → **BẮT BUỘC phát `"Idle_Down_Pet"`** cho các Pet tiến hóa/cưỡi (`100, 400, 1100` hoặc mọi Pet có clip `"Idle_Down_Pet"`), còn các Pet thường (`Pet1`, ...) phát `"Idle_Down"`!
- Danh sách 11 Pet gốc kiểm chứng từ `pet.txt`:
  1. `Cánh cụt` (Rank 1, HP 45 / ATK 55 — Tinh mắt / Tăng Tốc / Hăng máu)
  2. `Rùa Ú Nu` (Rank 1, HP 55 / ATK 45 — Check Hàng / Tiếp Tế / Mai cứng)
  3. `Mái Mơ` (Rank 3, HP 50 / ATK 50, Tiến hóa `300` — Mưa trứng / Gáy to / Sung Mãn)
  4. `Gấu Tồ` (Rank 4, HP 45 / ATK 55, Tiến hóa `400` — Bomb hóa lá / Bứt Phá / Gấu điên)
  5. `Khỉ Khờ` (Rank 4, HP 60 / ATK 40 — Chuối như ý / Sung Sức / Kiên Cường)
  6. `Ngựa Bảnh` (Rank 2, HP 40 / ATK 60, Tiến hóa `600` — Đứng Hình / Thần Tốc / Cường Hóa)
  7. `Trâu Chọi` (Rank 3, HP 70 / ATK 30 — Trâu húc / Bomb trâu / Máu trâu)
  8. `Lân Lửa` (Rank 3, HP 30 / ATK 70 — Xả Linh Tinh / Tiếp Sức / Hung Bạo)
  9. `Tinh Linh` (Rank 2, HP 60 / ATK 40 — Tàng hình / Tốc Hành / Nộ Khí)
  10. `Heo Hớn` (Rank 5, HP 55 / ATK 45 — Rải bomb / Bomb béo / Da dày)
  11. `Rồng HP` (Rank 5, HP 60 / ATK 40, Tiến hóa `1100` — Thần tốc / Khai Sáng / Thần thú)

### Tab 4 — `Trang phục` (`set_avatar.txt` — Đủ 114 Trang phục theo `characterId`)
- Copy đủ **114 PNG `ico_chac_*.png`** (`UI_Original/hero_icons/`) và **114 PNG `ico_body_*.png`** (`UI_Original/avatar_body/`).
- Import đủ **117 Spine Hero/Costume (`1..114, 1000..1002`)** → `Assets/BoomBaAssets/Spine/hero/{id}/` (patch regex `"spine":"3.4.02"` & `"deform"`→`"ffd"`).
- Tab 4 lọc đúng danh sách trang phục có `characterId == selectedHeroId` từ `set_avatar.txt`; **LƯU Ý BẮT BUỘC: luôn dùng `set_avatar.id` (KHÔNG dùng `imageId` vì `imageId` bị gán cố định = `9` cho toàn bộ ID `59..114`!)** để tải icon `ico_chac_{id}`, `ico_body_{id}` và đổi ngay Spine Hero trên bục `bgr_char` VÀ trong `BattleScene` sang `Spine/hero/{id}/`!

### Tab 5 — `Phụ kiện` (`item_gadget.txt` — 24 Phụ kiện), Tab 6 — `Danh hiệu` (`Symbol.txt` — 18 Danh hiệu Spine) & Tab 7 — `Thú cưỡi` (`Ufo.txt` — 5 UFO)
- **Tab 5:** Dùng đủ 24 `gadget_icons/gadget_1..24.png` + `PopupGadgetAll` từ `UI_10`.
- **Tab 6:** Copy đủ 18 `ico_danh_hieu_1..18.png` + import **18 Spine động `danhhieu/1..18`** (`Assets/BoomBaAssets/Spine/danhhieu/{id}/`, anim `"animation"`, `pmaVertexColors = false`) — hiển thị **hiệu ứng Danh hiệu Spine động bay trên đầu Hero** ngay trên bục `bgr_char` thay vì chỉ chữ phẳng!
- **Tab 7:** Dùng đủ 5 `ufo_icons/ico_ufo_1..5.png` + 5 Spine `UFO1..5` từ `UI_11`.

---

## 3. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Chạy Editor Importer nhập đủ **117 Hero/Costume Spines, 16 Pet Spines (gồm dạng tiến hóa `300/400/600/1100`), 67 Bomb Spines (bỏ `53, 54`), 18 Danh hiệu Spines**, và đủ toàn bộ PNG icon (`hero_icons`, `avatar_body`, `bomb_icons`, `pet_icons`, `pet_skills`, `danh_hieu`, `ufo_icons`) với **0 lỗi Console**.
2. Kiểm thử Play Mode trong `PopupEquip`:
   - Tab 1: hiện đủ 7 Hero, chuyển Hero cập nhật ngay Spine & 3 thanh chỉ số 10 đoạn.
   - Tab 2: cuộn xem đủ 67 Bom (cả Owned & Unowned).
   - Tab 3: hiện đủ 11 Pet với 3 icon skill thật (`skill_pet*_1..3.png`) và xem thử dạng tiến hóa (`300/400/600/1100`, phát đúng `"Idle_Down_Pet"` để hiển thị đầy đủ, không bị tàng hình).
   - Tab 4: đổi sang trang phục bất kỳ trong `set_avatar.txt` thấy Hero trên bục `bgr_char` đổi ngoại hình Spine thật ngay lập tức.
   - Tab 6: trang bị Danh hiệu thấy **Spine động `danhhieu`** chạy trên đầu Hero trên bục `bgr_char`.
3. Chụp 3 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui12_equip_full_costume_and_title_spine.png` (Tab 4 đổi skin thật + Danh hiệu Spine động trên đầu Hero trên bục `bgr_char`).
   - `ui12_equip_all_67_bombs.png` (Tab 2 cuộn danh sách 67 Bom với icon thật & huy hiệu cấp).
   - `ui12_equip_all_11_pets_3skills.png` (Tab 3 hiện đủ 11 Pet với 3 icon skill thật `Lv1/Lv15/Lv30` & thanh Level/Star).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_12_report.md` và cập nhật `UI_12` → `DONE` trên `00_BOARD.md`.
