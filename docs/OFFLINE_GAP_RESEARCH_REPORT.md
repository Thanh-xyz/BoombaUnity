# BoomBa · Báo cáo đối chiếu ngoại tuyến với APK gốc

**Ngày 31/12/2026** · Kiểm tra tĩnh cây làm việc `BoomBa` tại HEAD `7eb9914`, gồm các thay đổi có sẵn chưa commit. Chỉ tạo báo cáo này. Không chạy Unity, Play Mode, EditMode hoặc thay đổi mã, cảnh, prefab hay tài nguyên.

## 1. Tổng quan độ hoàn thiện Offline theo M1–M6

**Hai chỗ chặn tiến trình đã xác định được bằng phép tính.** Ngay cả khi thắng hết và nhận tối ưu, còn thiếu ít nhất **160 thể lực** để qua 140 ải. Trên đường nâng Pet trong Sảnh, 10 đá ban đầu chỉ đủ đưa một Pet tới **3★**, còn dư 4 đá. Mục 3 nêu giả thiết và cách tính. Luồng 100 màn của bản 1.5.0 là một nhánh khác với 140 ải Boss.

| Module | % ước lượng | P0 | P1 | P2 | MISSING_FEATURE | Nhận xét |
|---|---:|---:|---:|---:|---:|---|
| M1 · Chiến đấu | 70% | 0 | 9 | 4 | 0 | Có đủ 10 loại ô, cần xử lý đồng hồ, bộ nút và quyền dùng đồ. |
| M2 · Vào và kết thúc trận | 50% | 0 | 1 | 4 | 3 | Có chọn Tướng và tổng kết, thiếu hướng dẫn, nhánh Level và chi tiết quà. |
| M3 · Phòng và popup | 45% | 0 | 9 | 7 | 6 | Có các màn chính, còn thiếu Túi đồ, phòng Chiến Bang và các luồng con. |
| M4 · Dữ liệu và luật | 60% | 0 | 15 | 0 | 1 | Cả hai bản sao khớp 294/294 tệp. Nhiều giao dịch bỏ qua trường quan trọng. |
| M5 · Hình và âm | 70% | 0 | 0 | 16 | 0 | Có 296/314 bộ Spine và 43/43 âm chính, còn lệch liên kết và thời điểm phát. |
| M6 · Tiến trình và lưu | 40% | 2 | 6 | 0 | 0 | Hai chỗ chặn và nhiều số dư tách rời dù tên khóa đọc/ghi phần lớn khớp. |
| **Tổng 83 phát hiện** | **≈56%** | **2** | **40** | **31** | **10** | Ưu tiên M6-01, M6-02 rồi tính đúng kết quả và kho. |

### 1.1. Cách đọc điểm và bằng chứng

Ước lượng theo mười tiêu chí mỗi nhóm, trọng số đều. Điểm 2 khi thấy đủ thành phần chính cho tiêu chí trong phạm vi kiểm tra, 1 khi chỉ có một phần, 0 khi thiếu đường sử dụng chính. Tổng điểm nhân 5 cho tỷ lệ, toàn bộ lấy trung bình không trọng số (335/6). Tỷ lệ này mô tả mức bao phủ chức năng qua mã và tài nguyên, không đo độ giống từng pixel hay tỷ lệ kiểm thử đạt. Quét hết danh mục không chứng minh mọi hành vi trong APK đã được tái hiện. Khi thiếu bằng chứng cho một chi tiết, chỉ chấm phần có thể kiểm tra.

| Nhóm | Mười tiêu chí theo thứ tự | Điểm từng tiêu chí |
|---|---|---|
| M1 | Nạp map, loại ô, bom cơ bản, HP/timer trên HUD, điều khiển, giới hạn mode, bóng cứu, kỹ năng, sinh quái, nhịp trận | 2 2 2 2 1 1 1 1 1 1 |
| M2 | Splash, chọn Tướng, ghi tên, hướng dẫn, Level, phân kết quả, sao, cúp, liệt kê quà, điều hướng | 1 1 2 0 0 2 1 2 0 1 |
| M3 | Sảnh, tab trang bị, bảng hệ, UFO, phòng đội/chọn đồ, Boss, phòng Chiến Bang, Túi, xem Pet, hồ sơ | 2 2 1 1 1 1 0 0 0 1 |
| M4 | Hai bản sao, nạp map, đọc bảng, giới hạn, giá, thưởng, lò, thanh lý, điều kiện mở, menu nhanh | 2 2 1 1 1 1 1 1 1 1 |
| M5 | Bộ nhân vật, bộ bom, bộ quái, kho âm, nổ, bẫy, kỹ năng, hiệu ứng UI, sự kiện âm, nhãn và sprite | 2 2 2 2 1 1 1 1 1 1 |
| M6 | Lưu hồ sơ, sao ải, hồi thể lực, đủ đá, nguồn mảnh, tiếp tế quả qua rơi, tích lũy vé, nguyên liệu, hoạt động, kết toán Boss | 2 2 0 0 0 0 1 1 1 1 |

Mỗi ID tính một lần. **P0** chặn tiến trình, **P1** sai luật hoặc sai giao dịch, **P2** khác hình, âm hoặc phản hồi, **MISSING_FEATURE** thiếu hẳn đường chức năng hoặc chỉ có khung. Rủi ro từ luồng tĩnh được ghi là khả năng cần thử. Những câu hỏi thuần túy `UNVERIFIED — cần xác minh thêm` nằm ngoài tổng. Mức độ trong hàng có ghi chú bất định chỉ áp dụng cho sai khác đã dẫn chứng.

Đã đọc `docs/BUG_TRACKER.md`, 60 dòng đầu `docs/CHANGELOG.md` và đối chiếu `docs/WORKER_STATUS.md` trước khi kiểm kê. Các mốc BUG-003…037 đã đóng, 50/50 EditMode và 18/18 popup là trạng thái ghi nhận trước đây. Các hàng về Pet 7, bẫy, âm thanh, giao dịch, quota và chuyển màn xét đường khác hoặc mức chi tiết khác. Không coi việc thiếu bằng chứng động là hồi quy.

**Quy ước đường dẫn**

- `A/` là `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/`. `R/` = `A/Resources/`, `D/` = `R/pack/database/`, `P/` = `R/prefabs/`, `G/` = `A/Scene/`, `C/` = `A/Scripts/Assembly-CSharp/`.
- `B/` là `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/`, bản Boom Bá 1.5.0. `E/` = `B/Scripts/Assembly-CSharp/`. Dùng A cho dữ liệu, prefab và scene. Khi A chỉ có khai báo, dùng thân hàm B để đối chiếu chéo. Hai bản có khác biệt, không mặc định đồng nhất.
- Gốc local `/home/thanh/Documents/1.Projects/BoomBa/`. Các đường bắt đầu bằng `Core/`, `UI/`, `Player/`, `Bomb/`, `Battle/`, `AI/`, `Grid/`, `Monster/` và `Data/` tính từ `Assets/_Project/Scripts/`. Tên cảnh local tính từ `Assets/_Project/Scenes/`. `Assets/` và `ProjectSettings/` tính từ gốc dự án. Dòng bắt đầu từ 1. Với JSON nén, dùng tên khóa và ID. Tên rút gọn trong ngoặc nhọn thay lần lượt từng giá trị.

### 1.2. Bản đồ hai bản xuất và cảnh local

Quét đệ quy theo phần mở rộng, bỏ `.meta` khi đếm tệp, dùng GUID trong meta để dò tham chiếu. A có 7.247 tệp, 810 C# ở Assembly-CSharp. B có 4.991 tệp, 1.735 C# ở cùng thư mục và không có bản sao D tại cùng đường dẫn. Đếm GameObject theo đầu khối YAML `--- !u!1 &`, bao gồm cả đối tượng tắt.

| Cảnh trong G và B/Scene | A | B | Đường tương ứng hoặc giới hạn |
|---|---:|---:|---|
| ActionScene.unity | 16 | 16 | UI/ExplorationActivitiesController.cs:78–149 · Hoạt động |
| ArenaScene.unity | 380 | 380 | UI/ArenaPanelController.cs:62–138 · sân đấu local |
| ClanScene.unity | 84 | 84 | UI/ClanPanelController.cs:84–152 · bang |
| GameOfflineScene.unity | 142 | 142 | Core/GameManager.cs:396–405 · thiếu nhánh riêng M2-04 |
| GameScene.unity | 104 | 102 | UI/BattleHUD.cs:115–183 · BattleScene |
| GameSelectScene.unity | 154 | 154 | UI/LobbySceneController.cs:145–264 · LobbyScene |
| GameTutorialScene.unity | 257 | 257 | UI/LoginSceneController.cs:149–151 · thiếu M2-03 |
| LevelScene.unity | 26 | 26 | UI/CampaignPanelController.cs:131–180 · 140 ải thuộc luồng khác |
| MapWarClanScene.unity | 50 | 50 | UI/WarClanMapController.cs:52–99 · bản đồ bang |
| RoomBossScene.unity | 114 | 114 | UI/RoomBossExplorationController.cs:74–98 · chọn đảo |
| RoomTeamScene.unity | 130 | 130 | UI/RoomTeamPanelController.cs:100–184 · phòng đội |
| RoomWarClanScene.unity | 102 | 102 | UI/WarClanMapController.cs:107–169 · đi thẳng vào trận |
| SplashScene.unity | 56 | 9 | UI/LoginSceneController.cs:47–79 · LoginScene |
| TeamScene.unity | 107 | 107 | E/SwitchModeController.cs:31–40, ProjectSettings/EditorBuildSettings.asset:7–15 · chưa xác nhận vai trò local độc lập |

A có 608 prefab, trong đó 590 thuộc P với 5.895 GameObject, 376 prefab trong P/game. B có 606 prefab, 589 thuộc thư mục tương ứng. Có 605 đường prefab chung. A riêng `GameObject/CommandSuggestion`, `GameObject/DebugLogItem`, `P/extras/AutoButton`. B riêng `Resources/UIFakeStoreCanvas`. Chênh danh mục không tự tạo yêu cầu chức năng. A và B có đủ 45 đường .anim và 37 đường .controller chung. B và A có 89 đường atlas chung, B còn `Resources/spine/skill/skill2/skeleton.atlas.atlas`. Quét bổ sung `A/Texture2D/` có 43 PNG, `A/Sprite/` có 43 tệp dữ liệu. Local `Assets/BoomBaAssets/UI_Original/` có 1.306 PNG. Bản đồ tải từ `Database/map/`, thư mục tham khảo là `Assets/BoomBaAssets/Maps_Ref/`. Không suy tương đồng hình từ số tệp. Phạm vi phân tích chỉ gồm hành vi local.

### 1.3. Danh mục dữ liệu và đường sử dụng

Cả 294 đường dẫn và nội dung tệp trong D đều trùng từng byte với hai bản sao tại `Assets/BoomBaAssets/Database/` và `Assets/StreamingAssets/BoomBaAssets/Database/`, bỏ `.meta`. SHA-256 khi nối đường dẫn tương đối đã sắp thứ tự, byte 0 và nội dung thô từng tệp là `5073b030f2aefcda387611f3ce9e88b905c49b5ebc35461180cdecba795d3876`. `Core/BoomBaAssetPaths.cs:8–36` ưu tiên StreamingAssets. Có đường đọc đích danh 23/27 tệp gốc ở cấp thư mục và bộ nạp map con. Đếm đường đọc không chứng minh mọi trường vào gameplay. 26/27 tệp cấp gốc phân tích được trực tiếp sau loại BOM. Tệp Gadget có hai dòng thiếu dấu nháy, local đã có bước xử lý.

| Tệp trong D và cả hai bản sao | Quy mô | Điểm đọc hoặc điểm thay thế ở BoomBa | Kết quả kiểm tra |
|---|---:|---|---|
| Symbol.txt | 18 | Core/CosmeticBonusManager.cs:81 | Danh hiệu có chỉ số, điều kiện bị che khi mở khóa thử M4-03 |
| Ufo.txt | 5 | Core/UfoManager.cs:46 | Đã nạp, đường nâng và mua M3-02/03 |
| avatar_hero.txt | 33 | UI/PlayerProfileController.cs:200–206 | **Chưa thấy nạp**, chọn ảnh M3-09 |
| bomb.txt | 67 | Data/GameDatabaseLoader.cs:157 | 37 lock, 5 hệ có 13/12/13/14/15 dòng. 69 bộ hình khác số dòng chỉ số |
| character.txt | 7 | Data/GameDatabaseLoader.cs:133 | price_type 2, ID 1/3 giá 300, còn lại 1.200. Xem M1 và M4-08 |
| clan_config.json | 40 | Core/ClanManager.cs:92 | Cấp, số thành viên và EXP. Phí tạo ở config riêng |
| config.json | 12 khóa | Core/PlayerEconomy.cs:209–223, Core/ClanManager.cs:204–222 | **Chưa thấy nạp**, M3-02, M4-01/02, M6-01/02 |
| element_monster.json | 28 | Data/ElementSystem.cs:33, UI/RoomBossExplorationController.cs:107 | Ánh xạ hệ có sẵn, xem M3-01 |
| item_consume.txt | 69 | UI/ShopAndSellPanelController.cs:111 | 21 giá dưới 10, xem M4-04, M6-05 |
| item_gadget.txt | 24 | Core/GadgetManager.cs:49,84–86 | Xử lý lỗi dòng 23–24 trong bộ nhớ. Giá dữ liệu 30–500 |
| item_marries.txt | 6 | Core/SocialManager.cs:311 | Dữ liệu nhẫn có điểm đọc |
| login_7_days.json | 7 | Core/PlayerEconomy.cs:107 | Quà ghép bị cắt M4-14 |
| map.txt | 252 | Monster/MonsterSpawner.cs:50 | gate_boss có 140 dòng thuộc Chiến dịch. Xem M4-13 và mục 3 |
| material.json | 25 | UI/CraftPanelController.cs:45 | 5 hệ × 5 bậc, M4-07/16 |
| pet.txt | 11 | Data/HeroDatabaseLoader.cs:82 | Mảng food và tiến hóa M6-02/04 |
| pet_fruit.txt | 47 | UI/PetFoodPanelController.cs:60 | Có EXP, thiếu tiếp tế |
| quick_menu.json | 9 + 15 | Core/EventAndQuickMenuManager.cs:227 | Nhóm và đích, M4-12 |
| rank.txt | 34 | Core/RankSystem.cs:42 | Có tra cúp thắng/thua |
| set_avatar.txt | 114 | Core/CosmeticBonusManager.cs:70 | 52 lock, tách khỏi ảnh hồ sơ |
| slot_machine.txt | 10 + 12 | UI/SlotMachinePanelController.cs:186–202 | **Chưa thấy nạp**, ký hiệu và bảng trả M4-10 |
| stone.txt | 10 | Core/CosmeticBonusManager.cs:92 | HP và ATK, mỗi nhóm 1/5/10/50/100 |
| thanhly.json | 30 | UI/ShopAndSellPanelController.cs:127 | 6 loại × 5 bậc, M4-06 |
| tip.txt | 8 | UI/SceneLoadingOverlay.cs:56 | Lời nhắc tải cảnh |
| tip_action.txt | 5 | UI/ExplorationActivitiesController.cs:78–149 | **Chưa thấy nạp**, M4-11 |
| unlock_gadget.json | 6 | Core/GadgetManager.cs:61,99–107 | 6 ô theo cấp 1/5/10/20/30/40 |
| upgrade_bomb.json | 149 | Core/PlayerEconomy.cs:91–101 | Lv2–150, thiếu requirePoint M4-07 |
| vip_benefit.txt | 21 | UI/VipBenefitPanelController.cs:55 | Cấp 0–20. Quà, bonusEnergyMax và số lượt M4-15, M6-08 |
| map/map_*.json | 267 | Grid/MapJsonLoader.cs:11–38, Data/MapArchiveCatalog.cs:59 | Đã quét toàn bộ khóa địa hình, xem mục 2 |

Tên thật phân biệt hoa thường là `bomb.txt`, `Symbol.txt`, `Ufo.txt`, `vip_benefit.txt`. Không tính các tên minh họa khác trong đề bài là tệp thất lạc.

### 1.4. Chỉ mục gốc đầy đủ

<details>
<summary>608 prefab, 45 clip hoạt ảnh, 37 controller, 44 OGG và 267 mã map của A</summary>

Mỗi dòng nêu thư mục và toàn bộ tên cơ sở. Thêm phần mở rộng ở tiêu đề nhóm. Mọi khoảng ID bao gồm hai đầu. Chỉ mục giữ cả tên tài nguyên nằm ngoài luồng chơi để kiểm đếm.

#### prefab · 608 tệp

