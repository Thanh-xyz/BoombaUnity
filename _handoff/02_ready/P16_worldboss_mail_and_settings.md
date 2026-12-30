# P16 — Boss Thế Giới, Hộp Thư (`Mail`) & Cài Đặt + Giftcode (`Setting`)

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P16_worldboss_mail_settings_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
1. **Boss Thế Giới (`WorldBossManager` + `WorldBossPanelController`):** trận đua tổng sát thương `60s` với `Boss01`/`boss_dark` (`3.4.02`, HP `50,000`), bảng xếp hạng Top 5 sát thương cục bộ, thưởng mốc sát thương (`500 / 1,500 / 3,000` dmg → `Gold/Gem`).
2. **Hộp Thư (`MailManager` + `MailPanelController`):** hòm thư offline (thư chào mừng, thư thưởng hạng, thư thưởng Boss Thế Giới), chấm đỏ `countUnReadMail`, cắt tiêu đề `> 11` → `8 + "..."`, đọc & nhận quà đính kèm (`GetGold.ogg`), sắp xếp bằng `List.Sort` mới nhất lên đầu.
3. **Popup Cài Đặt (`SettingsPopupController`):** dùng `UI_Original/setting/`, toggle **`"Music"`**, **`"SFX"`**, **`"JoyStick3"`** (D-Pad / Joystick), **`"DisplayName"`** (ẩn/hiện tên `OverheadUnitUI`), **Giftcode offline** (`BOOMBA2026` → `+50,000 Gold, +200 Gem`, 1 lần/code), và **Đăng xuất** về `LoginScene`.

---

## 2. Đường dẫn Asset đã kiểm chứng (Tái sử dụng `UI_Original/` sẵn có trong `BoomBa`)
- `Assets/BoomBaAssets/UI_Original/mail/` (8 PNG)
- `Assets/BoomBaAssets/UI_Original/setting/` (24 PNG)
- `Assets/BoomBaAssets/UI_Original/arenascene/` (12 PNG)
- `Assets/BoomBaAssets/Sounds/`: `GetGold.ogg`, `button_click.ogg`.
- Boss Spine `3.4.02` sẵn có: `Assets/BoomBaAssets/Spine/monster/3/` (`Boss01`), `Assets/BoomBaAssets/Spine/monster/15/` (`boss_dark`).

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P16_worldboss_mail_settings_spec.md`.
- `PlayerPrefs` keys: `"Music"`, `"SFX"`, `"JoyStick3"` (`0..3`), `"DisplayName"` (`1`/`0`).
- Fix 2 bug gốc: tách riêng `WorldBossAttempts` (không đọc `actionGoldHunting`), sort thư bằng `List.Sort`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/Core/WorldBossManager.cs` & `Assets/_Project/Scripts/UI/WorldBossPanelController.cs`.
2. `Assets/_Project/Scripts/Core/MailManager.cs` & `Assets/_Project/Scripts/UI/MailPanelController.cs`.
3. `Assets/_Project/Scripts/UI/SettingsPopupController.cs`: gắn toggle `DisplayName` trực tiếp vào `OverheadUnitUI` + `VirtualJoystick` + `AudioManager` + Giftcode `BOOMBA2026` + Logout.
4. Thêm 3 nút **Boss TG**, **Hộp Thư** (có chấm đỏ), **Cài Đặt** trong `LobbyScene` (và nút Cài Đặt nhỏ trong `PausePanel`).
5. Editor Tool `Assets/_Project/Editor/P16WorldBossMailSettingsBuilder.cs` (`BoomBa/P16/Build WorldBoss, Mail & Settings UI`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Không sửa hỏng `HOTFIX_01`, `HOTFIX_02`, hoặc `P02`–`P15`.
- Mọi Boss Spine dùng `pmaVertexColors = false`, URP 2D shader.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test **Hộp thư:** mở thư chào mừng, nhận quà đính kèm cộng `Gold/Gem`, chấm đỏ tắt đúng.
- [ ] Test **Cài đặt:** nhập giftcode `BOOMBA2026` nhận `+50,000 Gold / +200 Gem` (nhập lần 2 báo đã dùng); tắt `DisplayName` ẩn tên trên đầu nhân vật trong `BattleScene`.
- [ ] Test **Boss Thế Giới:** vào đánh 1 lượt ghi nhận tổng sát thương & cập nhật Top 5 cục bộ.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p16_worldboss_mail_settings.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P16_report.md` và cập nhật `P16 = DONE` trong `_handoff/00_BOARD.md`.
