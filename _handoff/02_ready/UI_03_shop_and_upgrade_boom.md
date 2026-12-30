# UI_03 (MÀN 3: CỬA HÀNG & NÂNG CẤP BOM) — Dựng `PopupShop`, `PopupUpgradeBoom`, `PopupBuyItem` & `PopupSellItem` Chuẩn Tọa Độ YAML Gốc

> **Nguồn đối chiếu gốc đã trích xuất từ APK (`MetaBomb_Exported` — tỉ lệ gốc `1136×640`, scale mượt lên `1280×720`):**
> - `Resources/prefabs/shopscene/PopupShop.prefab` & `ShopItem.prefab`
> - `Resources/prefabs/shopscene/PopupUpgradeBoom.prefab`
> - `Resources/prefabs/shopscene/PopupBuyItem.prefab` & `PopupSellItem.prefab`
> - **Cấm tuyệt đối:** KHÔNG copy `.prefab`, `.meta`, `.asset`, `.mat`, hay `.cs` cũ vào `BoomBa`. Chỉ dùng PNG sạch & dựng UI mới trong C# Unity 6 (`URP 2D`).

---

## 1. Asset Đã Kiểm Chứng 100% Có Sẵn + 3 PNG Cần Copy Thêm
- **Đã có sẵn trong `BoomBa/Assets/BoomBaAssets/UI_Original/`:**
  - Nền & Khung: `common/background/{bgr_round_1,bgr_round_2,bgr_content_1,bgr_content_2,bgr_content_3,bgr_content_5,bgr_content_10,bgr_content_15,bgr_label_1,bgr_lable}.png`, `equipscene/Rounded.png`, `shopscene/shop-roof.png`, `shopscene/material/{panel_left,panel_gadget,Lucky_Slot}.png`.
  - Tab & Nút: `common/tab/{tab_3_on,tab_3_off,tab_4_on,tab_4_off}.png`, `common/button/{btn_close_1,btn_type1_1,btn_type1_4,btn_plus,btn_minus}.png`, `equipscene/btn_join.png`.
  - Icon & Viền: `common/icon/{gold,gem,energy,atomic,icon_boss,icon_medal,icon_vip,bom,power,speed}.png`, `common/{Icon_Gold,item_gold,out-of-stock,not-for-sale}.png`, `common/border/{round_border1,round_border5}.png`, `common/other/bgr_lvl_1.png`, `avataricon/avatar_border.png`, `common/progress/{progress_bar,progress_bar1,progress_bar2,progress_bar3}.png`, `selectcharacter/{active1,active2}.png`, `luckyspin/star.png`, và `PlayerBGR.png`, `Add_Btn.png` (đã có trong `UI_Original/lobby_icons/`).
- **Copy thêm PNG sạch từ `MetaBomb_Exported` (nếu chưa có trong `BoomBa/Assets/BoomBaAssets/UI_Original/`):**
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_round.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_round.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/effect/mask_ui.png` → `Assets/BoomBaAssets/UI_Original/effect/mask_ui.png`
  - `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/consume/consume_5.png` (và các `consume_*.png` đang dùng trong Shop) → `Assets/BoomBaAssets/UI_Original/consume/`

---

## 2. Bảng Tọa Độ YAML Gốc — `PopupShop` & `ShopItem` (Mái Hiên Cửa Hàng + Tab Dọc Trái + Lưới 2 Cột)

### A. Khung `PopupShop` (`1136×640` gốc)
- `BgrPopup`: stretch full `(0,0)-(1,1)`, màu `#000000` (`a=0.78`), click nền để đóng.
- `Content/Panel`: `pos=(50, -20)`, `size=(930, 600)`, sprite = `common/background/bgr_round_2.png` (`Sliced`).
- **`Roof` (Mái hiên đỏ trắng đặc trưng Boom Bá):** `anchor=(0.5, 1.0)`, `pos=(0, 30)`, `size=(978, 140)`, sprite = `shopscene/shop-roof.png` (`Simple`).
  - Bên trong `Roof/Group` (`pos=(0, -22.5)`): thanh tiền tệ `Gold` (`200×48`, `PlayerBGR.png` + `gold.png` `56×55` + `Add_Btn.png` `56×55`) và `Gem` (`200×48`, `PlayerBGR.png` + `gem.png` `56×55` + `Add_Btn.png` `56×55`), font trắng `22pt`.
