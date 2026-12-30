# UI_13 (THÁM HIỂM — PHẦN 1: BẢN ĐỒ 7 ĐẢO 2 CHẾ ĐỘ THƯỜNG / SIÊU KHÓ, PHÒNG BOSS, XẾP HẠNG BOSS & ĐỦ 28 QUÁI/BOSS SPINE) — Dựng `RoomBossScene`, `RankBoss`, `ItemAvaMonster`, `ToolTopBoss` & Import `monster/16..28` Chuẩn YAML & C# Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` + `ExportedUnityProject`):**
> - Scene & Prefab YAML: `Scene/RoomBossScene.unity`, `Resources/prefabs/roomscene/{RankBoss,ItemRankBoss,ItemTypeMapRank,ItemAvaMonster}.prefab`, `Resources/prefabs/tooltip/ToolTopBoss.prefab`
> - Logic C# gốc: `MapBossController.cs`, `ItemMapBossController.cs` (7 Đảo × 2 Chế độ `MAP_NORMAL=1` / `MAP_SUPER=2` + 7 Boss Spine thật!)
> - Database gốc: `Resources/pack/database/element_monster.json` (Ngũ hành 28 Quái/Boss `id 1..28`)
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ copy PNG sạch & 3 file Spine sạch (`.json`, `.atlas.atlas` → `.atlas.txt`, `.png`).

---

## 1. Asset Đã Kiểm Chứng Có Sẵn + 2 Nhóm Asset Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Bản đồ & 2 Chế độ: `scene/background.png`, `roomscene/{bgr_xephang,map_boss,map_boss_super,bgr_boss_super,btn_normal,btn_super,complete_map,complete_map_3star,name_map,star,title,bgr_title,bgr_chat,boos_room,invite,ready,Items_btn}.png`.
  - Khung, Nút & Tooltip: `common/{bgr-popup,bgr_ava,chat_notify,notification}.png`, `common/background/bgr_content_1.png`, `common/button/{btn_back,btn_close_1}.png`, `common/tab/tab_0_off.png`, `common/other/bgr_lvl_3.png`, `common/icon/{gold,gem,energy,atomic}.png`, `common/tooltip/{tip1_content,tip1_arrow}.png`, `rank/rank_2.png`, `lobby_icons/{PlayerBGR,Add_Btn,chat}.png`.
- **Copy thêm 2 nhóm asset sạch từ `MetaBomb_Exported`:**
  1. **26 Ảnh chân dung Quái/Boss (`ava_monster_*.png` cho `ItemAvaMonster`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/avatarmonster/ava_monster_*.png` → `Assets/BoomBaAssets/UI_Original/avatar_monster/`
  2. **13 Quái/Boss Spine bổ sung (`monster/16..28` — đã kiểm chứng 13/13 có `tf=False, path=False`, hoàn thiện đủ 28/28 Quái/Boss!):**
     - Từ `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/monster/{16..28}/` copy **chỉ 3 file sạch mỗi thư mục** (`*.json`, `*.atlas.atlas` → **đổi tên thành `*.atlas.txt`**, `*.png`; tuyệt đối không copy `.meta`/`.asset`/`.mat`) → `Assets/BoomBaAssets/Spine/monster/{16..28}/`.
     - **Patch JSON tự động:** regex `"spine"\s*:\s*"[^"]+"` → `"spine": "3.4.02"` và đổi **`"deform"` → `"ffd"`** (bắt buộc cho `23`, `25`, `28`), tạo Material URP 2D `Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`.
     - Tên file đặc biệt đã kiểm chứng: `16..25` dùng `skeleton.json`, `26` dùng `Penguin1.json`, `27` dùng `Penguin2.json`, `28` dùng `Boss_earless.json`.

---

## 2. Bảng Tọa Độ YAML & Logic Gốc — Màn Hình Bản Đồ Thám Hiểm (`RoomBossScene.unity` + `ItemMapBossController.cs`)

