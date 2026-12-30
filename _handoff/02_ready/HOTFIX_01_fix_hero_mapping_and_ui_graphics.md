# HOTFIX_01 (ƯU TIÊN SỐ 1) — Sửa Toàn Bộ Mapping Nhân Vật Spine (`avatarId`) & Lỗi Đồ Hoạ UI (`LobbyScene` + `BattleHUD`)

> **Mức độ:** **CRITICAL — Làm ngay trước khi tiếp tục `P09`–`P14`!**
> **Bằng chứng kiểm tra trực tiếp trên ảnh chụp `Assets/Screenshots/`:**
> 1. **Sai hoàn toàn model nhân vật:** `HeroPetCatalogBuilder.cs` đang gán `hero/1..7` (`Player1..7`), nhưng thực tế **`Player2..7` đều là skin của Sún Ngơ** (Alice, yêu tinh Giáng Sinh, cô gái da đỏ...), KHÔNG phải Trẩu Tre, Mốc Xoăn, Phệ Dô, Tí Lùn, Tiên cá, Sóc!
> 2. **Vỡ / méo đồ hoạ UI:** `TopInfoBar` kéo giãn chữ `"Thông Tin"`, ô slot `EquipPanel` dùng ảnh sọc vàng + chữ đen chìm nền tối, `EquipPanel`/`UpgradePanel` che mất nhân vật preview bên trái, 2 khung avatar góc trên `BattleHUD` bị trắng trơn, chữ nút skill bị cứng `"Z - Bật nhảy"`.

---

## 1. Sửa BUG #1 — Ánh xạ ĐÚNG Spine Nhân Vật theo `avatarId` trong `character.txt`

| Hero ID | Tên | `avatarId` THẬT | Nguồn Spine ĐÚNG (`MetaBomb_Exported/.../pack/spine/hero/`) | Trạng thái JSON |
|---|---|---|---|---|
| `1` | **Sún Ngơ** | `1` | `1/Player1.{json,atlas.atlas,png}` | `3.4.02` (sẵn dùng) |
| `2` | **Trẩu Tre** | **`11`** | `11/Player11.{json,atlas.atlas,png}` | `3.4.02` (sẵn dùng) |
| `3` | **Mốc Xoăn** | **`21`** | `21/Player21.{json,atlas.atlas,png}` | `3.4.02` (sẵn dùng) |
| `4` | **Phệ Dô** | **`31`** | `31/Player31.{json,atlas.atlas,png}` | `3.4.02` (sẵn dùng) |
| `5` | **Tí Lùn** | **`41`** | `41/Player41.{json,atlas.atlas,png}` | `3.4.02` (sẵn dùng) |
| `6` | **Tiên cá** | **`51`** | `51/Player51.{json,atlas.atlas,png}` | Header `3.5.51` nhưng **schema giống hệt `3.4.02`** (chỉ đổi `"spine":"3.4.02"` trong file JSON khi copy) |
| `7` | **Sóc** | **`84`** | `84/Player84.{json,atlas.atlas,png}` | Header `3.6.45` có khóa `"deform"` (đổi `"spine":"3.4.02"` và `"deform"` → `"ffd"` khi copy; nếu lỗi parse runtime thì log rõ và fallback tạm về `Player41`) |

### Đường dẫn nguồn đầy đủ (KHÔNG copy `.meta`/`.asset`/`.mat`, đổi `.atlas.atlas` → `.atlas.txt`)
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/11/Player11.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/21/Player21.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/31/Player31.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/41/Player41.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/51/Player51.{json,atlas.atlas,png}`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/hero/84/Player84.{json,atlas.atlas,png}`

Copy vào `Assets/BoomBaAssets/Spine/hero/{11,21,31,41,51,84}/`, sinh lại Material URP 2D (`Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`), `AtlasAsset`, `SkeletonDataAsset`, rồi cập nhật lại:
- `Assets/_Project/Data/Heroes/Hero_1.asset` → `Player1_SkeletonData`
- `Assets/_Project/Data/Heroes/Hero_2.asset` → **`Player11_SkeletonData`**
- `Assets/_Project/Data/Heroes/Hero_3.asset` → **`Player21_SkeletonData`**
- `Assets/_Project/Data/Heroes/Hero_4.asset` → **`Player31_SkeletonData`**
- `Assets/_Project/Data/Heroes/Hero_5.asset` → **`Player41_SkeletonData`**
- `Assets/_Project/Data/Heroes/Hero_6.asset` → **`Player51_SkeletonData`**
- `Assets/_Project/Data/Heroes/Hero_7.asset` → **`Player84_SkeletonData`**

