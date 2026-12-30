# Báo Cáo Hoàn Thành — VS02 (Hệ Thống Bang Hội & Bang Chiến)

- **Ngày hoàn thành:** 2026-12-29
- **Trạng thái:** `DONE` (`Unity Console = 0 errors`, 5/5 kịch bản Play Mode `PASS`, đủ 3 ảnh xác minh)
- **Scene chỉnh sửa:** `Assets/_Project/Scenes/LobbyScene.unity`

---

## 1. Phần A — Logic Cốt Lõi (`Assets/_Project/Scripts/Core/`)

1. **[ClanManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/ClanManager.cs)** (tạo mới)
   - Đọc đầy đủ **40 cấp Bang** từ `Assets/BoomBaAssets/Database/clan_config.json` (`Lv.1`: 15 thành viên / 0 EXP, `Lv.2`: 16 / 400 EXP, ..., `Lv.40`: 50 / 14,963 EXP).
   - Lưu trạng thái bền vững qua `PlayerPrefs`: `HasClan`, `ClanId`, `ClanName`, `ClanSlogan`, `ClanFlagId (1..13)`, `ClanLevel (1..40)`, `ClanExp`, `ClanMedals`, `IsLeader`, `LastCheckInDate`, `CheckInCount`, `WarClanPoints_{1..11}`.
   - `TryCreateClan(name, slogan, flagId, out error)`: kiểm tra tên (`>= 2` ký tự), khẩu hiệu, chưa có Bang, trừ đúng **`500 Gem`** qua `PlayerEconomy.TrySpendGem(500)`.
   - 8 Bang AI cố định (`Hỏa Long Bang`, `BoomBáVN`, `Thiên Địa Hội`, `Sún Ngơ Team`, `Tí Lùn Club`, `Bá Vương Hội`, `Ngũ Hành Môn`, `Vô Song Bang`), hỗ trợ `GetSuggestedClans()`, `SearchClans(query, byId)`, `JoinClan()`, `LeaveClan()`, `UpdateClanSettings()`.
   - Điểm danh hàng ngày `TryCheckIn` (1 lần/ngày theo `yyyy-MM-dd`): `+100 Clan EXP` (tự động lên cấp Bang theo `clan_config.json`), `+2,000 Gold`, `+10 Clan Medals`.
   - Bang Chiến 11 lãnh thổ (`RecordWarClanBattle`, `GetGateStandings`, `GetTopClans` sắp xếp giảm dần theo `level` → `score`).

2. **[GameSessionConfig.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameSessionConfig.cs)** & **[GameManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/GameManager.cs)**
   - Bổ sung `SelectedWarClanGateId` và `IsWarClanSuperMode`.
   - Trong `GameManager.FinalizeEndMatch()`: khi `SelectedWarClanGateId > 0`, tự động gọi `ClanManager.RecordWarClanBattle(gateId, won)` và reset cờ.

---

## 2. Phần B — Giao Diện Chuẩn YAML Gốc & Editor Builder

1. **[ClanPanelController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/ClanPanelController.cs)**:
   - Tự động chuyển `PopupClanCreate` (4 tab: `Gợi ý / Thành lập / Tìm kiếm / Xếp hạng`) khi chưa có Bang ↔ `HomeClan` (`MenuPanel` + `MemberPanel` + 4 nút chức năng + `Button_Camp` mở Bang Chiến + `LeaveClan`) khi đã có Bang.
   - Đầy đủ sub-popup `PopupGuildFlag` (13 cờ `clan_flag_1..13`), `PopupRankTopClan`, `PopupClanSetting`.
2. **[WarClanMapController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/WarClanMapController.cs)**:
   - Bản đồ 11 lãnh thổ (`gate_1..11` / `gate_1_normal..11_normal`), chuyển 2 chế độ `THƯỜNG` (`bgr_map_clan_normal`) ↔ `CAO CẤP` (`bgr_map_clan`), nút `Rank_btn` & `Statistical_btn`.
   - `PopupInfoGateWarClan` hiển thị BXH chiếm giữ lãnh thổ (`PanelRank` + `YourClan`), thông tin phần thưởng (`PanelDetail`), và nút `VÀO LÃNH THỔ` vào `BattleScene`.
3. **[LobbySceneController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/UI/LobbySceneController.cs)** & **[ClanAndWarClanBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Editor/ClanAndWarClanBuilder.cs)**:
   - MenuItem `BoomBa/Vertical Slices/Build VS02 Clan & WarClan` (idempotent), gắn nút `Bang Hội` (`lobby_icons/clan.png`) và lưu `LobbyScene.unity`.

---

## 3. Kết Quả Kiểm Thử Play Mode (5/5 PASS)

| Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|
| **Test 1 — Lập Bang Thật** | **PASS** | Chưa có Bang → hiện `PopupClanCreate`; tên rỗng bị chặn (`emptyFail=True`), thiếu Gem bị chặn (`poorFail=True`); đủ Gem lập `TestBang` trừ đúng **`500 Gem`**, Lv.1 `maxMember=15` (`clan_config.json`), chuyển sang `HomeClan`. |
| **Test 2 — Điểm Danh & Lên Cấp** | **PASS** | `TryCheckIn` lần 1 trả `True` (`+100 EXP, +2,000 Gold, +10 Clan Medals`), lần 2 cùng ngày bị chặn (`c2Blocked=True`). Cộng thêm `300 EXP` (tổng 400) → Bang tự lên **Lv.2** (`maxMember=16`). |
| **Test 3 — Đổi Cờ, Tìm Kiếm, Rời & Gia Nhập** | **PASS** | Đổi cờ `flagId=5`, tìm `"Hỏa Long"` ra đúng `Hỏa Long Bang`, `LeaveClan()` quay về `PopupClanCreate`, `JoinClan(1001)` vào vai trò Thành viên (`IsLeader=False`). |
| **Test 4 — Bản Đồ Bang Chiến** | **PASS** | Mở `WarClanMapPanel` từ `Button_Camp`, chuyển `Thường ↔ Cao Cấp`, mở `PopupInfoGateWarClan` cổng #1, `RecordWarClanBattle(1, true)` tăng đúng `+50` điểm và cập nhật `YourClan`. |
| **Test 5 — BXH Bang** | **PASS** | `GetTopClans` trả đủ 8 Bang sắp xếp giảm dần theo `level` → `score` (`#1: Hỏa Long Bang Lv.12`). |

- **Unity Console:** `0 errors`.

---

## 4. Ảnh Xác Minh

- [VS02_clan_create.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VS02_clan_create.png)
- [VS02_clan_home.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VS02_clan_home.png)
- [VS02_war_clan_map.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/VS02_war_clan_map.png)
