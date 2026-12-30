# VS02 — Hệ Thống Bang Hội & Bang Chiến (Vertical Slice: UI YAML + Logic + Test)

> **Loại gói:** Vertical Slice #2 (**UI YAML gốc + Logic C# chuẩn gốc + Kiểm thử Play Mode chung 1 gói**).  
> **Mục tiêu:** Xây dựng trọn vẹn **Hệ Thống Bang Hội (`ClanScene` + `PopupClanCreate` + `PopupGuildFlag` + `PopupRankTopClan`)** và **Bản Đồ Bang Chiến (`MapWarClanScene` + `PopupInfoGateWarClan`)** dựa 100% trên asset, tọa độ YAML, `clan_config.json` và logic gốc APK 2018 — **không dữ liệu giả, không lập Bang miễn phí**.  
> **Ngôn ngữ báo cáo:** Tiếng Việt, ghi vào `_handoff/03_done/VS02_report.md`.  
> **Nguồn chuẩn:**
> - YAML gốc: `MetaBomb_Exported/ExportedProject/Assets/Scene/{ClanScene,MapWarClanScene}.unity`, `Resources/prefabs/clanscene/{PopupClanCreate,PopupGuildFlag,PopupRankTopClan,ItemClan,ItemMemberClan}.prefab`, `Resources/prefabs/warclanscene/PopupInfoGateWarClan.prefab`.
> - Logic gốc C# 2018: `ClanSceneController.cs`, `PopupClanCreateController.cs`, `MapWarClanSceneController.cs`.
> - Database thật: `Assets/BoomBaAssets/Database/clan_config.json` (40 cấp Bang, `level: 1..40`, `member: 15..50`, `exp: 0..14963`).

---

## 0. Kiểm tra tài nguyên (KHÔNG CẦN COPY THÊM PNG)

Toàn bộ sprite gốc đã có sẵn trong `Assets/BoomBaAssets/UI_Original/`:
- Nút Sảnh: `Assets/BoomBaAssets/UI_Original/lobby_icons/clan.png`
- Thư mục `Assets/BoomBaAssets/UI_Original/clanscene/`:
  - `title.png`, `icon_member.png`, `diem_danh.png`, `diem_danh_hide.png`, `chat.png`, `rank.png`, `setting.png`, `camp.png`, `find_btn.png`, `refresh_btn.png`, `clan_rank1.png`, `clan_rank2.png`, `clan_rank3.png`, `kick_btn.png`, `give_gift.png`, `tick_box.png`, `bgr_item_reward-clan.png`
- 13 cờ Bang: `Assets/BoomBaAssets/UI_Original/clanscene/icon/clan_flag_1.png` .. `clan_flag_13.png`
- Thư mục `Assets/BoomBaAssets/UI_Original/warclan/`:
  - `bgr_map_clan.png`, `bgr_map_clan_normal.png`, `tab_normal.png`, `tab_super.png`, `bgr_title.png`, `bgr_item_0.png`, `bgr_item_1.png`, `Rank_btn.png`, `Statistical_btn.png`, `Help_btn.png`
  - 22 ảnh cổng lãnh thổ: `gate_1.png` .. `gate_11.png` và `gate_1_normal.png` .. `gate_11_normal.png`
- Khung & icon chung:
  - `Assets/BoomBaAssets/UI_Original/scene/background.png`
  - `Assets/BoomBaAssets/UI_Original/roomscene/title.png`
  - `Assets/BoomBaAssets/UI_Original/common/button/`: `btn_back.png`, `btn_close_1.png`, `btn_type1_1.png`, `btn_type1_3.png`, `btn_type1_4.png`
  - `Assets/BoomBaAssets/UI_Original/common/background/`: `bgr_round_1.png`, `bgr_round_7.png`, `bgr_content_1.png`, `bgr_content_10.png`, `bgr_content_12.png`, `bgr_content_15.png`, `bgr_content_17.png`, `bgr_content_21.png`
  - `Assets/BoomBaAssets/UI_Original/common/tab/`: `tab_3_on.png`, `tab_3_2_on.png`, `tab_6_on.png`, `tab_6_off.png`
  - `Assets/BoomBaAssets/UI_Original/common/progress/`: `progress_bar4.png`, `progress_bar5.png`
  - `Assets/BoomBaAssets/UI_Original/common/other/bgr_lvl_3.png`
  - `Assets/BoomBaAssets/UI_Original/common/notification.png`
  - `Assets/BoomBaAssets/UI_Original/common/icon/gem.png`
  - `Assets/BoomBaAssets/UI_Original/equipscene/bgr_item_lable.png`

---

## Phần A — Logic Cốt Lõi (`Assets/_Project/Scripts/Core/`)