- `GameObject/` (2) — `CommandSuggestion`, `DebugLogItem`
- `Resources/` (1) — `I2Languages`
- `R/images/iconrank/` (1) — `RankingUp`
- `R/images/sprites/` (4) — `Explosion`, `Item_bomb`, `Item_range`, `Item_speed`
- `R/images/sprites/effect/` (6) — `Ef_Poison`, `Eff_Fireball`, `Eff_candy`, `Eff_fire`, `Fire`, `Fireball`
- `R/images/sprites/gameoffline/` (3) — `GridItem`, `PopupPause`, `PopupShopGemIapFake`
- `P/actionscene/` (12) — `ItemGateHunting`, `ItemGateMaterial`, `ItemGroupAction`, `ItemRankMaterial`, `ItemRewardWorldBoss`, `ItemWorldBoss`, `Node`, `PopupHunting`, `PopupMaterialAction`, `PopupRewardWorldBoss`, `PopupSysTable`, `PopupWorldBoss`
- `P/arenascene/` (3) — `ItemArenaRank`, `PanelSearchArena`, `PopupHistoryArena`
- `P/chat/` (4) — `ItemChat`, `ItemChatIcon`, `ListIconChat`, `PopupChat`
- `P/clanscene/` (12) — `InfoMemberClan`, `ItemClan`, `ItemIconClan`, `ItemMemberClan`, `ItemRankClan`, `ItemRewardWarClan`, `PopupClanCreate`, `PopupGiftWarClan`, `PopupGuildFlag`, `PopupRankTopClan`, `PopupSettingClan`, `PopupStatisticaGiftlWarClan`
- `P/common/` (53) — `BgrPopup`, `Camera`, `Canvas`, `CanvasPopup`, `CellLog`, `CellLogsDetail`, `Effect_Open_Chest`, `FirstBattle`, `FriendsPopup`, `GGSoundManager`, `GadgetItem`, `ItemBoomUpgrade`, `ItemGadget`, `ItemInventory`, `MailPopup`, `NetController`, `PanelSearch`, `PanelSearchSolo`, `PopupBoomAll`, `PopupChangeName`, `PopupChangePwd`, `PopupChooseGift`, `PopupConfirm`, `PopupEndGame`, `PopupEndGameOffline`, `PopupExchange`, `PopupGadgetAll`, `PopupGiftCode`, `PopupInventory`, `PopupLevelUp`, `PopupLinkAccount`, `PopupLogout`, `PopupLogs`, `PopupLuckyBox`, `PopupLuckySpin`, `PopupNotify`, `PopupNotifyDown`, `PopupPayCard`, `PopupRankUp`, `PopupReport`, `PopupReward`, `PopupSetting`, `PopupStageClear`, `PopupTransLevel`, `SFXPool`, `SlideMessage`, `Slot_Battle`, `Tab_Button`, `Tabs`, `Tags`, `Tags5`, `Toast`, `Top_Bar`
- `P/equipscene/` (15) — `ItemAvatar`, `ItemAvatarGroup`, `ItemBoom`, `ItemBoomGroup`, `ItemEquipBarrier`, `ItemHero`, `ItemHeroGroup`, `ItemPet`, `ItemPetGroup`, `ItemSymbol`, `ItemSymbolGroup`, `ItemUFOGroup`, `PopupPetFood`, `PopupUFO`, `PopupUpgradeAvatar`
- `P/event/` (6) — `Event1`, `EventDefault`, `ItemEventInfo`, `ItemEventReward`, `PopupEvent`, `TagEvent`
- `P/extras/` (1) — `AutoButton`
- `P/friends/` (2) — `ItemFriend`, `ItemInBox`
- `P/game/bomb/` (1) — `Bomb_1`
- `P/game/bomb/explosive/` (9) — `Explosive_0`, `Explosive_1`, `Explosive_2`, `Explosive_3`, `Explosive_4`, `Explosive_5`, `Explosive_6`, `Explosive_7`, `Explosive_8`
- `P/game/effects/` (19) — `Effect_1`, `Effect_10`, `Effect_11`, `Effect_12`, `Effect_13`, `Effect_14`, `Effect_15`, `Effect_16`, `Effect_2`, `Effect_3`, `Effect_4`, `Effect_5`, `Effect_6`, `Effect_7`, `Effect_8`, `Effect_9`, `Gold`, `Shield`, `Title_Effect`
- `P/game/item/` (31) — `Item_1`, `Item_10`, `Item_1001`, `Item_1002`, `Item_1008`, `Item_1022`, `Item_11`, `Item_12`, `Item_13`, `Item_14`, `Item_15`, `Item_16`, `Item_17`, `Item_18`, `Item_19`, `Item_2`, `Item_20`, `Item_3`, `Item_37`, `Item_38`, `Item_39`, `Item_40`, `Item_41`, `Item_42`, `Item_43`, `Item_44`, `Item_45`, `Item_5`, `Item_7`, `Item_8`, `Item_9`
- `P/game/map/` (9) — `Caltrops_1`, `Floor`, `Move_Down_1`, `Move_Left_1`, `Move_Right_1`, `Move_Up_1`, `Pits_1`, `PlayerPos`, `Water`
- `P/game/map/angcovat/` (26) — `Background_1`, `Background_2`, `Background_3`, `Background_4`, `Stone_1`, `Stone_2`, `Stone_3`, `Stone_4`, `Wood_1`, `Wood_10`, `Wood_11`, `Wood_12`, `Wood_13`, `Wood_14`, `Wood_15`, `Wood_16`, `Wood_17`, `Wood_18`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`, `Wood_8`, `Wood_9`
- `P/game/map/boat/` (28) — `Background_1`, `Background_2`, `Background_3`, `Background_4`, `Background_5`, `Background_6`, `Background_7`, `Background_8`, `Background_9`, `Stone_1`, `Stone_10`, `Stone_11`, `Stone_12`, `Stone_13`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Stone_9`, `Wood_1`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`
- `P/game/map/candy/` (19) — `Background_1`, `Background_2`, `Stone_1`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Stone_9`, `Wood_1`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`, `Wood_8`
- `P/game/map/desert/` (17) — `Background_1`, `Background_2`, `Stone_1`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Wood_1`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`
- `P/game/map/gold1/` (29) — `Background_1`, `Background_2`, `Background_3`, `Background_4`, `Stone_1`, `Stone_10`, `Stone_11`, `Stone_12`, `Stone_13`, `Stone_14`, `Stone_15`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Stone_9`, `Wood_1`, `Wood_10`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`, `Wood_8`, `Wood_9`
- `P/game/map/grass/` (52) — `Background_1`, `Background_10`, `Background_11`, `Background_12`, `Background_13`, `Background_14`, `Background_15`, `Background_16`, `Background_17`, `Background_18`, `Background_19`, `Background_2`, `Background_20`, `Background_21`, `Background_22`, `Background_23`, `Background_24`, `Background_25`, `Background_26`, `Background_27`, `Background_28`, `Background_3`, `Background_4`, `Background_5`, `Background_6`, `Background_7`, `Background_8`, `Background_9`, `Stone_1`, `Stone_10`, `Stone_11`, `Stone_12`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Stone_9`, `Wood_1`, `Wood_10`, `Wood_11`, `Wood_12`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`, `Wood_8`, `Wood_9`
- `P/game/map/ice/` (28) — `Background_1`, `Background_10`, `Background_11`, `Background_12`, `Background_13`, `Background_14`, `Background_15`, `Background_2`, `Background_3`, `Background_4`, `Background_5`, `Background_6`, `Background_7`, `Background_8`, `Background_9`, `Stone_1`, `Stone_10`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Stone_9`, `Wood_1`, `Wood_2`, `Wood_3`
- `P/game/map/monsters/` (28) — `Monster_1`, `Monster_10`, `Monster_11`, `Monster_12`, `Monster_13`, `Monster_14`, `Monster_15`, `Monster_16`, `Monster_17`, `Monster_18`, `Monster_19`, `Monster_2`, `Monster_20`, `Monster_21`, `Monster_22`, `Monster_23`, `Monster_24`, `Monster_25`, `Monster_26`, `Monster_27`, `Monster_28`, `Monster_3`, `Monster_4`, `Monster_5`, `Monster_6`, `Monster_7`, `Monster_8`, `Monster_9`
- `P/game/map/sea/` (27) — `Background_1`, `Background_2`, `Stone_1`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Stone_7`, `Stone_8`, `Wood_1`, `Wood_10`, `Wood_11`, `Wood_12`, `Wood_13`, `Wood_14`, `Wood_15`, `Wood_16`, `Wood_17`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`, `Wood_8`, `Wood_9`
- `P/game/map/volcano/` (37) — `Background_1`, `Background_10`, `Background_11`, `Background_12`, `Background_13`, `Background_14`, `Background_15`, `Background_16`, `Background_17`, `Background_18`, `Background_2`, `Background_3`, `Background_4`, `Background_5`, `Background_6`, `Background_7`, `Background_8`, `Background_9`, `Stone_1`, `Stone_2`, `Stone_3`, `Stone_4`, `Stone_5`, `Stone_6`, `Wood_1`, `Wood_10`, `Wood_11`, `Wood_12`, `Wood_13`, `Wood_2`, `Wood_3`, `Wood_4`, `Wood_5`, `Wood_6`, `Wood_7`, `Wood_8`, `Wood_9`
- `P/game/player/` (6) — `NameTitleMyTeam`, `NameTitleOtherTeam`, `PanelController`, `Pet`, `Player_1`, `Status_Infor`
- `P/game/rada/` (2) — `Alert`, `Rada`
- `P/game/team/` (3) — `ItemTypeMap`, `Item_Team`, `Player_Avatar`
- `P/game/unitmoving/` (5) — `UnitMoving_0`, `UnitMoving_1`, `UnitMoving_2`, `UnitMoving_3`, `UnitMoving_4`
- `P/graftscene/` (3) — `ItemGraft`, `PopupGraft`, `TabGraft`
- `P/guide/` (2) — `ArrowGuide`, `GameSelectGuide`
- `P/homescene/` (10) — `DetectKeyboadInput`, `HistoryPlayer`, `InfoPlayerCommon`, `ItemAvatar`, `ItemGiftRank`, `ItemRankTop`, `PopupChangeAvatar`, `PopupGiftRank`, `PopupHelpInfo`, `RankTop`
- `P/inform/` (3) — `InformImage`, `InformText`, `PopupFirstRecharge`
- `P/language/` (2) — `BBOLangScript`, `BBOLangUI`
- `P/loginscene/` (3) — `ItemServer`, `Itemserver_1`, `PanelListServer`
- `P/lucky/` (1) — `StarItem`
- `P/marries/` (3) — `PopupGiveAGift`, `PopupMarries`, `PopupShowItemMarry`
- `P/missionscene/` (6) — `Item7Days`, `ItemInviteFB`, `ItemMission`, `ItemReward`, `ItemUse`, `PopupMission`
- `P/myg/` (2) — `PopupLoginMyG`, `PopupUpdateInfoMyG`
- `P/quickmenu/` (2) — `ItemQuickMenu`, `QuickMenu`
- `P/rank/` (3) — `ItemRank`, `ItemRankChild`, `PopupRankDetail`
- `P/reward/` (2) — `PopupSigninForRewards`, `SignReward`
- `P/roomscene/` (14) — `ItemAvaMonster`, `ItemEquip`, `ItemFriendInvite`, `ItemGate`, `ItemMapBoss`, `ItemRankBoss`, `ItemTypeMapRank`, `PopupChooseEquip`, `PopupGateBoss`, `PopupInviteBattle`, `PopupOfflineLevel`, `PopupSelectCharacter`, `RankBoss`, `TransCharacter`
- `P/shopiap/` (7) — `History`, `ItemBuy`, `ItemIAP`, `PopupBuy`, `PopupShopGemIap`, `PopupShopOffline`, `StoreAndBenefit`
- `P/shopscene/` (9) — `ItemCart`, `ItemEquip`, `PopupBuyItem`, `PopupEquip`, `PopupSellItem`, `PopupShop`, `PopupUpgradeBoom`, `ShopItem`, `ShopItemPet`
- `P/slotmachine/` (8) — `ItemSM`, `SMGemEffect`, `SMPayCell`, `SMPayGroup`, `SMPayTable`, `SMTopCell`, `SlotItemSM`, `SlotMachine`
- `P/tooltip/` (13) — `TipRankDetail`, `ToolTipAction`, `ToolTipChat`, `ToolTipCommon`, `ToolTipInfoSkill`, `ToolTipReview`, `ToolTipReviewPet`, `ToolTipTeam`, `ToolTipText`, `ToolTipUpgradePet`, `ToolTipUserFewInfo`, `ToolTopBar`, `ToolTopBoss`
- `P/tutorial/` (2) — `Tutorial_1`, `Tutorial_arrow`
- `P/warclanscene/` (11) — `ItemChatClanWar`, `ItemRankWarClan 1`, `ItemRankWarClan`, `ItemRankWarClanSmall`, `ItemStatistical`, `PanelSearchWarClan`, `PopupInfoGateWarClan`, `PopupRankPlayerWarClan`, `PopupStatisticalWarClan`, `big_map_normal`, `big_map_super`
- `R/references/prefabs/` (1) — `Mesh_FR`

#### anim · 45 tệp

- `R/animations/` (8) — `AnimChatShow`, `NotifyChat`, `ToastAnim`, `ToastAnimReplay`, `TransArrow`, `focus_gate`, `menu_close`, `menu_open`
- `R/animations/alert/` (2) — `Alert`, `Start`
- `R/animations/firstbattle/` (2) — `FirstBattle`, `Start`
- `R/animations/guide/` (1) — `ArrowBeat`
- `R/animations/slotmachine/` (1) — `AnimSMLight`
- `R/images/effects/rada/` (2) — `Rada`, `Rada_Ice`
- `R/images/iconrank/` (2) — `Loop`, `Ranking_up`
- `R/images/loading/` (2) — `def`, `loading`
- `R/images/loading/loadingscene/` (3) — `End`, `Loading`, `Start`
- `R/images/luckyspin/` (2) — `ellipse_effect`, `slot_effect`
- `R/images/map/move/` (1) — `Move`
- `R/images/sprites/` (9) — `Chest`, `Smoke001`, `gold`, `itemboom`, `itemrange`, `itemspeed`, `tutorialsetting_1`, `tutorialskill`, `tutorialskillpet`
- `R/images/sprites/effect/` (6) — `Eff_Fires`, `ballfire`, `candy`, `fire`, `fireball`, `poison`
- `P/game/effects/` (3) — `Gold`, `Shuriken`, `Status`
- `P/tutorial/` (1) — `TutorialJoystick`

#### controller · 37 tệp

- `R/animations/` (6) — `Content`, `Icon_Chat`, `Menu_Btn`, `NotifyChat`, `TransArrow`, `focus`
- `R/animations/alert/` (1) — `Alert`
- `R/animations/firstbattle/` (1) — `FirstBattle`
- `R/animations/guide/` (1) — `ArrowGuide`
- `R/animations/slotmachine/` (1) — `Content`
- `R/images/effects/rada/` (2) — `Rada_Grass`, `Rada_Ice`
- `R/images/iconrank/` (1) — `RankingUp`
- `R/images/loading/` (1) — `Image`
- `R/images/loading/loadingscene/` (1) — `LoadingScene`
- `R/images/luckyspin/` (2) — `bgrspin`, `slot_effect`
- `R/images/map/move/` (1) — `Move`
- `R/images/sprites/` (9) — `GameObject 1`, `GameObject`, `Item_bomb`, `Item_range`, `Item_speed`, `PanelText 1`, `PanelText`, `Smoke01`, `Tutorial8`
- `R/images/sprites/effect/` (6) — `Ef_Poison`, `Eff_Fireball`, `Eff_candy`, `Eff_fire`, `Fire`, `Fireball`
- `P/game/effects/` (3) — `GameObject`, `Gold`, `Status_Infor`
- `P/tutorial/` (1) — `Tutorial1`

#### ogg · 44 tệp

- `R/references/sounds/` (1) — `espannol`
- `R/sounds/` (43) — `Battle_Grass_0`, `Battle_Grass_1`, `Battle_Grass_2`, `Battle_Grass_3`, `Battle_Ice`, `DropBomb`, `GetGold`, `ItemCollect`, `ReadyGo`, `ThrowBomb`, `alert`, `amulet`, `anti_rada`, `background_0`, `background_1`, `bear_trap`, `bombInvisible`, `button_click`, `caltrops`, `clearStage`, `crab_attack`, `cure`, `cuuthuong`, `dust`, `explosive`, `jump`, `jumpBomb`, `khoangach`, `lens`, `levelUp`, `lose`, `open_chest`, `popsicle_breaker`, `powerup`, `rada`, `shield`, `sm_bet`, `sm_cashout`, `sm_result`, `sm_spinning`, `steal_shield`, `win`, `zombie_skill`

#### Chỉ mục tên bản đồ · D/map/map_{id}.json

1–70, 999–1070, 2000–2010, 2012, 2100–2110, 2200–2212, 2300–2312, 2400–2412, 2500–2508, 2600–2612, 2700–2707, 3000–3004, 3100–3109, 3200–3206, 3300–3305, 9000, 9998–10001.

</details>

### 1.5. Spine, hình động và âm thanh

Trong `R/pack/spine/` có 225 bộ, cả 225 có thư mục tương ứng dưới `Assets/BoomBaAssets/Spine/`. `hero` gồm 1–114 và 1000–1002 (117), `bomb` gồm 1–63, 65–68, 1000–1001 (69), `pet` gồm 1–11, 100, 300, 400, 600, 1100 (16), `ufo` gồm 1–5 (local `UFO`), `danhhieu` gồm 1–18. `R/spine/monster/` có 1–28, đủ cả 28 ở local. Không có thư mục effect riêng bên trong pack/spine. Các nhóm còn lại dưới `R/spine/` được liệt kê dưới đây. `effect/arrow_pet` chuyển sang `VFX/arrow_pet` ở local.

| Nhóm | Đối chiếu local | Số bộ | Thư mục con trong A |
|---|---|---:|---|
| effect | có GUID tham chiếu | 25 | `banana`, `binhcuuhoa`, `buff_atk`, `buff_heal`, `draw`, `explosive/kim`, `explosive/moc`, `explosive/tho`, `explosive/thuy`, `fire`, `invisible`, `lose`, `pet_chicken/egg`, `pet_chicken`, `pet_ngua/freeze2s`, `pet_panda/no`, `pet_panda`, `pet_penguin`, `pet_pikalong/refreshobs`, `pet_trau/feetaura`, `pet_trau/hit`, `stageclear`, `turtle`, `unicorn_aura`, `win` |
| effect | đã nhập, chưa thấy GUID | 10 | `arrow_pet`, `bomb_upgrade`, `buffalo_loop`, `effect_open_gift`, `effect_up_pet`, `focus`, `levelup`, `open_card`, `pet_trau/topaura`, `show_100x100` |
| effect | chưa thấy bản tương ứng | 2 | `buff_heal/chan`, `pet_ngua/freeze_aura` |
| game | có GUID tham chiếu | 1 | `shield` |
| game | chưa thấy bản tương ứng | 4 | `saiyan`, `tnt`, `trap1`, `trap2` |
| skill | chưa thấy bản tương ứng | 4 | `13`, `6`, `char08`, `skill1` |
| ui | có GUID tham chiếu | 5 | `dautruong`, `hoatdong`, `luyentap`, `thamhiem`, `trangbi` |
| ui | đã nhập, chưa thấy GUID | 2 | `loading`, `tranhcup` |
| ui | chưa thấy bản tương ứng | 8 | `boat`, `cup`, `dautruongglobal`, `homeclan`, `lava`, `mushr`, `notification`, `water` |

Đếm theo `*_SkeletonData.asset`, A có 314 bộ và 315 JSON do `ui/lava/skeleton2.json` bổ sung. Local có 296 bộ, 284 GUID xuất hiện trong `.unity`, `.asset` hoặc `.prefab` ngoài cây Spine của dự án, 12 chưa thấy tham chiếu trực tiếp. Trong effect có 35/37 bộ, 25 tham chiếu trực tiếp. Có GUID chỉ chứng minh có nơi trỏ tới. Tải động hoặc object tắt có thể làm thay đổi kết quả quan sát.

Cả 43 tên `R/sounds/` có ở `Assets/BoomBaAssets/Sounds/` và bản B. So byte với B trùng 43, với A trùng 0. Điều này không đủ kết luận chất lượng âm. `espannol` ở `R/references/sounds/` nằm ngoài bộ 43. Tìm thấy tham chiếu cảnh cho 42/43 âm chính, 38 có đường phát tĩnh, 4 có hàm bọc chưa thấy caller. `anti_rada`, `steal_shield`, `crab_attack` và `popsicle_breaker` ở `Core/AudioManager.cs:45–48,157–160` và `BattleScene.unity:476–479`. Còn `khoangach` chưa thấy nối. Xem thêm mục 2. Không đếm việc nhập tài nguyên là hoàn tất tích hợp.

## 2. Danh sách chi tiết phần còn thiếu và sai lệch

### 2.1. M1 · Chiến đấu

| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |
|---|---|---|---|---|---|---|
| M1-01 | P1 | M1 | D/map/map_3002.json → time=60, E/GameScene.cs:937–948 | Grid/GridManager.cs:167, Core/GameManager.cs:72–75, BattleScene.unity:3385, Data/MapArchiveCatalog.cs:77–90,128–154, UI/SearchArenaOverlay.cs:111–125 | Có đọc time nhưng đồng hồ chỉ đặc cách ải 200. Bản 1.5.0 ưu tiên time dương, mặc định Zombie 120s, còn lại 180s. Nhóm 3002–3004 có thể vào danh sách chọn. | Giải quyết thời lượng sau khi chọn bản đồ, đồng bộ cả mẫu số tính sao. Xác nhận riêng luật ải 200. |
| M1-02 | P1 | M1 | G/GameScene.unity:385,1318,1769,1937,1970,7866–7884, E/UserSettingModel.cs:5–11,21–28, E/GameScene.cs:329–365 | UI/SettingsPopupController.cs:40–47,66,92–103, UI/VirtualJoystick.cs:18–46, BattleScene.unity:4290 | JoyStick3 gốc mặc định 1, có D-Pad 0, động 1, cố định mới 2 và cũ 3. Cài đặt local mặc định 0, một đường chuyển chỉ xoay hai giá trị. Trận chỉ có cần cố định, không đọc lựa chọn. | Áp dụng cả bốn kiểu, giữ lựa chọn sau tải lại và kiểm tra điểm chạm. |
| M1-03 | P1 | M1 | E/GameScene.cs:1461–1468,1819–1867, G/GameScene.unity:299,692,860,1228,7874–7879 | BattleScene.unity:769–774,1509–1514,4045–4050,7858–7863,11582–11587, UI/BattleHUD.cs:115–139,243–249,367–378,609–615, Core/GameManager.cs:265–278, Bomb/BombManager.cs:69–75, Player/PetSkillController.cs:109–116 | Gốc chọn hai vật phẩm ở mode 1 hoặc Tướng/Pet ở nhánh khác. Zombie bị giới hạn bom và Pet. Local có cả Z/X lẫn Q/E, trạng thái nhiễm vẫn sống và thiếu chặn tương ứng ở đầu vào. | Ánh xạ theo nghĩa chế độ, kiểm tra cả phím và nút tại nơi thực thi. Không sao chép số enum giữa hai build. |
| M1-04 | P1 | M1 | D/item_consume.txt:139–144 id 18, E/ItemUseModel.cs:6, E/PlayerController.cs:966–1003, G/GameScene.unity:821–826,7866–7887 | Core/UfoManager.cs:149–159, Battle/BattleConsumableController.cs:30,55–89,153–173, UI/BattleHUD.cs:367–378,609–615, Player/UnitStats.cs:655–723 | Gốc ẩn bom và hiện SlotRevival thứ năm khi bị nhốt, còn bình, chưa dùng và không là Zombie. Local xếp bình vào một ô Q/E, phụ thuộc lựa chọn đồ. | Tách nút theo trạng thái bóng và quyền dùng, kiểm tra kho id 18 một lần khi thoát. |
| M1-05 | P1 | M1 | D/pet.txt:319–333, kỹ năng 1010 ghi “giảm 1 tốc độ”, value [40], duration 0 | Player/PetSkillController.cs:222–230,380–421, Data/GameDatabaseLoader.cs:65–73, Player/UnitStats.cs:259–260,391–396,439–441 | Hệ số 0,75 trong 4s khác một bậc tốc độ theo mô tả. Bậc 4 cho 4,40, xuống 3 là 3,95, nhân hệ số còn 3,30. Không tính lại lỗi độ trễ hoặc bán kính. | Đối chiếu giảm một bậc và giới hạn dưới. Thời lượng, cách áp cho quái và ý nghĩa 40 là UNVERIFIED — cần xác minh thêm trước khi đổi. |
| M1-06 | P1 | M1 | D/map/map_1.json → monsters, D/map.txt → gate_boss id 1, E/MapCreator.cs:247–257, E/GameOfflineScene.cs:349–369 | Data/MapJsonData.cs:17, Monster/MonsterSpawner.cs:126–150,297–320 | Dữ liệu vị trí quái không đi vào nhánh sinh theo ải. Local chọn ô ngẫu nhiên theo dòng chỉ số. Nhánh Offline của B có dùng vị trí đầu tiên ở 61–69. | Phân biệt nhánh và ghép theo ID khi có nguồn. Số quái đồng thời của BOSS là UNVERIFIED — cần xác minh thêm, không nhân bản theo mọi tọa độ. |
| M1-07 | P1 | M1 | D/map/map_14.json → box ở (8,1) type 7, E/Square.cs:184–187, E/PathUtil.cs:98–103,171–203,284 | Grid/GridManager.cs:762–765,877–894, Bomb/Bomb.cs:548, AI/BotController.cs:479 | Dự báo trong B đi tiếp qua nước nhưng bỏ ô nước. Dự báo local dừng tia. Với bom (7,1) tầm 2, nguy hiểm tại (9,1) có thể khác. | Đối chứng đường dự báo của bot. Sát thương thật sau nước là UNVERIFIED — cần xác minh thêm, chưa thay luật nổ từ bằng chứng tìm đường. |
| M1-08 | P1 | M1 | D/character.txt:46–54, D/pet.txt:17–30 có hồi chiêu, E/GameState.cs:1147–1159 | Player/PlayerController.cs:123–129,277–295, Player/HeroSkillController.cs:61–89, Player/UnitStats.cs:150–155,259–261, Player/PetSkillController.cs:71–88 | Phím thử F1–F7 và Shift+1–6 có thể nạp lại Tướng/Pet trong trận, làm mới hồi chiêu hoặc HP, kể cả chọn lại cùng ID. | Cô lập thao tác thử khỏi đường chơi thông thường và giữ trạng thái chiến đấu. |
| M1-09 | P2 | M1 | E/GameScene.cs:170–176,1872–1899, E/FirstBattleController.cs:23–29,61–73, P/common/FirstBattle.prefab:73,92,110,147 | Core/GameManager.cs:130–149, Core/AudioManager.cs:81–85 | B chờ TEAM 5s, nhánh khác 3s, có tip và Slot_Battle. Local dùng 2,2s chung và phát ReadyGo lúc bắt đầu. | Khớp mốc khóa điều khiển, lời nhắc và âm hiệu theo từng nhánh. |
| M1-10 | P2 | M1 | G/GameScene.unity:128,7887, E/GameState.cs:1112–1144, R/animations/alert/Alert.anim | Player/UnitStats.cs:647–653, UI/BattleHUD.cs:581–590 | B gọi alertHp.Play khi mất máu, HUD local cập nhật chỉ số mà thiếu lớp cảnh báo tương ứng. | Phát cảnh báo đúng điều kiện trúng đòn của nhân vật chính. |
| M1-11 | P2 | M1 | E/GameState.cs:524–532, E/GameScene.cs:879–885 | Grid/GridManager.cs:969–983, Core/GameManager.cs:286–307 | Khối rơi DROP_SQUARE có chuyển tỉ lệ 0→1 trong 0,3s với BackOut. Local đặt khối nâu tức thì. | Đồng bộ hình và chuyển động, giữ riêng thời điểm ô bắt đầu chặn. |
| M1-12 | P2 | M1 | E/GameScene.cs:856–868 khởi tạo từng nhân vật theo dữ liệu | Core/ArenaTournamentManager.cs:51–56,274–289, Core/GameManager.cs:96–100, Player/UnitStats.cs:150–160, Assets/_Project/Prefabs/Bot_TrauTre.prefab:189,323–329, UI/OverheadUnitUI.cs:58–62 | Đối thủ Arena có thể là Tướng 5. Đổi heroDbId và InitFromData chưa chạy đầy đủ ApplyHeroData, prefab vẫn mang nhận diện Tướng 2. Cần quan sát hình thực tế. | Kiểm tra ID, tên trên đầu và bộ xương ngay khi ghép đối thủ khác 2. |
| M1-13 | P1 | M1 | D/map/map_10001.json → box id 49 tại (6,6), E/Square.cs:65–70,91–149, E/Player.cs:54, E/GameScene.cs:1570–1579,1609–1618,1634–1645 | Grid/GridManager.cs:644–655,843, Player/PlayerController.cs:416–448, AI/BotController.cs:223, Bomb/Bomb.cs:132–150 | B chỉ áp băng chuyền cho người khi ô không có bom, tăng/giảm tốc theo hướng, tự trôi khi đứng yên. Local luôn cộng vector cố định 2,4 kể cả đi ngang băng chuyền hoặc vừa đặt bom. | Tách điều kiện đẩy người và đẩy bom. Kiểm bốn hướng, vuông góc, đứng yên và ô có bom. Quy đổi speedConveyor 10 sang đơn vị Unity là UNVERIFIED — cần xác minh thêm. |