### A. Thanh Trên, Thanh Đáy & 2 Chế Độ `Thường` (`Normal`) / `Siêu Khó` (`RISKY`)
- **Nền:** `scene/background.png` full stretch → dải nền giữa `bgr_map_boss` (`anchor=(0.5,1)`, `pos=(0, -68)`, `size=(1136, 464)`, `roomscene/bgr_xephang.png` ở chế độ Thường; đổi sang `roomscene/bgr_boss_super.png` khi bật Siêu Khó).
- **Thanh Tiêu Đề `Title`:** `anchor=(0,1)-(1,1)`, `pos=(55, -29)`, `size=(-104, 52)`, `roomscene/title.png`, gồm `RoomNumber` (`pos=(-334, -5)`, `24pt` trắng) và `ButtonBack` (`anchor=(0,0.5)`, `pos=(-110, -0.7)`, `140×50`, `common/button/btn_back.png`).
- **Top Bar (`pos=(224, -2)`):** 3 cụm `Stamina` (`energy.png`), `Gold` (`gold.png`), `Diamond` (`gem.png`) nền `PlayerBGR.png` (`156×39`) + `Add_Btn.png` (`48×48`).
- **Khu Cuộn 7 Đảo (`MapBossNormalSnap` / `MapBossSuperSnap`):** `Scroll_Map` (`pos=(0, -175)`, `height=400`), 7 thẻ `ItemMapBoss` (`0..6`), **mapping chính xác 7 Boss Spine thật (`ItemMapBossController.cs`):**
  - Đảo 0: `monster/3/Boss01` | Đảo 1: `monster/6/boss_beast` | Đảo 2: `monster/15/boss_dark` | Đảo 3: `monster/12/Boss04_jelly` | Đảo 4: `monster/9/03_golem` | **Đảo 5: `monster/25/skeleton`** | **Đảo 6: `monster/28/Boss_earless`** (tất cả chạy `"Idle_Down"`).
  - Chế độ Thường (`typeMap=1`) dùng ảnh đảo `map_boss.png` (`0..6`); Chế độ Siêu Khó (`typeMap=2`) dùng `map_boss_super.png` (`0..6`).
  - Huy hiệu tiến độ trên đảo (`UpdateAward`): `award=1` → `complete_map.png`; `award=2` → `complete_map_3star.png`; `award=0` → `roomscene/star.png` + tổng số sao (`x/30`).
- **2 Nút Chuyển Chế Độ (`TabButton` góc dưới trái `pos=(-106.4, 117.6)`):**
  - `Normal`: `103×107`, `roomscene/btn_normal.png`, chữ `"Thường"` (`18pt` trắng, `pos=(0, -42.4)`).
  - `RISKY`: `103×107`, `roomscene/btn_super.png`, chữ `"Siêu khó"` (`18pt` trắng, `pos=(0, -42.4)`).
- **Cụm Đáy Trái (`PanelSetting_1`, `pos=(-347, 9)`, `size=(425, 86.6)`, `roomscene/bgr_chat.png`):** nút `Button_Chat` (`96×87`, `lobby_icons/chat.png`) + 2 dòng chat cyan `#5FCBFE` `15pt` + nút **`Equip_btn`** (`pos=(433, 0)`, `size=(101, 80)`, `roomscene/Items_btn.png` — bấm mở `PopupChooseEquip` chọn 2 vật phẩm trận từ `UI_11`!).
- **2 Ô Đứng Tổ Đội (`PanelLeft_2`, `pos=(30, 81)`):** `Slot1` (`pos=(137, 0)`) & `Slot2` (`pos=(395, 0)`), mỗi ô `181.6×93.6` (`bgr_ava.png`), gồm cụm `TransCharacter` (`Pet`, `Hero`, `Boom`, `Symbol` Spine), `TitleName` (`153×43.2`, `bgr_title.png` + `rank_*.png` + `bgr_lvl_3.png` `#5F2800`), `Icon_Master` (`36×36`, `boos_room.png`), `Ready_bgr` (`92×45`, `ready.png`), và nút `ButtonInvite` (`53.6×53.6`, `invite.png`).

