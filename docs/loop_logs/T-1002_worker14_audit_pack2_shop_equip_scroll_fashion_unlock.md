# T-1002 — Worker 14 (worker14/gpt-6.3-astra) — audit_pack2_shop_equip_scroll_fashion_unlock
- Exit: `0` | Duration: `542.8s` | ToolCalls: `6` | Retries: `0` | Tokens: `in=62102, out=2972`

**Kết quả kiểm tra tĩnh, chỉ đọc** — không sửa file và không gọi Unity. `MetaBomb_Exported` không xuất hiện trong đường dẫn tìm được ở repo này, nên không thể đối chiếu trực tiếp với bản export đó; phần dữ liệu avatar dưới đây đối chiếu hai bản `set_avatar.txt` đang có trong `Assets`.

## 1. Cửa hàng thiếu khung từng vật phẩm

- `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs:502–510` tạo nền thẻ bằng `shopItemBgSprite`. Sprite này được gán ở `Assets/_Project/Editor/UI03ShopUpgradeBuilder.cs:178–184` từ `common/background/bgr_content_15.png`.
- Khung riêng quanh icon được tạo ở `ShopAndSellPanelController.cs:524–531`: lấy `rankBorderSprites[rank - 1]` làm `Image` của `ItemReward`, rồi đặt icon làm con.
- Nguyên nhân có thể kết luận từ code: khung icon chỉ hiện nếu `rankBorderSprites` có sprite hợp lệ. Nếu trường này chưa được wire trong scene hoặc sprite load thất bại thì `bImg.sprite` là `null`, nên không có khung. Mặt khác, nền thẻ `bgr_content_15.png` được chỉ định rõ là nền cho **toàn thẻ**, không thay thế khung icon.
- Asset khung gốc dùng chung: `Assets/BoomBaAssets/UI_Original/common/border/round_border1.png` đến `round_border5.png`; builder gán chúng ở `Assets/_Project/Editor/UI03ShopUpgradeBuilder.cs:394–400`. Asset khung avatar riêng cũng có `Assets/BoomBaAssets/UI_Original/avataricon/avatar_border.png`.
- **Cách sửa:** kiểm tra scene đã lưu có `rankBorderSprites` được gán và các sprite trên load thành công; bảo đảm mỗi item có `Image` khung khác null trước khi thêm icon. Nếu playtest cho thấy thiếu **toàn bộ nền thẻ** chứ không chỉ viền icon, kiểm tra tương tự `shopItemBgSprite` ở dòng 508.

## 2. Tab Trang bị thiếu viền ô; preview có viền nét đứt

- `Assets/_Project/Editor/UI09EquipCardsBuilder.cs:50–75` wire sprite nền thẻ và các tài nguyên card; `Assets/_Project/Scripts/UI/EquipPanelController.cs:509–515` chọn nền thẻ theo trạng thái sở hữu. Đây là nền card, không phải một lớp viền độc lập cho mọi ô.
- Bomb có lớp viền rank được tạo tường minh tại `EquipPanelController.cs:655–660`. Các card Hero/Pet/Skin lại dựa vào sprite nền `bgr_content_6`, `bgr_content_6_hide`, `bgr_round_4`, `bgr_round_6`; nếu mong muốn là **viền rank quanh icon từng item**, các nhánh tương ứng chưa thêm lớp giống Bomb. `UI02EquipPopupBuilder.cs:241–247` wire rank border cho controller, nhưng wire tài nguyên một mình không tạo viền.
- `Assets/_Project/Editor/UI02EquipPopupBuilder.cs:111–118` dựng Spine preview; `EquipPanelController.cs:298–365` cập nhật preview. Trong đoạn code được kiểm tra không thấy tạo viền nét đứt quanh nhân vật. Có các sprite `focusItem0Sprite`/`focusItem2Sprite` được wire ở `UI09EquipCardsBuilder.cs:69–70` và dùng cho card/tick tại `EquipPanelController.cs:680–681`, `1223+`, nhưng chưa có bằng chứng tĩnh rằng chúng tạo viền nét đứt quanh preview. Cần kiểm tra hierarchy/asset scene xuất từ `MetaBomb_Exported` để xác định chính xác đối tượng nét đứt.
- **Cách sửa:** thêm lớp `Image` dùng sprite viền thích hợp vào card Hero/Pet/Skin nếu yêu cầu viền rank; truy vết đối tượng preview nét đứt trong scene/export rồi xóa hoặc tắt đúng `Image`/child đó. Không nên gỡ `focusItem*` hàng loạt vì chúng còn dùng cho trạng thái card.

## 3. ScrollRect giật lên đầu khi chọn item