- `Close`: `anchor=(1, 1)`, `pos=(-45, -105)`, `size=(64, 66)`, sprite = `common/button/btn_close_1.png`.
- **Thân `shop`:** `anchor=(0.5, 0.0)`, `pos=(0, 15)`, `size=(855, 510)`, sprite = `common/background/bgr_content_10.png` (`Sliced`).
  - `round` (Lưới cuộn sản phẩm): stretch `(0,0)-(1,1)` với `pos=(0, -15)`, `size=(-30, -90)`, sprite = `equipscene/Rounded.png` (`Tiled`).
  - `Viewport` (`mask_ui.png`) chứa `gridGroup` (`GridLayoutGroup`, **2 cột**, `cellSize=(350, 150)`, `spacing=(16, 12)`).
  - Thanh đáy `Refresh` (`anchor=(0.5, 0)`, `height=75`): hiện nhãn `"Tự động làm mới:"` (`#886F57`, `22pt`) + đồng hồ `#FF0000` + nút `"Làm mới"` (`175×50`, `equipscene/btn_join.png` `Sliced`, icon `gem.png`) hoặc nhãn `"Túi đồ của bạn"` (`25pt`, `#886F57`) khi ở tab Thanh lý.
- **Cột Tab dọc bên trái (`Scroll View`):** `anchor=(0, 0)-(0, 1)`, `pos=(70, 0)`, `width=220`, chứa các nút tab dọc dùng `common/tab/tab_4_on.png` (đang chọn) & `tab_4_off.png` (chưa chọn), chữ trắng `22pt` (`pos=(-32.5, -5)`):
  - Các tab: **Tiêu hao**, **Bom**, **Nhân vật**, **Thú cưng**, **Phụ kiện**, **Thanh lý** (nối thẳng vào logic `ShopAndSell` đã làm ở `P13`).

### B. Thẻ `ShopItem` (`350×150`, `bgr_content_15.png` `Sliced`)
- `ItemReward`: `anchor=(0, 0.5)`, `pos=(10, 0)`, `size=(100, 100)`:
  - `Mask` (`mask_round.png`) chứa icon vật phẩm + `Border` (`round_border1..5.png`) + `Qty` (`17pt` trắng, đáy) + `Level` (`47×46`, `bgr_lvl_1.png`, `anchor=(1,0)`, `pos=(-18, 9.9)`, chữ trắng `20pt`).
- `vGroup` (Phải, `pos=(-7, -20)`, `size=(-122, -27)`):
  - `Name`: chữ trắng đậm `22pt`.
  - `hGroup`: nhãn `"Mua"` (`18pt`) + khung giá `bgr_label_1.png` (`Sliced`) gồm `PriceType` (`gold.png`/`gem.png`, `46.7×45.8`) + `Cost` (`22pt`, màu nâu `#544331`).
- Huy hiệu `Vip` (khi cần VIP): `anchor=(0, 1)`, `pos=(35, 0)`, `size=(82, 60)`, `icon_vip.png` + chữ `#63350B` `24pt`.
- Ruy-băng góc trên phải (`147×71`, `anchor=(1,1)`): `out-of-stock.png` (`"HẾT HÀNG"`) / `not-for-sale.png`.

---

## 3. Bảng Tọa Độ YAML Gốc — `PopupUpgradeBoom` (Bàn Rèn Nâng Cấp Bom & Phụ Kiện)
- `BgrPopup`: đen `#000000` (`a=0.94`).
- `Top_Bar` (`anchor=(0.5, 1)`, `pos=(0, -5)`): 3 ô `Stamina` (`energy.png`), `Gold` (`gold.png`), `Diamond` (`gem.png`), mỗi ô `156×39` nền `PlayerBGR.png` + `Add_Btn.png` (`48×48`).
- `Content`: `pos=(0, -26)`, `size=(1028, 544)`, sprite = `common/background/bgr_round_1.png` (`Sliced`).
- `Button_Close`: `anchor=(1, 1)`, `pos=(-13, -21)`, `size=(64, 66)`, `btn_close_1.png`.
- **Cột Trái `Upgrade` (`360×518`):** nền `shopscene/material/panel_left.png`.
  - `slot` (`pos=(0, 77)`, `size=(300, 300)`):
    - `ItemUpgrade`: `pos=(0, -32.1)`, `size=(100, 80)`, `scale=(1.2, 1.2)` — hiện **Spine `SkeletonGraphic`** của Bom đang chọn (đảm bảo `pmaVertexColors = false`).
    - 3 ô nguyên liệu bên dưới: `Meterial_0` (`pos=(-101, -130)`), `Meterial_1` (`pos=(5, -130)`), `Meterial_2` (`pos=(103, -130)`), mỗi ô `80×80`, viền `avataricon/avatar_border.png`, số lượng `15pt` màu `#25A79C` (`pos=(0, -24)`).
    - Ô **`BuaMayMan` (Đá may mắn):** `pos=(-128.3, 129.7)`, `size=(100, 100)`, nền `shopscene/material/Lucky_Slot.png`, chữ `"Bùa may mắn"` (`16pt`), icon `consume/consume_5.png` (`89×89`) + `round_border1.png`.
    - VFX `Animation`: `pos=(0, -75.9)` (Spine `bomb_upgrade` đã có từ `P07`).
  - 3 dòng thông số đáy (nhãn vàng `#FFD50F` `15pt` + hộp nền `bgr_lable.png` + giá trị trắng `16pt`):
    - `CurrLvl`: `pos=(-119, -141)` (`"Cấp hiện tại:"` + hộp `100×35` tại `+101.4`)
    - `Percent`: `pos=(-129, -180)` (`"Tỉ lệ:"` + hộp `100×35` tại `+113`)
    - `Gold`: `pos=(-129, -226)` (`"Giá:"` + hộp `165×35` tại `+81`, kèm `Icon_Gold.png` `25×25`)
  - Nút **`Nâng cấp`**: `pos=(105, -223)`, `size=(137, 52)`, sprite = `common/button/btn_type1_4.png`, chữ trắng `20pt`.
