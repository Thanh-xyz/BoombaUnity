# Audit Report C2 (ui_battlehud_waiting_arena_endgame_exploration)
- Worker: `worker15/gpt-6.3-astra` | Exit: `0` | Duration: `705.5s` | ToolCalls: `16` | Retries: `1` | Tokens: `in=134537, out=8328`

Tôi sẽ chỉ đọc ba nguồn được chỉ định, ưu tiên đọc `_handoff/00_BOARD.md`, các controller C# hiện tại và quét prefab/YAML gốc để lập đối chiếu có số dòng/tên asset cụ thể. Không gọi Unity MCP và không sửa file.

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity Score hiện tại: 72/100**

Phạm vi chấm: Battle HUD, Overhead UI, Waiting Room, Arena, Endgame và Exploration theo C2; chỉ tính các sai lệch còn đọc thấy trong project hiện tại.

### Đã khớp tương đối tốt

- **Battle HUD cơ bản**
  - BoomBa hiện tại có timer, avatar/HP hai bên, bot name, consumable slots, countdown, kill feed, boss HP, pause và action buttons trong `Assets/_Project/Scripts/UI/BattleHUD.cs:19-92`.
  - Các vật phẩm trận đấu `[Q]/[E]`, cooldown và icon thật đã được nối trong `BattleHUD.cs:369-421`.
  - Kill Feed và chống chồng lên Boss HP đã có trong `BattleHUD.cs:319-357`.

- **Endgame cơ bản**
  - Có 3 sao, Win/Lose/Draw VFX, thưởng Gold/EXP/Trophy/Gem và 3 nút Restart/Lobby/Next Stage trong `BattleHUD.cs:72-92`, `590-708`.
  - Có chuyển cảnh loading khi về Lobby hoặc sang stage tiếp theo tại `BattleHUD.cs:434-439`, `710-719`.

- **Overhead UI**
  - Có tên nhân vật, HP bar, danh hiệu/ký hiệu người chơi và vòng chân trong `Assets/_Project/Scripts/UI/OverheadUnitUI.cs:51-120`.
  - HP fill được cập nhật theo `CurrentHp / MaxHp` tại `OverheadUnitUI.cs:141-151`.

- **Waiting Room**
  - `RoomTeamPanelController.cs` đã có hero Spine, rank, trophy, win/loss, win-rate, map selection, 1v1/2v2/Zombie và nút mở Arena/Gift Rank tại `Assets/_Project/Scripts/UI/RoomTeamPanelController.cs:12-63`.
  - `SearchArenaOverlay.cs` có trạng thái tìm trận, timer, cancel và chọn opponent tại `Assets/_Project/Scripts/UI/SearchArenaOverlay.cs:8-141`.

- **Exploration**
  - Có 7 đảo, Normal/Super mode, boss Spine, `PopupGateBoss`, `RankBoss`, monster avatar row tại `Assets/_Project/Scripts/UI/RoomBossExplorationController.cs:16-83`.
  - Có `PopupHunting`, `PopupMaterialAction`, `PopupSysTable` và `PopupWorldBoss` trong `LobbyScene.unity`, các object được tham chiếu tại:
    - `Assets/_Project/Scenes/LobbyScene.unity:19686`
    - `Assets/_Project/Scenes/LobbyScene.unity:34268`
    - `Assets/_Project/Scenes/LobbyScene.unity:130983`
    - `Assets/_Project/Scenes/LobbyScene.unity:40322`
  - Đã có các nút mở hoạt động tại `Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs:73-139`.

---

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI

### - **[P1] Arena vẫn là tournament local giả lập, chưa đối chiếu logic Arena server gốc** | Mảng: `Logic`

- **Game gốc:**
  - `ArenaScene.cs:7-23` định nghĩa đầy đủ trạng thái Arena: `END`, `GROUP`, `GROUP_16`, `GROUP_8`, `GROUP_4`, `GROUP_2`.
  - Arena thực hiện join/search qua session thật tại `ArenaScene.cs:65-74`, `175-199`.
  - Danh sách và kết quả Arena được nhận từ server tại `ArenaScene.cs:246-260`, sau đó parse `ProtoTopListBossDetail`/status server.

