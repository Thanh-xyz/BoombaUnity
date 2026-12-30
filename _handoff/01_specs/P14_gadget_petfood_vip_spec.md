# Spec Kỹ Thuật P14 — Phụ Kiện 6 Ô (`Gadget`), Cho Pet Ăn (`PetFood`) & Quyền Lợi VIP

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP)

---

## 1. Hệ Thống Phụ Kiện 6 Ô (`ItemGadgetModel.cs`, `PanelGadget.cs`, `SlotGadget.cs`)
- **Loại vật phẩm:** `type = 20` (`ItemGadgetModel.cs:57-62`).
- **Công thức chỉ số & chi phí (`ItemGadgetModel.cs:64-87`):**
  - `getTotalHp(level) = Hp + (((level - 1) * sHp >= 0) ? ((level - 1) * sHp) : 0)` (`:64-72`)
  - `getTotalAtk(level) = Atk + (((level - 1) * sAtk >= 0) ? ((level - 1) * sAtk) : 0)` (`:74-82`)
  - `goldUpgrade(nextLvl, rank) = nextLvl * rank * 2500` (`:84-87`)
- **6 ô phụ kiện & cấp mở khóa (`unlock_gadget.json`, `SlotGadget.cs:87-97`):**
  - Slot 1: `Lv 1` | Slot 2: `Lv 5` | Slot 3: `Lv 10` | Slot 4: `Lv 20` | Slot 5: `Lv 30` | Slot 6: `Lv 40`.
- **Dữ liệu mẫu (`item_gadget.txt`):** `Kính cận` (`rank 1, hp=20 +10/lv`), `Kính râm` (`rank 2, hp=30 +15/lv`), `Kính trái tim` (`rank 3, hp=40 +20/lv`), `Kính gucci` (`rank 4, hp=50 +25/lv`), `Kính rayban` (`rank 5, hp=60 +30/lv`), `Găng cao su` (`rank 1, atk=20 +10/lv`), ...

---

## 2. Cho Pet Ăn Trái Cây (`PopupPetFoodController.cs`, `BombConstant.cs`)
- **Dữ liệu (`pet_fruit.txt`):** `id=1 Táo (20 EXP)`, `id=2 Chuối (1000 EXP)`, `id=3 Đào (1000 EXP)`, ...
- **Cơ chế món ưa thích (`PopupPetFoodController.cs:227-240`):** lọc theo whitelist `petModel.food` (không có hệ số nhân EXP).
- **Công thức lên cấp (`BombConstant.cs:55-58`, `PopupPetFoodController.cs:116-120`):**
  - `ExpPetUpLevel(nextLvl) = Mathf.Round(500f * Mathf.Pow(1.4f, nextLvl - 1))`.
  - Hỗ trợ **Xác nhận / Hủy hoàn trả (`dataCache`)** (`PopupPetFoodController.cs:49-50, 167-199`).
  - *Lưu ý edge case:* vòng `while` gốc không kiểm tra `level < LEVEL_PET_MAX` → bản `BoomBa` cần chặn `level < 30`.

---

## 3. Quyền Lợi VIP (`VIPBenefit.cs`, `vip_benefit.txt`)
- 8 chỉ số hiển thị từ `vip_benefit.txt`, tô màu giá trị bằng **`#FDE549`** (`VIPBenefit.cs:30-48`): `numBuyGold`, `numBuyEnergy`, `bonusEnergyMax`, `numMaxFriends`, `numRevivalBoss`, `numJoinMapGold`, `numJoinMapMaterial`, `resetMapAdventure`.
- **Cơ chế tích lũy VIP & trừ lượt ngày:** **`UNKNOWN`** trong `VIPBenefit.cs` (server-side; bản offline theo dõi `TotalGemSpent`).