- **Chế độ Nâng cấp Phụ kiện (`Gadget` panel trái `360×512`):** nền `shopscene/material/panel_gadget.png`, `ItemUI` (`100×100`, `anchor=(0.5,1)`, `pos=(0,-136.9)`), nhãn vàng `#EAC416`, nút `Upgrade` (`135×50`, `btn_type1_4.png`).
- **Cột Phải `Main` (`width=620`):**
  - `TabGroup` (`anchor=(0, 1)`, `pos=(0, -30)`): 2 tab ngang `159×63` (`tab_3_on.png` / `tab_3_off.png`, chữ `#353434` `22pt`): **`Nâng cấp Bom`** & **`Nâng cấp Phụ kiện`**.
  - Nền `Brg_Content`: `pos=(0, -22)`, `size=(620, 468)`, `bgr_content_1.png` (`Sliced`).
  - `Scroll_Boom` (trên): `pos=(0, 54)`, `size=(607, 292.3)`, `bgr_content_2.png` (`Sliced`) — danh sách Bom đang sở hữu.
  - `Scroll_Inventory` (dưới): `pos=(0, -175)`, `size=(607, 150)`, `bgr_content_5.png` (`Sliced`) — nhãn `"Nguyên liệu của bạn:"` (`pos=(-177, -10)`, `20pt`) + lưới nguyên liệu đá nâng cấp.

---

## 4. Bảng Tọa Độ YAML Gốc — `PopupBuyItem` (`700×525`) & `PopupSellItem` (`700×500`)
- Khung ngoài: `bgr_round_1.png` (`Sliced`) → `Panel` (`-40, -35`, `bgr_content_1.png`) → `Item` (`pos=(0, -23)`, `size=(-24, -101)`, `bgr_content_2.png`).
- Góc trên trái: `ItemReward` (`100×100`, `pos=(27, -25)` với Buy / `(35, -25)` với Sell).
- Bên phải (`vGroup`, `pos=(150, -25)`, `width=470`): Tên (`22pt`, `#000000`), Mô tả (`20pt`, `#555555`), bộ tăng giảm số lượng (`btn_minus.png` + hộp `bgr_content_3.png` + `btn_plus.png`), và hộp `Total` (`bgr_content_3.png` + `gold.png`/`gem.png` `40×40` + số tiền trắng `20pt`).
- Khi mua Nhân vật (`Character` mode): hiện `Spine` (`scale=1.5`) bên trái + 3 thanh `Bomb / Power / Speed` (`191×15` dùng `progress_bar{,1,2,3}.png` + `active1/active2.png`).
- Nút xác nhận đáy (`anchor=(0.5, 0)`, `pos=(0, 7)`, `size=(170, 66)`, `btn_type1_1.png`, chữ trắng `25pt`): **`Mua`** / **`Bán`**.
- Nút `Close`: `anchor=(1, 1)`, `size=(64, 66)`, `btn_close_1.png`.

---

## 5. Tiêu Chí Nghiệm Thu & Ảnh Xác Minh Bắt Buộc
1. Nối nút **`Cửa hàng`** (`shop.png` ở Dock phải Sảnh) mở `PopupShop` mới; nút **`Nâng cấp`** (`upgrade.png` ở Dock đáy Sảnh) mở `PopupUpgradeBoom` mới. Bấm mua/bán một món mở `PopupBuyItem`/`PopupSellItem` tương ứng và cập nhật `Gold/Gem` thật.
2. `Unity Console = 0 errors`.
3. Chụp 2 ảnh xác minh ở Play Mode lưu tại `Assets/Screenshots/`:
   - `ui03_popup_shop.png` (mở `PopupShop` thấy rõ mái hiên `shop-roof.png`, tab dọc `tab_4_on/off`, lưới 2 cột `ShopItem`).
   - `ui03_popup_upgrade_boom.png` (mở `PopupUpgradeBoom` thấy rõ bàn rèn `panel_left.png`, Spine Bom, 3 ô nguyên liệu + `Lucky_Slot`, lưới Bom & Nguyên liệu bên phải).
4. Viết báo cáo ngắn tại `_handoff/03_done/UI_03_report.md` và cập nhật `UI_03` → `DONE` trên `00_BOARD.md`.
