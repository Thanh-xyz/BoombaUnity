# UI_09 (TRANG BỊ — PHẦN 2: CHUẨN HÓA 6 THẺ ITEM TRONG `PopupEquip`) — Dựng `ItemHero`, `ItemBoom`, `ItemPet`, `ItemAvatar`, `ItemSymbol` & `ItemEquipBarrier` Chuẩn YAML & Logic C# Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` + `ExportedUnityProject`):**
> - Prefab YAML: `Resources/prefabs/equipscene/{ItemHero,ItemBoom,ItemPet,ItemAvatar,ItemSymbol,ItemEquipBarrier}.prefab`
> - Logic C# gốc: `ItemHeroEquipControl.cs`, `ItemPetEquipController.cs`, `ItemSymbolController.cs`, `BombConstant.cs`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng Có Sẵn + 3 Nhóm PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Khung Sở hữu vs Chưa sở hữu: `common/background/{bgr_content_6,bgr_content_6_hide,bgr_round_4,bgr_round_6}.png`, `equipscene/{Rounded,Rounded_hide,bgr_label,lable_hide,bgr_item_lable,bgr_item_lable_hide,label_symbol}.png`.
  - Icon, Thanh & Huy hiệu: `common/icon/{icon_hp,icon_hp_hide,icon_atk,icon_atk_hide,icon_star,gem}.png`, `common/other/{bgr_lvl_1,bgr_lvl_2,Shape,Ellipse}.png`, `common/progress/{progress_bar4,progress_bar5}.png`, `common/border/round_border1..5.png`, `common/focus/{focus_item_0,focus_item_2,focus_item_2_Eng}.png`, `effect/mask_round.png`.
  - Nút & Khóa: `equipscene/{btn_join,btn_upgrade,btn_info,icon_info_hide,info_symbol,rank_pet_1..5,bnt_db,bnt_db1,btn_cb,btn_cb1}.png`, `roomscene/Lock.png`, `bomb_icons/ico_bomb_*.png` (và `BoomBaAssets/P04_Icons/{ico_chac_1,ico_chac_11,ico_chac_21,ico_chac_31,ico_chac_41,ico_chac_51,ico_chac_84,ico_pet_1..6,skill_pet1_1}.png`).
- **Copy thêm 3 nhóm PNG sạch từ `MetaBomb_Exported` (chưa có trong `BoomBa`):**
  1. **18 Banner Danh Hiệu minh họa thật:** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/danh_hieu/ico_danh_hieu_*.png` → `Assets/BoomBaAssets/UI_Original/danh_hieu/`
  2. **Chân dung Hero bổ sung (`ico_chac_5.png` và các Hero/Skin đang mở):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/hero/ico_chac_*.png` → `Assets/BoomBaAssets/UI_Original/hero_icons/`
  3. **Đủ 3 icon Kỹ năng mỗi Pet (`skill_pet*_1..3.png`):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/skill/skill_pet*.png` → `Assets/BoomBaAssets/UI_Original/pet_skills/`

---

## 2. Bảng Tọa Độ YAML & Logic Đổi Trạng Thái Sở Hữu / Chưa Sở Hữu Cho 6 Thẻ Item

### A. `ItemHero` (`340×250`, Tab 1 — Nhân vật)
- **Đổi sprite Owned (`level > 0`) vs Unowned (`level <= 0`, từ `ItemHeroEquipControl.SetUI()`):**
  - Owned: nền ngoài `bgr_content_6.png`, nền trong `bgr_round_4.png`, ô chân dung `equipscene/Rounded.png`, thanh chỉ số `equipscene/bgr_label.png`, icon `icon_hp.png` / `icon_atk.png`.
  - Unowned: `bgr_content_6_hide.png`, `bgr_round_6.png`, `equipscene/Rounded_hide.png`, `equipscene/lable_hide.png`, `icon_hp_hide.png` / `icon_atk_hide.png`, chữ HP/ATK = `"?"`.
- `IconHero`: `anchor=(0.5, 1)`, `pos=(-97, -13)`, `size=(105, 158)` + `NameHero` (`anchor=(0.5, 0)`, `pos=(0, -43)`, `16pt`, `#473C3C`).
- `Infobase` (`pos=(67, 0)`, `size=(198, 210)`):
  - **Khi đã sở hữu (`LevelPanel`):** hộp `bgr_label.png` (`169.8×29`), huy hiệu cấp `bgr_lvl_2.png` (`47×46`, `pos=(-90, 65)`, chữ trắng `18pt`), thanh EXP `144×12` (`progress_bar4/5.png`, công thức `BombConstant.ExpHeroUpLevel(lvl) = Mathf.Round(120f * Mathf.Pow(1.23f, lvl))`, chữ `13pt`).
  - **Khi chưa sở hữu (`CostPanel`):** nút mua `PriceBtn` (`156×42`, `equipscene/btn_join.png` `Sliced`, icon `gem.png` `30×31`, giá trắng `18pt`).
  - `Hp` (`pos=(0, -7)`, `153×29`, icon `40×39`), `Atk` (`pos=(0, -40)`, `153×29`, icon `40×39`).
  - `Skill` (`pos=(-10, -93)`, `50×50`) + `name_skill_txt` (`15pt`, `#584C4C`) + `Button_Info` (`pos=(146, 0)`, `35×35`, `btn_info.png` / `icon_info_hide.png` — bấm mở `ToolTipInfoSkill`).