### 2.2. M2 · Vào và kết thúc trận

| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |
|---|---|---|---|---|---|---|
| M2-01 | P2 | M2 | G/SplashScene.unity:164,199,3042–3043, E/SplashScene.cs:12–25 | LoginScene.unity:2362,2794–2808,3610, UI/LoginSceneController.cs:47–79 | Splash gốc có nhánh bật VN, tắt EN trước chọn nhân vật. Local gộp vào nền tĩnh. | Dựng lại trình tự hiển thị bản VN, giữ nguyên đường vào hồ sơ local. |
| M2-02 | P2 | M2 | P/roomscene/PopupSelectCharacter.prefab:813–815,3525, E/PopupSelectCharacter.cs:10–12,54–76,86–121,166–173, E/CharacterIndex.cs:12,22–25, D/character.txt:2–9,62–69 | LoginScene.unity:259,409,2751,2886,3507,4020,4220, UI/LoginSceneController.cs:35,79,110–151 | Gốc cho 1/3, trạng thái đầu 5 chưa chọn, ẩn chỉ số, chặn xác nhận, thanh DEF/MAX chia 10. Local chọn sẵn 1, chủ yếu đổi viền, số tĩnh. Trường tên prefab 30, local cắt 20 bằng code. | Khôi phục trạng thái chưa chọn và số theo Tướng. Không mở lại BUG-037, trần hợp lệ cuối cùng chưa xác nhận. |
| M2-03 | MISSING_FEATURE | M2 | E/PopupSelectCharacter.cs:138–145, G/GameTutorialScene.unity:3698,4173, E/GameTutorialScene.cs:60–81,244–254,431–446 | UI/LoginSceneController.cs:149–151, ProjectSettings/EditorBuildSettings.asset:7–15 | Có cảnh hướng dẫn sau khâu chọn Tướng trong B. Đường local vào thẳng Sảnh. | Tái hiện các bước hướng dẫn có bằng chứng, tách lần đầu và hồ sơ đã chơi. |
| M2-04 | MISSING_FEATURE | M2 | G/SplashScene.unity:170–186,2994–2997, B/Scene/SplashScene.unity:544–547, E/SwitchModeController.cs:17–18,25–40, G/LevelScene.unity:201,272,458,1916–1917, E/LevelScene.cs:8,20–42, E/ItemLevelControl.cs:17–32,49–60, E/GameOfflineScene.cs:56–69,99–110,154–182,349–368, E/OffBomb.cs:16–22 | UI/CampaignPanelController.cs:131–135,152–180, Core/GameManager.cs:396–405, ProjectSettings/EditorBuildSettings.asset:7–15 | Nhánh LevelOffline 100 màn, 15 ô/trang, mở theo thành tích +1, có luật bom và quái riêng. Local chỉ thay thế một phần bằng Chiến dịch Boss 140 ải. | Giữ riêng hai bộ luật. B có lối vào LevelScene từ Splash khi khởi động ngoại tuyến. Khôi phục đúng nhánh này. |
| M2-05 | MISSING_FEATURE | M2 | P/common/PopupEndGame.prefab:1273–1310,1539–1546, E/PopupEndGame.cs:269–323 | BattleScene.unity:6190–6212, UI/BattleHUD.cs:657–688, Core/GameManager.cs:478–508 | Kết quả gốc chia Gold, EXP, cúp, Gem và các quà khác, lọc năng lượng và HeroExp. Local chủ yếu ghi tổng, thắng Tinh Thạch có +3 nguyên liệu không thấy danh sách. | Mang chi tiết quà thực nhận tới kết quả, tách quà qua thư và tránh phát lại khi vẽ. |
| M2-06 | P1 | M2 | P/common/PopupEndGame.prefab:1542, E/PopupEndGame.cs:269–323, E/GiftWorldBossController.cs:57–60 | Core/WorldBossManager.cs:93–122, Core/GameManager.cs:458,466–470,506–508, UI/BattleHUD.cs:661–667,685–686 | Ở Boss Thế Giới, ghi thư có 5/20/50 Gem theo mốc nhưng bỏ giá trị trả về, HUD có thể báo +0. Vàng cũng cần phân biệt nhận ngay và chờ thư. | Đối soát kết quả, thư và số dư đúng một lần cho từng loại, không suy mốc gốc từ số local. |
| M2-07 | P2 | M2 | P/common/PopupEndGame.prefab:1549–1563, E/PopupEndGame.cs:195–245 | BattleScene.unity:2543,7569,8728,11105, UI/BattleHUD.cs:72–92,601–716 | Gốc có hai dãy tối đa 3+3. Scene còn chuỗi cố định BoomerVN và Trẩu Tre, HUD chưa dựng danh sách theo trận. | Điền từng ô theo người chơi và bot thực có, ẩn ô dư. |
| M2-08 | P2 | M2 | E/PopupEndGame.cs:128–156,382–414, E/PopupEndGameOffline.cs:34–84, P/common/PopupEndGameOffline.prefab:1083,1341,1599 | UI/BattleHUD.cs:194–210,432–437,618–655,688–779, UI/LobbySceneController.cs:268–272 | B tách vùng hành động thua Boss và đích trở về theo chế độ. LevelOffline có Map, Again, Next. Local dùng nhóm nút chung về Sảnh, có ngoại lệ Arena. | Đối chiếu từng kết quả theo chế độ. Giữ nhánh Arena, phân biệt Hòa thường với Hòa ở Boss. |

### 2.3. M3 · Phòng và popup

| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |
|---|---|---|---|---|---|---|
| M3-01 | P2 | M3 | P/roomscene/ItemAvaMonster.prefab:169, P/actionscene/PopupSysTable.prefab:107–202, E/ItemAvarEnemyController.cs:10–14,24–29 | UI/RoomBossExplorationController.cs:56,267–271, UI/ExplorationActivitiesController.cs:91,144–149 | Có bảng tương khắc ở Hoạt động. Thiếu đường mở từ ảnh quái trong phòng Boss. | Nối ảnh quái với bảng hiện có và trả về đúng ải. |
| M3-02 | P1 | M3 | D/config.json:13, D/stone.txt id 1–10, D/Ufo.txt:2–45, E/UFOModel.cs:32–35, E/PopupUFO.cs:118–124,135–197,206–240, E/UserCharacterModel.cs:173–179 | Core/UfoManager.cs:21–22,31,70–100,133–146, UI/UfoAndChooseEquipController.cs:241–305, Core/CosmeticBonusManager.cs:127–131,179,199, Player/UnitStats.cs:174–177 | Gốc cộng hai loại điểm HP/ATK bằng đá, có hoàn tác, trần 200.000. Local tăng chung bằng EXP trả 40 vàng/điểm, năm lựa chọn +50…150, trần Lv30. Đá trang sức đi đường khác. Mỗi cấp UFO cộng 25 mỗi chỉ số, thay giá trị cơ sở 0 bằng 20. | Theo dõi riêng HP và ATK của từng UFO, chọn/trả đá, chỉ trừ khi chốt, kiểm tra số thật vào trận. |
| M3-03 | P1 | M3 | E/PopupEquipController.cs:953–986,1271–1282, E/ItemUFOController.cs:30–56, E/GXMLParser.cs:76–81 | UI/UfoAndChooseEquipController.cs:163–172,198–210, Core/UfoManager.cs:70–100 | Gốc tách dùng, nâng và xác nhận mua. BoomBa mặc định có UFO 1 và 2, chọn chiếc 1, EXP ban đầu 25/100. Nhấn mua trừ Gem theo price nếu dương, nếu không thì trừ 500 Gem, rồi tự trang bị. Parser B chưa chứng minh require là giá bán. | Tách xác nhận, sở hữu và sử dụng. Giá, trạng thái sở hữu ban đầu là UNVERIFIED — cần xác minh thêm. |
| M3-04 | P2 | M3 | G/RoomTeamScene.unity:12230,12248, G/RoomBossScene.unity:10332,10350, E/CanvasAvatarUI.cs:141–159 | LobbyScene.unity:126875–126893, UI/RoomTeamPanelController.cs:268–280,309–349, UI/UfoAndChooseEquipController.cs:241–305 | Có năm tài nguyên UFO cho Trang bị. Phòng chờ chưa có đường cập nhật aniUfo Idle tương ứng. | Hiển thị UFO đã chọn ở phòng có node gốc. Hình UFO trên sân chiến đấu là UNVERIFIED — cần xác minh thêm. |
| M3-05 | P1 | M3 | P/roomscene/PopupChooseEquip.prefab:490,777,1116,1395, E/PanelRoom.cs:123–125, E/PopupChooseEquip.cs:94–107,127–131 | LobbyScene.unity:126343–126348,126869–126875,109158–109223,82823–82825, UI/LobbySceneController.cs:233,264,363–365, UI/RoomTeamPanelController.cs:100,179–184, UI/UfoAndChooseEquipController.cs:72–77,91–100,311–324 | Rủi ro lần mở đầu từ Đội. Controller nằm trên PopupEquip tắt, listener ở Awake, tìm cả object tắt rồi chuyển cha con. Backdrop nhận raycast, Close không có callback YAML. Chưa chứng minh kẹt bằng Play Mode. | Khởi tạo độc lập một lần trước khi mở từ mọi phòng. Kiểm tra cả đường Boss bật cha ở UI/RoomBossExplorationController.cs:106–112,139–153. |
| M3-06 | P1 | M3 | E/UserInventoryModel.cs:576–588, E/PopupChooseEquip.cs:23–34,47–84, E/HotKey.cs:58–59,83–84, D/item_consume.txt:139–144,283–285 | UI/UfoAndChooseEquipController.cs:338–371,391–432, LobbyScene.unity:126908, Battle/BattleConsumableController.cs:30–34,55–64,81–94 | B lọc nhóm 38–47 cho hai ô, có tooltip, tránh trùng. Local cho cả 18 và có nhánh in #id thay tên. | Lọc theo kho, giữ hai ô khác nhau, hiển thị tên/mô tả và xử lý ô hết số lượng. Cùng quy tắc với M1-04. |
| M3-07 | MISSING_FEATURE | M3 | G/GameSelectScene.unity:581–585,8831, P/common/PopupInventory.prefab:125–446,573, E/PopupInventoryController.cs:172–204,215–267,281–302, E/ItemConsumeModel.cs:9,17–19,23–31, P/common/PopupTransLevel.prefab:125,444,3282, P/common/PopupChooseGift.prefab:127,203,1102 | LobbyScene.unity:162527–162529,157478,65192,157553, UI/LobbySceneController.cs:156–157,635–644, UI/GadgetPanelController.cs:9–19,28–48, UI/ShopAndSellPanelController.cs:489–517, Core/UfoManager.cs:105–131 | Túi đồ đang mở Gadget sáu ô. Thiếu năm lọc Tất cả/Vật phẩm/Thực phẩm/Khoáng sản/Mảnh ghép, dùng 1/10/tất cả, chuyển cấp 19/20 và chọn quà 25/26/27/37, trứng 7. | Nối kho theo loại và ID, phục hồi các nhánh dùng có dữ liệu, bảo toàn lối vào Gadget. |
| M3-08 | MISSING_FEATURE | M3 | P/tooltip/ToolTipReviewPet.prefab:689–991, E/PopupEquipController.cs:685–740 | UI/EquipPanelController.cs:751–759,797–813, Core/GameSessionConfig.cs:117–120 | Chạm Pet chủ yếu chọn ngay. Thiếu panel xem, mặc, tháo về ID 0 và chuyển sang nâng sao theo Pet đang xem. Local ép ID từ 1 đến 11. | Tách xem và mặc. Cho phép tháo, xử lý trạng thái không Pet trước khi mở chức năng này. |
| M3-09 | P1 | M3 | P/homescene/PopupChangeAvatar.prefab:124–178, E/PopupChangeAvatarController.cs:38–96,108–123, D/avatar_hero.txt → typePrice, E/GXMLParser.cs:367–379 | UI/PlayerProfileController.cs:200–206,238–255, Core/SocialManager.cs:427–429, Core/GameSessionConfig.cs:99–103 | Local đặt miễn phí 33 ảnh. B có điều kiện mở, giá và xác nhận. A và B dùng tên trường khác nhau. | Đối chiếu typePrice với unlock_type trước khi áp giá, phân biệt ảnh đã có và ảnh khóa. |
| M3-10 | P2 | M3 | P/homescene/InfoPlayerCommon.prefab:230–322,376–466, E/InfoPlayerCommonController.cs:86–136 | UI/PlayerProfileController.cs:111–151,258–276 | Một số trường cố định như ID 100001, 65% và Hỏa Long Bang chưa phản ánh nhân vật đang xem. | Dùng hồ sơ local, lịch sử và bang thật. Ẩn trường không có nguồn. |
| M3-11 | P2 | M3 | P/common/PopupGiftCode.prefab:105,1031, E/PopupGiftCode.cs:19–41 | UI/SettingsPopupController.cs:50–56,118–139 | Có thưởng một lần 50.000 vàng + 200 Gem nhưng chỉ mã thử BOOMBA2026. Báo sai/rỗng có thể lộ mã, thiếu trình bày phần quà. | Phân biệt rỗng, sai và đã nhận. Dùng popup quà cho mã local đã xác nhận. Giá trị mã gốc chưa rõ. |
| M3-12 | P1 | M3 | G/RoomBossScene.unity:129,677,1344,5505, P/roomscene/PopupGateBoss.prefab:200,293,423,462,501–506,2430–2880, E/ChoseGateController.cs:38–69,98–104, D/map.txt → id 1 | UI/RoomBossExplorationController.cs:74–83,93–98,165–173,226–241, UI/CampaignPanelController.cs:99–101,131–137,306–327 | Dự báo ba địch theo đảo thay cho từng ải. Ải 1 có một loại, 100 vàng và 10 EXP. Thiếu danh sách rơi, x10 chưa ẩn theo times_atk dương. Kiểm quota đã có. | Dùng bản ghi đang chọn cho quái, quà và x10. Button_Refesh gốc tắt, giữ nguyên. |
| M3-13 | P2 | M3 | P/roomscene/RankBoss.prefab:234–270,324,438, E/RankBoss.cs:173–195, E/ItemRankBossController.cs:30–39 | UI/RoomBossExplorationController.cs:316–346 | Năm dòng dựng sẵn, có thể hiện 00:82 ở đảo 7 thay định dạng phút/giây/phần giây. | Lưu thời gian thật theo ải, định dạng có nhớ phút, hiện trống khi chưa có thành tích. |
| M3-14 | MISSING_FEATURE | M3 | G/RoomWarClanScene.unity:1301,1429,1503,1841,8485, E/RoomWarClanSceneController.cs:8–12,52–76,158–168, P/warclanscene/PopupInfoGateWarClan.prefab:124–238,517–670 | UI/WarClanMapController.cs:107–169, Core/GameManager.cs:83–104, Monster/MonsterSpawner.cs:73–101 | Chọn cổng đi thẳng vào PvE. Thiếu phòng, lịch sử, thời gian và điểm cá nhân/bang. Mode 1 tắt bot nên nhánh nhân HP bot không áp dụng, có đường vào SpawnTestWave. | Tách thông tin cổng và phòng trước trận. Xác minh đội hình của từng cổng trước khi thay sóng thử. |
| M3-15 | MISSING_FEATURE | M3 | E/MapWarClanSceneController.cs:89–117, P/warclanscene/PopupStatisticalWarClan.prefab:14, P/warclanscene/PopupRankPlayerWarClan.prefab:128 | UI/WarClanMapController.cs:52–57, Core/ClanManager.cs:353–369 | Thống kê và xếp hạng người chơi Chiến Bang đang dùng thông báo hoặc bảng chung. | Dựng hai chế độ xem theo điểm và lịch sử cổng local. |
| M3-16 | P2 | M3 | E/MapWarClanSceneController.cs:253–267, P/warclanscene/PopupInfoGateWarClan.prefab:498–650 | UI/WarClanMapController.cs:122–125,163–164, Core/GameManager.cs:521–524, Core/ClanManager.cs:353–369 | Có hai vùng thưởng gốc. Giao diện hứa ×1,5 nhưng nhánh thắng cộng 3.000 vàng ở cả hai chế độ. | Hiển thị theo kết toán. Hệ số gốc là UNVERIFIED — cần xác minh thêm. |
| M3-17 | P1 | M3 | G/RoomWarClanScene.unity:8485, G/RoomBossScene.unity:677,1344, E/PopupEndGame.cs:382–405 | UI/WarClanMapController.cs:160–169, Core/GameSessionConfig.cs:37, UI/BattleHUD.cs:203–204,432–437, UI/CampaignPanelController.cs:329–347, Grid/GridManager.cs:129–139, Core/GameManager.cs:490–508,521–524, Core/ClanManager.cs:353–369 | Thoát giữa trận cổng chỉ dọn hoạt động. ID cổng tĩnh có thể đè map Chiến dịch kế tiếp và ghi cả kết quả bang. Khi đã có bang, thắng có thể thêm 50 điểm, 3.000 vàng và 20 huy chương. | Xóa ngữ cảnh khi rời cổng, bảo đảm chỉ một chế độ có quyền kết toán. Khác điều kiện HasClan đã sửa. |
| M3-18 | P1 | M3 | E/PanelRoomBoss.cs:74–109,133–146, D/map.txt → id 1 và 1001 | Core/GameSessionConfig.cs:31, UI/RoomBossExplorationController.cs:61,93–98,136–137,177–206, UI/CampaignPanelController.cs:50–52,121–128,152–156,244–245 | Sau Super → trận → Sảnh, biến của phòng mới khởi tạo thường, cờ tĩnh vẫn có thể là Super. Có nguy cơ chọn 1001 giá 5 khi đang thấy Thường giá 1. | Đồng bộ cờ lúc hiện phòng và kiểm ID, giá ngay trước trừ. |
| M3-19 | MISSING_FEATURE | M3 | P/common/PopupLevelUp.prefab:51,89,343, E/UserLevelModel.cs:23–34, E/Util.cs:670–675, E/PopupLevelUp.cs:25–31 | Core/PlayerEconomy.cs:209–223, Core/GameManager.cs:508, UI/CampaignPanelController.cs:234, UI/LuckyBoxPanelController.cs:91, UI/LuckySpinPanelController.cs:120 | Giá trị báo lên cấp bị bỏ qua ở nhiều nguồn. Thiếu popup và âm levelUp của nhánh tăng cấp khi currLevel khác 1. | Một luồng thông báo tăng cấp duy nhất, giữ thứ tự kết quả và hiệu ứng. |
| M3-20 | P1 | M3 | E/ArenaScene.cs:67, E/PopupEndGame.cs:382–408 | UI/SearchArenaOverlay.cs:93–98, UI/BattleHUD.cs:203–204,432–437, UI/LobbySceneController.cs:268–272, UI/ArenaPanelController.cs:69, Core/GameManager.cs:515–519, Core/ArenaTournamentManager.cs:213–228 | Cờ Arena có thể còn sau Pause → Sảnh → đóng Arena → Chiến dịch. Một thắng khác có thể tính vòng bảng +30 điểm, 2.000 vàng, 10 huy chương. | Tách yêu cầu mở lại bảng khỏi quyền ghi kết quả của trận đã rời. |
| M3-21 | MISSING_FEATURE | M3 | G/ArenaScene.unity:4984,19970, P/arenascene/PopupHistoryArena.prefab:1892,4473,4587–4589, E/PopupHistoryArena.cs:28–58, E/ArenaScene.cs:284–285 | UI/ArenaPanelController.cs:34–47,178–206,209–240 | Có bảng điểm và chọn đối thủ nhưng thiếu lịch sử nhánh đấu 30 ô, dấu loại và nhà vô địch. | Lưu kết quả từng vòng local và tái hiện sơ đồ. Điều kiện mở là UNVERIFIED — cần xác minh thêm. |
| M3-22 | P2 | M3 | P/actionscene/PopupRewardWorldBoss.prefab:105–179, E/PopupWorldBossController.cs:111–122, E/ItemGiftBossController.cs:13–33 | UI/WorldBossPanelController.cs:30–41, LobbyScene.unity:40540,118436–118439,140037, Core/WorldBossManager.cs:86–111 | Bảng gốc tách hạng, huy chương và quà. Local dùng nhãn Top tĩnh trong khi kết toán theo sát thương. | Tách hai tiêu chí, hiển thị đúng cách nhận local. Quà từng hạng gốc là UNVERIFIED — cần xác minh thêm. |

### 2.4. M4 · Dữ liệu và luật

| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |
|---|---|---|---|---|---|---|
| M4-01 | P1 | M4 | D/config.json:2–13, E/GXMLParser.cs:561–572, E/ItemGadgetModel.cs:46–50,85–87 | Core/PlayerEconomy.cs:65–81,209–223,280–309, Core/GadgetManager.cs:145–161, UI/PetFoodPanelController.cs:25,224–234 | Trần User 70 so với nhánh 99, Bom 150 và Gadget 500 chưa chặn trong giao dịch, Pet 50 so với 30. Các đường xử lý EXP không thống nhất. | Dùng trần theo trường tại nguồn ghi và UI. Giữ giá Gadget đúng cấp kế × rank × 2.500. |
| M4-02 | P1 | M4 | D/config.json:9–11, E/PopupClanCreateController.cs:153,203, E/GXMLParser.cs:568–570 | Core/ClanManager.cs:52,204–222 | Tạo bang dùng 500 Gem, chưa ép Lv10 tại giao dịch, trong cấu hình là 2.000 và Lv10. | Đọc ngưỡng và chi phí Gem theo E/GXMLParser.cs:568–570, xác nhận phạm vi điều kiện cấp. Phí đổi tên 1.000 là trường khác. |
| M4-03 | P1 | M4 | D/Symbol.txt → symbol id 1 require 5, D/set_avatar.txt → lock, D/bomb.txt:2–3, D/character.txt → price, E/PopupEquipController.cs:685–740 | UI/EquipPanelController.cs:456–473,600,1129–1171, UI/ShopAndSellPanelController.cs:341–354 | UnlockAllForTesting bật mặc định, nhiều loại luôn được xem là đã có, nhánh mua/hợp thành bị che. Không thể đánh giá giá trị phần thưởng bằng hồ sơ này. | Tách hồ sơ thử, dùng sổ sở hữu thật cho mua, mặc và nhận. Bộ đồ khởi tạo chính xác là UNVERIFIED — cần xác minh thêm. |
| M4-04 | P1 | M4 | D/item_consume.txt → pricetype, price, id 5/15/18, E/PriceType.cs:6–10, E/GXMLParser.cs:326–327, E/ShopModel.cs:3–13, E/ShopItemController.cs:53–65,113–131 | UI/ShopAndSellPanelController.cs:111–126,294–318 | 55 dòng loại 0 NotSale có thể vào vòng bán Gem. 14 dòng loại 2. Giá tối thiểu 10 làm id 15 và 18 từ 1 thành 10, id 5 từ 0 thành 10. | Dùng cờ và giá từng mặt hàng. ShopModel có priceType riêng, danh mục bán chính xác là UNVERIFIED — cần xác minh thêm. |
| M4-05 | P1 | M4 | D/bomb.txt:1–3, E/GXMLParser.cs:34–36, D/item_gadget.txt:1–3, D/character.txt → price | UI/ShopAndSellPanelController.cs:328–362,371–399,419,458, LobbyScene.unity:157414–157465 | Bom 2 có gold 40.000 và price 100, UI coi 100 là vàng và đánh ID từ mảng icon 25 phần tử. Gadget dùng 15.000 + 5.000 × rank, Pet 150 + 50 × chỉ mục. Tướng có đọc price. | Dùng ID dữ liệu độc lập với vị trí ảnh. Đơn vị price và danh sách chào bán Pet/Bom/Gadget của từng bản là UNVERIFIED — cần xác minh thêm. |
| M4-06 | P1 | M4 | D/thanhly.json → type 7/11/10/9/20/8 × rank 1–5, E/PopupShopController.cs:148–168, E/RewardModel.cs:11–65 | UI/ShopAndSellPanelController.cs:127–166,489–510 | Bán các món tiêu hao type 3 theo bảng type 7, lấy rank từ vị trí i % 5 + 1. Giá có thể phụ thuộc thứ tự danh sách. | Tra cặp loại và phẩm chất thật, không áp giá cho tổ hợp vắng trong bảng. |
| M4-07 | P1 | M4 | D/upgrade_bomb.json → level 2–150, D/material.json → type/point/rank, D/item_consume.txt id 5, E/UpgradeBoomController.cs:205–220,247–262,405–424 | Core/PlayerEconomy.cs:91–101,163–167,280–309, UI/UpgradePanelController.cs:118–119,137,185–194,241–263,307–315 | Chỉ dùng vàng. Ô nguyên liệu hiện 12, 15…27 không có hành động. Tỉ lệ 85% hoặc 100% thay cho tổng từng round(point/requirePoint × 100) cùng hệ cộng 30 điểm phần trăm nếu có đá. | Kết nối kho, hoàn tác chọn và tính tỉ lệ hiển thị theo gốc. Cách làm tròn xác suất thực nhận khi vượt 100 chưa có bằng chứng. |
| M4-08 | P1 | M4 | E/ItemHeroEquipControl.cs:55–61, E/RewardModel.cs:35,439–445, E/BombConstant.cs:65–68, D/config.json:4 | UI/EquipPanelController.cs:513–517, Core/PlayerEconomy.cs:153–162,226–235, UI/UpgradePanelController.cs:60–90,301–319, LobbyScene.unity:157779–157795 | Đúng công thức EXP Tướng nhưng thanh chỉ đọc. Thiếu nhận type 13 theo ID. Có hàm mua cấp bằng vàng, UI lò chính nối Bom/Gadget. | Ghi EXP theo Tướng, cộng dồn và chặn ở 70. Tránh mở thêm tab chưa có căn cứ. |
| M4-09 | P1 | M4 | D/config.json:6, E/PopupEquipController.cs:862–881, E/BombConstant.cs:45–48,70–78 | UI/EquipSubPopupsController.cs:247–290, UI/EquipPanelController.cs:956–957,1001 | Trang phục giới hạn 10, thu 5.000 + 2.500 × cấp, thanh SkinExp chỉ đọc. B giới hạn 20, một nhánh hiển thị cấp kế × 10 × rank, hàm khác cấp kế × 50 và 0 vàng. | Tra đúng nhánh click trước khi đổi chi phí, gắn mảnh với ID. Công thức cuối cùng là UNVERIFIED — cần xác minh thêm. |
| M4-10 | P1 | M4 | D/slot_machine.txt:1 → data và pay-table[0..11] | UI/SlotMachinePanelController.cs:22–25,186–202 | Máy trả jackpot hoặc ×5 cho bộ ba, ×1,5 cho mọi đôi. Bảng gốc có bộ ba 2 ×500, bộ ba 10 ×10, hai 10 ×5 và một 10 ×2. | Ghép ký hiệu theo ID và thứ tự ưu tiên bảng, xác minh riêng sentinel −1. Không suy xác suất quay từ bảng trả thưởng. |
| M4-11 | MISSING_FEATURE | M4 | D/tip_action.txt → id 1,3,2,5,105, E/DatabaseModel.cs:77,284–288 | UI/ExplorationActivitiesController.cs:78–149,229–237, UI/SceneLoadingOverlay.cs:56 | Có lời nhắc tải cảnh và văn bản độc riêng nhưng thiếu bộ tip Hoạt động theo ID. | Đọc đúng bảng và hiển thị ở ngữ cảnh tương ứng đã xác nhận. |
| M4-12 | P1 | M4 | D/quick_menu.json → QuickMenu.functions, E/ItemQuickMenuScript.cs:17–75 | Core/EventAndQuickMenuManager.cs:227, UI/QuickMenuPopupController.cs:116–156 | Các mã 1/2/4/5 dồn về Chiến dịch, 12/13 về cửa hàng. B phân biệt đổi, săn, tinh thạch, sự kiện và tab con. | Theo B, mã 9 mở tab 3 của PopupEquip, 10 và 11 mở tab 2, 14 mở mục 2 của UpgradeBoom. Đối chiếu từng mã còn lại trước khi nối đích. |
| M4-13 | P1 | M4 | D/map.txt → gate_boss[].drop_item, E/ChoseGateController.cs:38–58, E/RewardModel.cs:11–65,86–98 | Monster/MonsterSpawner.cs:14–23,46–69, Core/GameManager.cs:490–508, UI/CampaignPanelController.cs:228–234 | Bỏ mảng rơi ở 54 ải Super. Đánh tay nhân lại vàng/EXP ×1,5 trong khi quét lấy gốc. A đã có hai dãy số riêng. | Đọc và hiện từng dòng quà, đối soát hai đường. Hệ số chi trả và phép rút thưởng thực là UNVERIFIED — cần xác minh thêm. |
| M4-14 | P1 | M4 | D/login_7_days.json → ngày 4–7, E/RewardModel.cs:11–65 | Core/PlayerEconomy.cs:107–116,343–366, UI/DailyRewardPanelController.cs:84–85 | Chỉ cộng tiền. Thiếu quà trang phục 4 và 25 ngày 4–5, vật phẩm 3 ×20 ngày 6, nguyên liệu 4 ×20 ngày 7. | Giải mã từng loại quà theo ID, lưu và hiển thị biên nhận theo ngày. |
| M4-15 | P1 | M4 | D/vip_benefit.txt → dãy quà cấp 2, E/RewardModel.cs:11–65,307–318 | UI/VipBenefitPanelController.cs:55,68–76,112,128–145 | Dùng vàng tìm được hoặc 50.000 × cấp. Ví dụ cấp 2 còn có mảnh Pet 5 ×20 và Bom 28, ngoài 150.000 vàng. | Đọc đầy đủ bộ ba loại, ID, số lượng. Không coi Bom 28 là Đá Omega 28. |
| M4-16 | P1 | M4 | D/material.json → id 1–25, atomic/rank/type, E/GraftSceneController.cs:109–141,201–214, E/SlotSoulGraft.cs:18–22 | UI/CraftPanelController.cs:23,45,58–59,72–112, Core/GameManager.cs:484–487 | Gộp 25 loại theo ba bậc, ghép 3 đổi 1, mua 3 giá 3.000. Mất thông tin hệ và ID khi chuyển sang lò. | Định danh theo ID và loại. Công thức ghép từng món là UNVERIFIED — cần xác minh thêm, không suy từ atomic. |

### 2.5. M5 · Hình và âm

| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |
|---|---|---|---|---|---|---|
| M5-01 | P2 | M5 | D/bomb.txt → type, E/GameState.cs:477–481, E/BombModel.cs:5, E/GameOfflineScene.cs:192, E/GameScene.cs:1407,1432, P/game/bomb/explosive/Explosive_1.prefab:13,31,48 và P/game/bomb/explosive/Explosive_{5,6,7,8}.prefab:146 | Bomb/Bomb.cs:380–387, Bomb/BombManager.cs:124–131,147, Bomb/BlastEffect.cs:49–85, BattleScene.unity:9414–9419 | B tra [1,5,6,7,1,8] cho type 0…5. Local lấy dư 4, lần lượt Thủy/Thủy/Kim/Mộc/Thổ/Thủy. Bom 1 type 5 sai hệ hiển thị. | Tra theo type, giữ nhánh sprite 1 riêng. Kiểm cả thân, đầu tia và góc giao. |
| M5-02 | P2 | M5 | P/game/item/Item_1001.prefab:166,182–183, P/game/map/Caltrops_1.prefab:186,202–203, E/GameScene.cs:1147–1148 | Bomb/BearTrap.cs:36–40,67–70, Grid/GridManager.cs:276–286 | trap1 và trap2 có Idle lặp. Local dùng sprite tĩnh cho bẫy tương ứng. | Đối chiếu đúng loại đặt và bẫy có sẵn, giữ logic va chạm. Không mở lại BUG-007. |
| M5-03 | P2 | M5 | P/game/effects/Effect_14.prefab:162,178, P/game/item/Item_1022.prefab:151,167–168, E/GameScene.cs:1150–1152 | Player/HeroSkillController.cs:159–163,220–233 | Có tài nguyên skill/char08 và skill/skill1 cho cụm kỹ năng Tiên cá. Local tạo vòng tròn sprite. | Khớp hình đặt và kích hoạt, giữ riêng câu hỏi bán kính. |
| M5-04 | P2 | M5 | P/game/player/Player_1.prefab:351,357,579,595,886,902, E/PlayerController.cs:291–303,494–508 | Assets/_Project/Prefabs/Player_TiLun.prefab:16,102,138,271,352, Player/UnitStats.cs:414–420,607–615,798–800 | Gốc gắn Focus nhận diện bản thân và SaiYan khi SUPER_MEN. Prefab local có SpineVisual và Shadow, trạng thái chủ yếu đổi màu/chữ. | Gắn đúng đối tượng, gỡ khi hết hiệu lực và khi tái sinh. |
| M5-05 | P2 | M5 | P/game/effects/Effect_1.prefab:119–121,199,295, P/game/effects/Effect_2.prefab:99,181, E/GGSound.cs:15–20 | Player/HeroSkillController.cs:102–110,133–135, BattleScene.unity:3882–3884,3912–3926 | Hồi máu có buff_heal và buff_heal/chan kèm cuuthuong, hiệu ứng 2 có lens. Local một lớp và dùng cure hoặc powerUp ở nhánh tương ứng. | Ghép lớp chân/thân và âm đúng sự kiện. Kiểm cả người thi triển và người nhận. |
| M5-06 | P2 | M5 | P/game/effects/Effect_{3…10}.prefab:99–101,179, E/GGSound.cs:15–20, E/GameScene.cs:1095–1122,1139–1152 | Player/PetSkillController.cs:128–130,142–144,149–159,167–169,214–226,281–291, BattleScene.unity:476–479 | Nhiều cặp hình/âm khác prefab, gồm vòng trâu, trứng và lớp đóng băng. Xem ma trận M5 dưới bảng. | Đối chiếu từng event trước khi thay, tránh phát hai lần từ cùng hiệu ứng. Giữ cơ chế Pet đã đóng. |
| M5-07 | P2 | M5 | P/game/map/monsters/Monster_13.prefab:437,453, P/game/map/monsters/Monster_21.prefab:262,287, E/BossController.cs:37–52, D/map.txt → id 21,3200 | Monster/MonsterSpawner.cs:126–149,260–280, Monster/BossController.cs:137–145,204–240, Core/AudioManager.cs:159, BattleScene.unity:8026 | Quái 13 có Protect_dark, 21 có crab_attack. Local dùng shield chung, chưa có đường gọi âm cua trong pha đánh. | Xác định đúng pha và ID trước khi gắn, không áp cùng hiệu ứng cho mọi lần sinh. |
| M5-08 | P2 | M5 | P/tooltip/ToolTipReviewPet.prefab:2331,3101, P/tooltip/ToolTipUpgradePet.prefab:2082,2852 | LobbyScene.unity:126724–126725,129287,38553, UI/EquipSubPopupsController.cs:354,370–373,380–387 | Tham chiếu tới hai component còn tồn tại nhưng skeletonDataAsset rỗng. Hiệu ứng arrow_pet và levelup có thể thoát sớm. | Gắn dữ liệu Skeleton, kiểm Idle/Run2 và lúc giao dịch thành công. |
| M5-09 | P2 | M5 | P/shopscene/PopupUpgradeBoom.prefab:6479,10541, E/UpgradeBoomController.cs:623–626 | LobbyScene.unity:157852–157854, UI/UpgradePanelController.cs:55–56,326–340 | Gốc có aniUpgrade và bomb_upgrade. Hai trường VFX lò trống, nhánh thành công chỉ âm và chữ. | Nối đúng hiệu ứng theo hành động và phân biệt thất bại. |
| M5-10 | P2 | M5 | P/common/PopupReward.prefab:127, P/missionscene/ItemReward.prefab:37,202, E/popup_show_gift.cs:19–29,40–50, P/common/Effect_Open_Chest.prefab:100, E/PopupLuckyBox.cs:299–301, E/PopupGift.cs:33–62 | UI/LuckyBoxPanelController.cs:83–95,111–136, Player/SpineCharacterController.cs:139–141, LobbyScene.unity:44246–44247 | Thiếu trình bày từng thẻ quà cách nhau 0,5s. openGiftVfx rỗng làm lệnh tại local không có hình. B có cờ needEffect mặc định tắt. | Đối chiếu theo loại quà, chỉ bật hiệu ứng Start khi đúng nhánh. Không bắt buộc mọi rương phải phát. |
| M5-11 | P2 | M5 | E/SlotMachineScript.cs:223,235–240, E/SlotItemSMScript.cs:123–130, P/slotmachine/SMGemEffect.prefab:16 → m_Name | LobbyScene.unity:89101–89105, UI/SlotMachinePanelController.cs:144–147,174–180,198–209, UI/LobbySceneController.cs:739–742 | Gốc quay lặp sm_spinning, dừng sm_result, thắng sm_cashout và popsicle_breaker với Gem. Local PlayOneShot, dừng bằng button_click. | Đồng bộ quay, dừng và thắng, cắt vòng âm khi đóng. |
| M5-12 | P2 | M5 | G/GameSelectScene.unity:8312,13169,13632,13974, E/GameSelectScene.cs:203–253 | LobbyScene.unity:60692,60737,50013,50059,56856,56902,139764,139810,157482,157489,157529, UI/LobbySceneController.cs:841,864–869 | Icon cúp là sprite. Có RedExcl 22×22 thiếu sprite, các tham chiếu chấm nhiệm vụ, thư và sự kiện bằng 0 thay cho notification/Idle. | Đối chiếu tín hiệu có quà, đã nhận và tái mở. Xác nhận cả hình thực tế, tránh quy mọi Image trống thành lỗi. |
| M5-13 | P2 | M5 | P/warclanscene/big_map_super.prefab:3059,5392,6175,10058 | UI/WarClanMapController.cs:81–99, LobbyScene.unity:158325–158326 | Bản đồ Super dùng nền và cổng tĩnh, thiếu các lớp water, lava, mushr, boat. | Tách lớp trang trí đúng vị trí và bảo toàn vùng bấm cổng. |
| M5-14 | P2 | M5 | D/pet.txt → food, D/pet_fruit.txt → name, E/PopupPetFoodController.cs:226–238 | UI/PetFoodPanelController.cs:79–81,150–154, LobbyScene.unity:115131–115144 | Trạng thái chưa chọn in tên trường (pet.food). Lời nhắc yêu cầu bấm HỦY nhưng cancelButton rỗng, thao tác hủy đang gắn vào nút đóng. | Dùng hướng dẫn theo thao tác có thật và tên quả, xác nhận đóng không tiêu kho. |
| M5-15 | P2 | M5 | E/PopupEndGameOffline.cs:34–57, E/PopupEndGame.cs:123–141, E/StageClearController.cs:25–28 | Core/GameManager.cs:530–536, Core/AudioManager.cs:147,163–173 | Local thắng mọi campStage dương gọi clearStage không dừng nhạc như PlayWin/Lose. B tách popup dừng nhạc và StageClear. | Đối chiếu sự kiện hiển thị trước khi gắn clip, kiểm nhạc nền không chồng khi chuyển cảnh. |
| M5-16 | P2 | M5 | P/shopscene/ShopItem.prefab:439,457,495, E/ShopItemController.cs:53–65,113–131, E/PopupBuyItem.cs:120–124 | LobbyScene.unity:136604, UI/ShopAndSellPanelController.cs:343–354,472–480,567–573,612–618 | Có chặn mua trùng/đầy nhưng statusText rỗng làm mất phản hồi. Gốc phân biệt đã có, hết hàng và không bán. | Hiện lý do tại thẻ hoặc thông báo, giữ nguyên kiểm tra giao dịch đã sửa. |

### 2.6. M6 · Tiến trình và lưu

| ID | Mức độ | Module | Bằng chứng APK gốc (file/dòng/key) | Hiện trạng BoomBa (file/dòng) | Mô tả sai lệch/thiếu | Đề xuất sửa chuẩn APK |
|---|---|---|---|---|---|---|
| M6-01 | P0 | M6 | D/map.txt → energy, D/config.json:8, E/UserStaminaModel.cs:13–34, E/Timer.cs:25–29, D/item_consume.txt id 8 | Core/PlayerEconomy.cs:28–62,238–256, Core/EventAndQuickMenuManager.cs:46,79–123,131–161, UI/CampaignPanelController.cs:152–181,329–347, UI/BattleHUD.cs:764–778, Core/GameManager.cs:545–560 | Hồ sơ mới tối đa 260 thể lực cho tối thiểu 420. Thiếu hồi +1 theo nhịp 900 giây dưới trần và chưa có luồng dùng thuốc +20. Chờ qua ngày không giải quyết. | Khôi phục bộ đếm từ cấu hình, xử lý trần và lưu thời gian. Kết nối dùng id 8 từ kho. Tránh suy cơ chế bù nhiều chu kỳ vắng mặt. |
| M6-02 | P0 | M6 | D/pet.txt → id 3/4/6/11, evolutionStar/Mega/Avatar, D/config.json:2, E/BombConstant.cs:50–53, E/PopupEquipController.cs:824–853, E/ToolTipReviewPet.cs:70–98,203–215, E/ItemConsumeModel.cs:29 | UI/EquipPanelController.cs:456–465,732–736,804–835, UI/EquipSubPopupsController.cs:74–94,320–378, LobbyScene.unity:126692–126698,126718–126730, Data/HeroDatabaseLoader.cs:10–28, Player/PetFollower.cs:42–51 | Đường có callback dừng ở 3★. Không có nguồn cộng GemMega và mảnh. B nâng sao bằng mảnh, tiến hóa dùng Omega, có cấp tiến hóa riêng. Local đổi hình ở 5★ và chặn sao tại 5. | Tách hai giao dịch, dùng kho id 28, nối thưởng mảnh theo ID. Bảo toàn hình đã có, không cho tăng miễn phí nếu mất callback. |
| M6-03 | P1 | M6 | D/pet.txt → hp/sHp/evolutionStat, E/PetModel.cs:107–162 | Player/UnitStats.cs:180–186, UI/EquipPanelController.cs:844–846, UI/PetFoodPanelController.cs:124–127 | B nhân phần tăng theo cấp với star + 1. Local nhân cả tổng với 1 + 0,15 × (star − 1). Gấu Lv2 1★ trước bonus cho 59 local so với 73 theo B. | Dùng chung phép tính cho xem trước và vào trận. Kiểm chứng riêng biểu thức cộng tiến hóa bất thường của B. |
| M6-04 | P1 | M6 | D/pet.txt → food, D/pet_fruit.txt → id/exp, D/item_consume.txt id 22, E/PopupPetFoodController.cs:226–238, E/BombConstant.cs:55–58 | UI/PetFoodPanelController.cs:23–25,73–111,134–179,185–234, LobbyScene.unity:115131–115143, Core/GameManager.cs:490–508 | Bốn nút cho bảy quả hợp lệ, không phân trang. Kho chỉ có mặc định và trừ. Ví dụ Gấu hết quả bấm được trước Lv15. | Cho truy cập đủ danh sách, ghi FruitQty theo ID từ quà xác nhận, giữ việc khóa đúng Pet khi xác nhận. |
| M6-05 | P1 | M6 | D/item_consume.txt → id 5/8/15/22/28, E/ItemConsumeModel.cs:7,11,29, E/ChoseGateController.cs:133–180 | Core/UfoManager.cs:105–129, UI/ShopAndSellPanelController.cs:159–160,309–318, UI/UpgradePanelController.cs:118–119,307–315, Core/PlayerEconomy.cs:259–277, UI/CampaignPanelController.cs:210–227 | Mua tăng ConsumeQty, chức năng trừ số dư song song hoặc không có hành động dùng. Bomb nguyên tử 15 không bổ sung SweepTickets, đá 5 không bổ sung LuckyCharmQty. | Một giao dịch kho cho mỗi ID, phân biệt vật phẩm và chỉ số sau khi dùng. Đối soát dữ liệu cũ trước chuyển đổi. |
| M6-06 | P1 | M6 | D/material.json → id 1, E/SlotSoulGraft.cs:18–22, E/GraftSceneController.cs:109–141 | UI/CraftPanelController.cs:23,58–59,72–112, Core/GameManager.cs:484–487 | Cùng MatQty_1 chưa ghi, lò hiện 9 còn thưởng đọc 0. Thắng đầu +3 có thể biến 9 thành 3. | Dùng cùng hàm khởi tạo và cộng. Số dư đầu gốc là UNVERIFIED — cần xác minh thêm. |
| M6-07 | P1 | M6 | P/actionscene/PopupWorldBoss.prefab:143,273, E/PopupWorldBossController.cs:47,104–125, E/GiftWorldBossController.cs:57–60 | UI/WorldBossPanelController.cs:78–83,119–129, UI/BattleHUD.cs:176–201, BattleScene.unity:6183,6195, Core/WorldBossManager.cs:24–67,93–122, Core/GameManager.cs:466–470,541–571 | Vào chính trừ lượt và reset sát thương. Restart ải 200 không qua hai bước đó, có thể tái dùng sát thương để ghi thư. | Dùng chung kiểm tra vào lượt và reset đúng lần, chặn khi hết. Xác nhận khả năng bấm ở từng loại popup. |
| M6-08 | P1 | M6 | E/PopupHuntingController.cs:49–70, E/GateHuntingController.cs:34–60, E/PopupMaterialActionController.cs:47,63–81, E/GateMaterialController.cs:42–62 | UI/ExplorationActivitiesController.cs:52–75,95–104,154–196,202–257, Core/GameManager.cs:472–488 | Có điều kiện theo cấp ở B. Local mở năm mức mỗi loại, trả thưởng bằng mảng/hàm cố định. Không có kiểm cấp tương ứng khi vào. | Ánh xạ cổng và điều kiện trước khi trừ lượt. Mốc cấp, phí và lượng quà chính xác của từng tầng là UNVERIFIED — cần xác minh thêm. |

