# P09 — Rương May Mắn (`LuckyBox`), Vòng Quay (`LuckySpin`) & Chế độ Đấu Đội 2v2

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P09_luckybox_spin_team2v2_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
1. **Rương May Mắn (`LuckyBoxPanelController`):** Rương Vàng (`10,000` / `90,000 Gold`) & Rương Kim Cương (`50` / `450 Gem`), nút mở x1/x10, đếm ngược miễn phí (`"Miễn phí"`), VFX `effect_open_gift` (`Start`) + `open_chest.ogg`.
2. **Vòng Quay May Mắn (`LuckySpinPanelController`):** 8 ô thưởng dùng đúng vật lý góc quay gốc (`m_Accel = 15f`, `m_SpeedMax = 8π`, giảm tốc 5 vòng `1800° + 14.4°`), giá `10 Gem`, khóa đóng popup khi đang quay, SFX `sm_spinning.ogg` / `sm_result.ogg`.
3. **Chế độ Đấu Đội 2v2 (`SelectedMode = 2`):** 4 nhân vật trên 4 spawn thật (`Team 0`: Player + Bot Đồng đội vs `Team 1`: 2 Bot Địch). Đồng đội tự giải cứu khi Player bị `BURNING`, Player chạm đồng đội để cứu (`cuuthuong.ogg`), kỹ năng **Hồi máu (`id=1`)** & **Lá chắn (`id=2`)** áp dụng cho cả đội (`teamId`).

---

## 2. Đường dẫn Asset đã kiểm chứng (Không copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`, đổi `.atlas.atlas` → `.atlas.txt`)
- **Spine VFX mới (`3.4.02`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/effect_open_gift/item_showing.{json,atlas.atlas,png}` (anim: `Start`)
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/spine/effect/focus/Focus_ring.{json,atlas.atlas,png}` (anim: `Focus`)
- **UI có sẵn (`Assets/BoomBaAssets/UI_Original/`):** `luckybox/`, `luckyspin/`.
- **SFX có sẵn (`Assets/BoomBaAssets/Sounds/`):** `open_chest.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `GetGold.ogg`, `cuuthuong.ogg`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P09_luckybox_spin_team2v2_spec.md`.
- Vòng quay: `m_FeeGem = 10`, `m_Accel = 15f`, `m_SpeedMax = Mathf.PI * 8f`, `extra = 1800f + (360f - targetAngle) + 14.4f`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/UI/LuckyBoxPanelController.cs`: Rương Vàng/Kim Cương x1/x10, lưu cooldown miễn phí qua `PlayerPrefs`, cộng thưởng vào `PlayerEconomy`, phát VFX `effect_open_gift` + `open_chest.ogg`.
2. `Assets/_Project/Scripts/UI/LuckySpinPanelController.cs`: vòng quay 8 ô chuẩn vật lý `PopupLuckySpin.cs`, trừ `10 Gem`, chặn đóng khi đang quay, phát `sm_spinning.ogg` / `sm_result.ogg`.
3. Nâng cấp **2v2 Team Mode**:
   - `UnitStats.cs`: thêm `public int teamId = 0;` (`0` = phe Player, `1` = phe địch).
   - `GameManager.cs`: khi `SelectedMode == 2`, spawn 1 Bot Đồng đội (`spawn[1]`, `teamId = 0`) + 2 Bot Địch (`spawn[2, 3]`, `teamId = 1`). Thắng khi toàn bộ `teamId == 1` chết; Thua khi toàn bộ `teamId == 0` chết.
   - `BotController.cs`: phân biệt bạn/địch theo `teamId`; Bot đồng đội ưu tiên chạy tới cứu Player đang `IsBurning` và tránh đặt bom lên đồng đội.
   - `HeroSkillController.cs`: **Hồi máu (`id=1`)** & **Lá chắn (`id=2`)** áp dụng cho toàn bộ đơn vị còn sống cùng `teamId`.
   - `PlayerController.cs`: chạm vào đồng đội đang `IsBurning` (`<= 0.85` unit) sẽ giải cứu (`cuuthuong.ogg`).
4. `MapSelectPanelController.cs` & `LobbyScene`: thêm nút **Rương**, **Vòng Quay** và lựa chọn chế độ **`2v2 Team`**.
5. Editor Tool `Assets/_Project/Editor/P09SocialMinigameBuilder.cs` (`BoomBa/P09/Build LuckyBox, Spin & 2v2`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Spine VFX `effect_open_gift` & `focus` bắt buộc `pmaVertexColors = false`, shader URP 2D (không hồng shader).
- Không sửa hỏng `P02`–`P08`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test **Rương Vàng/Kim Cương:** mở miễn phí / x10 trừ đúng tài nguyên, hiện thưởng & VFX `effect_open_gift`.
- [ ] Test **Vòng Quay:** trừ `10 Gem`, quay mượt tăng/giảm tốc đúng vật lý, dừng đúng ô thưởng.
- [ ] Test **2v2 Team:** vào trận thấy 4 nhân vật trên 4 góc spawn, dùng Hồi máu/Lá chắn tác dụng lên cả Bot đồng đội, cứu đồng đội đang `BURNING`.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p09_team2v2_spin.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P09_report.md` và cập nhật `P09 = DONE` trong `_handoff/00_BOARD.md`.
