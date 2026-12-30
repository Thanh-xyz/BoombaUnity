# P06 — Luồng hoàn chỉnh `Login → Chọn Nhân Vật → Sảnh → Trang bị (Hero/Bom/Pet) → Chọn Map → Vào trận`

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P06_full_ui_flow_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
Kết nối các gói `P01`–`P05` thành vòng lặp game **hoàn chỉnh chơi được từ đầu đến cuối** bằng UI gốc của APK (chạy offline 100%, lưu `PlayerPrefs`):
1. **`LoginScene.unity`:** Màn đăng nhập / **"Chơi ngay"**, nếu lần đầu chưa có tên nhân vật thì mở **`PopupSelectCharacter`** chọn **`Sún Ngơ` (`id=1`)** hoặc **`Mốc Xoăn` (`id=3`)** và đặt tên (chặn tên rỗng theo `PopupSelectCharacter.cs:64-81`).
2. **`LobbyScene.unity` (Sảnh chính theo `GameSelectScene.cs`):**
   - Hiển thị thông tin người chơi (`tên`, `Lv`, `EXP`, `HP/ATK/Bom/Lửa/Tốc`), **preview Spine `3.4.02` trực tiếp** của Hero + Pet đang chọn.
   - **Popup Trang bị (`EquipPanelController`):** 3 Tab chuẩn gốc (`Nhân vật 1..6`, `Bom 1..8`, `Thú cưng 1..6`) với icon gốc, hệ ngũ hành, chỉ số ATK/HP và 3 ô skill Pet (`Lv1/15/30`). Chọn là cập nhật ngay preview & lưu `PlayerPrefs`.
   - **Panel Chọn Map (`MapSelectPanelController`):** 6 map đại diện đủ 6 theme (`Grass`, `Ice`, `Desert`, `Candy`, `Volcano`, `Boat`), hiển thị kỷ lục `0–3` sao (`star_0.png`/`star_1.png`), toggle chế độ **`PvP Bot`** / **`PvE Quái`**, nút **"VÀO TRẬN"**.
3. **`BattleScene.unity`:** Đọc `GameSessionConfig` khi khởi động trận (áp dụng Hero, Bom, Pet, Map, Mode), lưu kỷ lục sao khi kết thúc trận, thêm nút **"Về Sảnh"** trên `EndGamePanel` và `PausePanel`.

---

## 2. Đường dẫn Asset đã kiểm chứng (Không copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)

### A. Tái sử dụng trực tiếp `UI_Original/` đã có sẵn trong `BoomBa` (`/home/thanh/Documents/1.Projects/BoomBa/Assets/BoomBaAssets/UI_Original/`)
- **Nền & Login:** `scene/background.png`, `loginscene/{logo,btn_1,btn_2,round_rect,popup}.png`
- **Chọn nhân vật lần đầu:** `selectcharacter/{boy,girl,active1,active2,bgr-select-char,title}.png`
- **Sảnh chính:** `homescene/{title_info_player,label,circle,Bgr_searching}.png`
- **Popup Trang bị:** `equipscene/{bgr_char,bgr_label,Rounded,btn_join,rank_pet_1,rank_pet_2,rank_pet_3,rank_pet_4,rank_pet_5}.png`
- **Chọn Map & Sao:** `roomscene/{star_0,star_1,complete_map,complete_map_3star,name_map,ready}.png`
- **Nút & Icon dùng chung:** `common/button/{btn_back,btn_close_1,btn_type1_1,btn_type1_2}.png`, `common/icon/{bom,icon_atk,icon_hp,speed,icon_star}.png`
- **Nhạc nền & SFX (`Assets/BoomBaAssets/Sounds/`):** `background_0.ogg`, `button_click.ogg`.

