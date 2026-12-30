# Báo cáo hoàn thành UI_03 (Màn 3: Cửa Hàng & Nâng Cấp Bom)

- **Trạng thái:** `DONE`
- **Unity Console:** `0 errors`
- **2 Ảnh xác nhận:**
  1. [ui03_popup_shop.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui03_popup_shop.png)
  2. [ui03_popup_upgrade_boom.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/ui03_popup_upgrade_boom.png)

## 1. Hạng mục đã triển khai
- Copy sạch PNG: `effect/mask_round.png`, `effect/mask_ui.png` và 69 icon `consume_*.png` vào `Assets/BoomBaAssets/UI_Original/`.
- **`PopupShop` & `PopupBuyItem`/`PopupSellItem`** ([ShopAndSellPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs)):
  - Khung `bgr_round_2.png` + mái hiên đỏ-trắng `shop-roof.png` + thanh tiền `Gold/Gem` + 6 tab dọc bên trái (`Tiêu hao / Bom / Nhân vật / Thú cưng / Phụ kiện / Thanh lý`, `tab_4_on/off`) + lưới 2 cột `ShopItem` (`350×150`, `bgr_content_15.png`) + thanh đáy `Tự động làm mới` & nút `Làm mới`.
  - Modal `PopupTradeModal` (`700×500`, `btn_minus`/`btn_plus`, cập nhật `Gold/Gem` thật khi mua/bán).
- **`PopupUpgradeBoom`** ([UpgradePanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/UpgradePanelController.cs)):
  - Cột trái bàn rèn `panel_left.png` / `panel_gadget.png`, Spine `SkeletonGraphic` Bom sống động, `Lucky_Slot` Bùa may mắn (`consume_5.png`), 3 ô nguyên liệu, 3 hàng `Cấp hiện tại / Tỉ lệ / Giá` + nút `Nâng cấp` (`btn_type1_4.png`).
  - Cột phải 2 tab `Nâng cấp Bom` / `Phụ kiện` (`tab_3_on/off`), lưới 15 Bom `Scroll_Boom` có viền rank & huy hiệu sao xanh `bgr_lvl_1.png`, và khay `Nguyên liệu của bạn:` `Scroll_Inventory`.
- Editor Tool: [UI03ShopUpgradeBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI03ShopUpgradeBuilder.cs) (`BoomBa/UI_03/Build PopupShop & PopupUpgradeBoom`).

## 2. Kiểm thử Play Mode
- Bấm mua 1 món trong `PopupShop` mở `PopupBuyItem` (`BuyModal=True`), xác nhận mua trừ đúng `Gem: 775 -> 765`.
- Mở `PopupUpgradeBoom` hiển thị sống động Spine Bom, 15 Bom & 6 nguyên liệu, **`Unity Console = 0 errors`**.
