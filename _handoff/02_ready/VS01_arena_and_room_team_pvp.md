# VS01 — Đấu Trường & Phòng Chờ PvP (Vertical Slice: UI YAML + Logic + Test)

> **Loại gói:** Vertical Slice #1 (**UI YAML gốc + Logic C# chuẩn gốc + Kiểm thử Play Mode chung 1 gói**).  
> **Mục tiêu:** Xây dựng trọn vẹn hệ thống **Phòng Chờ PvP (`RoomTeamScene`)**, **Giải Đấu Trường (`ArenaScene`)**, **Hộp Tìm Trận (`PanelSearchArena`)**, **Quà Mốc Xếp Hạng (`PopupGiftRank` — 34 bậc từ `rank.txt`)**, và **Thông Báo Thăng Hạng (`PopupRankUp`)** dựa 100% trên asset, tọa độ YAML và logic gốc APK 2018 — **không dữ liệu giả, không mở khóa miễn phí**.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/VS01_report.md`.  
> **Nguồn chuẩn:**
> - YAML gốc: `MetaBomb_Exported/ExportedProject/Assets/Scene/{RoomTeamScene,ArenaScene}.unity`, `Resources/prefabs/arenascene/{PanelSearchArena,ItemArenaRank}.prefab`, `Resources/prefabs/homescene/{PopupGiftRank,ItemGiftRank}.prefab`, `Resources/prefabs/common/PopupRankUp.prefab`.
> - Logic gốc C# 2018: `ArenaScene.cs`, `PanelArenaSearch.cs`, `PanelRoomTeam.cs`, `SlotRoomController.cs`, `PopupGiftRank.cs`, `ItemGiftRank.cs`, `PopupRankUp.cs`, `RewardModel.cs`.
> - Database thật: `Assets/BoomBaAssets/Database/rank.txt` (34 bậc, `id: 1..34`).

---

## 0. Kiểm tra tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Toàn bộ sprite gốc đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`:
- Nền & khung chung:
  - `Assets/BoomBaAssets/UI_Original/scene/background.png`
  - `Assets/BoomBaAssets/UI_Original/common/background/bgr_round_7.png`
  - `Assets/BoomBaAssets/UI_Original/common/background/bgr_round_8.png`
  - `Assets/BoomBaAssets/UI_Original/common/background/bgr_content_15.png`
  - `Assets/BoomBaAssets/UI_Original/common/background/bgr_content_21.png`
  - `Assets/BoomBaAssets/UI_Original/common/bgr_ava.png`
  - `Assets/BoomBaAssets/UI_Original/common/other/bgr_lvl_3.png`
  - `Assets/BoomBaAssets/UI_Original/common/button/btn_back.png`
  - `Assets/BoomBaAssets/UI_Original/common/button/btn_close_1.png`
  - `Assets/BoomBaAssets/UI_Original/common/button/btn_type3_1.png`
  - `Assets/BoomBaAssets/UI_Original/common/icon/trophy.png`
  - `Assets/BoomBaAssets/UI_Original/common/icon/icon_medal.png`
  - `Assets/BoomBaAssets/UI_Original/common/icon/gem.png`
  - `Assets/BoomBaAssets/UI_Original/common/icon/gold.png`
  - `Assets/BoomBaAssets/UI_Original/common/icon/energy.png`
  - `Assets/BoomBaAssets/UI_Original/common/titlerankname/Rank_1.png` .. `Rank_7.png`
- Phòng chờ (`RoomTeamScene`):
  - `Assets/BoomBaAssets/UI_Original/roomscene/bgr_xephang.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/title.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/bgr_title.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/boos_room.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/invite.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/ready.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/bgr_chat.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/Items_btn.png`
- Đấu trường (`ArenaScene`):
  - `Assets/BoomBaAssets/UI_Original/arenascene/Board.png`
  - `Assets/BoomBaAssets/UI_Original/arenascene/bgr_demthoigian.png`
  - `Assets/BoomBaAssets/UI_Original/arenascene/icon_nobody.png`
  - `Assets/BoomBaAssets/UI_Original/arenascene/label_1.png` .. `label_5.png`
  - `Assets/BoomBaAssets/UI_Original/arenascene/line.png`
  - `Assets/BoomBaAssets/UI_Original/arenascene/ss.png`
  - `Assets/BoomBaAssets/UI_Original/arenascene/x.png`