---

## 3. Bảng Tọa Độ YAML Gốc — `ItemAvaMonster`, `RankBoss` (`993.8×597`) & `ToolTopBoss`
- **`ItemAvaMonster` (`100×100`, gắn trong ô `Đối thủ` của `PopupGateBoss`):**
  - Ảnh chân dung `avatar_monster/ava_monster_{id}.png`.
  - Nhãn ngũ hành `Element` (`pos=(7.5, 17.2)`, nền đen `a=0.78`, chữ trắng `16pt`) đọc hệ từ `element_monster.json` (`1=Lửa, 2=Đất, 3=Sét, 4=Nước, 5=Cây`). Bấm vào mở `ToolTopBoss` / `PopupSysTable`.
- **`RankBoss` (`993.8×597`, Bảng Xếp Hạng Tốc Độ Hạ Boss):**
  - Khung: `common/bgr-popup.png` (`Sliced`) → `bgrContent` (`942×500`, `pos=(0, -27.1)`, `bgr_content_1.png`), nút `Close` (`75×75`, `btn_close_1.png`).
  - `TabGroup` (`pos=(65, 231.3)`): 2 tab `tab_0_off.png` (`"Tuần này"` / `"Tuần trước"`, `24pt` trắng).
  - `BossSearch` (`pos=(176, 254)`): `"Boss:"` (`24pt`, `#7A593D`) + dropdown `BoxSearch` (`261×49`) mở danh sách `ItemTypeMapRank` (`251×55`, `20pt` trắng) lọc theo từng đảo.
  - `GridView` (`pos=(0, 45)`, `size=(860, 289)`): Header 3 cột `#7A593D` `24pt`: `Chủ phòng` (`x=-194`), `Thời gian` (`x=113`), `Đội` (`x=313`); mỗi hàng `ItemRankBoss` (`830×75`, chữ trắng `25pt`); đáy hiện `BestScoreWeek` (`y=-400`) & `BestScore` (`y=-480`).
- **`ToolTopBoss` (`190×60`):** `common/tooltip/tip1_content.png` (`Sliced`) + mũi tên `tip1_arrow.png` (`20×10`) + chữ trắng `20pt`.

---

## 4. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Import đủ 13 Quái/Boss Spine `monster/16..28` (`3.4.02`, `deform→ffd` cho `23/25/28`) & 26 chân dung `ava_monster_*.png` (`0 errors` Console).
2. Nâng cấp màn Thám Hiểm (`IslandMap` từ `UI_05`) hỗ trợ chuyển đổi 2 chế độ **Thường (`map_boss.png`) / Siêu Khó (`map_boss_super.png` + `bgr_boss_super.png`)**, hiện đủ **7 Boss Spine thật trên 7 đảo** (gồm Đảo 5 `25/skeleton` & Đảo 6 `28/Boss_earless`), nút `Items_btn` mở `PopupChooseEquip`, nút `Xếp hạng Boss` mở `RankBoss`, và hiện `ItemAvaMonster` có nhãn ngũ hành trong `PopupGateBoss`.
3. Chụp 2 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui13_exploration_super_mode_7bosses.png` (bật chế độ **Siêu Khó** `btn_super` thấy nền `bgr_boss_super`, đảo `map_boss_super`, Boss Đảo 5/6 Spine thật + nút `Thường/Siêu khó` & `Items_btn`).
   - `ui13_rank_boss_and_monster_avatars.png` (mở `RankBoss` hoặc `PopupGateBoss` thấy `ItemAvaMonster` chân dung quái + nhãn ngũ hành & bảng `RankBoss`).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_13_report.md` và cập nhật `UI_13` → `DONE` trên `00_BOARD.md`.
