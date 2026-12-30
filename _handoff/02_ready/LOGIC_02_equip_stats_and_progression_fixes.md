# LOGIC_02 (PHẦN 2: CHUẨN HÓA LOGIC TRANG BỊ, CHỈ SỐ & TIẾN TRÌNH) — Sửa 9 Lỗi Logic Đã Kiểm Chứng Trong `BoomBa/Assets/_Project/Scripts/`

> **Mục tiêu:** Chuẩn hóa toàn bộ logic **Trang Bị (7 Tab), Chỉ Số, Ghép Mảnh, Nâng Cấp & Phụ Kiện**. Toàn bộ 9 lỗi dưới đây đều được rà trực tiếp trên mã nguồn hiện tại của `BoomBa`.
> **Nguyên tắc:** Sửa gọn, đúng chỗ, không phá vỡ UI/Spine `3.4.02` (`UI_01..UI_14`) và giữ tương thích với `LOGIC_01`.

---

## 1. Lỗ Hổng Mở Khóa Pet Miễn Phí (`"Hợp thành"`) Không Kiểm Tra Mảnh
- **File & dòng lỗi:** `UI/EquipPanelController.cs:798-806`
  - Bấm `Button_Join` (`"Hợp thành"`) trên Pet chưa sở hữu sẽ gọi thẳng `SetPetOwned(petId, true)` **mà không kiểm tra `frags >= fragNeed` hay trừ mảnh!**
- **Cách sửa chuẩn:**
  - Trong listener của `joinBtn`: kiểm tra `if (frags < fragNeed) return;`, trừ mảnh `SetPetFragments(petId, frags - fragNeed);` rồi mới gọi `SetPetOwned(petId, true);`.
  - Khi `frags < fragNeed`, làm mờ nút (`joinBtn.interactable = false;` hoặc đổi màu xám) để người chơi biết chưa đủ mảnh.

---

## 2. Lỗ Hổng Mở Khóa Trang Phục Miễn Phí & Nâng Cấp Trên Skin Chưa Sở Hữu
- **File & dòng lỗi:** `UI/EquipPanelController.cs:921-928, 947-953`
  - Bấm vào bất kỳ Trang phục nào chưa sở hữu ở Tab 4 sẽ tự gọi `if (!owned) SetSkinOwned(capturedId, true);` và mặc luôn miễn phí!
  - Nút `Button_Upgrade` vẫn hiển thị & bấm nâng cấp được trên Skin chưa sở hữu.
- **Cách sửa chuẩn:**
  1. Trong listener thẻ `ItemAvatar`: nếu `!owned`, chỉ xem trước hoặc mua bằng giá thật từ `set_avatar.txt` (khi thêm field `public int price;` vào `SetAvatarEntry` nếu chưa có) — tuyệt đối không tự gọi `SetSkinOwned(..., true)` miễn phí.
  2. Chỉ hiển thị `Button_Upgrade` (`upBtn.gameObject.SetActive(owned)`) khi `owned == true`.

---

## 3. Bỏ Qua Cấp Độ Trang Phục (`GetTotalHp(1)`) & Lỗi Tràn Skin Sang Hero Khác
- **File & dòng lỗi:** `Core/CosmeticBonusManager.cs:134-140, 159-189` & `UI/EquipPanelController.cs:328-333`
  - `GetTotalCosmeticHp()` / `GetTotalCosmeticAtk()` gán cứng `skin.GetTotalHp(1)` / `skin.GetTotalAtk(1)`, bỏ qua cấp thật `BoomBa_SkinLv_{skin.id}` sau khi người chơi nâng cấp ở `PopupUpgradeAvatar`.
  - `SelectedSkinId` lưu chung 1 khóa toàn cục — đổi sang Hero khác vẫn lấy Skin cũ của Hero 1!
- **Cách sửa chuẩn:**
  1. Trong `CosmeticBonusManager.GetTotalCosmeticHp()` & `GetTotalCosmeticAtk()`: đọc cấp thật `int skinLv = Mathf.Max(1, PlayerPrefs.GetInt($"BoomBa_SkinLv_{skin.id}", 1));` rồi truyền `skin.GetTotalHp(skinLv)` / `skin.GetTotalAtk(skinLv)`.
  2. Trong `GetActiveSkin()` (và `EquipPanelController.RefreshLeftPreviewStats()`): chỉ trả về / áp dụng Skin khi `skin.characterId == GameSessionConfig.SelectedHeroId` (tránh tràn skin của Hero 1 sang Hero 7).