### 2.7. Kiểm tra chéo và các giới hạn bằng chứng

Các mục sau giải thích trường hợp khớp, giao nhau giữa các module và những quy tắc chưa thể suy ra. Không cộng thêm ID.

#### Địa hình, vật phẩm và điểm sinh

Quét `D/map/map_*.json` theo các mảng `box`, `obj_item`, `player_pos`, `monsters`, `items` và khóa `time`. Có 267 bản đồ 13×13, mapId khớp tên, không phát hiện hai box trùng tọa độ trong cùng bản đồ. Tổng 30.560 box. Đọc tên và tính chất theo `E/Square.cs:13–31,62,154`, đối chiếu `Grid/GridManager.cs:207–331,481–494,644–652,753–764`. Cả mười mã xuất hiện đều có nhánh local. Mười nền gồm Grass 40, Candy 38, Volcano 38, Desert 37, Ice 34, Boat 31, Sea 21, Angcovat 18, Gold1 8 và Gold 2.

| box.type | Loại | Số ô | Số map | Đối chiếu local |
|---:|---|---:|---:|---|
| 4 | Gỗ | 13.706 | 258 | Vật cản phá được |
| 5 | Đá | 15.951 | 265 | Vật cản cứng |
| 7 | Nước | 394 | 35 | Kiểm dự báo lửa M1-07 |
| 8 | Cỏ | 2 | 1 | map_9000, đổi độ trong suốt |
| 9 | Gai | 114 | 20 | Làm chậm và sát thương định kỳ |
| 15 | Hố | 96 | 19 | Dừng và sát thương |
| 16 | Băng chuyền trái | 73 | 14 | Lực theo hướng |
| 17 | Băng chuyền phải | 70 | 14 | Lực theo hướng |
| 18 | Băng chuyền lên | 79 | 14 | Lực theo hướng |
| 19 | Băng chuyền xuống | 75 | 14 | Lực theo hướng |

- `D/map/map_10001.json` có gai, hố và bốn hướng. `Player/PlayerController.cs:368–416` áp gai mỗi 0,9s với max(10, round(8% HP tối đa)), hệ số địa hình 0,65 và làm chậm 0,55 trong 1,5s. Hố gây max(12, round(10% HP tối đa)), giữ 1,5s, nghỉ 3,5s. Băng chuyền 2,4 đơn vị/s. Đối chiếu `AI/BotController.cs:187–223`, `Bomb/Bomb.cs:132–190,336`. `E/Square.cs:33–35` còn khai báo HEAT 1066 và HAS_ITEM 1067, cả hai vắng trong box. Xem M1-13 về trường hợp có bom. Các hằng số chính xác trong A là **UNVERIFIED — cần xác minh thêm**. Ice xuất hiện ở 34 nền, không chứng minh băng trượt. Không tìm thấy mã box riêng cho trượt, bùn, cổng dịch chuyển, công tắc hoặc gió. Chưa đủ cơ sở thêm các loại ô này.
- Mọi tọa độ dẫn theo JSON. `Grid/GridManager.cs:194–195,215` đảo trục Y về hệ tọa độ chơi, nên (8,1) trên map 14 tương ứng (8,11) khi kiểm ô trong Unity. Có 32.758 đối tượng nền trong 265 map (trừ 3000 và 9998), imgId 1–28. 1.056 điểm người chơi, 1.209 điểm quái với ID 1–21 và 23–28. Có 240 map có khóa items, chỉ hai map có phần tử. `D/map/map_1.json` có 4 × id 7 và 4 × id 8, `D/map/map_2.json` có 4 × id 1. `E/Item.cs:3,15,17` và `Grid/GridManager.cs:187–205,345–398,406–423` cho thấy cả ba có ánh xạ MaxPower, MaxSpeed, ExtraBomb. Không coi imgId nền là item nhặt được.
- `D/map/map_2210.json` có điểm sinh trên hố tại (3,9) và (9,3), `D/map/map_10001.json` có điểm trên băng chuyền (6,6). `Grid/GridManager.cs:333–358,452–476` có chỉnh vị trí bằng tìm kiếm theo chiều rộng và thêm biên cho 999, 2012, 3001, 9000, 9998. Có 230/231 tổ hợp tên nền, loại hình và imgId trong `Assets/_Project/Data/MapThemeCatalog.asset:16–951`. Cụ thể, 67/68 Background, 88/88 Wood và 75/75 Stone có imgId dương. Bỏ qua 13.123 biên đá imgId 0 vì `Grid/GridManager.cs:222–231` chỉ tạo va chạm. `D/map/map_3001.json` dùng Gold 5 ở năm ô, danh mục dòng 859–877 chỉ có 1–4. `Data/MapThemeCatalog.cs:28–40`, `Grid/GridManager.cs:197` có dự phòng. `E/GameScene.cs:962–970` có tra nền nhưng chưa tìm được Gold/Background_5 riêng trong A. Hình đích và vị trí sinh thực tế là **UNVERIFIED — cần xác minh thêm**.
- Có 165 map thiếu time, 92 bằng 0 và 10 bằng 60 (3002–3004, 3200–3206). M1-01 chỉ khẳng định sai khác khi bản đồ có thể vào trận. Trong 140 ải có 1.166 vị trí quái và 259 dòng chỉ số. `D/map/map_1.json` có sáu vị trí ID 1, `D/map/map_10.json` có ba ID 1, hai ID 2 và một ID 3. `Monster/MonsterSpawner.cs:115–150,297–320` chọn mỗi dòng một ô cách người chơi ít nhất 2,5 khi đủ ô, dùng hp/atk dương trực tiếp. Không lấy 1.166 trừ 259 để kết luận số quái bị thiếu.

#### Kỹ năng, bóng nước và HUD

| Câu hỏi | APK và BoomBa | Kết luận kỹ thuật |
|---|---|---|
| Trẩu Tre, 3s hay 4s | D/character.txt:46–55 mô tả 3s, id 1018 value 95 target 1 duration 4. Player/HeroSkillController.cs:116–129 giảm 95% cho cả đội 4s, hồi 60s. | Khớp trường số. Tạm giữ 4s. Thời điểm hết khiên trong bản chạy gốc là UNVERIFIED — cần xác minh thêm. |
| Tiên cá, rối loạn | D/character.txt:161–170 id 1021, 35%, 5s, hồi 60s. D/item_consume.txt id 38 mô tả hai hiệu ứng ngẫu nhiên của bẫy. E/PlayerStatus.cs:15,19 tách CHAOTIC 6 và AUTO_BOOMB 8. E/PlayerController.cs:1093–1135 có đảo hướng. Player/HeroSkillController.cs:159–164,220–225,249–278 và Player/PlayerController.cs:200–204,241–254 cho vùng bán kính 2,5, trúng một lần, 35% ATK, chia 50/50 đảo hướng hoặc đặt mỗi 0,55s trong 5s, quái chậm 0,55. | Có căn cứ cho hai trạng thái và thời gian vùng. Đồng nhất bẫy 38 với kỹ năng, xác suất chia đều, bán kính, chu kỳ bom và tác dụng lên quái đều UNVERIFIED — cần xác minh thêm. |
| Sóc, lướt hay tăng tốc | D/character.txt:190–199 ghi lướt về phía trước, hồi 15s, id 1023, [35], duration 5. E/GameScene.cs:1241–1249 phân biệt TELEPORT và DASH, E/PlayerController.cs:594–624 có lướt thẳng 0,3s. Player/HeroSkillController.cs:166–173 và Player/PlayerController.cs:563–604 lướt tối đa ba ô trong 0,3s. | Bằng chứng nghiêng về lướt. Liên kết trực tiếp 1023 với DASH, số ô, ý nghĩa 35 và 5 là UNVERIFIED — cần xác minh thêm. Chưa có căn cứ thêm tăng tốc 5s. |
| Trâu Chọi | D/pet.txt:319–333, Player/PetSkillController.cs:222–230,380–421 dùng trễ 2s, trong ba ô theo khoảng cách lớn nhất hai trục, 40% ATK Pet, trần 40% HP đích, hồi 35s. | Xem M1-05 cho phần giảm tốc duy nhất đang xét. Player/UnitStats.cs:207–254 có nhánh nội tại cấp 15/30 cho 11 Pet. |
| Bóng nước | E/GameState.cs:1029–1046 bật/tắt BURNING, E/PlayerController.cs:966–1003 xử lý nút. Assets/_Project/Prefabs/Player_TiLun.prefab:290–291 và Assets/_Project/Prefabs/Bot_TrauTre.prefab:346–347 cùng đặt 5s. Player/UnitStats.cs:60–68,485–490,655–723 yêu cầu đồng đội còn sống hoặc tự cứu, chưa dùng lần hồi, cứu về 40% HP và miễn nhiễm 1,2s. | M1-04 xác nhận khác nút. Thời gian, % HP, giới hạn lần cứu, khoảng cách và luật chạm thật của APK là UNVERIFIED — cần xác minh thêm. |
| Chạm cứu hoặc kết liễu | Player/PlayerController.cs:126–164,262–274 kiểm tra bán kính 0,85 khi chính người chơi bị nhốt. Người sống cứu đồng đội. AI/BotController.cs:91–97,299–311,335–347 dừng khi bị nhốt, có cứu khi an toàn. Monster/MonsterController.cs:168–185 có sát thương theo ô và hồi chiêu. E/GameState.cs:1029–1046 không định nghĩa bên chạm. | Chưa thấy đường đối xứng cho người sống chạm bot địch đang bị nhốt. Thử hai chiều, chạm đồng thời và hết giờ. Không kết luận luật quái từ luật nhân vật. |
| HP, timer, team và Pause | G/GameScene.unity:654–659,767,1009,1465,4439–4459 và P/game/player/Player_1.prefab:208–275 có timer, team mặc định ẩn và HP trên đầu. BattleScene.unity:1157–1162,1430–1435,5027–5052,8306–8311, UI/OverheadUnitUI.cs:51–101,141–152 dùng HP trên đầu và ẩn cụm góc. R/images/sprites/gameoffline/PopupPause.prefab:157,195, UI/BattleHUD.cs:158–183,203–208 có dừng, tiếp tục và thoát. | Cấu trúc chính có mặt. Điểm neo pixel, trạng thái hiện team sau khi vào từng mode và đích thoát là các ca chụp lại. |
| KillFeed và Sudden Death | E/GameState.cs:524–532 có DROP_SQUARE. Core/GameManager.cs:286–307 chỉ ở chế độ 0/2 phù hợp, 30s cuối, nhịp 0,45s. UI/BattleHUD.cs:345–356 hiện một thông báo 2,6s. Có đường gọi Monster/BossController.cs:157, Monster/MonsterSpawner.cs:171, Battle/BattleConsumableController.cs:232. Core/GameManager.cs:354–366 không ghi danh sách hạ gục tại nhánh chết. | Có cảnh báo, chưa chứng minh gốc có nhật ký hạ gục nhiều dòng. Mốc và nhịp rơi gốc là UNVERIFIED — cần xác minh thêm. Không mở lại BUG-032. |

#### Màn hình, ngữ cảnh và các trường hợp dễ báo nhầm

- **Hai nhánh chơi.** `G/SplashScene.unity:170–186,2994–2997` và `B/Scene/SplashScene.unity:118–133,544–547` cùng trỏ GUID `f9b8ddf8f9653589bf6257733f456f8e` của SwitchModeController. `E/SwitchModeController.cs:17–18,25–40` cho đường ngoại tuyến tới LevelScene với InGame mặc định 0. `E/BarControler.cs:16–23,40–81`, `E/DataManagerOffline.cs:10–31,35–48` và `E/PopupEndGameOffline.cs:39–53` cho 15 thể lực mặc định, khi ở danh sách và dưới 15 hồi 1/900s, có nhánh đổi 1 Gem lấy 1, thắng mới trừ 1, lưu Achievement. Không áp các con số này cho 140 ải.
- **100 màn không đòi 100 map khác nhau.** `G/GameOfflineScene.unity:9257,10835–10843,10870–10871`, `E/GameOfflineScene.cs:244–289,349–369` chọn map 61–69, Tướng 1 ở player_pos[0], HP 500, đánh 100, tốc độ 1,8, một bom dài một. Lấy monsters[0] với HP 100, đánh 10. `D/map/map_61.json` đến `D/map/map_64.json` có quái đầu 26, 65–69 có 27. `E/OffBomb.cs:16–22` và `E/GameOfflineScene.cs:56–69,99–110` cho thấy bom nổ sau 1,5 giây và người chơi đứng trúng ô mất lượng máu bằng MaxHP. BoomBa lấy thời gian nổ từ fuseTime, dùng 3 giây nếu thiếu dữ liệu hợp lệ (`Bomb/Bomb.cs:55,244,380,409`) và xét khiên trước khi trừ máu (`Player/UnitStats.cs:635–653`). Local `UI/CampaignPanelController.cs:343–347` lấy map theo ải, `Monster/MonsterSpawner.cs:86–89,115–126` lấy gate_boss.
- **Sao, cúp và nút.** `E/GameOfflineScene.cs:154–182` đợi 0,8s, làm tròn giây còn lại, thắng từ 120 được 3★, từ 60 được 2★, dưới 60 được 1★, lưu kỷ lục. `E/PopupEndGameOffline.cs:34–84` thắng có Next, thua có Again, Map về danh sách. Local `Core/GameManager.cs:396–405` dùng 60%/30%, tương ứng 108/54 khi trận 180s, riêng thắng 200 luôn 3★. Công thức BOSS 140 trong `E/PopupEndGame.cs:169–178` là **UNVERIFIED — cần xác minh thêm**. `BattleScene.unity:6198–6212` và `UI/BattleHUD.cs:618–655,690–779` có thắng/thua/hòa, StageClear, chơi lại và tiếp ải. `D/rank.txt`, `Core/RankSystem.cs:208–233` và `Core/GameManager.cs:511–513` cho cộng/trừ cúp khi đủ điều kiện thắng/thua, Hòa không đổi. B dùng âm thua cho Hòa và xử lý riêng Hòa Boss theo `E/PopupEndGame.cs:128–156`.
- **Ngọc và Ngũ Hành.** `C/PopupEquipController.cs:7–21` có 8 hằng, nhưng `P/shopscene/PopupEquip.prefab:3196,3456,3716,3976,4236,4496,4756` chỉ có ID 0, 1, 2, 3, 5, 6, 7. `E/PopupEquipController.cs:392–404` để trống case 4. `UI/EquipPanelController.cs:13,148–155,296`, `LobbyScene.unity:126438–126446` có 7 tab. Không thấy bảng Jade độc lập trong D. Không đề nghị tab thứ tám. Bảng hệ của quái có bằng chứng riêng ở M3-01.
- **ShopMaterial.** `G/GameSelectScene.unity:7998`, `E/GameSelectScene.cs:433–435` và `E/UpgradeBoomController.cs:169–186,763–768` dẫn về lò. `P/shopscene/PopupUpgradeBoom.prefab:1189–1194,2027–2032` có nhóm ShopPanel giữa tắt. `UI/LobbySceneController.cs:763–772` mở lò phù hợp. Thiếu thao tác nguyên liệu được tính ở M4-07. Không kết luận cần một cửa hàng tách rời.
- **Bom.** `D/bomb.txt` có ID 1–63, 65–68. Hình 1000/1001 không có dòng chỉ số cùng ID. `UI/EquipPanelController.cs:602–655` đọc theo bản ghi, `Core/GameSessionConfig.cs:111–114` chặn ngoài 1–69, `Data/GameDatabaseLoader.cs:109–116` trả bản ghi đầu khi không thấy ID. `Data/FullEquipRosterCatalog.cs:74–79` tra hình riêng. Không suy phải bán đủ 69 bom. `UI/LobbySceneController.cs:941–943` còn phụ thuộc mảng hình ngắn, nên kiểm màn Sảnh sau khi mặc ID 68.

#### M5 · Dấu vết liên kết và ảnh trống

Bảng dưới nối `P/game/effects/Effect_N.prefab` (soundStart dòng 99–101, riêng 1 dòng 119–121), `E/GameScene.cs:1095–1122,1139–1152` và `E/GGSound.cs:15–20` với các nhánh local ở M5-05/06. Đây là cặp của prefab. Thời điểm thực sự phát theo từng nhân vật cần nghe ở Play Mode. Đặc biệt, `E/GameScene.cs:1100–1106` tạo pool Rada cho Pet 1 nên chưa đủ bằng chứng buộc đổi Radar sang dust chỉ từ tên hình của Effect_3.

| N | Hình và âm gốc | Dấu vết ở local |
|---:|---|---|
| 1 | buff_heal + chan, cuuthuong | healClip dùng cure, thiếu lớp chân |
| 2 | buff_atk, lens | powerUp ở nhánh tăng công |
| 3 | pet_penguin, dust | Radar |
| 4 | turtle, rada | PowerUp |
| 5 | pet_chicken, anti_rada | PowerUp |
| 6 | pet_panda, steal_shield | Heal |
| 7 | pet_chicken/egg, explosive | Chưa thấy đường phát riêng cùng nhịp trứng trong nhánh đã dò |
| 8 | pet_trau/topaura, bombInvisible | Alert và feetaura, Explosion lúc trúng |
| 9 | pet_ngua/freeze_aura, powerup | Amulet và unicorn_aura |
| 10 | pet_pikalong/refreshobs, caltrops | PowerUp |

- `E/ItemUseModel.cs:22` và `E/GameScene.cs:1366–1368` có dấu vết khoan 26. Nơi phát `khoangach` và việc dùng `open_card` trong điểm danh là **UNVERIFIED — cần xác minh thêm**. `UI/DailyRewardPanelController.cs:84–85` và `LobbyScene.unity:44026–44028` có trường openCardVfx trống. Không yêu cầu phát ở mọi lần nhận.
- Đếm thành phần Image có `m_Sprite: {fileID: 0}` trong YAML ba cảnh, gồm cả node tắt. Có 127 trường hợp, Battle 10, Lobby 116, Login 1. Phân màu gồm 54 đen, 23 trắng (16 alpha 0,01, 7 cần kiểm gán động), 50 có màu khác. `LoginScene.unity:839` là lớp phủ alpha 0,56. `LobbyScene.unity:76343,157579` và `UI/LobbySceneController.cs:848–859` có avatar gán khi chạy. `LobbyScene.unity:8485,70568` và `UI/UfoAndChooseEquipController.cs:343–344,375–388` có ô ẩn khi trống. `LobbyScene.unity:84198,126726,126862` và `UI/EquipSubPopupsController.cs:104–117` là trường hợp GemMegaIco cần mở tooltip để xem. Không có cơ sở gọi cả 127 là ô lỗi trắng.
- Đường chữ có thể lộ nằm tại `UI/UfoAndChooseEquipController.cs:365,369,418–432` (tên đã có nhưng toast dùng số), `UI/RoomBossExplorationController.cs:270` (số quái) và `UI/PetFoodPanelController.cs:150–154`. Nút đóng đã gọi CancelFeed ở dòng 80–81. Tình trạng nhìn thấy thật và chồng lớp là **UNVERIFIED — cần xác minh thêm**.

## 3. Vòng lặp kinh tế và kiểm toán PlayerPrefs (M6)

### 3.1. Hồ sơ mới và mô hình tính

Mô phỏng tĩnh bằng cách duyệt dữ liệu theo ID và tính lại các phép cộng/trừ ở code, không ghi PlayerPrefs. Đi theo đường chọn Tướng → Sảnh → ải thường 1–70 → Super 1001–1070. Mỗi ải thử một lần và giả định thắng ngay, không tính càn quét, thua, nạp lại, phím thử, can thiệp số dư hoặc EXP ngoài ải trong bảng cấp. Đó là điều kiện **thuận lợi nhất về chi phí qua đủ 140 ải**, không dự báo người chơi chắc chắn thắng. Mục tiêu là thắng từng ải ít nhất một lần. Đi tắt bằng ải mở sẵn không đạt mục tiêu này.

`Core/PlayerEconomy.cs:39–62,129–155,209–223,238–277` cho Lv1, EXP 0, 100.000 vàng, 500 Gem, mặc định 30/30 thể lực và 25 vé. `Core/GameSessionConfig.cs:50–75` mở tới 15 và 1001, lưu sao tốt nhất từng ải. `UI/CampaignPanelController.cs:50–59,131–181,265–276,329–347` có hai nhánh, mỗi nhánh 7 đảo × 10 ải. `D/map.txt` có 252 dòng, 140 dòng mục tiêu đều unlock_level 0. Còn 112 dòng khác, 48 có unlock_level dương, chưa đủ căn cứ xếp thêm vào Chiến dịch.

| Nhóm | Trường trong D/map.txt | Thể lực tối thiểu | Vàng / EXP từ bảng | Vàng / EXP thắng tay local |
|---|---|---:|---:|---:|
| Thường 1–70 | energy 1, times_atk −1 | 70 | 244.236 / 66.688 | 244.236 / 66.688 |
| Super 1001–1070 | energy 5, times_atk 3 mỗi ải | 350 | 288.721 / 107.409 | 433.079 / 161.112 |
| **Tổng** | 140 chiến thắng | **420** | **532.957 / 174.097** | **677.315 / 227.800** |

`Core/GameManager.cs:490–508` nhân Super ×1,5 rồi RoundToInt từng dòng, kể cả khi bản ghi đã có số dương. `UI/CampaignPanelController.cs:228–234` quét lấy cơ sở. `E/ChoseGateController.cs:50–58` hiển thị trị số trong bảng. Kết toán gốc khi quét so với đánh tay là **UNVERIFIED — cần xác minh thêm**. Không tự áp hệ số mới. Thưởng thua local 200 vàng và 30 EXP trước hệ số, lượt đã tiêu không hoàn.