- `UsedTick`: `pos=(95, 82)`, `size=(147, 74)`, `common/focus/focus_item_2.png`.

### B. `ItemBoom` (`340×130`, Tab 2 — Bom)
- Khung: `bgr_content_6.png` (`Sliced`) → `BgrContent` (`-6, -6`, `bgr_round_4.png` `Sliced`).
- `IconBoom`: `anchor=(0.5, 1)`, `pos=(-110, -15)`, `size=(100, 100)` (`mask_round.png` + `ico_bomb_*.png` + `round_border1..5.png` + huy hiệu cấp `IconLvl` `47×46`, `anchor=(1,0)`, `pos=(-4, 14)`, `bgr_lvl_1.png`, số `20pt`).
- `Infobase` (`pos=(66, 0)`, `size=(180, 118)`):
  - `name_txt`: `pos=(-1.2, 24.8)`, `18pt`, `#403E3C`; `type` (Hệ ngũ hành): `pos=(-1.2, 3.2)`, `16pt`; đường kẻ `line`: `pos=(-20, -11.3)`, `size=(193, 2)`, `common/other/Shape.png`.
  - `Atk`: `pos=(-3.2, -33)`, `size=(160, 30)`, `equipscene/bgr_label.png`, `icon_atk.png` (`40×39`), số trắng `18pt`, nút `info` (`35×35`, `info_symbol.png`).
- `UsedTick`: `anchor=(0, 1)`, `pos=(295.5, -26)`, `size=(86, 43)`, `focus_item_2.png`; viền chọn `Focus`: `focus_item_0.png` (`Sliced`).

### C. `ItemPet` (`630×255`, Tab 3 — Thú cưng, Có Chuyển Đổi `Cơ bản` / `Đặc biệt`)
- Khung: `bgr_content_6.png` → `bgr_round_4.png` (Unowned đổi sang `bgr_content_6_hide.png` / `bgr_round_6.png` / `lable_hide.png` / `icon_hp_hide.png` / `icon_atk_hide.png` đúng `ItemPetEquipController.SetUI()`).
- Nhãn tên `Boder`: `pos=(93.2, 232.4)`, `size=(181, 38)`, `equipscene/rank_pet_1..5.png`, `NamePet` (`17pt` trắng).
- `IconPet`: `anchor=(0.5, 1)`, `pos=(-231, -59)`, `size=(150, 150)`.
- **Chế độ 1 — `Infobase` (`pos=(66, -16)`, `size=(428, 210)`):**
  - Thanh `Level` (`pos=(11, 70)`, `343×30`, `bgr_label.png`): `bgr_lvl_2.png` (`47×46`, `#312F2F` `18pt`) + `ExpBgr` (`230×16`, `progress_bar4/5.png`, công thức `500 * 1.4^(nextLvl-1)`) + `Button_Upgrade` (`pos=(327, 3)`, `49×50`, `btn_upgrade.png` → mở `PopupPetFood`).
  - Thanh `Star` (`pos=(11, 22)`, `343×30`, `bgr_label.png`): `icon_star.png` (`47×46`, `#6F3620` `18pt`) + `FragBgr` (`230×16`, công thức `(currStar + 1) * 50`) + `Button_Upgrade` (`pos=(327, -4)`, `49×50`, `btn_upgrade.png` → mở `ToolTipUpgradePet`).
  - Khi chưa sở hữu hiện `Frage` (`"Mảnh ghép:"`, `#353434` `18pt`) + `Button_Join` (`110×45`, `btn_join.png`, `"Hợp thành"` `14pt`).
  - `Hp` (`pos=(14, -62)`, `160×30`) & `Atk` (`pos=(227, -62)`, `160×30`).
