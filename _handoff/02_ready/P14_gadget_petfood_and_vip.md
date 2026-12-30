# P14 — Phụ Kiện 6 Ô (`Gadget`), Cho Pet Ăn (`PetFood`) & Quyền Lợi VIP

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P14_gadget_petfood_vip_spec.md`
> Unity đích: `6000.0.85f2` (2D URP)

---

## 1. Mục tiêu & Phạm vi
1. **Phụ kiện 6 ô (`GadgetManager` + `GadgetPanelController`):** mở khóa theo cấp User (`1, 5, 10, 20, 30, 40`), gắn/tháo/nâng cấp theo đúng công thức `nextLvl * rank * 2500 Gold`, cộng thẳng chỉ số `HP/ATK` vào `UnitStats` trong trận!
2. **Cho Pet ăn trái cây (`PetFoodPanelController`):** đọc `pet_fruit.txt`, lọc theo whitelist `pet.food`, cộng EXP `500 * 1.4^(nextLvl-1)` (giới hạn `level <= 30`), hỗ trợ Xác nhận / Hủy hoàn trả + `levelUp.ogg`.
3. **Quyền lợi VIP (`VipBenefitPanelController`):** đọc `vip_benefit.txt`, tính cấp VIP từ `TotalGemSpent`, hiển thị 8 quyền lợi tô màu `#FDE549` và nhận quà VIP 1 lần/cấp.

---

## 2. Đường dẫn Asset đã kiểm chứng (KHÔNG copy `.meta`/`.asset`/`.mat`/`.prefab`/`.cs`)
- **Database** (copy sang `Assets/BoomBaAssets/Database/` nếu chưa có):
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/item_gadget.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/unlock_gadget.json`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/pet_fruit.txt`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/database/vip_benefit.txt`
- **UI có sẵn (`Assets/BoomBaAssets/UI_Original/`):**
  - `equipscene/{gadget_add,gadget_bgr,gadget_lock,TitlePetFood}.png`
  - `common/icon/icon_vip.png`
- **SFX có sẵn (`Assets/BoomBaAssets/Sounds/`):** `levelUp.ogg`, `GetGold.ogg`, `button_click.ogg`.

---

## 3. Thông số chuẩn gốc
Xem chi tiết `file:line` tại `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P14_gadget_petfood_vip_spec.md`.
- Gadget: `HP/ATK = base + Max(0, (lvl-1)*step)`, `upgradeGold = nextLvl * rank * 2500`.
- PetFood: `ExpPetUpLevel = Round(500 * 1.4^(nextLvl-1))`, **bắt buộc chặn `level < 30`** trong vòng `while`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. `Assets/_Project/Scripts/Core/GadgetManager.cs`: đọc `item_gadget.txt` & `unlock_gadget.json`, lưu 6 ô + cấp phụ kiện qua `PlayerPrefs`, cung cấp `GetTotalBonusHp()` & `GetTotalBonusAtk()`.
2. Cộng `GadgetManager.GetTotalBonusHp/Atk()` vào `UnitStats` (trong `BattleScene`) và bảng chỉ số `LobbyScene`.
3. `Assets/_Project/Scripts/UI/GadgetPanelController.cs`: 6 ô (`gadget_add/bgr/lock`), gắn/tháo/nâng cấp.
4. `Assets/_Project/Scripts/UI/PetFoodPanelController.cs`: cho Pet ăn trái cây theo whitelist `pet.food`, Confirm & Cancel rollback + `levelUp.ogg`.
5. `Assets/_Project/Scripts/UI/VipBenefitPanelController.cs`: hiển thị bảng VIP từ `vip_benefit.txt` (`#FDE549`), nhận quà VIP 1 lần/cấp.
6. Editor Tool `Assets/_Project/Editor/P14GadgetPetFoodVipBuilder.cs` (`BoomBa/P14/Build Gadget, PetFood & VIP UI`).

---

## 5. Ràng buộc an toàn Unity 6 (2D URP)
- Không sửa hỏng `P02`–`P13`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] `Unity Console = 0 errors`.
- [ ] Test **Phụ kiện 6 ô:** ô 1 mở ở Lv1, ô 2..6 hiện khóa `Lv. 5/10/20/30/40`; gắn `Kính cận` & nâng lên Lv2 trừ đúng `5,000 Gold` (`2 * 1 * 2500`), HP cộng vào `BattleScene`.
- [ ] Test **Cho Pet ăn:** cho ăn trái cây trong whitelist tăng EXP/level (dừng đúng Lv30); bấm Hủy hoàn trả lại số lượng trái cây.
- [ ] Test **VIP:** hiển thị đúng 8 quyền lợi `#FDE549`, nhận quà VIP 1 lần.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p14_gadget_petfood_vip.png`.
- [ ] Ghi báo cáo vào `_handoff/03_done/P14_report.md` và cập nhật `P14 = DONE` trong `_handoff/00_BOARD.md`.