- **BoomBa hiện tại:**
  - `Assets/_Project/Scripts/Core/ArenaTournamentManager.cs:50-67` dùng danh sách đối thủ cố định hard-code.
  - `GetSortedStandings()` tự tạo danh sách local tại `ArenaTournamentManager.cs:113-158`.
  - Tiến triển AI được random local tại `ArenaTournamentManager.cs:201-210`.
  - Reward và chuyển vòng cũng tự quyết định local tại `ArenaTournamentManager.cs:184-242`.
  - `ArenaPanelController.cs:173-208` chỉ render danh sách từ `ArenaTournamentManager.GetSortedStandings()`, không có nguồn `Proto`/server tương đương.

- **Cách sửa chuẩn gốc:**
  - Thay `FixedOpponents`, `PlayerPrefs` standings và random AI bằng model Arena nhận từ backend/session.
  - Giữ state `16 → 8 → 4 → 2 → End` của `ArenaScene.cs`.
  - Tách rõ Group Stage, Knockout Stage, timer, player status và kết quả server như các event `ArenaJoin`, `ArenaSearchBattle`, `ArenaListNockOut`, `ArenaOut`.

---

### - **[P1] World Boss dùng timer, leaderboard và thông tin trận giả cố định** | Mảng: `Logic/UI`

- **Game gốc:**
  - `PopupWorldBossController.cs:37-58` nhận `ProtoGameStatus`, số lượt đánh `data.numberAtk`, danh sách người chơi `data.aUser[i]`, tên/avatar/damage thực.
  - Timer mở/đóng Boss lấy từ `data.info.aVector[0].aNumber[0]` tại `PopupWorldBossController.cs:59-67`.
  - Timer tiếp tục giảm theo thời gian thật tại `PopupWorldBossController.cs:72-90`.
  - Nút đánh gọi session thật tại `PopupWorldBossController.cs:104-107`.
  - Nút mua lượt gọi `GetInfoExchange(6)` tại `PopupWorldBossController.cs:125-128`.

- **BoomBa hiện tại:**
  - Timer bị hard-code thành `"00:59:58"` tại `Assets/_Project/Scripts/UI/WorldBossPanelController.cs:49-57`.
  - Leaderboard lấy từ local `WorldBossManager.GetTop5()` tại `WorldBossPanelController.cs:60-66`.
  - Khi không có dữ liệu, `WorldBossManager.GetTop5()` trả về 5 tên/damage cố định tại `Assets/_Project/Scripts/Core/WorldBossManager.cs:60-78`.
  - Nút thêm lượt chỉ đổi text thông báo, không cộng lượt và không gọi luồng mua lượt tại `WorldBossPanelController.cs:40-45`.
  - Nút Start luôn ép map `1041`, stage `200`, mode `1` tại `WorldBossPanelController.cs:70-81`.

- **Cách sửa chuẩn gốc:**
  - Đọc trạng thái World Boss từ DB/session: `status`, `numberAtk`, `strTime`, countdown, avatar, tên và damage top list.
  - Thay timer cố định bằng countdown tính từ timestamp server.
  - Nút thêm lượt phải gọi flow mua lượt tương đương `GetInfoExchange(6)`.
  - Không dùng danh sách `VuaBom`, `ThầnLửa`, `TíLùnPro` cố định làm dữ liệu thật.

---

### - **[P1] RankBoss đang hiển thị dữ liệu giả lập, không lấy bảng xếp hạng tuần/tháng từ nguồn gốc** | Mảng: `Logic/UI`

- **Game gốc:**
  - `RankBoss.cs:137-159` khi đổi tab gọi:
    - `GetTopBoss(0, idMapFillter)` cho tuần hiện tại.
    - `GetTopBoss(1, idMapFillter)` cho tuần trước.
  - Dữ liệu parse từ `ProtoTopListBossDetail` tại `RankBoss.cs:162-187`.
  - Mỗi row lấy `id`, `hostName`, `time`, `teamCount`, `aUser` thật tại `RankBoss.cs:171-179`.
  - Prefab row gốc là `Assets/Resources/prefabs/roomscene/ItemRankBoss.prefab`, được tham chiếu trong `RankBoss.cs:22-30`.