### A1. Tạo mới `Assets/_Project/Scripts/Core/ClanManager.cs`
1. **Load `Assets/BoomBaAssets/Database/clan_config.json`:**
   - Struct/Class `ClanConfigEntry { public int level; public int member; public int exp; }`.
   - 40 cấp thật từ file: Lv.1 (`member=15, exp=0`), Lv.2 (`member=16, exp=400`), ..., Lv.36–40 (`member=50`, Lv.40 `exp=14963`).
   - Expose `GetMaxMembersForLevel(int level)`, `GetExpRequiredForNextLevel(int level)`.
2. **Lưu trữ trạng thái Bang của người chơi (`PlayerPrefs`):**
   - `HasClan` (`BoomBa_Clan_Has`), `ClanId` (`BoomBa_Clan_Id`), `ClanName` (`BoomBa_Clan_Name`), `ClanSlogan` (`BoomBa_Clan_Slogan`), `ClanFlagId` (`1..13`), `ClanLevel` (`1..40`), `ClanExp`, `ClanMedals`, `IsLeader`, `LastCheckInDate` (`yyyy-MM-dd`), `CheckInCount`, `WarClanPoints_{gateId}` (`gateId: 1..11`).
3. **Thành lập Bang (`CostGemCreateClan = 500` — chuẩn `BombConstant.COST_GEM_CREATE_CLAN`):**
   - `public static bool TryCreateClan(string name, string slogan, int flagId, out string error)`
   - Kiểm tra tên không rỗng (`>= 2` ký tự), khẩu hiệu không rỗng, chưa có Bang, và **trừ đúng `500 Gem` bằng `PlayerEconomy.TrySpendGem(500)`** (thiếu Gem trả `false` kèm thông báo lỗi tiếng Việt rõ ràng).
   - Tạo Bang Lv.1, `ClanExp = 0`, `IsLeader = true`, cờ `Mathf.Clamp(flagId, 1, 13)`, sinh 4 thành viên AI khởi đầu.
4. **Gợi ý, Tìm kiếm, Gia nhập, Rời Bang & Cài đặt:**
   - 8 Bang AI mẫu cố định: `Hỏa Long Bang`, `BoomBáVN`, `Thiên Địa Hội`, `Sún Ngơ Team`, `Tí Lùn Club`, `Bá Vương Hội`, `Ngũ Hành Môn`, `Vô Song Bang` (đủ `id`, `name`, `slogan`, `level`, `memberCount`, `maxMembers`, `flagId`, `score`).
   - `public static List<ClanSummaryEntry> GetSuggestedClans()`
   - `public static List<ClanSummaryEntry> SearchClans(string query, bool byId)` — lọc thật theo tên (không phân biệt hoa thường) hoặc theo ID.
   - `public static bool JoinClan(int clanId)` — gia nhập Bang AI miễn phí ở vai trò Thành viên (`IsLeader = false`).
   - `public static void LeaveClan()` — xóa sạch `HasClan = false`, reset `IsLeader = false`, giữ nguyên `ClanMedals` cá nhân (hoặc lưu lịch sử).
   - `public static void UpdateClanSettings(string slogan, int flagId)` — cập nhật khẩu hiệu & cờ Bang.
5. **Điểm danh hàng ngày:**
   - `public static bool CanCheckInToday()` — kiểm tra `LastCheckInDate != DateTime.Now.ToString("yyyy-MM-dd")`.
   - `public static bool TryCheckIn(out int expGain, out int goldGain, out int clanMedalGain)` — mỗi ngày chỉ **1 lần duy nhất**: cộng `+100 Clan EXP` (tự động lên cấp Bang theo ngưỡng `clan_config.json`!), `+2,000 Gold`, `+10 Clan Medals`, tăng `CheckInCount`. Gọi lần 2 cùng ngày trả `false`.
6. **Bang Chiến (`WarClan` — 11 lãnh thổ `gate_1..gate_11`):**
   - `public static int GetGatePoints(int gateId)` / `public static int GetTotalWarClanPoints()`.
   - `public static List<ClanWarGateRankEntry> GetGateStandings(int gateId, out int myClanRank)` — trả về BXH các Bang cạnh tranh tại cổng `gateId` (có Bang người chơi nếu `HasClan`).
   - `public static void RecordWarClanBattle(int gateId, bool won)` — thắng cộng `+50` điểm lãnh thổ + `+150 Clan EXP` + `+3,000 Gold` + `+20 Clan Medals`; thua cộng `+15` điểm lãnh thổ + `+50 Clan EXP` + `+800 Gold`.