- Tìm trận, xếp hạng & nút bấm:
  - `Assets/BoomBaAssets/UI_Original/homescene/Bgr_searching.png`
  - `Assets/BoomBaAssets/UI_Original/homescene/boom_seaching.png`
  - `Assets/BoomBaAssets/UI_Original/loginscene/btn_1.png`
  - `Assets/BoomBaAssets/UI_Original/equipscene/bgr_label.png`
  - `Assets/BoomBaAssets/UI_Original/equipscene/info_symbol.png`
  - `Assets/BoomBaAssets/UI_Original/setting/thang.png`
  - `Assets/BoomBaAssets/UI_Original/setting/thua.png`
  - `Assets/BoomBaAssets/UI_Original/warclan/bgr_item_0.png`
  - `Assets/BoomBaAssets/UI_Original/warclan/bgr_item_1.png`
  - `Assets/BoomBaAssets/UI_Original/lobby_icons/chat.png`
  - `Assets/BoomBaAssets/UI_Original/rank/rank_1.png` .. `rank_34.png`
  - `Assets/BoomBaAssets/UI_Original/rank/rank_1_small.png` .. `rank_34_small.png`

> **Lưu ý Sprite & Spine:** Dùng lại `FullEquipRosterCatalog` / `heroCatalog` hiện có cho `SkeletonGraphic` (`hero/{avatarId}`) theo đúng quy ước `3.4.02` (`pmaVertexColors = false`, `Universal Render Pipeline/2D/Sprite-Unlit-Default`). Các ảnh `label_1`, `label_2`, `label_3` và `boom_seaching` là **multi-sprite sheet** (`_0`, `_1`, ...) nên trong Editor Builder dùng `AssetDatabase.LoadAllAssetsAtPath` lấy sub-sprite `_0` (hoặc tạo `Sprite`).

---

## Phần A — Logic Cốt Lõi (`Assets/_Project/Scripts/Core/`)

### A1. Nâng cấp `RankSystem.cs`
Mở rộng [RankSystem.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/RankSystem.cs):
1. **Parse mảng `bonus` từ `rank.txt`** (34 bậc, `id: 1..34`, `trophy: 0..7000`, `win: 25..2`, `lose: 0..10`):
   - Thêm trường `public int[] bonus;` vào `RankDbEntry`.
   - Quy ước `RewardModel.cs` gốc: `22 = MEDAL` (Huy hiệu), `2 = GEM` (Kim cương). Ví dụ:
     - `Đồng 5` (`id=2`, `trophy=100`): `bonus: [22, 6]` → 6 Huy hiệu.
     - `Kim cương 5` (`id=22`, `trophy=2900`): `bonus: [22, 36, 2, 10]` → 36 Huy hiệu + 10 Gem.
     - `Bá vương` (`id=34`, `trophy=7000`): `bonus: [22, 500, 2, 5000]` → 500 Huy hiệu + 5,000 Gem.
   - Bổ sung hàm:
     - `public static IReadOnlyList<RankDbEntry> GetAllRanks()`
     - `public static RankDbEntry GetRankById(int rankId)`
     - `public static int GetRankTierIndex(int rankId)` (map `1..34` → `1..7` tương ứng `Rank_1..Rank_7`: `1→1`, `2..6→2`, `7..11→3`, `12..16→4`, `17..21→5`, `22..26→6`, `27..34→7`).
     - `public static int GetBonusMedals(RankDbEntry entry)`
     - `public static int GetBonusGems(RankDbEntry entry)`
2. **Lưu trữ thành tích PvP thật (`PlayerPrefs`):**
   - `PvpWins` (`BoomBa_PvpWins`, default `0`)
   - `PvpLosses` (`BoomBa_PvpLosses`, default `0`)
   - `WinStreak` (`BoomBa_WinStreak`, default `0`)
   - `BestWinStreak` (`BoomBa_BestWinStreak`, default `0`)
   - `Medals` (`BoomBa_PlayerMedals`, default `0`) + `AddMedals(int amount)`
   - `PendingRankUpId` (`BoomBa_PendingRankUpId`, default `0`)
   - `WinRatePercent` (tính từ `PvpWins / (PvpWins + PvpLosses) * 100f`, nếu tổng = 0 trả `0f`).
