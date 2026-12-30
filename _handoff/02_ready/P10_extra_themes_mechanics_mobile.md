# P10 — 4 Theme Map Cuối (`Sea/Angcovat/Gold/Gold1`), Địa Hình Đặc Biệt, Đá/Ném Bom & Mobile Touch Joystick

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P10_extra_themes_mechanics_mobile_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
1. **Hoàn tất trọn bộ 10/10 theme map gốc:** bổ sung `Sea`, `Angcovat`, `Gold`, `Gold1` với màu nền Camera chuẩn `Util.cs:99-110`.
2. **Địa hình đặc biệt:** `Grass` (bụi cỏ che nhân vật), `Caltrops` (chông gai làm chậm + sát thương), `Pits` (hố bẫy kẹt chân ngắn).
3. **Đá / Ném Bom & `Superman`:** `Item_9_PushBomb` (đá trượt bom `speed = 12f`), `Item_5_Gloves` (ném bom parabol `height = 0.5f, 0.18f/ô`), `Item_13_Superman` (bất tử + tăng tốc 6s).
4. **Mobile Touch Joystick:** thêm `VirtualJoystick` + nút toggle Touch HUD trong `BattleScene` (hỗ trợ kéo chuột & cảm ứng song song bàn phím).

---

## 2. Đường dẫn Asset đã kiểm chứng (CHỈ copy PNG, KHÔNG copy `.meta`/`.asset`)
- **4 Theme Map mới** → `Assets/BoomBaAssets/MapThemes/{sea,angcovat,gold,gold1}/`:
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/sea/{map_boss_tg3,bgr,bgr_1,bgr_2}.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/angcovat/{tinh_thach_atlat,bgr,bgr_1,bgr_2}.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/gold1/{san_vang_atlat,bgr,bgr_1,bgr_2}.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/map/gold/{bgr,bgr_1,bgr_2}.png`
- **Map JSON mẫu (đã có trong `BoomBa/Assets/BoomBaAssets/Database/map/`):** `map_1061.json` (`Sea`), `map_2600.json` (`Angcovat`), `map_2700.json` (`Gold1`), `map_3000.json` (`Gold`).
- **SFX (đã có trong `BoomBa/Assets/BoomBaAssets/Sounds/`):** `caltrops.ogg`, `ThrowBomb.ogg`, `jumpBomb.ogg`, `dust.ogg`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P10_extra_themes_mechanics_mobile_spec.md`.
- Màu nền Camera: `Sea = #5BCAFEFF`, `Angcovat = #60755BFF`, `Gold = #334E59FF`, `Gold1 = #334E59FF`.
- Đá/trượt bom: `speed = 12f`, snap `<= 0.1f`. Ném/nhảy bom: `height = 0.5f, 0.18f`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. **Mở rộng 10 Theme Map:** cập nhật `MapThemeAtlasSlicer.cs` & `MapThemeCatalog.cs` cắt thêm 4 atlas (`sea`, `angcovat`, `gold1`, `gold` dùng chung atlas `san_vang_atlat.png`), thêm `map_1061`, `map_2600`, `map_2700`, `map_3000` vào `MapSelectPanelController.cs`.
2. **Địa hình đặc biệt (`GridManager.cs`, `PlayerController.cs`, `UnitStats.cs`):**
   - `Grass`: render trên nhân vật, chủ sở hữu thấy mờ (`alpha = 0.45`), địch không thấy trừ khi chung ô hoặc có Radar.
   - `Caltrops`: `-35%` tốc độ + gây `8` dmg/s + phát `caltrops.ogg`.
   - `Pits`: kẹt chân `0.8s` (cooldown `3s`/unit) + bụi `dust.ogg`.
3. **Đá / Ném Bom & `Superman` (`Bomb.cs`, `BombManager.cs`, `PlayerController.cs`, `UnitStats.cs`):**
   - `Item_9_PushBomb`: đi vào bom sẽ đá bom trượt `speed = 12f` theo hướng di chuyển tới khi đụng tường/bom khác/nhân vật.
   - `Item_5_Gloves`: bấm Space khi đang đứng trên bom của mình để ném bay 2–3 ô (`height = 0.5f, 0.18f/ô`, `ThrowBomb.ogg`).
   - `Item_13_Superman`: bật khiên bất tử + `+25%` tốc độ trong `6s` + tint vàng nhẹ.
4. **Mobile Touch Joystick (`Assets/_Project/Scripts/UI/VirtualJoystick.cs` & `BattleHUD.cs`):**
   - Joystick kéo thả (touch & mouse drag) gán vector hướng vào `PlayerController.ExternalMoveInput`.
   - Nút toggle **Touch HUD** trong góc `BattleHUD` / `PausePanel`.

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Không copy `.meta`/`.asset` từ `MetaBomb_Exported`.
- Không sửa hỏng `P02`–`P09`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test tải đủ 4 map mới (`map_1061 Sea`, `map_2600 Angcovat`, `map_2700 Gold1`, `map_3000 Gold`) — đúng màu nền Camera gốc, không hồng shader.
- [ ] Test địa hình `Grass` / `Caltrops` / `Pits` hoạt động đúng.
- [ ] Test **Đá bom (`PushBomb`)** trượt mượt `12f` & **Ném bom (`Gloves`)** parabol + `ThrowBomb.ogg`.
- [ ] Test **`VirtualJoystick`** kéo bằng chuột di chuyển mượt nhân vật trong Play Mode.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p10_themes_joystick.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P10_report.md` và cập nhật `P10 = DONE` trong `_handoff/00_BOARD.md`.