---

## 2. Sửa BUG #2 — Đồ Hoạ & Bố Cục UI Bị Méo / Che Nhân Vật / Khung Trắng

### A. `LobbyScene.unity` (`P06UiFlowBuilder.cs` & `P07RosterUpgradeBuilder.cs` / scene trực tiếp)
1. **9-Slice `Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png` (`72×72`):**
   - Trong `TextureImporter`, đặt `spriteBorder = new Vector4(16, 16, 16, 16)` (9-slice sạch) → `SaveAndReimport()`.
2. **Thay `TopInfoBar` (bỏ ảnh chữ `"Thông Tin"` bị kéo giãn):**
   - Đổi sprite `TopInfoBar` thành `bgr_item_lable.png` (`Image.Type.Sliced`, màu `#102438E8`, kích thước `1240×86`), chữ vàng/trắng rõ nét.
3. **Chỉnh lại bố cục Preview không bao giờ bị Popup che:**
   - Đặt nhân vật + Pet + Bom preview sang **bên trái** (`Hero: x = -4.0, y = -1.5, scale = 2.3`, `Pet: x = -5.5, y = -1.5, scale = 1.6`, `Bomb: x = -2.7, y = -1.45, scale = 1.85`) đứng trên bệ `equipscene/bgr_char.png` đúng tỷ lệ dọc (`320×472`, không kéo ngang).
   - Toàn bộ các panel bên phải (`EquipPanel`, `MapSelectPanel`, `UpgradePanel`, `DailyRewardPanel`, `CampaignPanel`) đặt tại **`anchoredPosition = (240, -30)`, `sizeDelta = (740, 520)`**, dùng nền **`bgr_item_lable.png` (`Image.Type.Sliced`, `#14263AEF`)** thay vì `bgr_char.png`.
4. **Sửa ô slot trong `EquipPanel`:**
   - Thay sprite `equipscene/Rounded.png` (ảnh sọc vàng bị méo!) bằng **`bgr_item_lable.png` (`Image.Type.Sliced`, `#1E354DF0`)**.
   - Bật `preserveAspect = true` trên mọi `itemIcons[i]`.
   - Đổi màu chữ `itemLabels[i]` từ `Color.black` → **`Color.white` (in đậm, có Outline đen)** để nổi bật rõ ràng trên nền tối.

### B. `BattleHUD` trong `BattleScene.unity`
1. **Lấp 2 ô avatar trắng trơn góc trên trái & phải:**
   - Gắn `playerPortraitImage` (trái) và `botPortraitImage` (phải) đúng vào `characterData.portraitSprite` (`ico_chac_{1,11,21,31,41,51,84}.png`, `preserveAspect = true`).
   - Tự động cập nhật lại `playerPortraitImage.sprite` khi đổi Hero (hoặc bấm `F1..F6`).
2. **Sửa chữ nút Skill góc dưới phải:**
   - Đổi text cứng `"Z - Bật nhảy"` thành động theo nhân vật: `$"Z - {hero.skillName}"` (ví dụ `Z - Hồi máu`, `Z - Lá chắn`, `Z - Cuồng bạo`, ...).

---

## 3. Kiểm chứng BẮT BUỘC (Chụp ảnh xác nhận trực tiếp)
- [ ] `Unity Console = 0 errors`.
- [ ] Chụp **`Assets/Screenshots/hotfix01_lobby_fixed.png`**: mở `LobbyScene` + `EquipPanel` → xác nhận `TopInfoBar` KHÔNG còn chữ `"Thông Tin"` kéo giãn, Hero/Pet/Bomb preview nằm rõ bên trái KHÔNG bị panel che, 7 ô Hero hiển thị đúng **chân dung + tên trắng rõ nét + model Spine khớp 100%** (Trẩu Tre đúng Trẩu Tre, Mốc Xoăn đúng Mốc Xoăn, Tí Lùn đúng Tí Lùn!).
- [ ] Chụp **`Assets/Screenshots/hotfix01_battle_fixed.png`**: vào `BattleScene` → xác nhận 2 khung avatar góc trên KHÔNG còn trắng trơn, nhân vật trong trận khớp 100% chân dung & tên, nhãn nút skill khớp `Z - <tên skill>`.
- [ ] Cập nhật báo cáo ngắn gọn vào `_handoff/03_done/HOTFIX_01_report.md` và đánh dấu `HOTFIX_01 = DONE` trong `_handoff/00_BOARD.md`.