---

## 4. Phần Thưởng Tiến Hóa Sao Pet (`+15%/sao`) Không Được Cộng Vào Chỉ Số Thật
- **File & dòng lỗi:**
  - `UI/EquipPanelController.cs:310-320, 811-812`
  - `UI/PetFoodPanelController.cs:125-126`
  - `UI/EquipSubPopupsController.cs:316-343` (`RefreshUpgradePetView`; `petLv2Icon` dòng 331, `bonusPct` dòng 321)
  - `ToolTipUpgradePet` hứa hẹn `"Tăng thêm +{bonusPct}% máu và tấn công của thú cưng"` (`reqStar * 15%`), nhưng toàn bộ công thức tính HP/ATK Pet đều bỏ qua `GetPetStar(petId)`! Ngoài ra `petLv2Icon` luôn dùng icon Pet cấp cũ thay vì dạng tiến hóa (`evolutionAvatar`).
- **Cách sửa chuẩn:**
  1. Áp dụng hệ số sao đồng nhất `float starMult = 1f + (EquipPanelController.GetPetStar(petId) - 1) * 0.15f;` khi tính HP/ATK của Pet trong `EquipPanelController` (`RefreshLeftPreviewStats` & `RenderPetGroup`), `PetFoodPanelController.RefreshView()`, và `Player/UnitStats.cs` (`UnitStats.InitFromData()`).
  2. Thêm field `public int[] evolutionAvatar;` vào `PetDbEntry` (`Data/HeroDatabaseLoader.cs`). Trong `EquipSubPopupsController.RefreshUpgradePetView()`: nếu `petDb != null && petDb.evolutionAvatar != null && petDb.evolutionAvatar.Length > 0`, lấy icon tiến hóa từ `equipPanel.fullRoster.GetPetIcon(petDb.evolutionAvatar[0])` cho `petLv2Icon`.

---

## 5. Lỗ Hổng Gắn Trùng 1 Phụ Kiện Vào Cả 6 Ô Lục Giác (Nhân 6 Chỉ Số)
- **File & dòng lỗi:** `Core/GadgetManager.cs:116-122` (`EquipGadget`; `GetEquippedGadgetId` dòng 110-114)
  - `GadgetManager.EquipGadget(int slotIndex, int gadgetId)` ghi thẳng `gadgetId` vào `slotIndex` mà không kiểm tra `gadgetId` đang được gắn ở ô khác.
- **Cách sửa chuẩn:**
  - Trong `EquipGadget(int slotIndex, int gadgetId)`: khi `gadgetId > 0`, duyệt `for (int s = 0; s < 6; s++)` — nếu `s != slotIndex && GetEquippedGadgetId(s) == gadgetId`, xóa ô cũ (`PlayerPrefs.SetInt(KeySlotPrefix + s, 0)`).

---

## 6. Thanh EXP Giả Cứng (`expMax / 2`, `expMax / 3`) Thay Vì Đọc Tiến Trình Thật
- **File & dòng lỗi:**
  - `UI/EquipPanelController.cs:497` (Hero: `expMax / 2`)
  - `UI/EquipPanelController.cs:715` (Pet: `expMax / 3` — bỏ qua `BoomBa_PetExp_{petId}` mà `PetFoodPanelController.cs:24` lưu thật!)
  - `UI/EquipPanelController.cs:911` (Skin: `expNeed / 2`)
- **Cách sửa chuẩn:**
  - Đọc giá trị thật từ `PlayerPrefs`:
    - Hero: `int expCur = Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_HeroExp_{h.heroId}", 0), 0, expMax);`
    - Pet: `int expCur = Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_PetExp_{petId}", 0), 0, expMax);`
    - Skin: `int expCur = Mathf.Clamp(PlayerPrefs.GetInt($"BoomBa_SkinExp_{sk.id}", 0), 0, expNeed);`