7. **BXH Bang (`GetTopClans(out int myClanRank)`):**
   - Đưa Bang người chơi (nếu `HasClan`) vào cùng 8 Bang AI và **sắp xếp giảm dần theo `level`, rồi đến `score`/`exp`**.

### A2. Cập nhật `GameSessionConfig.cs` & `GameManager.cs`
- Thêm vào [GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs):
  ```csharp
  public static int SelectedWarClanGateId; // 0 = không phải Bang Chiến, 1..11 = lãnh thổ Bang Chiến
  public static bool IsWarClanSuperMode;
  ```
- Trong [GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs) (`FinalizeEndMatch`):
  - Nếu `GameSessionConfig.SelectedWarClanGateId > 0`: gọi `ClanManager.RecordWarClanBattle(GameSessionConfig.SelectedWarClanGateId, result == MatchState.Win)` rồi reset `GameSessionConfig.SelectedWarClanGateId = 0`.

---

## Phần B — Giao Diện Chuẩn YAML Gốc (`Assets/_Project/Scripts/UI/` + Editor Builder)

### B1. `ClanPanelController.cs` (gồm cả `PopupClanCreate` & `HomeClan` + `PopupGuildFlag` + `PopupRankTopClan`)
- **Khi `!ClanManager.HasClan` → hiện `PopupClanCreate`** (chuẩn `895×592`, `bgr_round_1.png`, `bgr_content_1.png`, nút đóng `btn_close_1.png`, 4 tab `tab_3_on.png`/`tab_3_2_on.png`):
  - **Tab 0 (`Gợi ý`):** nút `refresh_btn.png` + danh sách 8 Bang (`ItemClan`) gồm cờ, tên, cấp, sĩ số, nút **`Gia nhập`**.
  - **Tab 1 (`Thành lập`):** `InputFieldName` (`bgr_content_12.png`), ô chọn cờ (`clan_flag_{id}.png` + nút `Chọn` mở `PopupGuildFlag` đủ 13 cờ `clan_flag_1..13`), `InputDesc` khẩu hiệu, nút **`Thành lập`** (`btn_type1_1.png`, giá thật **`500`** `gem.png`).
  - **Tab 2 (`Tìm kiếm`):** `InputFieldSearch`, toggle `Tìm theo Tên / ID`, nút `find_btn.png`, danh sách kết quả.
  - **Tab 3 (`Xếp hạng`):** BXH Bang (`clan_rank1..3.png` cho Top 3).
- **Khi `ClanManager.HasClan` → hiện `HomeClan`** (chuẩn `ClanScene.unity`):
  - **`MenuPanel`** (`471.8` rộng, `bgr_round_7.png` + `bgr_content_1.png`):
    - `IconClan` (`100×100`), `NameClan`, `IdClan`, `Member` (`icon_member.png` + `{count}/{maxMember}` từ `clan_config.json`).
    - Thanh EXP Bang (`progress_bar4/5.png` + `bgr_lvl_3.png` cấp hiện tại).
    - Khẩu hiệu (`bgr_content_15.png`).
    - 4 nút chức năng: **`Điểm danh`** (`diem_danh.png` / `diem_danh_hide.png` + chấm đỏ `notification.png`), **`Chat`** (`chat.png`, toast chat Bang nhanh), **`BXH`** (`rank.png` mở `PopupRankTopClan`), **`Cài đặt`** (`setting.png` đổi cờ & khẩu hiệu).
    - Nút lớn **`Button_Camp`** (`422×129`, `camp.png`) mở **`WarClanMapPanel`**.
    - Nút **`LeaveClan`** (`115×50`, `btn_type1_3.png`) rời Bang (có xác nhận hoặc rời ngay sạch sẽ).
  - **`MemberPanel`** (`636` rộng, `bgr_round_1.png`): danh sách thành viên (`ItemMemberClan`) gồm tên, chức vụ (`Bang chủ` / `Thành viên`), cấp độ, số lần điểm danh.