- **BoomBa hiện tại:**
  - `Assets/_Project/Scripts/UI/RoomBossExplorationController.cs:316-347` tự tạo 5 row.
  - Tên leaderboard hard-code tại `RoomBossExplorationController.cs:326`.
  - Thời gian được tính nhân tạo từ `_rankFilterIsland` và `_rankTab` tại `RoomBossExplorationController.cs:327-338`.
  - `bestScoreWeekTxt` và `bestScoreAllTxt` cũng dùng công thức giả tại `RoomBossExplorationController.cs:345-346`.
  - Không có gọi dữ liệu tương đương `GetTopBoss`.

- **Cách sửa chuẩn gốc:**
  - Khi mở tab hoặc đổi đảo, tải bảng tương ứng theo `tab=0/1` và `mapFilter`.
  - Parse danh sách boss/team/user/time từ DB/session.
  - Render `ItemRankBoss` theo dữ liệu thật, không tạo tên và thời gian cố định.

---

### - **[P1] Popup Đi Săn và Tinh Thạch dùng reward/toxic hard-code thay vì dữ liệu gate gốc** | Mảng: `Logic/Extract`

- **Game gốc:**
  - `PopupHuntingController.cs:36-76` nhận `ProtoGameStatus`.
  - Mỗi gate lấy động:
    - `level`
    - `goldReward`
    - `levelRequired`
    - `countDown`
    - `fee`
  - Các monster avatar được lấy từ `data.info.aVector[0]` tại `PopupHuntingController.cs:48-59`.
  - Mua thêm lượt gọi `GetInfoExchange(4)` tại `PopupHuntingController.cs:91-94`.
  - `PopupMaterialActionController.cs:36-81` cũng nhận động:
    - `level`
    - `toxic`
    - `levelRequired`
    - `typeElement`
    - `idIconMaterial`
    - `countDown`
    - `fee`
  - Mua thêm lượt Tinh Thạch gọi `GetInfoExchange(5)` tại `PopupMaterialActionController.cs:102-105`.

- **BoomBa hiện tại:**
  - Đi Săn dùng mảng reward cố định tại `Assets/_Project/Scripts/UI/ExplorationActivitiesController.cs:148-169`:
    - `"80K", "120K", "180K", "260K", "400K"`.
  - Tinh Thạch dùng toxic cố định tại `ExplorationActivitiesController.cs:197-222`:
    - `"Độc 10%", "Độc 20%", "Độc 35%", "Độc 50%", "Độc 70%"`.
  - Gate luôn được tạo cố định 5 dòng tại `ExplorationActivitiesController.cs:150-169`, `200-231`.
  - Mua lượt chỉ trừ 20 Gem rồi tăng local counter tại `ExplorationActivitiesController.cs:84-94`; không có flow tương đương `GetInfoExchange(4/5)`.
  - `StartHuntingActivity()` và `StartMaterialActivity()` tự gán map ID tại `ExplorationActivitiesController.cs:172-187`, `235-249`, không lấy gate data gốc.

- **Cách sửa chuẩn gốc:**
  - Import/đọc DB gate hoặc API response tương đương `ProtoGameStatus`.
  - Render số gate, reward, yêu cầu level, phí, countdown, monster list và material icon từ dữ liệu thật.
  - Tách đúng exchange type `4` cho Đi Săn và `5` cho Tinh Thạch.

---

### - **[P2] Endgame hiển thị 3 sao cho mọi trận thắng, trong khi game gốc chỉ bật panel sao cho Boss/PvE phù hợp** | Mảng: `UI/Logic`