---

## 7. Gán Cứng Sai Tên Kỹ Năng 2 & 3 Của Toàn Bộ 11 Pet
- **File & dòng lỗi:** `UI/EquipPanelController.cs:825`
  - Hiện gán cứng `new string[] { p.skillName1, "Tiếp Tế", "Phổ Độ" }` cho **mọi Pet**! Trong khi `PetDbEntry` (`Data/HeroDatabaseLoader.cs:21-26`) đã có sẵn `skill_name_1`, `skill_name_15`, `skill_name_30`, `skill_1`, `skill_15`, `skill_30` đọc từ `pet.txt`.
- **Cách sửa chuẩn:**
  - Lấy `var petDb = HeroDatabaseLoader.GetPetById(petId);` rồi điền đúng tên & mô tả kỹ năng:
    - `skillTitles[0]` = `petDb?.skill_name_1` (fallback `p.skillName1`)
    - `skillTitles[1]` = `petDb?.skill_name_15`
    - `skillTitles[2]` = `petDb?.skill_name_30`
    - Tương ứng mô tả tooltip lấy `petDb?.skill_1`, `petDb?.skill_15`, `petDb?.skill_30`.

---

## 8. Bỏ Qua Giá Hero Gốc Trong `character.txt`
- **File & dòng lỗi:** `UI/EquipPanelController.cs:537` & `Data/GameDatabaseLoader.cs:10-28`
  - `HeroDbEntry` chưa có field `price` nên `EquipPanelController` gán cứng `int gemCost = 150 + capturedId * 50;`.
- **Cách sửa chuẩn:**
  - Thêm `public int price;` vào `HeroDbEntry` (`Data/GameDatabaseLoader.cs`).
  - Tại `EquipPanelController.cs:537`: `int gemCost = (hDb != null && hDb.price > 0) ? hDb.price : (150 + capturedId * 50);`.

---

## 9. Lệch Tỉ Lệ Nâng Cấp Trang Phục (`PopupUpgradeAvatar`)
- **File & dòng lỗi:** `UI/EquipSubPopupsController.cs:258, 279-290`
  - UI hiển thị `pct = Mathf.Max(40, 100 - (lv - 1) * 5)` nhưng `OnUpgradeAvatarConfirmed()` luôn nâng cấp thành công 100%.
- **Cách sửa chuẩn:**
  - Theo đúng `BombConstant.PercentAvatarUpLevel` của bản gốc (`100f`), đổi `int pct = 100;` để giao diện và logic khớp nhau 100%.

---

## 10. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. `Unity Console = 0 errors`.
2. Kiểm thử Play Mode xác nhận đủ 5 kịch bản:
   - Pet chưa đủ mảnh không bấm `Hợp thành` mở miễn phí được; đủ mảnh thì trừ đúng mảnh và mở khóa.
   - Bấm Trang phục chưa sở hữu không mở khóa miễn phí; nâng cấp Trang phục đã sở hữu tăng đúng tổng HP/ATK ở `PanelCharacter` và không tràn sang Hero khác.
   - Gắn 1 phụ kiện đã có ở ô 0 sang ô 1 sẽ tự tháo khỏi ô 0 (không còn trùng 6 ô).
   - Tab Pet `Đặc biệt` hiển thị đúng tên & mô tả kỹ năng `Lv1/Lv15/Lv30` của từng Pet từ `pet.txt`, thanh EXP khớp với `PetFoodPanelController`.
   - Tab 1 hiển thị đúng giá `price` từ `character.txt`.
3. Chụp 2 ảnh xác minh lưu tại `Assets/Screenshots/`:
   - `logic02_equip_pet_real_skills_and_exp.png` (Tab Thú cưng thấy đúng tên skill `Lv1/Lv15/Lv30` từ `pet.txt` và thanh EXP thật).
   - `logic02_equip_gadget_nodup_and_stats.png` (Tab Phụ kiện không trùng slot & tổng HP/ATK cập nhật chuẩn).
4. Viết báo cáo ngắn tại `_handoff/03_done/LOGIC_02_report.md` và cập nhật `LOGIC_02` → `DONE` trên `00_BOARD.md`.
