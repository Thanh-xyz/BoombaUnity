# EQUIP_FIX_01 — Sửa Toàn Bộ 6 Lỗi UI & Logic Trong Tab Trang Bị (7 Tab, Tiến Hóa Pet, UFO & Skin)

> **Quy trình:** Thực thi theo `game-replica-pipeline` (Soi ảnh chụp + đối chiếu code & DB gốc APK + QA gate độc lập).
>
> **Số file PNG mới cần copy:** **0** (chỉ sửa **4 file runtime C#**: `EquipPanelController.cs`, `EquipSubPopupsController.cs`, `UfoAndChooseEquipController.cs`, `UfoManager.cs`).

---

## Tóm Tắt 6 Lỗi Đã Xác Minh Từ Ảnh Chụp & Code Thực Tế

1. **Dải băng đỏ `"Đang dùng"` bị trống chữ & tab chưa chọn mờ khó đọc** (`logic02_equip_pet_real_skills_and_exp.png`, `ui09_equip_symbol_real_banners.png`): ruy-băng đỏ góc phải thẻ Pet/Danh hiệu không hiện rõ chữ; nhãn các tab không chọn dùng màu nâu tối trên nền nâu sẫm nên rất khó đọc; dòng tổng hợp đáy tab **Phụ kiện** sát viền dưới ô `Lv. 20` (`logic02_equip_gadget_nodup_and_stats.png`).
2. **Preview nhân vật bên trái chưa đồng bộ Pet Tiến hóa (`300/400/600/1100`) & anim cưỡi:** `EquipPanelController.RefreshLeftPreviewStats()` (L327–358) luôn nạp `petId` cơ bản (`1..11`) thay vì gọi `PetFollower.ResolveActivePetVisualId(petId, petLv)` và luôn chạy `"Idle_Down"` trên `leftHeroSpine` (L347) kể cả khi cưỡi Pet `{6,7,8,10,11,400,1100}`.
3. **`OnItemClicked` cũ bỏ qua kiểm tra sở hữu:** `EquipPanelController.cs` (L1363–1375) cho phép gắn thẳng Hero/Bom/Pet chưa sở hữu nếu đi qua callback này.
4. **Lỗ hổng nâng cấp UFO miễn phí vô hạn:** `UfoAndChooseEquipController.cs` (L264, L284) cộng `_pendingExp` trực tiếp vào `UfoManager.AddUfoExp(...)` **không trừ Vàng/nguyên liệu** và không có giới hạn cấp tối đa (`MaxUfoLevel`).
5. **Số lượng vật phẩm trận `PopupChooseEquip` là số giả cứng:** `UfoAndChooseEquipController.cs` (L346) hiển thị `int qty = 5 + (i % 5) * 2;` thay vì tồn kho thật lưu `PlayerPrefs`.
6. **Nâng cấp Trang phục (`PopupUpgradeAvatar`) không có trần cấp:** `EquipSubPopupsController.cs` (L281–286) cho phép nâng mãi vô hạn thay vì chặn tại `MaxSkinLevel = 10`.

---

## Bước 1 — Sửa `Assets/_Project/Scripts/UI/EquipPanelController.cs`

1. **Sửa `CreateUsedTick(...)` (L1208–1219):** đảm bảo chữ `"Đang dùng"` nằm gọn giữa dải băng đỏ ngay cả khi `focusItem2Sprite != null` (không chỉ ở nhánh `else`), màu trắng sáng (`Color.white`), có `Outline` tối màu (`new Color(0.25f, 0f, 0f, 0.9f)`), `fontSize = 11`, `horizontalOverflow = HorizontalWrapMode.Overflow`, `anchoredPosition = new Vector2(10f, 6f)`.
2. **Tăng độ tương phản chữ tab `EquipTab` trong `RefreshSixTabView()` (L246–297, loop L254–267, dòng L266):** tab **đang chọn** dùng chữ nâu đậm `new Color(0.28f, 0.14f, 0.04f, 1f)`, các tab **chưa chọn** dùng chữ kem sáng `new Color(1f, 0.95f, 0.85f, 0.92f)` (thay màu cũ `new Color(0.32f, 0.20f, 0.08f, 1f)`).
3. **Nâng dòng tổng hợp đáy tab `Phụ kiện` trong `RefreshGadgetHexTab()` (L1007–1062, `gadgetHexStatusText` tại L1060–1061):** dời `gadgetHexStatusText.rectTransform.anchoredPosition` lên `+14px` tránh chạm mép khung dưới ô `Lv. 20`, thêm `Outline` tối mỏng cho dễ đọc.
4. **Đồng bộ Preview trái với Pet Tiến hóa & anim cưỡi trong `RefreshLeftPreviewStats()` (L327–358):**
   - **BẮT BUỘC đặt 2 dòng tính toán này TRƯỚC khối `if (leftHeroSpine != null)` (trước L327):**
     ```csharp
     int targetPetId = _previewPetSpineOverride > 0
         ? _previewPetSpineOverride
         : BoomBa.Player.PetFollower.ResolveActivePetVisualId(petId, petLv);
     bool heroRiding = BoomBa.Player.PetFollower.IsBikeVisualId(targetPetId);
     ```
   - Ở `if (leftHeroSpine != null)` (L347): khi `heroRiding == true`, chạy `ApplySpineGraphic(leftHeroSpine, hSkel, "Idle_Down_Pet", "Idle_Down");` thay vì chỉ `"Idle_Down"`.
   - Ở `if (leftPetSpine != null)` (L351): dùng lại biến `targetPetId` đã tính ở trên khi nạp `pSkel` từ `fullRoster.GetPetSkeleton(targetPetId)`.
5. **Chặn gắn đồ chưa sở hữu trong `OnItemClicked(int slotIdx)` (L1363–1377, với `dataIdx = _pageIndex * 8 + slotIdx`):**
   - Hero (L1368–1369): chỉ gán `SelectedHeroId` khi `IsHeroOwned(_lobby.heroCatalog[dataIdx].heroId)`
   - Bomb (L1370–1371): chỉ gán `SelectedBombId` khi `IsBombOwned(dataIdx + 1)`
   - Pet (L1372–1373): chỉ gán `SelectedPetId` khi `IsPetOwned(_lobby.petCatalog[dataIdx].id)`

---

## Bước 2 — Sửa `Assets/_Project/Scripts/Core/UfoManager.cs`

1. Thêm hằng giới hạn cấp:
   ```csharp
   public const int MaxUfoLevel = 30;
   ```
   và chặn trong `AddUfoExp(...)`: nếu `lv >= MaxUfoLevel`, không tăng cấp thêm (`exp = 0`).
2. Thêm tồn kho vật phẩm trận đấu thật (`PlayerPrefs` key `BoomBa_ConsumeQty_{itemId}`):
   ```csharp
   private const string KeyConsumeQtyPrefix = "BoomBa_ConsumeQty_";

   public static int GetConsumeItemQty(int itemId)
   {
       return Mathf.Max(0, PlayerPrefs.GetInt(KeyConsumeQtyPrefix + itemId, 5));
   }

   public static void AddConsumeItemQty(int itemId, int delta)
   {
       int next = Mathf.Max(0, GetConsumeItemQty(itemId) + delta);
       PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, next);
       PlayerPrefs.Save();
   }

   public static bool TryConsumeItem(int itemId)
   {
       int cur = GetConsumeItemQty(itemId);
       if (cur <= 0) return false;
       PlayerPrefs.SetInt(KeyConsumeQtyPrefix + itemId, cur - 1);
       PlayerPrefs.Save();
       return true;
   }
   ```

---

## Bước 3 — Sửa `Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs`

1. **Khóa lỗ hổng nâng cấp UFO miễn phí (`RefreshPopupUfoView` & `OnUfoAcceptUpgrade`):**
   - Chi phí Vàng thật: `int goldCost = _pendingExp * 40;`.
   - Khi `lv >= UfoManager.MaxUfoLevel`: hiện `"MAX LV.30"` trên `popupUfoExpTxt`, đặt `_pendingExp = 0`, không cộng EXP nữa.
   - Khi `_pendingExp > 0`: hiện `popupUfoExpDeltaTxt.text = $"+{_pendingExp} (-{goldCost:N0} Vàng)";`.
   - Trong `OnUfoAcceptUpgrade()`:
     ```csharp
     if (_pendingExp > 0)
     {
         int lv = UfoManager.GetUfoLevel(_editingUfoId);
         if (lv >= UfoManager.MaxUfoLevel) { _pendingExp = 0; RefreshPopupUfoView(); return; }
         int goldCost = _pendingExp * 40;
         if (!PlayerEconomy.TrySpendGold(goldCost))
         {
             if (popupUfoExpDeltaTxt != null)
                 popupUfoExpDeltaTxt.text = $"Thiếu Vàng! Cần {goldCost:N0}";
             return;
         }
         UfoManager.AddUfoExp(_editingUfoId, _pendingExp);
         _pendingExp = 0;
     }
     ```
2. **Dùng tồn kho thật ở `PopupChooseEquip` (`RefreshChooseEquipView()`, L346):**
   - Thay `int qty = 5 + (i % 5) * 2;` bằng:
     ```csharp
     int qty = UfoManager.GetConsumeItemQty(itemId);
     ```

---

## Bước 4 — Sửa `Assets/_Project/Scripts/UI/EquipSubPopupsController.cs`

1. Thêm `public const int MaxSkinLevel = 10;`.
2. Trong `RefreshUpgradeAvatarView()`:
   - Nếu `lv >= MaxSkinLevel`:
     - `avatarNextLvlTxt.text = "MAX";`
     - `avatarPriceTxt.text = "MAX";`
3. Trong `OnUpgradeAvatarConfirmed()`:
   - Thêm guard đầu hàm: `if (lv >= MaxSkinLevel) return;` để không trừ Vàng hay nâng vượt quá `Lv.10`.

---

## Checklist Xác Minh Bắt Buộc (5 Test + 2 Ảnh + 0 Error)

1. **Test 1 — UI Tab Trang bị & `"Đang dùng"`:** Mở tab `Thú cưng`, `Phụ kiện`, `Danh hiệu` → chữ trên các tab chưa chọn sáng rõ (cream-white), dải băng đỏ `"Đang dùng"` hiện chữ trắng rõ nét, dòng tổng hợp đáy tab `Phụ kiện` không chạm mép dưới.
2. **Test 2 — Preview trái Pet Tiến hóa:** Khi Pet 4 đạt `Lv.30`, `EquipPanelController.RefreshView()` nạp `Pet400` vào `leftPetSpine` và chạy anim cưỡi `Idle_Down_Pet` (hoặc fallback) trên `leftHeroSpine`.
3. **Test 3 — Guard `OnItemClicked`:** Gọi `OnItemClicked` vào 1 Hero/Bom/Pet chưa sở hữu → `SelectedHeroId`/`SelectedBombId`/`SelectedPetId` không đổi.
4. **Test 4 — `PopupUFO` trừ Vàng thật & trần `Lv.30`:** Thêm `+50 EXP` → hiện chi phí `-2,000 Vàng`; bấm Xác nhận khi đủ Vàng trừ đúng `2,000 Vàng`, khi thiếu Vàng báo `"Thiếu Vàng!"` và không tăng EXP; ở `Lv.30` hiện `"MAX LV.30"`.
5. **Test 5 — `PopupUpgradeAvatar` trần `Lv.10` & `PopupChooseEquip` tồn kho thật:** Skin ở `Lv.10` hiện `"MAX"` và không trừ Vàng; `PopupChooseEquip` hiển thị đúng `UfoManager.GetConsumeItemQty(itemId)`.
6. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: `PopupEquip` (tab `Thú cưng` hoặc `Danh hiệu` rõ chữ tab + `"Đang dùng"` + preview trái).
   - Ảnh 2: `PopupUFO` (hiện chi phí Vàng thật) hoặc tab `Phụ kiện` (dòng tổng hợp đáy thoáng đẹp).
7. **Unity Console = 0 errors**, ghi báo cáo vào `_handoff/03_done/EQUIP_FIX_01_report.md` và cập nhật `00_BOARD.md`.