- **Game gốc:**
  - `PopupEndGame.cs:128-141` phân biệt Win/Lose/Draw.
  - VFX được chọn theo đúng kết quả tại `PopupEndGame.cs:164-167`.
  - Panel sao chỉ bật khi mode là Boss tại `PopupEndGame.cs:169-181`.
  - Team mode hiển thị danh sách player hai đội tại `PopupEndGame.cs:182-245`.
  - Prefab gốc có `Panel_Star`, `Star_1`, `Star_2`, `Star_3` tại:
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/common/PopupEndGame.prefab:106-175`.

- **BoomBa hiện tại:**
  - `BattleHUD.HandleMatchEnded()` luôn tính `stars` cho mọi `Win` tại `Assets/_Project/Scripts/UI/BattleHUD.cs:607-611`.
  - Vòng lặp sao luôn refresh toàn bộ `starIcons` tại `BattleHUD.cs:638-655`, không có điều kiện chỉ hiển thị ở Boss/PvE.
  - Title Draw dùng `loseTitleSprite` vì dòng chọn sprite chỉ phân biệt `isWin` tại `BattleHUD.cs:613-616`.
  - Reward text dùng cùng một cấu trúc Gold/EXP cho Win, Draw và Lose tại `BattleHUD.cs:618-635`; chưa có routing reward riêng cho PvP, PvE, Đi Săn, Tinh Thạch, Boss Thế Giới và Bang Chiến.

- **Cách sửa chuẩn gốc:**
  - Chỉ bật panel sao cho mode có star result.
  - Thêm title/VFX Draw riêng.
  - Tạo reward resolver theo `SelectedMode`, `SelectedActivityType`, Boss World, Campaign và War Clan.
  - Không dùng reward fallback chung `1000 Gold / 100 EXP` cho tất cả mode.

---

### - **[P2] Thiếu màn hình player/team result ở PopupEndGame** | Mảng: `UI`

- **Game gốc:**
  - `PopupEndGame.cs:41-43` có:
    - `PlayerEndGameView[] lstPlayerViewTeam`
    - `PlayerEndGameView[] lstPlayerViewEnemy`
  - Các player trong từng team được populate tại `PopupEndGame.cs:182-245`.
  - `PlayerEndGameView.cs:5-35` hiển thị avatar, tên, nền team.
  - Có nút report và request friend tại `PlayerEndGameView.cs:37-45`.
  - Prefab có nhiều `PlayerView` và `ButtonAdd/ButtonReport` tại `PopupEndGame.prefab:177-465`.

- **BoomBa hiện tại:**
  - `BattleHUD.cs:72-92` chỉ có title, subtitle, reward text, stars và action buttons.
  - Không có field tương đương `lstPlayerViewTeam/lstPlayerViewEnemy`.
  - `BattleHUD.HandleMatchEnded()` tại `BattleHUD.cs:590-708` không tạo danh sách player/team result.
  - Trong scene hiện tại chỉ thấy `PopupEndGame` dạng object embedded tại `Assets/_Project/Scenes/BattleScene.unity:2379`, không có `PlayerEndGameView` roster gắn với endgame.

- **Cách sửa chuẩn gốc:**
  - Thêm hai roster Team/Enemy vào endgame.
  - Populate avatar, tên, team color, report và add-friend từ match result.
  - Chỉ ẩn report/request đối với chính người chơi như logic gốc `PopupEndGame.cs:208-213`, `228-232`, `238-241`.

---

### - **[P2] Overhead UI chưa có danh hiệu/rank asset riêng như prefab gốc; hiện đang dựng bằng TextMesh và symbol text** | Mảng: `Asset/UI`

- **Game gốc:**
  - Battle scene gốc quản lý joystick và UI battle thông qua `GameScene.cs:20`, `GameScene.cs:44`.
  - Unit được tạo từ prefab/UI pool tại `GameScene.cs:1437`, với asset/prefab được resolve bởi `GameScene.cs:402-531`.
  - Các asset rank/title gốc nằm trong MetaBomb dưới các nhóm:
    - `Assets/Resources/images/avataricon/Title.png`
    - `Assets/Resources/images/avataricon/avatar_border.png`
    - `Assets/Resources/prefabs/tooltip/ToolTopBoss.prefab`
    - `Assets/Resources/prefabs/roomscene/RankBoss.prefab`

- **BoomBa hiện tại:**
  - `OverheadUnitUI.cs:57-76` dựng tên bằng `TextMesh`, chỉ thêm `CosmeticBonusManager.ActiveSymbolName`.
  - HP background/fill cũng được tạo runtime bằng pixel trắng tại `OverheadUnitUI.cs:79-103`.
  - Vòng chân chỉ được tạo cho player tại `OverheadUnitUI.cs:38-41`, `108-120`.
  - Không có field Sprite/Spine riêng cho rank title, danh hiệu asset, avatar border hoặc boss title trong `OverheadUnitUI.cs:7-19`.

- **Cách sửa chuẩn gốc:**
  - Bổ sung asset slot riêng cho avatar border, rank/title badge và danh hiệu.
  - Tách `name`, `rank/title`, `HP`, `foot ring` thành các layer giống prefab gốc.
  - Boss/player/monster phải có rule hiển thị riêng; không chỉ dùng `TextMesh` và symbol string.

---

### - **[P2] Các prefab UI gốc chưa được trích xuất thành asset reusable trong BoomBa** | Mảng: `Extract/Asset`

- **Game gốc:**
  - Có prefab độc lập:
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/common/PopupEndGame.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupWorldBoss.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupHunting.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupMaterialAction.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupSysTable.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/roomscene/PopupGateBoss.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/roomscene/ItemRankBoss.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/homescene/PopupGiftRank.prefab`
    - `MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/common/PopupRankUp.prefab`