- **Nguyên nhân trực tiếp:** `Assets/_Project/Scripts/UI/EquipPanelController.cs:282–294`. Mỗi lần refresh, code destroy toàn bộ child của content, dựng lại card theo tab, rồi gán `scrollRect.verticalNormalizedPosition = 1f` tại dòng 294.
- Chọn item kích hoạt refresh trong callback, ví dụ Hero `EquipPanelController.cs:529–530`, Bomb `646–648`, Pet `747–748` / `820–821`, Skin `958–959`. Vì vậy thao tác chọn item sau khi cuộn sẽ xóa card và reset vị trí về đầu.
- **Cách sửa:** bỏ reset vô điều kiện; lưu `verticalNormalizedPosition` trước khi rebuild và phục hồi sau khi layout hoàn tất, hoặc chỉ reset khi người dùng đổi tab/lần đầu mở tab. Nếu đổi selection chỉ cập nhật preview/trạng thái selected, ưu tiên cập nhật card hiện có thay vì destroy/recreate toàn bộ content.

## 4. Tab Thời trang / Avatar lỗi hoặc thiếu item

- `Assets/BoomBaAssets/Database/set_avatar.txt` và `Assets/StreamingAssets/BoomBaAssets/Database/set_avatar.txt` đều parse thành **114** entry. Phân bố `characterId`: 1:24, 2:17, 3:13, 4:22, 5:19, 6:12, 7:7. Hai bản dữ liệu khớp số lượng/phân bố; không thấy dấu hiệu thiếu entry trong hai file.
- `Assets/_Project/Scripts/Core/CosmeticBonusManager.cs:68–78` chỉ đọc file tại thư mục do `BoomBaAssetPaths.ResolveAssetDir("Database")` trả về; lỗi parse bị catch và chỉ ghi warning. Cần xác nhận path resolve thực tế lúc chạy, vì hai file trên không đảm bảo runtime đang đọc đúng bản.
- `Assets/_Project/Scripts/UI/EquipPanelController.cs:899–907` lọc danh sách theo `characterId == SelectedHeroId`, nên hiển thị **skin của nhân vật hiện hành**, không phải toàn bộ 114 skin cùng lúc. Đây là lời giải thích chính xác cho “thiếu nhiều item” khi người test mong thấy đủ 114 trong một tab.
- Fallback ở `EquipPanelController.cs:909–915` chỉ lấy tối đa 20 entry đầu nếu không tìm thấy skin cho hero; fallback này cũng có thể che lỗi mapping `characterId`.
- Icon skin lấy bằng `fullRoster.GetHeroIcon(sk.id)` ở `EquipPanelController.cs:974–978`, dù comment nói đây là `set_avatar.id`, còn data có cả `id` và `imageId` tại `CosmeticBonusManager.cs:12–15`. Nếu asset icon được đánh ID theo `imageId`, lookup theo `id` sẽ trả null và chỉ rơi về portrait hero, không hiển thị artwork skin.
- `CosmeticBonusManager` không có `IsSkinOwned`/`IsAvatarOwned`; ownership nằm ở `EquipPanelController.cs:457`, key `BoomBa_SkinOwned_{id}`.
- **Cách sửa:** xác nhận runtime resolve đúng `set_avatar.txt`; quyết định UX là lọc theo hero hay hiển thị cả 114; kiểm tra mapping sprite của roster để dùng đúng trường `id` hoặc `imageId`; log rõ parse count và asset lookup miss thay vì chỉ fallback âm thầm.

## 5. Mở khóa toàn bộ để test

Các hàm sở hữu tìm được đều ở `Assets/_Project/Scripts/UI/EquipPanelController.cs`:

| Nhóm | File:Line | Mặc định hiện tại |
|---|---|---|
| Nhân vật | `EquipPanelController.cs:447` | `heroId <= 4` |
| Pet | `EquipPanelController.cs:450` | `petId <= 6` |
| Trang phục | `EquipPanelController.cs:457` | `skinId <= 2` |
| Bom | `EquipPanelController.cs:590` | `bombId <= 25` |

`PlayerEconomy.cs` không có các hàm `Is*Owned` được yêu cầu; `CosmeticBonusManager.cs` cũng không định nghĩa chúng. Shop gọi các hàm ở `EquipPanelController` (`ShopAndSellPanelController.cs:345, 379, 409`).

**Cách mở khóa test mà không đổi code ownership:** đặt PlayerPrefs `BoomBa_HeroOwned_{id}=1` cho 7 hero, `BoomBa_PetOwned_{id}=1` cho 11 pet, `BoomBa_BombOwned_{id}=1` cho đủ ID bom trong DB (comment hiện ghi 67, yêu cầu test nêu 69 nên cần xác nhận danh sách DB thực tế), và `BoomBa_SkinOwned_{id}=1` cho toàn bộ 114 `set_avatar.id`. Đọc ID từ DB thay vì giả định liên tục nếu ID có khoảng trống.
