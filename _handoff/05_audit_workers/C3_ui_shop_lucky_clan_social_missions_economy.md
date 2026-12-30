# Audit Report C3 (ui_shop_lucky_clan_social_missions_economy)
- Worker: `worker15/gpt-6.3-astra` | Exit: `0` | Duration: `475.8s` | ToolCalls: `8` | Retries: `1` | Tokens: `in=67033, out=5473`

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity ước tính: 48%.** Đây là điểm audit theo phạm vi C3, không phải điểm build/playtest.

Đã có nhiều phần khung và luồng UI tương ứng: Shop/Thanh lý, nâng cấp, spin/slot, clan/war-clan, chat, bạn bè/kết hôn, nhiệm vụ, quà 7 ngày, thư, VIP và QuickMenu. Các DB C3 được kiểm tra đều có bản trong project hiện tại tại `Assets/BoomBaAssets/Database/` (ví dụ `item_consume.txt`, `thanhly.json`, `slot_machine.txt`, `material.json`, `clan_config.json`, `item_marries.txt`, `vip_benefit.txt`, `rank.txt`, `quick_menu.json`). Nhiệm vụ có nối tiến trình cho trận thắng/chơi, đặt bom, diệt quái và nâng cấp: `GameManager.cs:457-458`, `BombManager.cs:98`, `MonsterController.cs:304`, `PlayerEconomy.cs:232,286,304,317`.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI (P0 / P1 / P2)

- **[P1] Giftcode chấp nhận chuỗi bất kỳ và cấp vàng cục bộ** | Mảng: `Logic/Economy`
  - **Game gốc:** `PopupGiftCode.cs` (Assembly-CSharp gốc) là luồng giftcode trong game online; không có bằng chứng trong code gốc rằng nhập chuỗi tùy ý sẽ được thưởng offline. Không thể chứng minh giá trị mã hợp lệ chỉ từ export.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/UI/SettingsPopupController.cs:118-132`: với mọi chuỗi không rỗng chưa có trong PlayerPrefs, code đánh dấu đã dùng rồi gọi `PlayerEconomy.AddGold(50000)`; không có danh sách mã hợp lệ hoặc xác minh server.
  - **Cách sửa chuẩn gốc:** Chỉ ghi nhận và trao thưởng sau khi mã được xác thực từ nguồn dữ liệu/server có thẩm quyền; không coi mọi chuỗi mới nhập là mã hợp lệ.

- **[P1] VIP hiển thị 8 quyền lợi nhưng chỉ có logic nhận vàng giả lập** | Mảng: `Logic/Economy`
  - **Game gốc:** `vip_benefit.txt` có dữ liệu 8 trường quyền lợi, ví dụ VIP 1 ở dòng 16-26 gồm `numBuyGold`, `numBuyEnergy`, `bonusEnergyMax`, `numMaxFriends`, lượt hồi sinh/map/reset và `gift`.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/UI/VipBenefitPanelController.cs:105-116` chỉ render 8 dòng mô tả. `:128-149` claim chỉ cộng vàng (fallback `50000 * vipLevel`, hoặc lấy phần tử gift đầu tiên nếu `gift[0] == 1`), rồi đánh dấu claimed trong PlayerPrefs; không áp dụng hạn mức mua, thể lực, bạn bè, hồi sinh hay lượt map. Mốc VIP lại tính từ tổng Gem đã tiêu cục bộ (`:68-77`).
  - **Cách sửa chuẩn gốc:** Tách quyền lợi theo dữ liệu VIP và nối từng quyền lợi vào hệ thống tương ứng; không mô tả quyền lợi là đã áp dụng khi chỉ có UI.

