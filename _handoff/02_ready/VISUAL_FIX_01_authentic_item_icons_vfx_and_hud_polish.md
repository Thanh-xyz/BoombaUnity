# VISUAL_FIX_01 — Sửa Toàn Bộ Lỗi Icon Sai, VFX Thô, Đen Nhân Vật, Chữ Chồng & Dock Sảnh Từ Ảnh `ORIG_01..04`

> **Mục tiêu:** Sửa dứt điểm toàn bộ lỗi hình ảnh nghiêm trọng được soi trực tiếp từ 6 ảnh xác minh của `ORIG_02`, `ORIG_03`, `ORIG_04`.
>
> **Số file PNG mới cần copy:** **0** (đủ 11 icon gốc `consume_{18,38,39,40,41,42,43,44,45,46,47}.png` đã có sẵn tại `Assets/BoomBaAssets/UI_Original/consume/`).
>
> **Phạm vi sửa đổi:** **6 file runtime C#** + **1 file Editor builder** (`VisualPolishFix1Builder.cs`).

---

## Tóm Tắt Các Lỗi Đã Soi Trực Tiếp Từ Ảnh `ORIG_02..04`

1. **`ORIG02_choose_equip_11_items.png` — Sai toàn bộ icon & cắt mất item #47:** `UfoAndChooseEquipController` đang lấy `consumeItemSprites[i % spriteLen]` nên hiện nhầm icon `EXP X2`, `Chúc Mừng Năm Mới`, `Lì Xì`... thay vì 11 icon thật `consume_{18,38..47}.png`; lưới 5 cột chỉ hiện được 10 item và **cắt mất `47 Thuốc giải`**. Đồng thời ở đáy Sảnh chính, dòng **Chat ticker đè thẳng lên 4 nút `Bang Hội / Bạn Bè / Sự Kiện / Nạp Đầu`**.
2. **`ORIG02_battle_items_hud.png` — Nút `[Q]/[E]` sai icon & cắt chữ `"Khiê"`:** 2 nút tiêu hao đang gắn cứng icon **tia sét Thể lực** & **Kim cương**, còn `KeyBadge` hẹp nên `"Khiên [E]"` bị cắt thành `"Khiê"`.
3. **`ORIG03_mermaid_zone_5s.png` — `Trâu Tre` bị đen thui như bóng ma & vòng Thôi miên che cả tường:** `UnitStats.ApplyChaotic` gọi `SetTint(Color.blue)` nhân RGB với màu nâu/da của Spine thành đen tuyền `(0,0,0)`. `MermaidHypnosisZone` vẽ hình tròn tím đặc phẳng ở layer `"Items"` che luôn tường đá.
4. **`ORIG04_pet8_fire_trail.png` — Lửa Pet 8 là chấm tròn đỏ bẹt:** `FireTrailPatch` vẽ hình tròn đỏ phẳng vô hồn ở layer `"Items"`.
5. **Tất cả ảnh trận đấu — `FloatingText` chồng đè thành cục neon:** Nhiều thông báo bật cùng lúc tại cùng vị trí (`THÔI MIÊN!`, `BẪY GẤU!`, `TÀNG HÌNH!`, `+65`...) đè chéo lên nhau, không có bóng tối/viền nên rất khó đọc.

---

## Bước 1 — Sửa `Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs`

1. Thêm field:
   ```csharp
   [Header("Authentic Battle Item Icons (18, 38..47)")]
   public Sprite[] authenticBattleItemSprites;
   ```
2. Thêm helper tra cứu đúng 1-1 theo `BattleConsumableController.AuthenticBattleItemIds` (`{18, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47}`):
   ```csharp
   public Sprite GetAuthenticBattleItemSprite(int itemId)
   {
       var ids = BoomBa.Battle.BattleConsumableController.AuthenticBattleItemIds;
       int idx = System.Array.IndexOf(ids, itemId);
       if (idx >= 0 && authenticBattleItemSprites != null && idx < authenticBattleItemSprites.Length && authenticBattleItemSprites[idx] != null)
           return authenticBattleItemSprites[idx];
       if (consumeItemSprites != null && consumeItemSprites.Length > 0)
           return consumeItemSprites[Mathf.Abs(idx >= 0 ? idx : itemId - 1) % consumeItemSprites.Length];
       return null;
   }
   ```
3. Trong `RefreshChooseEquipView()`:
   - Đổi dòng lấy icon từ `consumeItemSprites[i % spriteLen]` sang `Sprite ico = GetAuthenticBattleItemSprite(itemId);`.
   - Đảm bảo `chooseGridContent` hiển thị đủ **11/11 item** (6 cột × 2 hàng, không cắt mất `#47 Thuốc giải`):
     ```csharp
     var grid = chooseGridContent.GetComponent<GridLayoutGroup>();
     if (grid != null)
     {
         grid.cellSize = new Vector2(88f, 92f);
         grid.spacing = new Vector2(8f, 8f);
         grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
         grid.constraintCount = 6;
     }
     ```