3. **Nhận thưởng mốc Rank một lần duy nhất:**
   - `public static bool IsRankMilestoneClaimed(int rankId)` (`BoomBa_RankClaimed_{rankId}`)
   - `public static bool CanClaimRankMilestone(int rankId)` — chỉ `true` khi `Trophy >= entry.trophy`, `(GetBonusMedals(entry) > 0 || GetBonusGems(entry) > 0)` và `!IsRankMilestoneClaimed(rankId)`.
   - `public static bool TryClaimRankMilestone(int rankId, out int medals, out int gems)` — kiểm tra `CanClaimRankMilestone(rankId)`, đánh dấu đã nhận, cộng `AddMedals(medals)` và `PlayerEconomy.AddGem(gems)`.
4. **Sửa `RecordPvpResult(bool won)`:**
   - **QUAN TRỌNG:** Nếu `GameSessionConfig.IsPracticeMode` là `true`, trả về `0` ngay lập tức (không cộng/trừ Cúp, không tăng Win/Lose/WinStreak).
   - Bỏ clamp sai `Mathf.Max(15, cur.win)` — dùng **đúng** `cur.win` khi thắng và `-Mathf.Max(0, cur.lose)` khi thua theo `rank.txt`.
   - Lưu `prevRankId = GetCurrentRank().id`; sau khi cập nhật `Trophy`, nếu `GetCurrentRank().id > prevRankId`, gán `PendingRankUpId = GetCurrentRank().id`.
   - Cập nhật `PvpWins` / `PvpLosses` / `WinStreak` / `BestWinStreak`.

### A2. Mở rộng `GameSessionConfig.cs`
Thêm vào [GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs):
```csharp
public static bool IsPracticeMode;
public static bool IsArenaMatch;
public static bool ReturnToArenaOnLobbyLoad;
public static string MatchedOpponentName = "";
public static int MatchedOpponentHeroId = 1;
```

### A3. Tạo mới `Assets/_Project/Scripts/Core/ArenaTournamentManager.cs`
Quản lý Giải Đấu Trường cục bộ (persisted bằng `PlayerPrefs`):
- Hằng số giống `ArenaScene.cs` gốc:
  - `STATUS_ARENA_END = -1`
  - `STATUS_ARENA_GROUP = 0` (Vòng bảng tính điểm)
  - `STATUS_ARENA_GROUP_8 = 2` (Tứ kết)
  - `STATUS_ARENA_GROUP_4 = 3` (Bán kết)
  - `STATUS_ARENA_GROUP_2 = 4` (Chung kết)
- Model `ArenaStandingEntry`: `string name`, `int points`, `int heroId`, `int rankId`, `int level`, `bool isPlayer`.
- Model `MatchedOpponentInfo`: `string name`, `int heroId`, `int rankId`, `int level`.
- 15 đối thủ AI cố định (`VuaBom_VN`, `ThầnLửa99`, `SúnNgơPro`, `TíLùnMaster`, `TrẩuTreKing`, `PhệDôVIP`, `BôngXinh`, `HỏaLong`, `BăngTâm`, `LôiĐế`, `BãoCát`, `ĐộcVương`, `KimCương99`, `BomberPro`, `GàConVN`) với `heroId` `1..7` và `rankId` `2..26`.
- `public static int CurrentStatus` (mặc định `STATUS_ARENA_GROUP = 0`)
- `public static int PlayerArenaPoints` (mặc định `0`)
- `public static bool IsPlayerEliminated` (mặc định `false`)
- `public static int RemainingSeconds` (đếm ngược mùa giải 24h demo cục bộ hoặc reset giải mới)
- `public static List<ArenaStandingEntry> GetSortedStandings(out int playerRankIndex)` — trả về đủ **16 người** sắp xếp giảm dần theo `points` (ưu tiên `isPlayer` khi bằng điểm nếu muốn, hoặc deterministic theo tên).
- `public static void SetTournamentStage(int status)` — cho phép chuyển xem/chơi giữa Vòng bảng (`0`) và Vòng loại trực tiếp (`2/3/4`).
- `public static void ResetTournament()` — tạo giải đấu mới (Vòng bảng, `PlayerArenaPoints = 0`, `IsPlayerEliminated = false`).
- `public static void RecordArenaMatchResult(bool won)`:
  - Nếu `CurrentStatus == STATUS_ARENA_GROUP`: thắng `+30` điểm Arena + `2,000` Gold + `10` Huy hiệu; thua `+10` điểm Arena + `500` Gold. Đồng thời mô phỏng điểm ngẫu nhiên `+0..+15` cho một vài đối thủ AI để BXH sống động.
  - Nếu ở vòng loại trực tiếp (`8/4/2`):
    - Thắng: `8 → 4` (`+3,000G, +20 Huy hiệu`), `4 → 2` (`+5,000G, +40 Huy hiệu`), `2 → STATUS_ARENA_END` (Vô địch: `+10,000G, +100 Huy hiệu`).
    - Thua: `IsPlayerEliminated = true`, `CurrentStatus = STATUS_ARENA_END` (`+1,000G`).