- **[P1] Clan và Bang Chiến đang là mô phỏng cục bộ, không đồng bộ dữ liệu gốc** | Mảng: `Logic`
  - **Game gốc:** `MapWarClanSceneController.cs:70-75,158-160,211-223` lấy trạng thái/phòng qua session (`RoomPreviewWarClan`, `GetStatusMapWarClan`) và dựng lãnh thổ theo dữ liệu trả về; `clan_config.json:1-10` định nghĩa sức chứa và EXP theo cấp.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Core/ClanManager.cs:50-67,216-224,353-365` tạo clan, điểm lãnh thổ/thưởng bằng PlayerPrefs và giá trị hardcode; `:369-396` tạo bảng xếp hạng từ danh sách AI cố định. `WarClanMapController.cs:122-125` còn hiển thị thưởng/EXP hardcode; `:160-169` đưa nút vào battle cục bộ.
  - **Cách sửa chuẩn gốc:** Đọc cấu hình clan từ DB và đưa trạng thái clan/chiến, điểm, thưởng, xếp hạng qua cùng nguồn dữ liệu có thẩm quyền; không trình bày danh sách AI/điểm giả lập như trạng thái bang chiến thật.

- **[P1] Mua bán/xã hội vẫn dùng trạng thái local thay cho luồng online gốc** | Mảng: `Logic/Economy`
  - **Game gốc:** `PopupSellItem.cs:180-204` chỉ xử lý bán qua callback; `PopupShopController.cs:205-207,297-299` dựng item từ dữ liệu shop và callback thành công; `PopupChat.cs:230-272` gửi chat qua session. Các luồng này dựa trên dữ liệu/trả lời server, không phải thao tác ví local đơn thuần.
  - **BoomBa hiện tại:** `ShopAndSellPanelController.cs:315-328,347-349,378-407,435-477` trừ/cộng tiền và sở hữu bằng `PlayerEconomy`/PlayerPrefs. `FriendsAndMarryController.cs:242-253,280-289` gọi các thao tác SocialManager cục bộ, không có callback đồng bộ server như bản gốc.
  - **Cách sửa chuẩn gốc:** Mọi giao dịch phải kiểm tra sở hữu/số dư và chỉ cập nhật ví/kho sau khi thao tác thành công; nếu bản hiện tại cố ý chạy offline, ghi rõ trạng thái mô phỏng để không nhầm là parity online.

- **[P2] Tỷ lệ/quà quay và slot đang tự sinh, không lấy bảng kết quả từ cấu hình/server gốc** | Mảng: `Logic/Economy`
  - **Game gốc:** `PopupLuckySpin.cs:133-144` gửi yêu cầu `session.Spin()`; kết quả nhận và parse ở `:201-212`. `SlotMachineScript.cs:220-230,287-290` dựng kết quả ba cuộn từ dữ liệu trả về. DB gốc có `slot_machine.txt` (dòng 1 trở đi).
  - **BoomBa hiện tại:** `LuckySpinPanelController.cs:68-79` tự random ô; `:117-120` tự cộng thưởng. `SlotMachinePanelController.cs:130-155` tự random ba symbol.
  - **Cách sửa chuẩn gốc:** Dùng bảng thưởng/xác suất có nguồn xác thực và thống nhất kết quả với dữ liệu gốc; không coi random client là kết quả quay chuẩn server.

- **[P2] Nâng cấp đang dùng công thức/tỷ lệ nội bộ, chưa chứng minh khớp dữ liệu gốc** | Mảng: `Logic/Economy`
  - **Game gốc:** `UpgradeBoomController.cs:231-232` lấy chi phí từ `BombConstant.GoldUpgradeBomb(rank, level + 1)`; luồng nâng cấp quản lý vật liệu/xác suất trong controller.
  - **BoomBa hiện tại:** `PlayerEconomy.cs:161-165` dùng công thức chi phí Hero/Pet và DB chi phí bom riêng; `:290-304` dùng xác suất mặc định do UI truyền vào. `UpgradePanelController.cs:308-310` đặt chance 85% hoặc 100% nếu dùng lucky charm.
  - **Cách sửa chuẩn gốc:** Đối chiếu đủ bảng chi phí, vật liệu và xác suất với dữ liệu gốc cho từng rank/level; hiện có bằng chứng project đang dùng 85%/100% do code đặt, chưa có bằng chứng các giá trị này khớp DB gốc.

- **[P2] Nhiệm vụ Daily có thể phát Gem thưởng hardcode ngoài dữ liệu quà ngày** | Mảng: `Logic/Economy`
  - **Game gốc:** `ItemGift7Day.cs:18-21` hiển thị reward parse trực tiếp từ `model.bonus`; `MissionControl.cs:70-72` nạp danh sách quà 7 ngày từ DB/model.
  - **BoomBa hiện tại:** `PlayerEconomy.cs:341-360` lấy gold từ DB nhưng tự gán thêm `50 Gem` cho ngày thứ 4 trở đi (`:357`), không đọc loại/số lượng reward Gem từ `login_7_days.json`.
  - **Cách sửa chuẩn gốc:** Trao đúng toàn bộ reward theo từng phần tử `bonus` trong dữ liệu ngày; không thêm Gem theo chỉ số ngày nếu DB không khai báo.

- **[P2] API trừ tiền coi chi phí 0/âm là giao dịch thành công** | Mảng: `Logic/Economy`
  - **Game gốc:** Các thao tác shop/upgrade gốc đi qua request/callback (`PopupShopController.cs:297-299`, `UpgradeBoomController.cs`); không có bằng chứng chi phí âm được coi là hợp lệ.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Core/PlayerEconomy.cs:188-204`: `TrySpendGold` và `TrySpendGem` trả `true` ngay khi `amount <= 0`; Gem cũng tăng `TotalGemSpent` chỉ với amount dương.
  - **Cách sửa chuẩn gốc:** Từ chối chi phí âm; với chi phí bằng 0 chỉ cho phép nếu thao tác tương ứng thực sự có giá 0. Kiểm tra mọi caller trước khi ghi nhận giao dịch.