### B. Copy sạch bổ sung từ `MetaBomb_Exported` (chỉ PNG / Spine `3.4.02`, đổi `.atlas.atlas` → `.atlas.txt`)
- **Icon Bom `1..8`** → `Assets/BoomBaAssets/UI_Original/bomb_icons/`:
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/bomb/ico_bomb_{1..8}.png`
- **Spine Bom `3..8` (`3.4.02`, giữ `1, 2` đã có)** → `Assets/BoomBaAssets/Spine/bomb/{3..8}/`:
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/3/Boom3.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/4/Boom4.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/5/Boom5.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/6/Boom6.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/7/Boom7.{json,atlas.atlas,png}`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/8/Boom8.{json,atlas.atlas,png}`

> [!CAUTION]
> **Ràng buộc Spine `3.4.02`:** Không copy `pack/spine/hero/51+`, `pack/spine/bomb/53+`, hoặc `pack/spine/pet/{100,300,400,600,1100}` vì là Spine `3.5–3.6`, sẽ gây lỗi runtime.

---

## 3. Dữ liệu & Trạng thái Lưu trữ (`GameSessionConfig` / `PlayerPrefs`)
| Khóa | Kiểu | Mặc định | Ghi chú |
|---|---|---|---|
| `PlayerName` | `string` | `""` | Rỗng → mở `PopupSelectCharacter` ở `LoginScene` |
| `SelectedHeroId` | `int` | `5` (`Tí Lùn`) | `1..6` (đọc từ `character.txt`) |
| `SelectedBombId` | `int` | `1` (`Bomb`) | `1..8` (đọc từ `bomb.txt`) |
| `SelectedPetId` | `int` | `1` (`Cánh cụt`) | `1..6` (đọc từ `pet.txt`) |
| `SelectedMapId` | `int` | `1` (`Grass`) | `1` (Grass), `1011` (Ice), `1021` (Desert), `1031` (Candy), `1041` (Volcano), `1051` (Boat) |
| `SelectedMode` | `int` | `0` (`PvP Bot`) | `0 = PvP Bot`, `1 = PvE Quái` (`P05`) |
| `MapStars_<id>` | `int` | `0` | Lưu kỷ lục cao nhất `0..3` sao theo từng `mapId` |

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. **Cầu nối dữ liệu (`Assets/_Project/Scripts/Core/GameSessionConfig.cs`):**
   - Lưu/tải `PlayerPrefs`, cung cấp `SetMapBestStars(int mapId, int stars)`, `GetMapBestStars(int mapId)`.
   - Hằng số tên scene: `LoginScene`, `LobbyScene`, `BattleScene`.
2. **UI Controllers (`Assets/_Project/Scripts/UI/`):**
   - `LoginSceneController.cs`: nút **"Chơi ngay"**, nếu `PlayerName` rỗng thì mở `PopupSelectCharacter` (`boy.png`/`girl.png`, chặn tên rỗng theo `PopupSelectCharacter.cs:64-81`), phát `background_0.ogg`, load `LobbyScene`.
   - `LobbySceneController.cs`: hiển thị info user + tổng chỉ số từ `GameDatabaseLoader`, **preview Spine `3.4.02`** Hero + Pet đang chọn (`pmaVertexColors = false`), mở `EquipPanel` / `MapSelectPanel`, nút **"VÀO TRẬN"**.
   - `EquipPanelController.cs`: 3 Tab (`Nhân vật 1..6`, `Bom 1..8` kèm hệ ngũ hành & ATK, `Thú cưng 1..6` kèm `rank_pet_*` & 3 ô skill), click chọn là cập nhật ngay preview + lưu `GameSessionConfig`.
   - `MapSelectPanelController.cs`: 6 nút map (`1, 1011, 1021, 1031, 1041, 1051`) kèm sao `star_0.png`/`star_1.png`, toggle `PvP Bot` / `PvE Quái`, nút **"VÀO TRẬN"** load `BattleScene`.
3. **Tích hợp `BattleScene`:**
   - Đọc `GameSessionConfig` khi khởi động `BattleScene` (áp dụng Hero, Bom, Pet, Map, Mode; không phá vỡ phím debug `F1..F6`, `Shift+1..6`, `M` nếu test trực tiếp `BattleScene`).
   - Khi `GameManager` kết thúc trận: lưu kỷ lục sao bằng `GameSessionConfig.SetMapBestStars(mapId, stars)`.
   - Thêm nút **"Về Sảnh"** trên `EndGamePanel` và `PausePanel` (`Time.timeScale = 1f; SceneManager.LoadScene("LobbyScene");`).
4. **Editor Tool (`Assets/_Project/Editor/P06UiFlowBuilder.cs`):**
   - Menu **`BoomBa/P06/Build Login & Lobby Scenes`**: tạo tự động `Assets/_Project/Scenes/LoginScene.unity` và `Assets/_Project/Scenes/LobbyScene.unity`, gán `CanvasScaler (Scale With Screen Size, 1280x720, Match = 0.5)`, gắn toàn bộ sprite `UI_Original/`, và cập nhật `EditorBuildSettings` theo đúng thứ tự: **`0: LoginScene`**, **`1: LobbyScene`**, **`2: BattleScene`**.

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Mọi Canvas dùng `CanvasScaler` (`1280x720`, `Match = 0.5`) và có `EventSystem` tương thích Input System / Standalone Input Module đang bật trong project.
- Mọi `SkeletonAnimation` / `SkeletonGraphic` preview trong `LobbyScene` bắt buộc `pmaVertexColors = false` và shader URP 2D (không hồng shader).
- Không sửa hỏng các script `P01`–`P05` đã hoàn tất.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] Menu `BoomBa/P06/Build Login & Lobby Scenes` chạy sạch, `EditorBuildSettings` có đúng thứ tự `LoginScene → LobbyScene → BattleScene`.
- [ ] `Unity Console = 0 errors`.
- [ ] Test **End-to-End Flow:** `Play` từ `LoginScene` → bấm **"Chơi ngay"** → chọn nhân vật + nhập tên → vào `LobbyScene` → mở **Trang bị** đổi Hero/Bom/Pet (thấy preview Spine đổi ngay, không hồng shader) → chọn Map `1011 (Ice)` hoặc `1031 (Candy)` → bấm **"VÀO TRẬN"** → kiểm tra `BattleScene` tải đúng Hero, Bom, Pet, Map → bấm **"Về Sảnh"** quay lại `LobbyScene` mượt (không đóng băng `Time.timeScale`).
- [ ] Chụp 2 ảnh xác nhận: `Assets/Screenshots/p06_login_lobby.png` và `Assets/Screenshots/p06_equip_panel.png`.
- [ ] Ghi báo cáo ngắn gọn vào `_handoff/03_done/P06_report.md` và cập nhật `P06 = DONE` trong `_handoff/00_BOARD.md`.