| Điểm dừng mô phỏng | Đã chi thể lực | Vàng từ thắng lũy kế | EXP lũy kế | Cấp, EXP còn lại / yêu cầu kế |
|---|---:|---:|---:|---|
| Sau 30 ải đầu, chưa lấy mốc | 30 | 11.412 | 1.631 | Lv6, 432 / 436 |
| Qua đủ Thường | 70 | 244.236 | 66.688 | Lv22, 10.520 / 13.629 |
| Thắng cả 1038, tổng 108 ải | 260 | 283.630 | 75.426 | Lv23, 5.629 / 16.900 |
| Thắng cả 1070, giả định đã bù đủ | 420 | 677.315 | 227.800 | Lv28, 21.986 / 49.544 |

Tính cấp từ `E/BombConstant.cs:60–68` và `Core/PlayerEconomy.cs:153–155,209–223` bằng cách trừ round(120 × 1,24^cấp) tới khi thiếu EXP. Mốc 108 là cận trên lý thuyết về số ải riêng biệt theo giá, chưa tính EXP từ các hoạt động để nhận đủ mốc. Riêng tiền đề thắng ải cuối cũng cần thử. ID quái 28 trong ải 70 và 1070 lần lượt có 5.000.000 và 12.117.774 HP. Trong 180s cần tốc độ gây sát thương trung bình ít nhất khoảng 27.778 và 67.321 HP/s chỉ cho quái đó, bỏ qua di chuyển, khiên và quái khác. `Monster/MonsterSpawner.cs:126–149`, `Core/GameManager.cs:72–75,310–325` dùng HP dương và xử thua khi hết giờ PvE. Chưa đủ bằng chứng về sát thương đạt được để gọi đây là chỗ chặn thứ ba.

### 3.2. Vì sao thiếu ít nhất 160 thể lực

Đã dò tất cả nơi gọi `AddStamina` và `AddSweepTickets` trong mã chạy. Chỉ `Core/EventAndQuickMenuManager.cs:79–123,131–161` cấp thêm. Cờ `BoomBa_EvtClaim_{eventId}_{milestoneIdx}` lưu theo mốc, không chứa ngày hay tuần. `Core/PlayerEconomy.cs:330–366` dừng điểm danh sau 7 ngày. `UI/VipBenefitPanelController.cs:105–116` có nhãn quyền lợi nhưng không tăng trần 30 trong `Core/PlayerEconomy.cs:41,238–256`.

| Nguồn local | Điều kiện | Thể lực | Vé |
|---|---|---:|---:|
| Mặc định | Hồ sơ mới | 30 | 25 |
| Tiêu Gem | 100, 300, 1.000 | 55 | 35 |
| Đua cấp | 2, 5, 10 | 60 | 35 |
| Đua cúp | 100, 500, 1.500 | 55 | 30 |
| Điểm danh | 1, 3, 7 ngày | 60 | 40 |
| **Tối đa danh nghĩa kể cả lúc đầu** | Nếu mở hết và không tràn trần | **260** | **165** |

Sau 30 thắng có thể nhận hai mốc cấp 2 và 5. Nhận lúc đầy làm mất phần vượt trần. Ngay khi ưu ái tính đủ cả 12 mốc, còn thiếu 420 − 260 = **160**, hoặc 32 ải Super. Tối ưu số ải là 70 + floor((260 − 70)/5) = **108**. Một lần chơi lại tốn thêm 1 hoặc 5. `UI/BattleHUD.cs:764–778` và `Core/GameManager.cs:541–560` có thu khi tiếp và chơi lại. Không thấy cộng lại thể lực khi lên cấp, đổi ngày, đọc thư hay mua id 8. `E/UserStaminaModel.cs:13–34` và `D/config.json:8` có nhịp +1/900s dưới trần. 160 lần hồi tương đương 40 giờ tích lũy nếu đồng hồ chạy liên tục dưới trần. Đây là phép quy đổi sau khi có hồi, không phải thời gian chờ có hiệu lực trong bản hiện tại. Quy tắc bù lúc đóng ứng dụng là **UNVERIFIED — cần xác minh thêm**.

`UI/CampaignPanelController.cs:184–234` yêu cầu đã mở, đủ 3★, đủ số lượt, vé và thể lực. Quét x10 ải thường tốn 10 vé + 10 thể lực. Quét x10 Super vượt giới hạn 3/ngày từng ải, kể cả ví có đủ vé. Vé không bắt buộc để thắng lần đầu. Ngay cả giả sử đã có 3★ cho 140 ải, quét mỗi ải thêm một lần cần 140 vé và thêm 420 thể lực. Với kho hiện có không thể quét đều đặn lâu dài. `E/ChoseGateController.cs:133–180` kiểm tra Bomb nguyên tử 15 và năng lượng, xem M6-05.

### 3.3. Pet, sao, tiến hóa và thức ăn

| Giao dịch | Dữ liệu A và điều kiện B | Luồng BoomBa từ hồ sơ mới |
|---|---|---|
| Sở hữu | E/PopupEquipController.cs:824–853 kiểm mảnh theo ID cả khi chưa sở hữu | UI/EquipPanelController.cs:456–465,733–734,822–835 luôn mở do cờ thử. Pet sở hữu mặc định 35 mảnh. Nếu tắt cờ, Pet 7–11 chưa sở hữu có 20/50, thiếu 30. Mua ở UI/ShopAndSellPanelController.cs:437 chỉ ghi đã có. |
| 1★ → 5★ | E/BombConstant.cs:50–53 tính (sao + 1) × 50. Cần 100 + 150 + 200 + 250 = 700 mảnh đúng Pet. D/config.json:2 ghi trần 20. | UI/EquipPanelController.cs:804–819 hiện thanh mảnh nhưng nhánh thật đi tooltip. Chưa thấy cấp thêm PetFrag, chỉ trừ ở hợp thành. Nếu nối đúng điều kiện và giữ 35 mảnh sẵn có thì thiếu 665/Pet. |
| Đổi hình | D/pet.txt có 3→300, 4 Gấu Tồ→400 Gấu Bắc Cực, 6→600, 11→1100. Cả bốn có evolutionStar [5], evolutionMega [200], evolutionStat [20]. Bảy Pet khác không có đích. E/ToolTipReviewPet.cs:70–98,203–215 kiểm sao, petLv và Omega 28. | Data/HeroDatabaseLoader.cs:10–28 lấy evolutionAvatar. UI/EquipSubPopupsController.cs:320–378 dùng GemMega để tăng sao. Player/PetFollower.cs:42–51 đổi hình theo sao. Không thấy cấp tiến hóa riêng cùng kiểm tra 200 Omega. |
| Ngân sách đang chạy | E/ItemConsumeModel.cs:29, D/item_consume.txt id 28 có price 60 Gem, trường giá chưa chứng minh có bán mọi lúc. | BoomBa_GemMega mặc định 10 dùng chung, tiêu 2 → còn 8, tiêu 4 → còn 4. Lần kế cần 6. Tới 5★ cần 20 cho một Pet, 80 cho bốn, thiếu **10 hoặc 70** theo công thức local. Không tìm thấy nơi cộng key. |

`LobbyScene.unity:126692–126698,126718–126730` và `UI/EquipSubPopupsController.cs:74–94,131` nối callback. Đường dự phòng khi callback mất tăng sao không trừ gì, không tính là nguồn hợp lệ. Với bốn Pet đã sở hữu bắt đầu 1★, đối chiếu B cho tổng yêu cầu **2.800 mảnh chia đúng bốn ID và điều kiện 800 Omega**. Nếu giữ mỗi Pet 35 mảnh ban đầu thì thiếu 2.660 mảnh trước quà. Không trừ 10 GemMega khỏi 800 vì chưa chứng minh hai kho đồng nhất. B chứng minh kiểm tra khả năng chi, số thực trừ khi tiến hóa thành công còn **UNVERIFIED — cần xác minh thêm**. `E/PetModel.cs:107–162` có phép cộng `num += num × (100 + stat) / 100` sau nội tại. Với stat 20, không thể tự rút gọn thành ×1,2. Cần so lại số hiển thị thật trước khi chốt.

**Trái cây.** Theo `D/pet.txt`, Pet có ID p ăn được 1, p+1, p+12, p+23, p+34, 46, 47. `D/pet_fruit.txt` cho EXP theo thứ tự 20, 1.000, 5.000, 10.000, 50.000, 50.000, 1.000. `UI/PetFoodPanelController.cs:73–111,134–179,185–234` lọc đúng theo danh mục, chỉ bốn ô ở `LobbyScene.unity:115131–115143`. Mỗi ID có 10 quả mặc định dùng chung. Với Gấu, bốn ID đầu là 1, 5, 16, 27. Dùng hết được 160.200 EXP. `Core/PlayerEconomy.cs:155` dùng round(500 × 1,4^(cấp kế − 1)).

- Từ Lv1 lên Lv14 cần 137.152, còn 23.048/55.560. Lên Lv15 cần tổng 192.712, **thiếu 32.512 EXP**, chưa mở được nội tại đầu qua đường ăn này.
- Nếu truy cập thêm 38, 46, 47, cả bảy loại cho 1.170.200 EXP, đạt Lv20 với cùng công thức. ID 1, 46, 47 dùng chung cho 11 Pet. Không thể nhân lượng của một Pet lên 11 lần. Đổi cách hiển thị chưa đủ nuôi đến Lv30, cần khoảng 30,25 triệu EXP. Hàm nâng bằng vàng `Core/PlayerEconomy.cs:311–320` có tồn tại, bảng lò `LobbyScene.unity:157779–157795` ưu tiên Bom/Gadget nên không tính đó là nguồn tự nhiên đã xác nhận.
- Trước khi tăng trần từ 30 lên 50, kiểm tra giới hạn số. Ở cấp kế 47, 500 × 1,4^46 đã khoảng 2,64 tỷ, vượt Int32. `Core/PlayerEconomy.cs:155` và `UI/PetFoodPanelController.cs:224–234` đang dùng int. Đây là rủi ro khi thay trần, chưa phải lỗi chạm được ở trần 30.

### 3.4. Nguồn rơi, nguyên liệu, đá may mắn và hoạt động

`E/RewardModel.cs:11–65,86–98,307–318,439–445` phân biệt mã thưởng. Type 3 là vật phẩm tiêu hao, 4 trang phục, 7 Bom, 8 nguyên liệu, 9 thức ăn, 10 mảnh Pet, 11 mảnh trang phục, 13 EXP Tướng, 17 Tướng, 20 Gadget. Không dùng ID trùng số giữa hai loại để cấp nhầm.

- **Rơi theo ải.** Trong 252 dòng `D/map.txt`, chỉ 54 dòng có drop_item, đều ở Super 1001–1013, số lẻ 1015–1043 và 1045–1070. Mỗi dòng có một type 9, percent 70, ID 1–44 với 35–44 lặp thêm một lần. Không có dòng mảnh Pet, mảnh Tướng hay mảnh Bom. Trường 70 cho quả không chứng minh 70% cho mảnh. Nếu mỗi dòng thử một lần độc lập và 70 biểu thị phần trăm thì kỳ vọng 37,8 lần trúng sau 54 thắng đủ điều kiện. Cách rút, số lượng mỗi lần, xác suất mảnh từ rương/vòng quay là **UNVERIFIED — cần xác minh thêm**. `Monster/MonsterSpawner.cs:14–23` chưa nhận mảng, `Core/GameManager.cs:490–508` và `UI/CampaignPanelController.cs:228–234` không cấp quả. `UI/LuckyBoxPanelController.cs:83–119` và `UI/LuckySpinPanelController.cs:118–120` chỉ thấy tiền hoặc EXP.
- **Quà nhiều thành phần.** `D/login_7_days.json` tổng 620.000 vàng, kèm các món M4-14. `Core/PlayerEconomy.cs:343–366` cộng thêm 50 Gem/ngày 4–7, tức 200 Gem, không ghi các món. Đọc `D/vip_benefit.txt` bằng mã loại cho thấy các gói VIP 1–20 có mảnh Pet 4 ×50, 5 ×50, 10 ×360, 11 ×560, không thấy 3 hoặc 6. Còn có quả 46 ×670, thuốc 8 ×952 và nguyên liệu 5/10/15/20/25 mỗi loại ×50. Đây là tổng nội dung tệp khi cộng tất cả cấp, không phải số có thể lĩnh ở Lv1. `UI/VipBenefitPanelController.cs:68–76,128–145` hiện xét tổng Gem đã tiêu rồi chỉ cộng vàng. Ví dụ VIP 2 dùng mặc định 100.000 thay vì đọc 150.000 ở giữa dãy. Ngay cả nếu cộng toàn bộ mảnh VIP cho Pet 4 và 11 từ mốc 35, vẫn còn thiếu 615 và 105 mảnh tương ứng để đạt 5★.
- **Tinh luyện.** `D/upgrade_bomb.json` từ 25.000 đến 1.875.000 vàng và 5 đến 745 điểm. Cộng 149 lần thành công đầu tiên theo từng cấp cho một Bom là 141.550.000 vàng, tổng requirePoint 55.875. Không phải số nguyên liệu bắt buộc vì gốc hiển thị phần trăm theo từng viên. `D/material.json` có 5 hệ, điểm 5/10/15/20/25. `E/UpgradeBoomController.cs:205–220,247–262,405–424` lọc cùng hệ. `UI/CraftPanelController.cs:58–112` có thể mua và ghép bậc, `UI/UpgradePanelController.cs:241–263,307–315` chưa tiêu kho. Đá may mắn gọi là Bùa ở local, mặc định 5, trừ một khi trả tiền và bật dùng, hết vẫn thử 85%. Nguồn bổ sung đúng khóa chưa có. Vì lò chưa buộc vật liệu, không coi thiếu vật liệu là điều kiện chặn ải hiện tại.

| Hoạt động | Chi phí vào hiện tại | Kết quả khi thắng theo local | Đối chiếu |
|---|---|---|---|
| Đi Săn | 3 lượt/ngày, thêm 20 Gem/lượt, map 2700–2704 | 80.000, 120.000, 180.000, 260.000, 400.000 vàng. Tổng 1.040.000 | E/PopupHuntingController.cs:49–70, UI/ExplorationActivitiesController.cs:152–196, Core/GameManager.cs:472–477 |
| Đảo Tinh Thạch | 3 lượt/ngày riêng, thêm 20 Gem/lượt, map 1010/1020/1030/1040/1050 | 15.000 × tầng, tổng 225.000 vàng. +3 mỗi trận theo bậc 1/1/2/2/3, tức 6/6/3. Ảnh chỉ mục 0/4/9/14/19 chưa bảo đảm đúng loại khi nhận | E/PopupMaterialActionController.cs:63–81, UI/ExplorationActivitiesController.cs:202–258, Core/GameManager.cs:478–488 |
| Boss Thế Giới | 3 lượt/ngày riêng, mua thêm 20 Gem, ải 200 map 1041, 60s | Qua thư theo sát thương từ 0/500/1.500/3.000 lần lượt 5.000/15.000/40.000/100.000 vàng và 0/5/20/50 Gem. EXP trực tiếp 120 | E/PopupWorldBossController.cs:104–125, UI/WorldBossPanelController.cs:78–83,119–129, Core/WorldBossManager.cs:24–67,93–122, Core/GameManager.cs:466–470,506–508 |

Với giả thiết một thắng mỗi tầng, **đủ lượt thử hết năm tầng Đi Săn và năm tầng Tinh Thạch trong hai ngày**, hoặc mua 4 lượt tổng 80 Gem để vào cả mười trong ngày đầu. Boss Thế Giới có thể vào thêm bằng lượt riêng. Hai nhóm năm tầng mỗi nhóm cho 775 EXP (80 + 25 × tầng mỗi thắng). `UI/ExplorationActivitiesController.cs:52–75,95–104` không tiêu thể lực Chiến dịch. Không cộng số lượt mua vào nguồn thể lực. M6-07/08 và M3-22 cần được kiểm tra trước khi chốt khả năng hoàn tất theo luật gốc. Các tiêu chí thành tích và thưởng từng hạng trong APK là **UNVERIFIED — cần xác minh thêm**.

### 3.5. Kiểm toán khóa lưu

Quét 92 tệp C# chạy trong `Assets/_Project/Scripts/`, loại Editor. 32 tệp gọi PlayerPrefs. Đếm 118 GetInt, 115 SetInt, 17 GetString, 16 SetString, 2 DeleteKey và 115 Save. Gom hằng, chuỗi nội suy, nối tiền tố và tham số key cho lượt hoạt động, giờ mở rương, mã quà. Kết quả **108 họ khóa, 106 có cả đọc và ghi, hai chỉ đọc**. Không tìm thấy cặp viết sai chính tả đã chứng minh giữa hai script. Có đường ghi mà chỉ trừ, số mặc định khác nhau và các kho song song. Chúng vẫn gây thiếu tài nguyên dù khóa đánh vần đúng.

| Khóa hoặc cặp | Dữ liệu gốc liên quan | Kết luận và nơi kiểm |
|---|---|---|
| BoomBa_HeroExp_{} và BoomBa_SkinExp_{} | E/RewardModel.cs:31–35,439–445, E/PopupEquipController.cs:862–881 | Chỉ đọc ở UI/EquipPanelController.cs:517,957. Ghi cấp không nuôi thanh EXP hay số mảnh. |
| BoomBa_ConsumeQty_5 và BoomBa_LuckyCharmQty | D/item_consume.txt id 5, E/ItemConsumeModel.cs:7 | UI/ShopAndSellPanelController.cs:159–160,318 ghi qua Core/UfoManager.cs:105–129. UI/UpgradePanelController.cs:118–119,307–315 trừ kho khác. |
| BoomBa_ConsumeQty_8 và BoomBa_Stamina | D/item_consume.txt id 8, E/UserStaminaModel.cs:13–34 | Thuốc và thể lực là hai khái niệm hợp lý. Thiếu bước dùng thuốc rồi cộng 20 qua Core/PlayerEconomy.cs:238–256. |
| BoomBa_ConsumeQty_15 và BoomBa_SweepTickets | E/ChoseGateController.cs:133–180 | Càn quét UI/CampaignPanelController.cs:210–227 chỉ trừ vé. Mua id 15 không thay đổi vé. |
| BoomBa_ConsumeQty_22 và BoomBa_FruitQty_{} | D/item_consume.txt id 22, D/pet_fruit.txt → id | Tinh thể thức ăn chưa chuyển thành quả. UI/PetFoodPanelController.cs:73–74,185–207 chỉ trừ khi cho ăn. |
| BoomBa_ConsumeQty_28 và BoomBa_GemMega | E/ToolTipReviewPet.cs:83–94, E/ItemConsumeModel.cs:29 | Đá trong kho không cập nhật tooltip UI/EquipSubPopupsController.cs:324,362–366. |
| BoomBa_PetFrag_{} và BoomBa_PetStar_{} | E/PopupEquipController.cs:824–853 | UI/EquipPanelController.cs:462–465,813–835 ghi mảnh khi ghép, UI/EquipSubPopupsController.cs:358–369 tăng sao không trừ mảnh. |
| BoomBa_MatQty_1 | D/material.json → id, type, rank | Cùng tên, khác mặc định. UI/CraftPanelController.cs:58–59 và Core/GameManager.cs:485–486. Xem M6-06. |
| BoomBa_BattleItemSlot_{} và BoomBa_ConsumeQty_{} | E/HotKey.cs:58–59,83–84 | Core/UfoManager.cs:105–129,149–159 dùng chung với kho shop. Mặc định 5 món mỗi ID 18, 38–47 và hai ô 18/39. UI/ShopAndSellPanelController.cs:141–149 còn cho 3 món mỗi dòng đầu 1–4 một lần. |
| BoomBa_MapStars_{} và BoomBa_StageStars_{} | D/map.txt → id, D/map/map_1.json → mapId | Core/GameSessionConfig.cs:62–75,136–148 và Core/GameManager.cs:499,528 tách kỷ lục map và ải, UI/MapSelectPanelController.cs:87 đọc map. Không hợp nhất hai khóa. |
| Music, SFX, DisplayName, JoyStick3 | E/UserSettingModel.cs:5–11,21–28 | UI/SettingsPopupController.cs:63–66,92–112, Core/AudioManager.cs:55–56,112–120, UI/LobbySceneController.cs:710–741 và UI/OverheadUnitUI.cs:64 dùng tên trùng. Riêng JoyStick3 thiếu nơi áp dụng trong UI/VirtualJoystick.cs:18–46. |

<details>
<summary>Đối chiếu đủ 108 họ khóa với các dòng gọi API</summary>

`{}` đại diện ID, ngày hoặc chuỗi được nội suy. Dấu gạch ngang là không có nơi ghi tìm thấy. Các dòng là nơi chạm PlayerPrefs trực tiếp, không liệt kê lại mọi caller của hàm bao. Nhóm khóa hoạt động cùng đi qua biến key ở dòng 59/61.