- **[P2] Một số prefab gốc chưa được đưa nguyên trạng vào Assets hiện tại** | Mảng: `Asset`
  - **Game gốc:** Các prefab tồn tại trong MetaBomb, ví dụ `Resources/prefabs/shopscene/PopupUpgradeBoom.prefab`, `graftscene/PopupGraft.prefab`, `common/PopupLuckySpin.prefab`, `slotmachine/SlotMachine.prefab`, `clanscene/PopupClanCreate.prefab`, `warclanscene/PopupInfoGateWarClan.prefab`, `chat/PopupChat.prefab`.
  - **BoomBa hiện tại:** Không tìm thấy các file prefab cùng tên trong `Assets`; hiện có controller/builders C# tạo UI, ví dụ `Assets/_Project/Scripts/UI/UpgradePanelController.cs`, `LuckySpinPanelController.cs`, `WarClanMapController.cs`.
  - **Cách sửa chuẩn gốc:** Nếu mục tiêu là parity asset nguyên gốc, trích xuất/port các prefab này và đối chiếu hierarchy, sprite, listener; builder hiện tại không chứng minh prefab gốc đã được port.

## 3. Asset gốc cần trích xuất thêm (nếu có — ghi đường dẫn nguồn đầy đủ)

Các prefab gốc chưa thấy file tương ứng trong `BoomBa/Assets`:

- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/shopscene/PopupUpgradeBoom.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/graftscene/PopupGraft.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/common/PopupLuckySpin.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/slotmachine/SlotMachine.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/clanscene/PopupClanCreate.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/warclanscene/PopupInfoGateWarClan.prefab`
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/chat/PopupChat.prefab`

**Giới hạn kết luận:** Các controller có listener cho nhiều nút được kiểm tra, và DB C3 có bản trong project. Tôi không gắn lỗi “thiếu listener” cho những nút chưa thấy bằng chứng cụ thể; cũng không đọc file `.unity` theo yêu cầu.