### B2. `WarClanMapController.cs` (chuẩn `MapWarClanScene.unity` + `PopupInfoGateWarClan.prefab`)
- Nền bản đồ 11 lãnh thổ: `warclan/bgr_map_clan_normal.png` (Thường) và `warclan/bgr_map_clan.png` (Siêu Khó).
- 11 nút lãnh thổ bố trí rõ trên bản đồ dùng `gate_1_normal..11_normal` / `gate_1..11`.
- 2 nút tab trên cùng: `Button_Normal` (`tab_normal.png` — ảnh gốc chưa có chữ, Builder phủ thêm `Text` `"THƯỜNG"`) và `Button_Super` (`tab_super.png` — đã có sẵn chữ `"CAO CẤP"` trên ảnh).
- Top Bar (`btn_back.png`, thời gian chiến) + nút `Rank_btn.png` (mở BXH Bang) & `Statistical_btn.png` (toast tổng điểm Bang).
- Bấm cổng bất kỳ (`1..11`) mở **`PopupInfoGateWarClan`** (`1015×573`, `bgr_round_7.png`, `warclan/bgr_title.png`):
  - Trái (`PanelRank`): danh sách Bang chiếm giữ cổng (`bgr_item_0/1.png`) + `YourClan` (hạng & điểm Bang mình tại cổng này).
  - Phải (`PanelDetail`): mô tả lợi ích lãnh thổ, phần thưởng chiếm giữ (`ScrollReward` & `ScrollRewardVIP` dùng `equipscene/bgr_item_lable.png`), nút **`Vào Lãnh Thổ`** (`205×65`, `btn_type1_4.png`) → set `SelectedWarClanGateId = gateId`, `IsWarClanSuperMode`, `UseSessionInBattle = true` và load `BattleScene`.

### B3. Cập nhật `LobbySceneController.cs` & Editor Builder `ClanAndWarClanBuilder.cs`
- Thêm vào [LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs):
  - `public Button clanButton;`
  - `public ClanPanelController clanPanel;`
  - `public WarClanMapController warClanMapPanel;`
  - `public void OpenClanPanel()` và `public void OpenWarClanMap()`
  - Cập nhật `CloseAllSubPanels()` để ẩn cả `clanPanel` và `warClanMapPanel`.
- Tạo `Assets/_Project/Scripts/Editor/ClanAndWarClanBuilder.cs` với MenuItem **`[MenuItem("BoomBa/Vertical Slices/Build VS02 Clan & WarClan")]`** (idempotent): dựng `ClanPanel`, `WarClanMapPanel`, `PopupGuildFlag`, `PopupRankTopClan`, `PopupInfoGateWarClan` và nút `Bang Hội` (`lobby_icons/clan.png`) trong `LobbyScene.unity`, rồi lưu scene.

---

## Phần C — Kiểm Thử Tự Động Play Mode & Ảnh Xác Minh

Thực hiện 5 kịch bản trong Play Mode (`LobbyScene`), ghi kết quả vào `_handoff/03_done/VS02_report.md`:
1. **Test 1 — Lập Bang Thật:** Đảm bảo `HasClan = false` → mở `ClanPanel` hiện `PopupClanCreate`. Thử lập Bang tên rỗng (phải trả `false`), thử lập khi thiếu Gem (phải trả `false`). Đủ Gem → `TryCreateClan("TestBang", "Vô địch!", 3, out _)` trừ đúng `500 Gem`, tạo Bang Lv.1 (`maxMember == 15` từ `clan_config.json`), UI chuyển sang `HomeClan`.
2. **Test 2 — Điểm Danh & Lên Cấp Bang:** Gọi `TryCheckIn` → trả `true`, `+100 Clan EXP`, `+2,000 Gold`, `+10 Clan Medals`. Gọi lần 2 cùng ngày → trả `false`. Cộng thêm `300 EXP` (tổng `400`) → Bang tự lên **Lv.2** (`maxMember == 16`).
3. **Test 3 — Đổi Cờ, Tìm Kiếm, Rời & Gia Nhập Bang:** Đổi cờ (`flagId = 5`), tìm kiếm `"Hỏa Long"` ra đúng Bang `Hỏa Long Bang`, gọi `LeaveClan()` → `HasClan == false`, mở lại `ClanPanel` quay về `PopupClanCreate`, bấm `Gia nhập` một Bang AI → `HasClan == true`, `IsLeader == false`.
4. **Test 4 — Bản Đồ Bang Chiến (`WarClanMapPanel`):** Mở từ `Button_Camp`, chuyển `Thường ↔ Siêu Khó`, bấm cổng #1 mở `PopupInfoGateWarClan`, gọi `ClanManager.RecordWarClanBattle(1, true)` → điểm lãnh thổ cổng #1 tăng đúng `+50`, `YourClan` cập nhật.
5. **Test 5 — BXH Bang (`PopupRankTopClan`):** Xác nhận danh sách sắp xếp giảm dần theo `level` rồi đến `score`/`exp`.

Chụp **3 ảnh xác minh**:
- `VS02_clan_create.png` (`PopupClanCreate` tab Thành lập)
- `VS02_clan_home.png` (`HomeClan` + danh sách thành viên)
- `VS02_war_clan_map.png` (`MapWarClan` 11 lãnh thổ + `PopupInfoGateWarClan`)

Điều kiện `DONE`: **`Unity Console = 0 errors`**, 5/5 test PASS, 3 ảnh đã chụp, viết báo cáo `_handoff/03_done/VS02_report.md`.