4. Trong `UpdateSlotIcon(Image img, int itemId)`:
   - Dùng `Sprite sp = GetAuthenticBattleItemSprite(itemId);` thay vì `consumeItemSprites[idx % consumeItemSprites.Length]`.

---

## Bước 2 — Sửa `Assets/_Project/Scripts/UI/BattleHUD.cs`

1. Thêm field:
   ```csharp
   [Header("Authentic Battle Item Icons (18, 38..47)")]
   public Sprite[] authenticBattleItemSprites;
   ```
2. Trong `UpdateConsumableSlots()`:
   - Cập nhật động icon bên trong `itemButtons[i]` theo đúng `itemId` đang trang bị (thay icon Thể lực & Kim cương cứng):
     ```csharp
     var iconImg = itemButtons[i].transform.Find("Icon")?.GetComponent<Image>();
     if (iconImg != null && authenticBattleItemSprites != null)
     {
         int idx = System.Array.IndexOf(BoomBa.Battle.BattleConsumableController.AuthenticBattleItemIds, itemId);
         if (idx >= 0 && idx < authenticBattleItemSprites.Length && authenticBattleItemSprites[idx] != null)
         {
             iconImg.sprite = authenticBattleItemSprites[idx];
             iconImg.preserveAspect = true;
             iconImg.color = Color.white;
         }
     }
     ```
   - Đảm bảo `KeyBadge` không bao giờ cắt chữ `"Khiên [E]"` thành `"Khiê"`:
     ```csharp
     keyBadge.horizontalOverflow = HorizontalWrapMode.Overflow;
     keyBadge.verticalOverflow = VerticalWrapMode.Overflow;
     var badgeRt = keyBadge.rectTransform;
     if (badgeRt.sizeDelta.x < 88f)
     {
         badgeRt.sizeDelta = new Vector2(88f, 20f);
         badgeRt.anchoredPosition = new Vector2(0f, 26f);
     }
     keyBadge.text = $"{shortName} [{(i == 0 ? "Q" : "E")}]";
     ```

---

## Bước 3 — Sửa `Assets/_Project/Scripts/UI/FloatingText.cs`

Chống chồng chữ và thêm bóng tối sắc nét:
1. Thêm danh sách static theo dõi các text vừa spawn gần đây:
   ```csharp
   private struct RecentSpawn
   {
       public Vector3 pos;
       public float time;
   }
   private static readonly System.Collections.Generic.List<RecentSpawn> _recentSpawns = new System.Collections.Generic.List<RecentSpawn>();
   ```
2. Trong `Spawn(Vector3 worldPos, string message, Color color)`:
   - Dọn các entry cũ hơn `0.5f` giây (`Time.unscaledTime - r.time > 0.5f`).
   - Đếm số entry cách `worldPos` dưới `1.2f` world units (`overlap = Mathf.Min(4, count)`).
   - Đặt vị trí spawn: `worldPos + new Vector3(0f, 0.45f + overlap * 0.42f, 0f)`.
   - Thêm entry mới `{ pos = worldPos, time = Time.unscaledTime }` vào `_recentSpawns`.
3. Trong `Initialize(string message, Color color)`:
   - Giảm `characterSize` từ `0.085f` xuống `0.066f`.
   - Tạo child `Shadow` có `TextMesh` cùng text/font/size/alignment, màu `new Color(0f, 0f, 0f, 0.85f)`, `localPosition = new Vector3(0.03f, -0.03f, 0.01f)`, `MeshRenderer.sortingLayerName = "VFX"`, `sortingOrder = 499` (và giữ text chính ở `500`).

---

## Bước 4 — Sửa `Assets/_Project/Scripts/Player/UnitStats.cs`

Thay **CẢ 2 chỗ** `SetTint(Color.blue)` (tránh nhân RGB với màu nâu/da của Spine thành đen tuyền):
1. Trong `ApplyChaotic(float duration)` (dòng ~298): `SetTint(Color.blue);` → `SetTint(new Color(0.82f, 0.55f, 1f, 1f));`
2. Trong `Update()` sau khi hết hit-flash (dòng ~544): `if (IsChaotic) SetTint(Color.blue);` → `if (IsChaotic) SetTint(new Color(0.82f, 0.55f, 1f, 1f));`

---

## Bước 5 — Sửa `HeroSkillController.cs` & `PetSkillController.cs`

1. **`MermaidHypnosisZone` trong `Assets/_Project/Scripts/Player/HeroSkillController.cs`:**
   - Đổi `sr.sortingLayerName = "Ground"; sr.sortingOrder = 4;` (luôn nằm **dưới** tường và nhân vật).
   - Thay `GetOrCreateCircleSprite()` (hình tròn đặc tím bẹt) bằng vòng sóng đồng tâm có viền phát sáng:
     - Bên trong (`r < 0.84f`): fill tím mờ rất nhẹ `alpha = 0.14f`.
     - Viền ngoài (`0.84f <= r <= 1.0f`): ring tím sáng `alpha = 0.72f`, fade mượt ở mép ngoài.
   - Đặt `sr.color = Color.white;` để giữ nguyên alpha/màu đã bake trong texture.