- **BoomBa hiện tại:**
  - Không có các file prefab tương ứng dưới `BoomBa/Assets`.
  - Các UI tương ứng đang nằm dưới dạng object embedded trong:
    - `Assets/_Project/Scenes/BattleScene.unity`
    - `Assets/_Project/Scenes/LobbyScene.unity`
  - Ví dụ `PopupEndGame`, `PopupHunting`, `PopupWorldBoss`, `PopupGateBoss`, `PopupSysTable` chỉ xuất hiện là `m_Name` trong scene:
    - `BattleScene.unity:2379`
    - `LobbyScene.unity:19686`
    - `LobbyScene.unity:40322`
    - `LobbyScene.unity:49936`, `91996`
    - `LobbyScene.unity:130983`

- **Cách sửa chuẩn gốc:**
  - Trích xuất các prefab nguồn thành prefab độc lập trong `Assets/_Project/Prefabs/UI/...`.
  - Giữ nguyên hierarchy, kích thước, sprite reference, Spine reference và button binding của MetaBomb.
  - Scene chỉ nên instantiate prefab, tránh tiếp tục tạo toàn bộ row/UI bằng `new GameObject()` ở runtime.

---

## 3. Asset gốc cần trích xuất thêm

Các nguồn gốc cần tiếp tục trích xuất/đối chiếu:

```text
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/common/PopupEndGame.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupWorldBoss.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupHunting.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupMaterialAction.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupSysTable.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/roomscene/PopupGateBoss.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/roomscene/ItemRankBoss.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/roomscene/RankBoss.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/homescene/PopupGiftRank.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/common/PopupRankUp.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/actionscene/PopupRewardWorldBoss.prefab
```

Asset visual gốc liên quan Overhead/Rank/Boss:

```text
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/avataricon/Title.png
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/images/avataricon/avatar_border.png
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/tooltip/ToolTopBoss.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/tooltip/ToolTipTopBoss.prefab
/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/prefabs/roomscene/ItemAvaMonster.prefab
```

### Kết luận audit

- Không phát hiện P0 kiểu crash/scene không mở trong các file đã đọc.
- Các lỗi còn lại tập trung vào **dữ liệu giả lập local thay cho dữ liệu gốc**, đặc biệt ở:
  1. Arena.
  2. World Boss.
  3. RankBoss.
  4. Đi Săn/Tinh Thạch.
  5. Endgame theo từng mode.
- Các phần visual Battle HUD, waiting room và exploration đã được dựng khá đầy đủ, nhưng hiện vẫn chưa đạt parity gốc ở các luồng **server-driven state, reward và bảng xếp hạng**.