| Họ khóa | Đọc | Ghi hoặc xóa |
|---|---|---|
| `BoomBa_Arena_AiPts_{}` | Core/ArenaTournamentManager.cs:106 | Core/ArenaTournamentManager.cs:111 |
| `BoomBa_Arena_Eliminated` | Core/ArenaTournamentManager.cs:84 | Core/ArenaTournamentManager.cs:85 |
| `BoomBa_Arena_EndUtcSec` | Core/ArenaTournamentManager.cs:93 | Core/ArenaTournamentManager.cs:97,209 |
| `BoomBa_Arena_KnockoutRewardsClaimed` | Core/ArenaTournamentManager.cs:193 | Core/ArenaTournamentManager.cs:195,205 |
| `BoomBa_Arena_PlayerPoints` | Core/ArenaTournamentManager.cs:78 | Core/ArenaTournamentManager.cs:79 |
| `BoomBa_Arena_Status` | Core/ArenaTournamentManager.cs:72 | Core/ArenaTournamentManager.cs:73 |
| `BoomBa_AvatarIconId` | Core/GameSessionConfig.cs:101 | Core/GameSessionConfig.cs:102 |
| `BoomBa_BattleItemSlot_{}` | Core/UfoManager.cs:153 | Core/UfoManager.cs:159 |
| `BoomBa_BestWinStreak` | Core/RankSystem.cs:125 | Core/RankSystem.cs:126 |
| `BoomBa_BombLv_{}` | Core/PlayerEconomy.cs:158 | Core/PlayerEconomy.cs:286,304 |
| `BoomBa_BombOwned_{}` | UI/EquipPanelController.cs:600 | UI/ShopAndSellPanelController.cs:359 |
| `BoomBa_CampaignStage` | Core/GameSessionConfig.cs:46 | Core/GameSessionConfig.cs:47 |
| `BoomBa_CampaignUnlocked` | Core/GameSessionConfig.cs:52 | Core/GameSessionConfig.cs:53 |
| `BoomBa_Clan_CheckInCount` | Core/ClanManager.cs:185 | Core/ClanManager.cs:186 |
| `BoomBa_Clan_Exp` | Core/ClanManager.cs:161 | Core/ClanManager.cs:162 |
| `BoomBa_Clan_Flag` | Core/ClanManager.cs:149 | Core/ClanManager.cs:150 |
| `BoomBa_Clan_Has` | Core/ClanManager.cs:125 · UI/PlayerProfileController.cs:118 | Core/ClanManager.cs:126 |
| `BoomBa_Clan_Id` | Core/ClanManager.cs:131 | Core/ClanManager.cs:132 |
| `BoomBa_Clan_IsLeader` | Core/ClanManager.cs:173 | Core/ClanManager.cs:174 |
| `BoomBa_Clan_LastCheckIn` | Core/ClanManager.cs:179 | Core/ClanManager.cs:180 |
| `BoomBa_Clan_Level` | Core/ClanManager.cs:155 | Core/ClanManager.cs:156 |
| `BoomBa_Clan_Medals` | Core/ClanManager.cs:167 | Core/ClanManager.cs:168 |
| `BoomBa_Clan_Name` | Core/ClanManager.cs:137 · UI/PlayerProfileController.cs:119 | Core/ClanManager.cs:138 |
| `BoomBa_Clan_Slogan` | Core/ClanManager.cs:143 | Core/ClanManager.cs:144 |
| `BoomBa_Clan_WarGatePts_{}` | Core/ClanManager.cs:343 | Core/ClanManager.cs:363 |
| `BoomBa_ConsumeQty_{}` | Core/UfoManager.cs:108 | Core/UfoManager.cs:113,120,128 |
| `BoomBa_CosmeticSkinId` | Core/CosmeticBonusManager.cs:117 | Core/CosmeticBonusManager.cs:118 |
| `BoomBa_CosmeticStone_{}` | Core/CosmeticBonusManager.cs:127 | Core/CosmeticBonusManager.cs:131 |
| `BoomBa_CosmeticSymbolId` | Core/CosmeticBonusManager.cs:123 | Core/CosmeticBonusManager.cs:124 |
| `BoomBa_DailyClaimed` | Core/PlayerEconomy.cs:332 | Core/PlayerEconomy.cs:364 |
| `DisplayName` | UI/OverheadUnitUI.cs:64 · UI/SettingsPopupController.cs:65,111 | UI/SettingsPopupController.cs:112 |
| `BoomBa_EconInit` | Core/PlayerEconomy.cs:52 | Core/PlayerEconomy.cs:54 |
| `BoomBa_EvtClaim_{}_{}` | Core/EventAndQuickMenuManager.cs:133 | Core/EventAndQuickMenuManager.cs:153 |
| `BoomBa_FirstRechargeClaimed` | Core/EventAndQuickMenuManager.cs:186 | Core/EventAndQuickMenuManager.cs:187 |
| `BoomBa_FirstRecharged` | Core/EventAndQuickMenuManager.cs:180 | Core/EventAndQuickMenuManager.cs:181 |
| `BoomBa_FreeGemBoxUtc` | UI/LuckyBoxPanelController.cs:141 | UI/LuckyBoxPanelController.cs:150 |
| `BoomBa_FreeGoldBoxUtc` | UI/LuckyBoxPanelController.cs:141 | UI/LuckyBoxPanelController.cs:150 |
| `BoomBa_FruitQty_{}` | UI/PetFoodPanelController.cs:73 | UI/PetFoodPanelController.cs:74 |
| `BoomBa_GadgetLv_{}` | Core/GadgetManager.cs:141 | Core/GadgetManager.cs:159 |
| `BoomBa_GadgetSlot_{}` | Core/GadgetManager.cs:113 | Core/GadgetManager.cs:124,127,135 |
| `BoomBa_Gem` | Core/PlayerEconomy.cs:136 | Core/PlayerEconomy.cs:56,137 |
| `BoomBa_GemMega` | UI/EquipSubPopupsController.cs:324,362 | UI/EquipSubPopupsController.cs:366 |
| `BoomBa_Giftcode_{}` | UI/SettingsPopupController.cs:124 | UI/SettingsPopupController.cs:129 |
| `BoomBa_Gold` | Core/PlayerEconomy.cs:130 | Core/PlayerEconomy.cs:55,131 |
| `BoomBa_HeroExp_{}` | UI/EquipPanelController.cs:517 | — |
| `BoomBa_HeroLv_{}` | Core/PlayerEconomy.cs:157 | Core/PlayerEconomy.cs:232 |
| `BoomBa_HeroOwned_{}` | UI/EquipPanelController.cs:457 | UI/EquipPanelController.cs:458 |
| `BoomBa_HideFirstRechDate` | Core/EventAndQuickMenuManager.cs:192 | Core/EventAndQuickMenuManager.cs:195 |
| `BoomBa_HuntAttempts_{}` | UI/ExplorationActivitiesController.cs:59,68 | UI/ExplorationActivitiesController.cs:61,69 |
| `BoomBa_InboxJson` | Core/MailManager.cs:31 | Core/MailManager.cs:83 |
| `JoyStick3` | UI/SettingsPopupController.cs:66,102 | UI/SettingsPopupController.cs:94,103 |
| `BoomBa_LastDailyDate` | Core/PlayerEconomy.cs:340 | Core/PlayerEconomy.cs:365 |
| `BoomBa_LuckyCharmQty` | UI/UpgradePanelController.cs:118 | UI/UpgradePanelController.cs:119 |
| `BoomBa_MapStars_{}` | Core/GameSessionConfig.cs:138 | Core/GameSessionConfig.cs:147 |
| `BoomBa_MatAttempts_{}` | UI/ExplorationActivitiesController.cs:59,74 | UI/ExplorationActivitiesController.cs:61,75 |
| `BoomBa_MatQty_{}` | Core/GameManager.cs:486 · UI/CraftPanelController.cs:58 | Core/GameManager.cs:486 · UI/CraftPanelController.cs:59 |
| `BoomBa_MissionDate` | Core/MissionManager.cs:47 | Core/MissionManager.cs:49 |
| `BoomBa_MissionProg_{}` | Core/MissionManager.cs:59 | Core/MissionManager.cs:52,72 |
| `BoomBa_MissionState_{}` | Core/MissionManager.cs:60 | Core/MissionManager.cs:53,74,90 |
| `Music` | Core/AudioManager.cs:55 · UI/LobbySceneController.cs:140,710,730 · UI/SettingsPopupController.cs:63 | Core/AudioManager.cs:112 · UI/LobbySceneController.cs:711 |
| `BoomBa_OnlineRewardNextUtc` | UI/LobbySceneController.cs:351,358 | UI/LobbySceneController.cs:340 |
| `BoomBa_PendingRankUpId` | Core/RankSystem.cs:143 | Core/RankSystem.cs:144 |
| `BoomBa_PetExp_{}` | UI/EquipPanelController.cs:736 · UI/PetFoodPanelController.cs:114,173,195 | UI/PetFoodPanelController.cs:204 |
| `BoomBa_PetFrag_{}` | UI/EquipPanelController.cs:464 | UI/EquipPanelController.cs:465 |
| `BoomBa_PetLv_{}` | Core/PlayerEconomy.cs:159 | Core/PlayerEconomy.cs:317 · UI/PetFoodPanelController.cs:203 |
| `BoomBa_PetOwned_{}` | UI/EquipPanelController.cs:460 | UI/EquipPanelController.cs:461 |
| `BoomBa_PetStar_{}` | Player/PetFollower.cs:43 · Player/UnitStats.cs:181 · UI/EquipPanelController.cs:462 | UI/EquipPanelController.cs:463 |
| `BoomBa_PlayerMedals` | Core/RankSystem.cs:131 | Core/RankSystem.cs:132 |
| `BoomBa_PlayerName` | Core/GameSessionConfig.cs:95 | Core/GameSessionConfig.cs:96 |
| `BoomBa_PlayerTrophy` | Core/RankSystem.cs:101 | Core/RankSystem.cs:102 |
| `BoomBa_PvpLosses` | Core/RankSystem.cs:113 | Core/RankSystem.cs:114 |
| `BoomBa_PvpWins` | Core/RankSystem.cs:107 | Core/RankSystem.cs:108 |
| `BoomBa_RankClaimed_{}` | Core/RankSystem.cs:159 | Core/RankSystem.cs:181 |
| `SFX` | Core/AudioManager.cs:56 · UI/LobbySceneController.cs:719,735,741 · UI/SettingsPopupController.cs:64 | Core/AudioManager.cs:120 · UI/LobbySceneController.cs:720 |
| `BoomBa_SelectedBombId` | Core/GameSessionConfig.cs:113 | Core/GameSessionConfig.cs:114 |
| `BoomBa_SelectedHeroId` | Core/GameSessionConfig.cs:107 | Core/GameSessionConfig.cs:108 |
| `BoomBa_SelectedMapId` | Core/GameSessionConfig.cs:125 | Core/GameSessionConfig.cs:126 |
| `BoomBa_SelectedMode` | Core/GameSessionConfig.cs:132 | Core/GameSessionConfig.cs:133 |
| `BoomBa_SelectedPetId` | Core/GameSessionConfig.cs:119 | Core/GameSessionConfig.cs:120 |
| `BoomBa_SelectedUfoId` | Core/UfoManager.cs:72 | Core/UfoManager.cs:73 |
| `BoomBa_ShopStarterSeeded` | UI/ShopAndSellPanelController.cs:142 | UI/ShopAndSellPanelController.cs:144 |
| `BoomBa_SkinExp_{}` | UI/EquipPanelController.cs:957 | — |
| `BoomBa_SkinLv_{}` | Core/CosmeticBonusManager.cs:172,192 · UI/EquipPanelController.cs:469 | UI/EquipPanelController.cs:470 |
| `BoomBa_SkinOwned_{}` | UI/EquipPanelController.cs:467 | UI/EquipPanelController.cs:468 |
| `BoomBa_SlotJackpot` | UI/SlotMachinePanelController.cs:64 | UI/SlotMachinePanelController.cs:65 |
| `BoomBa_Social_FriendsJson` | Core/SocialManager.cs:137 | Core/SocialManager.cs:176,191 |
| `BoomBa_Social_RequestsJson` | Core/SocialManager.cs:138 | Core/SocialManager.cs:177,192 |
| `BoomBa_Social_SpeakerCount` | Core/SocialManager.cs:101 | Core/SocialManager.cs:102 |
| `BoomBa_Social_SpouseId` | Core/SocialManager.cs:367 | Core/SocialManager.cs:368 |
| `BoomBa_Social_SpouseRing` | Core/SocialManager.cs:373 | Core/SocialManager.cs:374 |
| `BoomBa_StageAttempts_{}_{}` | UI/CampaignPanelController.cs:142,148 | UI/CampaignPanelController.cs:148 |
| `BoomBa_StageStars_{}` | Core/GameSessionConfig.cs:62 | Core/GameSessionConfig.cs:69 |
| `BoomBa_Stamina` | Core/PlayerEconomy.cs:240 | Core/PlayerEconomy.cs:241 |
| `BoomBa_SuperCampaignUnlocked` | Core/GameSessionConfig.cs:58 | Core/GameSessionConfig.cs:59 |
| `BoomBa_SweepTickets` | Core/PlayerEconomy.cs:261 | Core/PlayerEconomy.cs:262 |
| `BoomBa_SymbolOwned_{}` | UI/EquipPanelController.cs:472 | UI/EquipPanelController.cs:473 |
| `BoomBa_TotalGemSpent` | Core/PlayerEconomy.cs:184 | Core/PlayerEconomy.cs:185 |
| `BoomBa_UfoExp_{}` | Core/UfoManager.cs:80 | Core/UfoManager.cs:89,101 |
| `BoomBa_UfoLv_{}` | Core/UfoManager.cs:79 | Core/UfoManager.cs:88,100 |
| `BoomBa_UfoOwned_{}` | Core/UfoManager.cs:76 | Core/UfoManager.cs:77 |
| `BoomBa_UserExp` | Core/PlayerEconomy.cs:68,148 | Core/PlayerEconomy.cs:58,79,149 |
| `BoomBa_UserLevel` | Core/PlayerEconomy.cs:67,142 | Core/PlayerEconomy.cs:57,78,143 |
| `BoomBa_VipClaimed_{}` | UI/VipBenefitPanelController.cs:119,133 | UI/VipBenefitPanelController.cs:143 |
| `BoomBa_WbAttemptsDate` | Core/WorldBossManager.cs:35 | Core/WorldBossManager.cs:37 |
| `BoomBa_WbBestDamage` | Core/WorldBossManager.cs:48 | Core/WorldBossManager.cs:103 |
| `BoomBa_WbTop5Json` | Core/WorldBossManager.cs:73 | Core/WorldBossManager.cs:113 |
| `BoomBa_WinStreak` | Core/RankSystem.cs:119 | Core/RankSystem.cs:120 |
| `BoomBa_WorldBossAttempts` | Core/WorldBossManager.cs:45 | Core/WorldBossManager.cs:38,57,67 |

</details>

## 4. Lộ trình triển khai theo gói nhỏ cho phiên có Unity

Mỗi gói dưới đây giới hạn 1–3 tệp mã hoặc cảnh và có ca nghiệm thu riêng. Danh sách là phạm vi đề xuất cho phiên sau. Không có gói nào đã được thực thi trong lần rà soát này. Gói nhắc nhiều ID xử lý điểm giao nhau. Với tính năng lớn, mỗi gói kiểm tra riêng một bước bằng hồ sơ mẫu, sau đó ghép theo thứ tự bảng. Không gộp các gói cùng chạm một tệp vào một lần kiểm chứng. Hiệu ứng thiếu nguồn cần đối chiếu đúng bộ gốc đã nêu ở mục 1.5 trước khi gắn.

**Cách nghiệm thu chung.** Dùng hồ sơ thử mới và bản sao hồ sơ có tiến trình, ghi điều kiện đầu, thao tác, giá trị mong đợi và thực đo. Mỗi PACK lưu ảnh Play Mode trước, sau và sau tải lại nếu có lưu dữ liệu. Tên gợi ý `PACK_01_01_truoc.png`, `PACK_01_02_sau.png`. Với thời gian, ưu tiên chuỗi ảnh có mốc. Với âm thanh, kèm log tên clip hoặc bản ghi nghe được vì ảnh tĩnh không chứng minh phát âm. Chụp cả trường hợp không đủ tài nguyên và kiểm Console. Chạy lại bộ EditMode liên quan trong phiên có Unity, đối chiếu mốc lịch sử 50 ca. Giữ kết quả chưa đủ bằng chứng ở trạng thái `UNVERIFIED — cần xác minh thêm`, không tự ấn định số mới chỉ để ca thử đạt.

### 4.1. Ưu tiên P0 · khôi phục đường tiến trình

| Gói | ID liên quan | Phạm vi | Tệp C# hoặc cảnh | Tiêu chí nghiệm thu và ảnh Play Mode |
|---|---|---|---|---|
| PACK_01 | M6-01 | Hồi thể lực | Core/PlayerEconomy.cs, UI/CampaignPanelController.cs | Từ 29/30 chụp trước 899s, sau 900s và khi đầy. Tải lại giữa chu kỳ, không cộng hai lần. Kiểm ải 1 và 1001 trừ 1/5. |
| PACK_02 | M6-01, M6-05 | Thuốc thể lực | Core/UfoManager.cs, Core/PlayerEconomy.cs, UI/ShopAndSellPanelController.cs | Kho id 8 có một, thể lực 5. Dùng thành 25, kho về 0. Thử dùng lại, đóng mở và trường hợp chạm trần. |
| PACK_03 | M6-02 | Nâng sao bằng mảnh | UI/EquipPanelController.cs, UI/EquipSubPopupsController.cs, Core/PlayerEconomy.cs | Gấu 1★ với 99/100 phải bị chặn, đủ 100 lên 2★ trừ đúng 100. Thử đủ 700 lên 5★, không đổi kho Omega hoặc tự lên khi thiếu callback. |
| PACK_04 | M6-02, M6-05 | Điều kiện tiến hóa | Data/HeroDatabaseLoader.cs, UI/EquipSubPopupsController.cs, Core/UfoManager.cs | Gấu 4★/200 và 5★/199 không đủ, 5★/200 đủ. Chụp kho id 28, bậc tiến hóa trước/sau. Pet 1 không hiện đích. Kiểm lượng trừ với chứng cứ gốc. |
| PACK_05 | M6-02 | Hiển thị theo bậc tiến hóa | Player/PetFollower.cs, UI/EquipPanelController.cs, UI/EquipSubPopupsController.cs | Đặt cùng sao khác bậc, chụp 3/300, 4/400, 6/600 và 11/1100 ở thẻ và trên sân sau tải lại. Không đổi dáng chỉ vì đủ sao. |
| PACK_06 | M6-02, M4-15 | Nguồn mảnh từ quà | UI/VipBenefitPanelController.cs, UI/EquipPanelController.cs, Core/UfoManager.cs | Thử gói VIP 2 có type 10 id 5 ×20. Chụp số mảnh tăng 20 đúng Pet, bấm lần hai không tăng. Kiểm tổng nguồn của 3,4,6,11 riêng, không tự thêm tỉ lệ. |

### 4.2. P1 · bảo toàn kết quả, điều khiển và dữ liệu