2. **`FireTrailPatch` trong `Assets/_Project/Scripts/Player/PetSkillController.cs`:**
   - Đổi `sr.sortingLayerName = "Ground"; sr.sortingOrder = 5;` (nằm dưới nhân vật).
   - Thay `GetOrCreateFireSprite()` (hình tròn đỏ bẹt) bằng gradient lửa radial (lõi vàng ấm `alpha=0.90` → giữa cam `alpha=0.65` → rìa đỏ trong suốt `alpha=0.0`).
   - Đặt `sr.color = Color.white;` và thêm nhịp rung nhẹ trong `Update()`:
     ```csharp
     float s = 0.85f + 0.12f * Mathf.Sin(Time.time * 12f + _cell.x * 1.7f + _cell.y * 2.3f);
     transform.localScale = new Vector3(s, s, 1f);
     ```

---

## Bước 6 — Tạo `Assets/_Project/Editor/VisualPolishFix1Builder.cs`

Tạo Editor tool menu `BoomBa/Fix/Apply Visual Fix 01`:
1. Đảm bảo toàn bộ 11 file `Assets/BoomBaAssets/UI_Original/consume/consume_{18,38,39,40,41,42,43,44,45,46,47}.png` được import dạng `TextureImporterType.Sprite`, `SpriteImportMode.Single`, `alphaIsTransparency = true`, `SaveAndReimport()`, rồi nạp thành `Sprite[] authenticSprites` (đúng thứ tự `{18, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47}`).
2. Mở `Assets/_Project/Scenes/LobbyScene.unity`:
   - Gán `authenticSprites` vào `UfoAndChooseEquipController.authenticBattleItemSprites`.
   - Cấu hình `GridLayoutGroup` của `chooseGridContent` (6 cột, `88×92`, `spacing 8×8`) để hiện đủ 11/11 item không cắt.
   - Tìm đúng GameObject `Hinh1_HomeGroup/BottomChatBox` (hoặc `GameObject.Find("BottomChatBox")`, có các child `ChatIcon`, `ChatLbl`, `ChatLine1`, `ChatLine2`) và dời vị trí **lên trên** cụm 4 nút dock (`Bang Hội / Bạn Bè / Sự Kiện / Nạp Đầu`) tối thiểu `+44px` để **không còn đè chữ lên icon nút**.
   - Lưu `LobbyScene.unity`.
3. Mở `Assets/_Project/Scenes/BattleScene.unity`:
   - Gán `authenticSprites` vào `BattleHUD.authenticBattleItemSprites`.
   - Với từng nút trong `BattleHUD.itemButtons[0..1]`, chỉnh `KeyBadge`: `sizeDelta = new Vector2(88f, 20f)`, `anchoredPosition = new Vector2(0f, 26f)`, `fontSize = 11`, `horizontalOverflow = Overflow`, `verticalOverflow = Overflow`.
   - Lưu `BattleScene.unity`.

---

## Bước 7 — Checklist Xác Minh Bắt Buộc (4 Test + 2 Ảnh + 0 Error)

1. **Test 1 — `PopupChooseEquip` (Lobby):** Hiển thị đủ **11/11** item (`18, 38..47`, thấy rõ cả `#47 Thuốc giải`), mỗi icon khớp đúng `consume_{id}.png` (không còn `EXP X2` / `Chúc Mừng Năm Mới`).
2. **Test 2 — `BattleHUD` `[Q]/[E]`:** 2 nút tiêu hao đổi đúng sprite theo `itemId` đang trang bị (không còn tia sét Thể lực & Kim cương); chữ `"Cứu hỏa [Q]"` / `"Khiên [E]"` hiển thị đầy đủ, không cắt thành `"Khiê"`.
3. **Test 3 — `MermaidHypnosisZone` & `FireTrailPatch` & `ApplyChaotic`:** `Trâu Tre` dính Thôi miên có màu tím nhạt (`0.82, 0.55, 1`), **không** đen tuyền; cả `MermaidHypnosisZone` lẫn `FireTrailPatch` nằm ở sorting layer `"Ground"` (dưới tường & nhân vật) và dùng radial ring/flame sprite (không phải hình tròn đặc phẳng).
4. **Test 4 — `FloatingText` anti-overlap:** Gọi `FloatingText.Spawn` 3 lần liên tiếp tại cùng vị trí → 3 text tách dọc rõ ràng (`Δy ≈ 0.42f`), có child `Shadow` màu đen mờ.
5. **Chụp 2 ảnh xác minh trong Play Mode:**
   - Ảnh 1: Sảnh chính mở `PopupChooseEquip` (11/11 icon thật + đáy Sảnh sạch không đè Chat ticker lên dock).
   - Ảnh 2: Trong trận đấu có nút `[Q]/[E]` đúng icon, `MermaidHypnosisZone` dưới tường với `Trâu Tre` sáng rõ & `FloatingText` tách dòng.
6. **Unity Console = 0 errors**, ghi báo cáo vào `_handoff/03_done/VISUAL_FIX_01_report.md` và cập nhật `00_BOARD.md`.
