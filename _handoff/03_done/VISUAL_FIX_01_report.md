# Báo cáo hoàn thành VISUAL_FIX_01 — Sửa Toàn Bộ Lỗi Icon Sai, VFX Thô, Đen Nhân Vật, Chữ Chồng & Dock Sảnh

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **4/4 PASS**

---

## 1. Các thay đổi đã thực hiện (6 file runtime C# + 1 Editor Builder)

1. **[UfoAndChooseEquipController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/UfoAndChooseEquipController.cs):**
   - Thêm `authenticBattleItemSprites` (đủ 11 sprite gốc `consume_{18,38..47}.png`) và `GetAuthenticBattleItemSprite(itemId)`.
   - Chỉnh `chooseGridContent` sang lưới **6 cột × 2 hàng** (`88×92`, spacing `8×8`) hiển thị trọn bộ 11/11 item không cắt `#47 Thuốc giải`; cập nhật cả 2 ô đang trang bị dùng đúng icon gốc.
2. **[BattleHUD.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/BattleHUD.cs):**
   - Thêm `authenticBattleItemSprites` và tự động gắn đúng sprite `consume_{itemId}` vào `itemButtons[i]/Icon` (thay icon Thể lực & Kim cương cứng).
   - Mở rộng `KeyBadge` (`88×20`, `Overflow`, `y=26`) hiển thị đầy đủ `"Cứu hỏa [Q]"` / `"Khiên [E]"`, không còn bị cắt thành `"Khiê"`.
3. **[FloatingText.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/FloatingText.cs):**
   - Thêm cơ chế chống chồng chữ `_recentSpawns` (tự tách dọc `+0.42f` khi nhiều chữ bật trong `0.5s` trong bán kính `1.2` units), giảm `characterSize = 0.066f`, và thêm child `Shadow` màu đen mờ (`sortingOrder = 499`) mờ dần đồng bộ.
4. **[UnitStats.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/UnitStats.cs):**
   - Thay cả 2 chỗ `SetTint(Color.blue)` (trong `ApplyChaotic` và sau hit-flash trong `Update`) bằng tím nhạt `new Color(0.82f, 0.55f, 1f, 1f)` để không làm đen tuyền nhân vật Spine như `Trâu Tre`.
5. **[HeroSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/HeroSkillController.cs) & [PetSkillController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PetSkillController.cs):**
   - Chuyển cả `MermaidHypnosisZone` (`sortingOrder=4`) và `FireTrailPatch` (`sortingOrder=5`) xuống layer `"Ground"` (nằm dưới tường và nhân vật).
   - Nâng cấp `MermaidHypnosisZone` thành vòng sóng đồng tâm phát sáng (`fill alpha 0.14`, `ring alpha 0.72`) và `FireTrailPatch` thành gradient lửa radial 3 tầng vàng→cam→đỏ trong suốt có nhịp rung nhẹ.
6. **[VisualPolishFix1Builder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/VisualPolishFix1Builder.cs):**
   - Đã chạy menu `BoomBa/Fix/Apply Visual Fix 01`: import đủ 11/11 `consume_{18,38..47}.png` dạng `Single Sprite`, gán vào `LobbyScene.unity` & `BattleScene.unity`, và dời `BottomChatBox` từ `y=-285` lên `y=-225` nằm gọn phía trên 4 nút dock Sảnh.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **`PopupChooseEquip` (Lobby)** | **PASS** | `items=11/11`, `matchedIcons=11/11` (`consume_{18,38..47}`), `cols=6`, thấy rõ `#47 Thuốc giải`. |
| 2 | **`BattleHUD` `[Q]/[E]`** | **PASS** | `ico=(consume_18, consume_39)`, `badges=('Cứu hỏa [Q]', 'Khiên [E]')` không cắt chữ. |
| 3 | **`MermaidHypnosisZone` & `FireTrailPatch` & `ApplyChaotic`** | **PASS** | `zoneLayer=Ground`, `fireLayer=Ground`, `chaotic=True`, `tint=(0.82, 0.55, 1.00)` (không đen). |
| 4 | **`FloatingText` anti-overlap & Shadow** | **PASS** | `dy12=0.42`, `dy23=0.42`, `shadows=True` cho cả 3 text. |
| 5 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [VISUALFIX01_lobby_choose_equip_11_icons.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/VISUALFIX01_lobby_choose_equip_11_icons.png) (sao lưu tại [_handoff/03_done/screenshots/VISUALFIX01_lobby_choose_equip_11_icons.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VISUALFIX01_lobby_choose_equip_11_icons.png))
- [VISUALFIX01_battle_vfx_hud_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/VISUALFIX01_battle_vfx_hud_clean.png) (sao lưu tại [_handoff/03_done/screenshots/VISUALFIX01_battle_vfx_hud_clean.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VISUALFIX01_battle_vfx_hud_clean.png))