- **Chế độ 2 — `Infospecial` (`428×210`, bật/tắt bằng cặp nút `Cơ bản` `btn_cb/btn_cb1.png` & `Đặc biệt` `bnt_db/bnt_db1.png`):**
  - 3 ô kỹ năng tròn `91×91` (`y = -26.9`, `x = 36, 182, 322`), viền `common/other/Ellipse.png` (`95×94`), icon `skill_pet{id}_{1..3}.png`, tên trên đỉnh (`18pt`, `#2B2B2B`); ô 2 & 3 có ổ khóa `roomscene/Lock.png` + chữ đỏ `#A72525` `"Cấp độ 15"` / `"Cấp độ 30"` khi Pet chưa đủ cấp. Bấm vào từng ô mở `ToolTipInfoSkill`.
- `UsedTick`: `pos=(243, 87)`, `size=(147, 74)`, `focus_item_2.png`.

### D. `ItemAvatar` (`340×210`, Tab 4 — Trang phục), `ItemSymbol` (`312×184`, Tab 6 — Danh hiệu) & `ItemEquipBarrier` (`685×110`)
- **`ItemAvatar` (`340×210`):** `bgr_content_6` → `bgr_round_4`, nhãn `rank_pet_1.png` (`181×38`, `pos=(-75.4, -3.8)`), `IconAvatar` (`105×158`, `pos=(-110, -40)`), thanh `Level` (`180×30`, `bgr_lvl_2` `41×40` + `ExpBgr` `129×12`, công thức `(currLvl + 1) * 50`) + nút `Button_Upgrade` (`40×41`, `btn_upgrade.png` → mở `PopupUpgradeAvatar`), `Hp`/`Atk` (`140×26`), `UsedTick` (`117.6×59.2`, `pos=(112, 74)`).
- **`ItemSymbol` (`312×184`):**
  - Owned: `bgr_item_lable.png` + `label_symbol.png` (`123×29`) + `icon_hp/icon_atk.png` (`47×46`). Unowned: `bgr_item_lable_hide.png` + `lable_hide.png` + `icon_hp_hide/icon_atk_hide.png` + `"?"`.
  - **Banner minh họa thật `IconSymbol`:** `anchor=(0.5, 1)`, `pos=(0, -18)`, `size=(262, 92)`, dùng ảnh **`danh_hieu/ico_danh_hieu_{id}.png`**!
  - `Hp` (`pos=(-83.7, -71)`), `Atk` (`pos=(62.9, -71)`), `Button_Info` (`pos=(63.1, -32)`, `40×41`, `info_symbol.png`), `UsedTick` (`pos=(97.2, 62.2)`, `117.6×59.2`).
- **`ItemEquipBarrier` (`685×110`):** dải phân cách chữ đậm `25pt` `#000000` tách nhóm **Đã sở hữu** (trên) và **Chưa sở hữu** (dưới) trong mỗi Tab.

---

## 3. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nâng cấp `EquipPanelController` (từ `UI_02`) áp dụng đúng 6 cấu trúc thẻ YAML trên + chuyển đổi Owned/Unowned + cặp nút `Cơ bản / Đặc biệt` cho Tab Thú cưng + hiển thị đủ banner minh họa thật `ico_danh_hieu_*.png` cho Tab Danh hiệu.
2. `Unity Console = 0 errors`.
3. Chụp 2 ảnh xác minh Play Mode lưu tại `Assets/Screenshots/`:
   - `ui09_equip_pet_base_vs_special.png` (Tab Thú cưng hiện đủ thanh Level/Star `progress_bar4/5` + nút `btn_upgrade.png` + trạng thái Unowned xám).
   - `ui09_equip_symbol_real_banners.png` (Tab Danh hiệu hiện rõ banner thật `ico_danh_hieu_*.png` trên nền `bgr_item_lable.png` + `label_symbol.png` + `ItemEquipBarrier`).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_09_report.md` và cập nhật `UI_09` → `DONE` trên `00_BOARD.md`.