| Gói | ID liên quan | Phạm vi | Tệp C# hoặc cảnh | Tiêu chí nghiệm thu và ảnh Play Mode |
|---|---|---|---|---|
| PACK_07 | M6-07, M2-06 | Lượt và thư Boss Thế Giới | Core/GameManager.cs, Core/WorldBossManager.cs, UI/BattleHUD.cs | Gây 500 sát thương, chụp kết quả 15.000 và 5 Gem, thư chưa nhận, số dư sau nhận. Restart phải trừ một lượt và sát thương về 0. Hết lượt không vào. |
| PACK_08 | M3-17, M3-20 | Thoát giữa trận | Core/GameSessionConfig.cs, UI/BattleHUD.cs, Core/GameManager.cs | Lần lượt rời cổng bang và Arena qua Pause, quay về đánh ải 1. Chụp map, điểm bang/cúp/điểm vòng bảng trước sau. Chỉ ghi kết quả ải 1. |
| PACK_09 | M3-18 | Ghi nhớ chế độ Boss | UI/RoomBossExplorationController.cs, UI/CampaignPanelController.cs | Vào Super, về Sảnh rồi vào lại. Chụp nhãn, ID và phí cùng là 1001/5 hoặc 1/1. Đổi qua lại ba lần. |
| PACK_10 | M3-05 | Chọn đồ lần đầu | UI/RoomTeamPanelController.cs, UI/UfoAndChooseEquipController.cs, LobbyScene.unity | Mở Đội đầu tiên chưa từng vào Trang bị. Chọn, tháo, đóng qua X và nền. Thử lại từ Boss. Chụp lần đầu và sau đóng, không còn lớp chặn hoặc listener kép. |
| PACK_11 | M1-04 | Cứu khi bị nhốt | Battle/BattleConsumableController.cs, UI/BattleHUD.cs, BattleScene.unity | Thử bình còn/hết, dùng rồi, Zombie. Chụp lúc hiện ô cứu thay bom, sau dùng một lần và hết giờ. Kiểm riêng hai chiều người và bot chạm bóng. |
| PACK_12 | M3-06 | Hai ô đồ mang theo | UI/UfoAndChooseEquipController.cs, Core/UfoManager.cs, Battle/BattleConsumableController.cs | Nạp kho có 18/38/39. Hiện tên 38 và 39, không trùng, bình không chiếm ô. Chụp trước và sau vào trận, thử số lượng 0. |
| PACK_13 | M1-03 | Giới hạn lệnh theo chế độ | UI/BattleHUD.cs, Player/PlayerController.cs, Bomb/BombManager.cs | Chụp từng bộ nút và sau nhiễm. Thử bom, Z/X, Q/E bằng chuột và bàn phím. Đầu vào bị cấm không trừ vật phẩm và không bắt đầu hồi chiêu. |
| PACK_14 | M1-01 | Đồng hồ | Core/GameManager.cs, Grid/GridManager.cs, UI/BattleHUD.cs | Chụp lúc bắt đầu map 3002, map 1, Zombie không có time và Boss Thế Giới. Đối chiếu lần lượt 60/180/120/60s và mẫu số của sao. |
| PACK_15 | M1-02 | Bốn kiểu điều khiển | UI/SettingsPopupController.cs, UI/VirtualJoystick.cs, BattleScene.unity | Chụp từng giá trị 0–3 trước và sau tải lại. Thử kéo ngoài tâm, nhả và bấm chéo. Hồ sơ trống bắt đầu ở 1. |
| PACK_16 | M1-08 | Đường đổi nhanh khi thử | Player/PlayerController.cs, Player/HeroSkillController.cs, Player/PetSkillController.cs | Trong chế độ chơi thường, mất HP và vừa dùng kỹ năng. Chụp trước/sau F1–F7, Shift+1–6. HP và hồi chiêu không tự làm mới. |
| PACK_17 | M1-05 | Giảm tốc Trâu Chọi | Player/PetSkillController.cs, Player/UnitStats.cs, Monster/MonsterController.cs | Đo cùng quãng đường ở bậc 4 và bậc thấp nhất, trước/sau giây thứ 2, ô 3 và 4. Ghi riêng thời lượng và quái. Không thay số chưa xác minh. |
| PACK_18 | M1-06 | Vị trí sinh quái | Monster/MonsterSpawner.cs, Data/MapJsonData.cs, Grid/GridManager.cs | Chụp với lưới tọa độ ải 1, 10, 61 và 1070. So vị trí, ID, HP theo đúng nhánh. Không tự sinh sáu con nếu chưa xác minh quy tắc đếm. |
| PACK_19 | M1-07 | Dự báo qua nước | Grid/GridManager.cs, AI/BotController.cs, Bomb/Bomb.cs | Chụp dự báo và khoảnh khắc nổ map 14 từ (7,1), kiểm (8,1) và (9,1) theo tọa độ JSON. Ghi riêng đường né và sát thương thật. |
| PACK_20 | M1-13 | Băng chuyền có bom | Player/PlayerController.cs, Grid/GridManager.cs, AI/BotController.cs | Trên map 10001 tại (6,6), chụp đứng yên, đi xuôi/ngược, cắt ngang và vừa đặt bom. Đối chiếu dịch chuyển người riêng với chuyển động của bom. |
| PACK_21 | M4-03 | Quyền sở hữu | UI/EquipPanelController.cs, UI/ShopAndSellPanelController.cs | So hồ sơ trắng và hồ sơ đã có đồ. Chụp trạng thái khóa, mua một lần và sau mở lại. Không làm mất món đã nhận. |
| PACK_22 | M4-01 | Trần tài khoản, Bom, Gadget | Core/PlayerEconomy.cs, Core/GadgetManager.cs, UI/UpgradePanelController.cs | Kiểm sát trần và ngay tại 70/150/500. Chụp số dư, không mất vàng khi đã đạt trần, đọc lại hồ sơ không vượt cấp. |
| PACK_23 | M4-01, M6-04 | Trần và EXP Pet | Core/PlayerEconomy.cs, UI/PetFoodPanelController.cs, UI/EquipPanelController.cs | Chụp trước/sau cấp 30, 46, 47 và 50. Giá trị EXP luôn dương khi còn lên được, lưu lại đúng, không trừ quả ở trần. |
| PACK_24 | M6-03 | Chỉ số Pet | Player/UnitStats.cs, UI/EquipPanelController.cs, UI/PetFoodPanelController.cs | So Gấu Lv2 1★ trước nội tại theo B được 73 HP. Đối chiếu xem trước với bonus vào trận ở Lv15/30 và sau tiến hóa. |
| PACK_25 | M6-04, M6-05 | Chọn quả và dùng tinh thể | UI/PetFoodPanelController.cs, Core/UfoManager.cs, LobbyScene.unity | Chụp đủ 7 loại của Gấu gồm 38/46/47. Hủy giữ kho, xác nhận trừ đúng một lần. Với id 22 chỉ thử bảng quà có căn cứ, ghi rõ nếu thiếu bảng. |
| PACK_26 | M4-13, M6-04 | Quà theo ải | Monster/MonsterSpawner.cs, Core/GameManager.cs, UI/CampaignPanelController.cs | Ải 1 mảng trống, 1003 hiện loại 9 id 3, percent 70. Đối chiếu quà đánh tay/quét và kho trong hai trường hợp trúng/trượt có kiểm soát. |
| PACK_27 | M4-14 | Điểm danh | Core/PlayerEconomy.cs, UI/DailyRewardPanelController.cs, UI/EquipPanelController.cs | Chụp ngày 4–7, kiểm trang phục 4/25, vật phẩm 3 ×20 và nguyên liệu 4 ×20. Nhận lại không cộng. Đối soát cả vàng và Gem. |
| PACK_28 | M4-15 | Giải mã phần còn lại của VIP | UI/VipBenefitPanelController.cs, Core/UfoManager.cs, Core/PlayerEconomy.cs | Chụp VIP 1 và 2. Ở VIP 2 xác nhận 150.000 vàng, Bom 28, thuốc 8 ×5 và các món còn lại. Không lặp mảnh đã ghi. |
| PACK_29 | M6-05 | Càn quét theo id 15 | UI/CampaignPanelController.cs, Core/UfoManager.cs, Core/PlayerEconomy.cs | Hồ sơ đã có vé và kho món. Chụp trước/sau x1, x10 thường, Super hết lượt, ải khóa và 2★. Chỉ giao dịch hợp lệ làm giảm tồn. |
| PACK_30 | M6-06, M4-16 | Tồn nguyên liệu | UI/CraftPanelController.cs, Core/GameManager.cs, UI/ExplorationActivitiesController.cs | Chụp trước lần thắng đầu, sau +3 và sau mở lại. Bảo đảm cộng đúng 3 trên số đã hiện, phân biệt hai vật liệu cùng bậc khác hệ. |
| PACK_31 | M4-07, M6-05 | Chọn nguyên liệu và đá 5 | UI/UpgradePanelController.cs, Core/UfoManager.cs, UI/CraftPanelController.cs | Chụp danh sách cùng hệ, chọn và tháo từng viên, đá 5 tăng 30 điểm phần trăm. Đóng khi chưa xác nhận không đổi tồn. |
| PACK_32 | M4-07 | Kết toán lò | Core/PlayerEconomy.cs, UI/UpgradePanelController.cs | Ở Lv2→3, thử 5/10 điểm và một đá, hiển thị 80%. Chụp thiếu vàng, thành công, thất bại. Đối chiếu chi phí và chống trừ hai lần. |
| PACK_33 | M4-08 | EXP Tướng | Core/PlayerEconomy.cs, UI/EquipPanelController.cs, Core/GameManager.cs | Cấp thưởng type 13 có ID, chụp thanh của hai Tướng. Chỉ đúng Tướng thay đổi, qua ngưỡng giữ dư, dừng ở 70. |
| PACK_34 | M4-09 | Mảnh trang phục | UI/EquipSubPopupsController.cs, UI/EquipPanelController.cs, Core/CosmeticBonusManager.cs | Dùng hai rank khác nhau và mốc 19→20. Chụp dự toán và đối chiếu chi phí thực theo callback gốc trước khi chốt. Thử thiếu một mảnh. |
| PACK_35 | M4-04, M4-05 | Danh sách và giá Shop | UI/ShopAndSellPanelController.cs, Data/GameDatabaseLoader.cs, LobbyScene.unity | Chụp id 5,15,18, Bom 2 và 68, hai Gadget khác rank. So loại tiền, giá và chênh ví. Không chốt mặt hàng chưa rõ quyền bán. |
| PACK_36 | M4-06 | Thanh lý | UI/ShopAndSellPanelController.cs, Core/UfoManager.cs | Chụp cùng món trước/sau đảo thứ tự. Giá giữ nguyên theo loại/rank. Thử type 3 không có dòng và bán quá số lượng. |
| PACK_37 | M4-02 | Điều kiện tạo bang | Core/ClanManager.cs, UI/ClanPanelController.cs | Kiểm Lv9/10 với 1.999 và 2.000 Gem, hủy rồi xác nhận. Chụp số dư và trạng thái bang sau mở lại. |
| PACK_38 | M3-02 | Hai loại điểm UFO | Core/UfoManager.cs, UI/UfoAndChooseEquipController.cs, Player/UnitStats.cs | Chọn đá 1 rồi 6, bỏ chọn, xác nhận và vào trận. Chụp từng cột HP/ATK, tồn và giới hạn 200.000 theo đúng nhánh. |
| PACK_39 | M3-03 | Mua và dùng UFO | Core/UfoManager.cs, UI/UfoAndChooseEquipController.cs, LobbyScene.unity | Chụp mua rồi hủy, mua thành công, dùng và nâng. Đảm bảo không tự thay chiếc đang mặc trước thao tác dùng. |
| PACK_40 | M3-09 | Đổi ảnh hồ sơ | UI/PlayerProfileController.cs, Core/SocialManager.cs, Core/GameSessionConfig.cs | So id 0 và 1. Chụp trạng thái đã mở/khóa, xác nhận hoặc hủy, mở lại đúng ảnh. Không thu theo trường chưa giải mã. |
| PACK_41 | M3-12 | Thông tin từng ải | UI/RoomBossExplorationController.cs, UI/CampaignPanelController.cs, Monster/MonsterSpawner.cs | Ải 1 hiện loại quái thực, 100 vàng, 10 EXP. Chụp 1001 có quà và ẩn x10, không bật nút refresh gốc tắt. |
| PACK_42 | M6-08 | Lượt hoạt động và khóa cấp | UI/ExplorationActivitiesController.cs, Core/GameManager.cs, UI/VipBenefitPanelController.cs | Chụp tầng khóa không mất lượt, tầng đủ điều kiện, lần thứ tư và sau đổi ngày cho từng nhóm. Đối chiếu từng thưởng theo mục 3.4. |
| PACK_43 | M4-10 | Bảng trả máy quay | UI/SlotMachinePanelController.cs, LobbyScene.unity | Thử có kiểm soát ba số 2, một/hai/ba số 10, đôi khác, jackpot. Chụp tổ hợp, bảng và Gem thực nhận, ưu tiên tổ hợp dài nhất đã xác nhận. |
| PACK_44 | M4-12 | Điểm đến menu nhanh | Core/EventAndQuickMenuManager.cs, UI/QuickMenuPopupController.cs, UI/LobbySceneController.cs | Chụp danh sách 9 nhóm, thử đủ 15 mã. Ghi đích thật, tab đang chọn và trạng thái khi quay về. Không dẫn nhầm sang Chiến dịch. |

### 4.3. MISSING_FEATURE · luồng còn thiếu

| Gói | ID liên quan | Phạm vi | Tệp C# hoặc cảnh | Tiêu chí nghiệm thu và ảnh Play Mode |
|---|---|---|---|---|
| PACK_45 | M2-04 | Danh sách 100 màn | UI/LoginSceneController.cs, UI/CampaignPanelController.cs, LobbyScene.unity | Từ lần khởi động ngoại tuyến, chụp trang 1 và 7 với 15 và 10 ô. Thử thành tích rỗng, chỉ mở màn 1, lưu điểm tốt nhất và mở đúng màn kế. |
| PACK_46 | M2-04 | Số dư của nhánh Level | Core/PlayerEconomy.cs, UI/CampaignPanelController.cs, Core/GameSessionConfig.cs | Chụp mặc định 15, hồi sau 900s khi thiếu, xác nhận đổi một Gem. Bảo toàn số dư Chiến dịch và thành tích khi chuyển nhánh. |
| PACK_47 | M2-04 | Luật chiến đấu Level | Core/GameManager.cs, Monster/MonsterSpawner.cs, Bomb/Bomb.cs | Chụp map 61 và 69, quái đầu 26/27, người chơi 500 HP và một bom dài một. So trường hợp ải Boss 61 vẫn dùng dữ liệu riêng. |
| PACK_48 | M2-04 | Sao và thoát Level | UI/BattleHUD.cs, Core/GameManager.cs, BattleScene.unity | Chụp 59/60/119/120s còn lại. Thắng mới mất một thể lực, Next, thua hiện Again, Map về danh sách. Kiểm màn cuối không vượt 100. |
| PACK_49 | M2-03 | Hướng dẫn | UI/LoginSceneController.cs, UI/BattleHUD.cs, BattleScene.unity | Chụp sau xác nhận nhân vật lần đầu, mỗi bước điều khiển tương ứng GameTutorialScene, vào Sảnh và mở lại hồ sơ đã hoàn thành. |
| PACK_50 | M3-07 | Túi và bộ lọc | UI/LobbySceneController.cs, UI/ShopAndSellPanelController.cs, LobbyScene.unity | Chụp Túi đồ từ Sảnh, đủ 5 lọc với số dư thật, thử dùng 1/10/tất cả và không đủ. Kiểm vẫn vào được Gadget. |
| PACK_51 | M3-07 | Chuyển cấp và chọn quà | UI/ShopAndSellPanelController.cs, Core/UfoManager.cs, LobbyScene.unity | Chụp dùng id 19/20 và các hộp 25/26/27/37, trứng 7. Chỉ cho chọn đích có dữ liệu, hủy bảo toàn kho, không tự sinh danh sách quà. |
| PACK_52 | M3-08 | Xem và tháo Pet | UI/EquipPanelController.cs, UI/EquipSubPopupsController.cs, LobbyScene.unity | Chụp Pet đang xem khác Pet đang mang. Xem không đổi trang bị. Thử chuyển tiếp tới cho ăn và nâng sao đúng ID. |
| PACK_53 | M3-08 | Trạng thái không mang Pet | Core/GameSessionConfig.cs, Player/PetFollower.cs, Player/UnitStats.cs | Thử ID 0 qua tải lại. Chụp sân không có Pet, không cộng nội tại. Mặc lại và so chỉ số. Chỉ cho thao tác tháo khi cả đường kỹ năng xử lý ID 0. |
| PACK_54 | M3-08 | Khóa kỹ năng khi tháo | Player/PetSkillController.cs, UI/BattleHUD.cs, UI/EquipSubPopupsController.cs | Tháo rồi bấm X và nút Pet. Chụp trạng thái tắt, không sinh hiệu ứng. Mặc lại Pet 7 và kiểm thời gian hồi. |
| PACK_55 | M2-05 | Quà cuối trận | Core/GameManager.cs, UI/BattleHUD.cs, BattleScene.unity | Chụp thắng Tinh Thạch có +3 đúng món, thắng không rơi, thua và quà qua thư. Đóng mở lại không ghi thêm. |
| PACK_56 | M3-14 | Phòng Chiến Bang | UI/WarClanMapController.cs, Core/ClanManager.cs, LobbyScene.unity | Chọn hai cổng, chụp thông tin trước khi đấu, thời gian, lịch sử, điểm cá nhân và bang. Thoát không tự ghi thắng. |
| PACK_57 | M3-14 | Đội hình cổng | Core/GameManager.cs, Monster/MonsterSpawner.cs, UI/WarClanMapController.cs | Chụp chế độ thường và Super cùng cổng. Ghi ID địch và HP, tách sóng thử. Nếu chưa có chứng cứ đội hình thì chỉ ghi kết quả xác minh. |
| PACK_58 | M3-15 | Thống kê Chiến Bang | UI/WarClanMapController.cs, Core/ClanManager.cs, LobbyScene.unity | Sau hai trận chụp thống kê và bảng cá nhân riêng, kiểm tổng điểm từ lịch sử local và trường hợp chưa có trận. |
| PACK_59 | M3-19 | Thông báo lên cấp | Core/PlayerEconomy.cs, UI/LobbySceneController.cs, UI/BattleHUD.cs | Chụp 2→3 sau đánh, quét và mở rương. Một lần hiện, âm đúng, chờ 2s và chuyển động 0,3s. Xác minh trường hợp 1→2 riêng. |
| PACK_60 | M3-21 | Lịch sử Arena | UI/ArenaPanelController.cs, Core/ArenaTournamentManager.cs, LobbyScene.unity | Chụp một nhánh đấu có loại và vô địch, kiểm 30 ô, lưu sau mở lại, xem lịch sử không làm đổi vòng. |
| PACK_61 | M4-11 | Lời nhắc Hoạt động | UI/ExplorationActivitiesController.cs, UI/SceneLoadingOverlay.cs | Đối chiếu năm ID 1/3/2/5/105 với đúng mô tả, chụp khi mở và đóng, không thay tip tải cảnh. |

### 4.4. P2 · hoàn thiện hiển thị và âm thanh

| Gói | ID liên quan | Phạm vi | Tệp C# hoặc cảnh | Tiêu chí nghiệm thu và ảnh Play Mode |
|---|---|---|---|---|
| PACK_62 | M1-09, M1-10 | Vào trận và báo mất HP | Core/GameManager.cs, UI/BattleHUD.cs, BattleScene.unity | Chụp mốc 3/5s theo mode, lúc mở điều khiển và trúng đòn. Kiểm cảnh báo không tự phát khi chỉ cập nhật số. |
| PACK_63 | M1-11 | Khối rơi | Grid/GridManager.cs, UI/BattleHUD.cs | Chụp khối tại 0 và 0,3s cùng cảnh báo. Kiểm thời điểm bị chặn, xác nhận không kích hoạt ở Zombie. |
| PACK_64 | M1-12, M2-07 | Nhận diện và kết quả đội | Core/GameManager.cs, UI/BattleHUD.cs, BattleScene.unity | Chụp đối thủ ID 5 ở phòng, trên sân và kết quả. Đổi tên mình, thử 1v1 và 2v2, ẩn ô còn dư trong hai dãy. |
| PACK_65 | M2-01, M2-02 | Splash và chọn nhân vật | UI/LoginSceneController.cs, LoginScene.unity | Chụp Splash VN, trạng thái chưa chọn, ID 1 và 3. So thanh chỉ số, tên rỗng và thao tác xác nhận khi chưa chọn. |
| PACK_66 | M2-08, M5-15 | Điều hướng và âm kết thúc | UI/BattleHUD.cs, Core/GameManager.cs, Core/AudioManager.cs | Chụp thắng, thua, hòa PvP và Boss, ghi âm hoặc log khi mở kết quả và StageClear. Kiểm về đúng màn, cúp Hòa bằng 0, không chồng nhạc. |
| PACK_67 | M3-01, M3-13 | Hệ quái và thành tích | UI/RoomBossExplorationController.cs, UI/ExplorationActivitiesController.cs, LobbyScene.unity | Chạm ảnh quái để xem bảng hệ, quay lại giữ nguyên ải. Chụp thời gian 82s chuyển thành 01:22 và phần giây, không dựng dòng giả. |
| PACK_68 | M3-04 | UFO phòng chờ | UI/RoomTeamPanelController.cs, UI/RoomBossExplorationController.cs, LobbyScene.unity | Chụp không UFO và đổi hai UFO ở Đội/Boss. So Idle và vị trí ngay sau đổi trang bị, không làm nhân vật cưỡi Pet trong phòng. |
| PACK_69 | M3-10, M3-11 | Hồ sơ và mã quà | UI/PlayerProfileController.cs, UI/SettingsPopupController.cs, LobbyScene.unity | Chụp không bang và có bang, tỷ lệ theo trận. Mã rỗng, sai, hợp lệ và lặp cho bốn phản hồi phù hợp, không lộ mã hoặc nhận đôi. |
| PACK_70 | M3-16, M3-22 | Nhãn thưởng bang và Boss | UI/WarClanMapController.cs, UI/WorldBossPanelController.cs, LobbyScene.unity | Chụp hai mức cổng và bảng quà Boss. So nhãn với biên nhận, không gắn hạng cho mốc sát thương hoặc hứa hệ số chưa có. |
| PACK_71 | M5-01 | Hệ nổ Bom | Bomb/BombManager.cs, Bomb/BlastEffect.cs, BattleScene.unity | Chụp đủ type 0–5. So lần lượt Explosive 1/5/6/7/1/8, ưu tiên Bom 1. Kiểm cả đầu tia và thời điểm biến mất. |
| PACK_72 | M5-02, M5-03 | Bẫy và Tiên cá | Bomb/BearTrap.cs, Player/HeroSkillController.cs, BattleScene.unity | Chụp Idle của trap1/trap2, lúc đặt và kích hoạt vùng Tiên cá. Đối chiếu hai lớp skill, không đổi tầm hay sát thương ngoài phạm vi. |
| PACK_73 | M5-04 | Nhận diện người chơi | Player/SpineCharacterController.cs, Player/UnitStats.cs, BattleScene.unity | Chụp Focus trên nhân vật chính, lúc có và hết SUPER_MEN, xác nhận không còn vòng dư sau trận. |
| PACK_74 | M5-05 | Lớp hồi máu và tăng công | Player/HeroSkillController.cs, Core/AudioManager.cs, BattleScene.unity | Chụp hiệu ứng 1 có thân và chân. Đối chiếu log âm cuuthuong/lens cho hiệu ứng 1/2, mỗi sự kiện phát một lần. |
| PACK_75 | M5-06 | Hình và âm Pet | Player/PetSkillController.cs, Core/AudioManager.cs, BattleScene.unity | Chụp lần lượt hiệu ứng 3–10 với log tên âm đã phát theo mục 2.7. Kiểm lớp trên đầu, chân, trứng và lúc đóng băng. |
| PACK_76 | M5-07 | Quái đặc biệt | Monster/BossController.cs, Monster/MonsterSpawner.cs, BattleScene.unity | Dùng quái 13 và 21, chụp đúng pha bảo vệ và tấn công đã xác nhận, log crab_attack. Không áp cho quái khác. |
| PACK_77 | M5-08, M5-14 | Tooltip và cho ăn | UI/EquipSubPopupsController.cs, UI/PetFoodPanelController.cs, LobbyScene.unity | Chụp Idle/Run2, hiệu ứng lên cấp, biểu tượng Omega và màn chưa chọn quả. Không lộ pet.food, đóng bảo toàn kho. |
| PACK_78 | M5-09 | Hiệu ứng lò | UI/UpgradePanelController.cs, LobbyScene.unity | Chụp lúc bắt đầu và thành công, so với thất bại hoặc hủy. Kiểm tham chiếu khác 0 và không phát trùng. |
| PACK_79 | M5-10 | Rương và thẻ thưởng | UI/LuckyBoxPanelController.cs, UI/DailyRewardPanelController.cs, LobbyScene.unity | Chụp mở 1 và 10, thời điểm xuất hiện hai thẻ liên tiếp cách 0,5s. Kiểm nhánh có/không needEffect, đối soát tổng quà. |
| PACK_80 | M5-11 | Âm và hình máy quay | UI/SlotMachinePanelController.cs, UI/LobbySceneController.cs, LobbyScene.unity | Chụp quay/dừng/thắng kèm log. Âm quay dừng hẳn khi đóng, có phản hồi dừng từng trục, Gem chỉ hiện khi thắng. |
| PACK_81 | M5-12 | Cúp và dấu thông báo | UI/LobbySceneController.cs, LobbyScene.unity | Chụp có và hết quà ở thư, nhiệm vụ và sự kiện. So ảnh cúp, notification/Idle và hình trên hai tỉ lệ màn hình. |
| PACK_82 | M5-13 | Trang trí cổng | UI/WarClanMapController.cs, LobbyScene.unity | Chụp hai thời điểm nền Super có nước, dung nham, nấm và thuyền. Mỗi cổng vẫn nhận bấm và trở về đúng nền thường. |
| PACK_83 | M5-16 | Phản hồi Shop | UI/ShopAndSellPanelController.cs, LobbyScene.unity | Chụp món đã có, Gadget đầy, không bán và mua thành công. Hiện lý do, không trừ tiền ở ba ca đầu. |

### 4.5. Kiểm chứng xuyên suốt trước khi kết luận hoàn tất

1. Chạy từ hồ sơ sạch không mở khóa thử. Ghi sổ từng nguồn và lần tiêu ở mốc 30, 70, 108, 140 ải, một lần quét, thua, chơi lại và đổi ngày. Đối soát thể lực đầu + hồi + nhận − tiêu = cuối sau khi trừ phần vượt trần. Không dùng cấp tài nguyên thủ công để kết luận tiến trình tự nhiên đạt.
2. Theo dõi riêng bốn Pet 3/4/6/11 từ mảnh đầu tới hình 300/400/600/1100. Phải chỉ được nguồn kiếm tự nhiên, từng lần trừ và tính bền vững của thức ăn. Gói kiểm điều kiện với kho mẫu không chứng minh đã có đủ nguồn. Nếu vẫn thiếu bảng rơi, ghi rõ số thiếu và dừng kết luận ở phần có chứng cứ.
3. Tách phiên Level 100 khỏi Boss 140. Ghi màn 1, ranh giới trang 15/16 và màn 100. Kiểm sao, bình cứu, thoát, chạm đồng đội/địch, bảng kết quả và vào lại từng chế độ. Mở lần đầu chọn đồ từ Đội ngay trên hồ sơ mới.
4. Lập bộ ảnh đối chứng cho 267 ID từ chỉ mục, ưu tiên map 1, 2, 14, 61, 2210, 3001, 3002, 9000 và 10001. So lớp nền, vật cản, điểm sinh, bốn hướng, đồng hồ và overlay. Đo Trẩu Tre tại giây 3/4, Tiên cá ở biên vùng, Sóc trước vật cản và Trâu Chọi ở tốc độ thấp/cao. Thử trên cùng kích thước khung nhìn với nguồn gốc có sẵn.

**Giới hạn kết luận.** Các đối chiếu trên bao phủ danh mục tệp được yêu cầu và các đường mã đã dẫn trong hai bản xuất. Kết quả chạy, thời điểm hình/âm, luật thiếu thân hàm và xác suất chưa có bảng cần được xác minh riêng. Báo cáo không xác nhận tương đồng hành vi 100% hoặc thông qua kiểm thử Play Mode.