- `public static MatchedOpponentInfo RollMatchOpponent(bool isArena)`: chọn đối thủ phù hợp để hiển thị ở `SlotEnemy` / truyền `MatchedOpponentName` & `MatchedOpponentHeroId` sang trận.

### A4. Cập nhật `GameManager.cs` (`FinalizeEndMatch`)
Trong [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs#L311-L312):
- Chỉ gọi `RankSystem.RecordPvpResult(result == MatchState.Win)` khi `(GameSessionConfig.SelectedMode == 0 || GameSessionConfig.SelectedMode == 2 || GameSessionConfig.SelectedMode == 3)` **VÀ** `!GameSessionConfig.IsPracticeMode` **VÀ** `campStage == 0`.
- Nếu `GameSessionConfig.IsArenaMatch` là `true`: gọi `ArenaTournamentManager.RecordArenaMatchResult(result == MatchState.Win)` rồi reset `GameSessionConfig.IsArenaMatch = false`.

---

## Phần B — Giao Diện Chuẩn YAML Gốc (`Assets/_Project/Scripts/UI/` + Editor Builder)

Dựng 4 panel chuẩn tọa độ YAML gốc ngay trong `LobbyScene.unity` (tất cả ở trạng thái ẩn mặc định, mở từ Lobby/nút điều hướng — giữ nguyên `UI_01..UI_14` đang hoạt động tốt):

### B1. `RoomTeamPanelController.cs` (chuẩn `RoomTeamScene.unity`)
- **Nền:** `scene/background.png` full-screen, `Title` bar `roomscene/title.png` (`size=(-104,52)` top) với `ButtonBack` (`common/button/btn_back.png`, `140×50`) và `RoomNumber` (`"Phòng Đấu Xếp Hạng"` hoặc `"Phòng Luyện Tập"`).
- **`PanelLeft_1`** (`roomscene/bgr_xephang.png`):
  - **`Slot1 (1)`** tại `(-348, -36)`, `size=(227, 117)`: Bục `common/bgr_ava.png` + `SkeletonGraphic` Hero thật (`hero/{avatarId}`) + `roomscene/bgr_title.png` (tên người chơi) + `rank_{id}_small.png` + `common/other/bgr_lvl_3.png` (`Lv.{UserLevel}`) + vương miện chủ phòng `roomscene/boos_room.png` + nhãn `roomscene/ready.png` (`"Sẵn sàng"`).
  - **`Slot1 (2)`** tại `(-40, -36)`, `size=(227, 117)`: Ô đồng đội.
    - Khi ở chế độ `1v1` (`SelectedMode == 0`): hiện nút `roomscene/invite.png` (`67×67`) nhãn `"Thêm Đồng Đội (2v2)"`.
    - Bấm vào ô này **toggle sang `2v2 Team` (`SelectedMode = 2`)**, hiện `SkeletonGraphic` đồng đội AI + nhãn `ready.png`; bấm lại về `1v1 Solo`.
- **`PanelRightTeam`** tại `(-201, -12)`, `size=(345, 388)`, nền `common/button/btn_type3_1.png`:
  - `Title` banner `common/titlerankname/Rank_{tier}.png` + `Text` tên rank hiện tại (`RankSystem.CurrentRankName`).
  - `IconRank` (`160×160`) hiển thị `rank/rank_{id}.png` — **bấm vào mở `PopupGiftRank`**.
  - `InfoOther`:
    - `Trophy` (`common/icon/trophy.png` + `equipscene/bgr_label.png`): `RankSystem.Trophy`
    - `Tỉ lệ thắng`: `$"{RankSystem.WinRatePercent:0.#}%"`
    - `Chuỗi thắng`: `$"{RankSystem.WinStreak}"`
    - `Thắng / Thua` (`setting/thang.png` / `setting/thua.png`): số thật từ `RankSystem.PvpWins` / `RankSystem.PvpLosses`.
  - Thanh chọn nhanh **Chế độ (`1v1` / `2v2` / `Zombie`)** + **`< Bản đồ >`** duyệt đủ 10 bản đồ trong `MapSelectPanelController.FeaturedMaps`.
  - 2 nút phụ gọn: **"Giải Đấu Trường"** (mở `ArenaPanel`) và **"Quà Mùa"** (mở `PopupGiftRank`).
  - **`ButtonStart`** tại `(-198, 16)`, `size=(220, 66)`, sprite `loginscene/btn_1.png`, chữ `"BẮT ĐẦU"` → mở `PanelSearchArena` tìm trận (1.8s rồi vào `BattleScene`).
- **`PanelSetting_1`** tại `(254, 9)`, `size=(490, 86.6)`, nền `roomscene/bgr_chat.png`:
  - Nút `lobby_icons/chat.png` (mở toast chat nhanh trong phòng).
  - **`Equip_btn`** (`101×80`, `roomscene/Items_btn.png`): gọi **`UfoAndChooseEquipController.OpenChooseEquip()`** (đã xác nhận tên hàm chuẩn ở dòng 292 `UfoAndChooseEquipController.cs`) để chọn 2 vật phẩm tiêu hao mang vào trận.
- **`NotifyTrain`** tại `(207, 127)`: CHỈ hiện khi `GameSessionConfig.IsPracticeMode == true` (`"* Chế độ Luyện tập không cộng/trừ Cúp xếp hạng"`).

### B2. `ArenaPanelController.cs` (chuẩn `ArenaScene.unity`)
- **Nền & Title:** `scene/background.png` + `roomscene/title.png` (`"ĐẤU TRƯỜNG"` + `btn_back.png`).
- **`SlotMe`** tại `(-348, -36)`, `size=(227, 117)`: Hero Spine của người chơi, rank nhỏ, level.
- **`PanelPoint`** (Vòng bảng — `500×420`, nền `common/background/bgr_round_7.png`):
  - Header `THÀNH TÍCH` (`warclan/bgr_item_1.png`) + nút `equipscene/info_symbol.png` hiện giải thích thể lệ (`"16 đấu thủ vòng bảng tính điểm (+30 thắng / +10 thua), Top 8 vào vòng loại trực tiếp!"`).
  - `ScrollRank` (`bgr_content_21.png`) hiển thị **16 dòng `ItemArenaRank`** (`470×40`, xen kẽ `warclan/bgr_item_0.png` / `bgr_item_1.png`, gồm `STT`, `Tên`, `Điểm`).
  - `YourRank` ghim đáy hiển thị hạng & điểm của chính người chơi.
  - `PanelTime` (`220×88`, `arenascene/bgr_demthoigian.png`): đếm ngược thời gian giải đấu `mm:ss`.
- **`PanelNockOut`** (Vòng loại trực tiếp):
  - `SlotEnemy` tại `(350, -23)`, `size=(227, 117)` hiển thị `arenascene/ss.png` (khi chờ) hoặc `SkeletonGraphic` đối thủ AI.
  - `Board` (`343×103`, `arenascene/Board.png`) + `LabelRound` (`276×76`, `arenascene/label_1..4.png` theo vòng `8/4/2`).
  - `PanelTimeNockOut` (`220×88`, `arenascene/bgr_demthoigian.png`).
- Nút chuyển nhanh **`Vòng Bảng` / `Loại Trực Tiếp` / `Giải Mới`**, và **`ButtonStart`** (`220×66`, `loginscene/btn_1.png`, `"TÌM TRẬN"`) → mở `PanelSearchArena` với `isArena = true` → vào `BattleScene` (`GameSessionConfig.IsArenaMatch = true`).

### B3. `PanelSearchArena` (trong `RoomTeamPanelController` hoặc controller riêng `SearchArenaOverlay`)
- Chuẩn YAML `PanelSearchArena.prefab`:
  - Backdrop tối chặn click xuyên.
  - Hộp giữa `441×179` (`homescene/Bgr_searching.png`).
  - Icon bom tìm trận `87×84` (`homescene/boom_seaching.png`) tại `(-135.8, 0.9)` **xoay tròn liên tục** khi tìm.
  - Chữ `"Đang tìm đối thủ..."` (`pos=(41, 23)`), đồng hồ đếm `00:00` (`pos=(42.7, -19.7)`).
  - Nút hủy `64×66` (`common/button/btn_close_1.png`) tại `(218.8, 75.8)` → dừng coroutine tìm trận an toàn, không rò rỉ.
- Cho phép expose `public void CancelSearch()` và `public bool IsSearching { get; }` để Play Mode test dễ dàng.

### B4. `GiftRankAndRankUpController.cs` (chuẩn `PopupGiftRank.prefab` + `PopupRankUp.prefab`)
- **`PopupGiftRank`** (`700×580`, `bgr_round_7.png`, panel trong `bgr_round_8.png`, ghi chú đáy `bgr_chat.png`, nút đóng `btn_close_1.png`):
  - Danh sách cuộn dọc **34 dòng `ItemGiftRank`** (`630×150`, `bgr_content_15.png`) sắp xếp **giảm dần** từ `id=34 (Bá vương)` → `id=1 (Chưa xếp hạng)`.
  - Mỗi dòng hiển thị:
    - `rank/rank_{id}.png` (`100×100`), tên rank + mốc cúp (`"100 Cúp"`).
    - Phần thưởng thật từ `rank.txt`: Huy hiệu (`common/icon/icon_medal.png` + số lượng) và Gem (`common/icon/gem.png` + số lượng); nếu không có thì hiện `"Không có thưởng."`.
    - Nút **`Nhận Mốc`** (sáng xanh khi `CanClaimRankMilestone(id)`, xám `"Đã nhận"` khi `IsRankMilestoneClaimed(id)`, khóa `"Chưa đạt"` khi thiếu cúp).
- **`PopupRankUp`**:
  - Hiển thị huy hiệu `rank/rank_{id}.png` lớn ở giữa + tiêu đề `"CHÚC MỪNG THĂNG HẠNG!"` + tên rank mới + nút `"ĐỒNG Ý"`.
  - Khi `LobbySceneController.Start()` chạy, nếu `RankSystem.PendingRankUpId > 0`, tự mở `PopupRankUp(PendingRankUpId)` rồi reset `PendingRankUpId = 0`.

### B5. Cập nhật `LobbySceneController.cs` & `RankTopPanelController.cs`
- Trong [LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):
  - Thêm các field tham chiếu: `public RoomTeamPanelController roomTeamPanel;`, `public ArenaPanelController arenaPanel;`, `public GiftRankAndRankUpController giftRankController;`.
  - Nối nút **`Đấu Trường`** (`enterBattleButton`) → `OpenRoomTeamPanel(false)` (Ranked, `IsPracticeMode = false`).
  - Nối nút **`Luyện Tập`** (`mapSelectButton`) → `OpenRoomTeamPanel(true)` (Practice, `IsPracticeMode = true`).
  - Cập nhật `CloseAllSubPanels()` để ẩn cả `roomTeamPanel` và `arenaPanel`.
  - **Sửa dòng hardcode thể lực** trong `RefreshAll()`: đổi `topEnergyText.text = "30/30";` → `topEnergyText.text = $"{PlayerEconomy.Stamina}/{PlayerEconomy.MaxStamina}";`.
  - Kiểm tra `RankSystem.PendingRankUpId` trong `Start()` để hiện `PopupRankUp`.
- Trong [RankTopPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/RankTopPanelController.cs):
  - Đưa người chơi thật vào danh sách rồi **sắp xếp giảm dần theo `RankSystem.Trophy`**, hiển thị đúng hạng `#k` trong `myRankText` (thay vì gắn cứng `#7`).
  - Thêm nút `"Quà Mùa"` mở `PopupGiftRank`.

### B6. Editor Builder `Assets/_Project/Scripts/Editor/ArenaAndRoomTeamBuilder.cs`
- Tạo MenuItem `[MenuItem("BoomBa/Vertical Slices/Build VS01 Arena & RoomTeam PvP")]` (idempotent — xóa đối tượng cũ cùng tên trước khi dựng lại).
- Dựng đầy đủ 4 UI panel (`RoomTeamPanel`, `ArenaPanel`, `PopupGiftRank`, `PopupRankUp`) + `PanelSearchArena` trong `LobbyScene.unity`, load & gán đủ sprite từ `Assets/BoomBaAssets/UI_Original/...`, wire toàn bộ button & controller references vào `LobbySceneController`, lưu scene (`EditorSceneManager.SaveScene`).
- Gắn lại `enterBattleButton` và `mapSelectButton` tới `RoomTeamPanel` (giữ nguyên toàn bộ nút khác của `LobbyScene`).

---

## Phần C — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện đầy đủ 5 kịch bản trong Play Mode (`LobbyScene`), lưu log kết quả vào `_handoff/03_done/VS01_report.md`:
1. **Test 1 — Phòng Chờ Xếp Hạng (`RoomTeamPanel`):** Mở từ nút `Đấu Trường`, xác nhận `NotifyTrain` ẩn, bấm ô `Slot1 (2)` chuyển `1v1 ↔ 2v2` (`SelectedMode` đổi `0 ↔ 2`), bấm `Equip_btn` mở được `PopupChooseEquip`, bấm `IconRank` mở được `PopupGiftRank` có đủ **34 bậc**.
2. **Test 2 — Phòng Luyện Tập (`IsPracticeMode = true`):** Mở từ nút `Luyện Tập`, xác nhận `NotifyTrain` hiện, gọi `RankSystem.RecordPvpResult(true)` và `RecordPvpResult(false)` → `Trophy`, `PvpWins`, `PvpLosses`, `WinStreak` **không đổi 1 điểm nào**.
3. **Test 3 — Thăng Hạng & Quà Mốc Thật:** Đặt `IsPracticeMode = false`, set `Trophy = 80`, gọi `RecordPvpResult(true)` → `Trophy` lên đúng `105` (`80 + 25` từ `rank.txt` id=1), `PendingRankUpId == 2` (`Đồng 5`), `WinStreak == 1`. Mở `PopupGiftRank`, claim mốc `Đồng 5` → `Medals` tăng đúng `+6`, gọi claim lần 2 trả `false`. (Khôi phục `PlayerPrefs` sau test hoặc dùng trạng thái sạch.)
4. **Test 4 — Giải Đấu Trường & Tìm Trận:** Mở `ArenaPanel`, xác nhận `GetSortedStandings` trả đúng **16 người** đã sort giảm dần. Bấm `ButtonStart` mở `PanelSearchArena` (`IsSearching == true`), bấm `CancelSearch()` đóng sạch (`IsSearching == false`). Gọi `ArenaTournamentManager.RecordArenaMatchResult(true)` ở vòng bảng → `PlayerArenaPoints` tăng đúng `+30`.
5. **Test 5 — BXH Động (`RankTopPanelController`):** Đặt `Trophy = 4500`, gọi `RefreshView()` → người chơi đứng `#2` (chỉ sau `VuaBom_VN` 4850), `myRankText` hiển thị `#2`.

Chụp **3 ảnh xác minh** vào `_handoff/03_done/screenshots/` (hoặc thư mục ảnh hiện hành của dự án):
- `VS01_room_team.png` (`RoomTeamPanel` đang mở)
- `VS01_arena_and_search.png` (`ArenaPanel` + `PanelSearchArena` đang tìm trận)
- `VS01_gift_rank.png` (`PopupGiftRank` hiển thị danh sách 34 bậc)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/VS01_report.md`.
