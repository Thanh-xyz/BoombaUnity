# P11 — Nhiệm Vụ Hàng Ngày, Chế Tạo Nguyên Liệu (`Graft`) & Xếp Hạng Cúp (`Rank`)

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P11_missions_craft_rank_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
1. **Nhiệm vụ hàng ngày (`MissionManager` + `MissionPanelController`):** 5 nhiệm vụ offline (Chơi 1 trận, Thắng 1 trận, Đặt 10 bom, Diệt 3 quái, Nâng cấp 1 lần) theo đúng 3 trạng thái `NOT_COMPLETE = 0`, `COMPLETE = 1`, `RECIEVED = 3` + chấm đỏ thông báo trên `LobbyScene`.
2. **Xếp hạng Cúp (`RankSystem`):** đọc `rank.txt`, cộng/trừ `Trophy` sau mỗi trận PvP/2v2, hiển thị tên hạng & huy hiệu `Rank_1..7.png` ngay trên hồ sơ Sảnh.
3. **Chế tạo nguyên liệu (`CraftPanelController`):** đọc `material.json`, cho phép ghép `3×` nguyên liệu bậc `N` → `1×` bậc `N+1` (hoặc đổi `Gold` mua nguyên liệu bậc 1 để dùng nâng cấp bom) + phát `open_chest.ogg`.

---

## 2. Đường dẫn Asset đã kiểm chứng (Không copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)
- **Database** (copy sang `Assets/BoomBaAssets/Database/` nếu chưa có):
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/rank.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/material.json`
- **UI có sẵn (`Assets/BoomBaAssets/UI_Original/`):**
  - `common/titlerankname/Rank_{1..7}.png`
  - `graftscene/{bgr_graft,bgr_hide,bgr_show}.png`
  - `common/button/btn_type1_{1,2}.png`
- **SFX có sẵn (`Assets/BoomBaAssets/Sounds/`):** `open_chest.ogg`, `GetGold.ogg`, `button_click.ogg`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P11_missions_craft_rank_spec.md`.
- Trạng thái nhiệm vụ: `0` (`curr/req`, `btn_type1_2`), `1` (`Hoàn thành`, `btn_type1_1`), `3` (ẩn nút).
- `rank.txt`: `0 = Chưa xếp hạng`, `100 = Đồng 5`, `200 = Đồng 4`, `300 = Đồng 3`, `400 = Đồng 2`, `500 = Đồng 1`, `800 = Bạc 5`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/Core/MissionManager.cs`: lưu tiến độ 5 nhiệm vụ trong `PlayerPrefs` (reset theo ngày), cung cấp `ReportEvent(MissionEventType, int amount)`, `ClaimReward(id)`, `HasClaimableMission`.
2. `Assets/_Project/Scripts/Core/RankSystem.cs`: đọc `rank.txt`, lưu `PlayerTrophy`, cộng/trừ cúp sau trận (`PvP` / `2v2`), trả về `RankName` & icon `Rank_1..7`.
3. `Assets/_Project/Scripts/UI/MissionPanelController.cs` & `Assets/_Project/Scripts/UI/CraftPanelController.cs`:
   - Popup Nhiệm vụ dùng `btn_type1_1.png` / `btn_type1_2.png`.
   - Popup Chế tạo dùng `UI_Original/graftscene/`, đọc `material.json`, ghép `3→1` nguyên liệu nâng cấp bậc cao hơn + toast `"Chế tạo thành công!"`.
4. Kết nối `MissionManager.ReportEvent(...)` vào `BombManager`, `MonsterController`, `GameManager`, `PlayerEconomy`.
5. Cập nhật `LobbyScene`: thêm nút **Nhiệm Vụ** (kèm chấm đỏ), **Chế Tạo**, và huy hiệu **Rank** trên thanh thông tin người chơi.
6. Editor Tool `Assets/_Project/Editor/P11MissionCraftRankBuilder.cs` (`BoomBa/P11/Build Mission, Craft & Rank UI`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- Không sửa hỏng `P02`–`P10`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test **Nhiệm vụ:** hoàn thành 1 nhiệm vụ (ví dụ đặt 10 bom hoặc nâng cấp 1 lần) → chấm đỏ bật → bấm nhận thưởng cộng `Gold/Gem`, nút ẩn (`RECIEVED = 3`).
- [ ] Test **Chế tạo:** ghép 3 nguyên liệu bậc 1 → nhận 1 nguyên liệu bậc 2 + toast thành công.
- [ ] Test **Xếp hạng:** thắng 1 trận PvP → tăng `Trophy`, đổi tên & huy hiệu hạng khi vượt mốc `100` (`Đồng 5`).
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p11_missions_craft_rank.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P11_report.md` và cập nhật `P11 = DONE` trong `_handoff/00_BOARD.md`.
