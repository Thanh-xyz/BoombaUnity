# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-30] — Playtest Fix Packs 1–4 Verified (`14/14 Tests PASS`, `0 Errors/Warnings`)
- **Gói 1 (Phòng Chờ, Sảnh & Thám Hiểm):** Sửa tráo nhãn Phòng Xếp hạng ↔ Luyện tập (`LobbySceneController:207,213`); thêm Spine Pet & Bom đi cùng nhân vật trong 2 phòng (`RoomTeamPanelController`); xóa trùng tên `"Sa Mạc"` trong dropdown 7 đảo (`UI13ExplorationRoomBossBuilder` & `LobbyScene.unity`); ẩn `"CHIẾN DỊCH PvE x/30"` khi không mở popup ải (`CampaignPanelController`).
- **Gói 2 (Cửa Hàng & Trang Bị 7 Tab):** Sửa dứt điểm `ScrollRect` nhảy giật lên đầu khi chọn item (`EquipPanelController`); **mở khóa toàn bộ 7 Hero, 11 Pet, 69 Bom, 114 Trang phục, 18 Danh hiệu (`UnlockAllForTesting = true`)** để test tự do; thêm viền khung nâu ấm cho mọi thẻ Trang bị & Cửa hàng + wire lại `shopItemBgSprite` & 5 `rankBorderSprites` trong `LobbyScene.unity` (hết trắng xóa); sửa Tab Thời trang tra icon `id`/`imageId`.
- **Gói 3 (Vật lý Trận Đấu):** Grid-snap dừng đúng tâm 1 ô khi thả phím (`PlayerController`); tắt sát thương linger `BlastEffect` tại ô bụi cây/gỗ vừa vỡ (`BombManager`/`BlastEffect`); gai `Caltrops` làm nổ bom ngay khi đặt hoặc trượt vào (`BombManager`/`Bomb`); cắt đủ 5 frame `Move_0..Move_4` của `move1.png` + `ConveyorTileAnimator` (`MapThemeAtlasSlicer`/`GridManager`).
- **Gói 4 (Skill Pet chuẩn `pet.txt`):** Sửa **Pet 1 Chim Cánh Cụt (Tinh mắt)** vừa bật Radar cho cả đội vừa tăng `MaxRangeCap` 30s cho chủ nhân; sửa **Pet 2 Rùa Ú Nu (Check Hàng)** bật `RevealStealth` cho cả đội (`UnitStats`/`PetSkillController`).
- **Verified:** Unity Test Runner **14/14 PASS (1.03s)**, **0 Compiler Errors, 0 Compiler Warnings**.

## [2026-12-30] — Loop 9 Verified (**Offline Gold Master — 14/14 Tests PASS, 0 Errors/Warnings, 0 P0/P1**)
- **Fixed `BUG-020` (`ArenaPanelController.cs`, `ArenaTournamentManager.cs`):** Tách tab hiển thị Knockout khỏi trạng thái giải đấu (`TournamentStage`), chặn tua lùi stage, thêm bitmask chống nhận lặp thưởng Knockout theo mùa; thêm Unit Test #14 `ArenaTournament_PreventsDuplicateKnockoutRewardFarm`.
- **Verified (`T-902` & `T-903`):** Review 7 file Loop 8 không có null-ref; `OFFLINE_CORE_QA: CLEAN (0 P0/P1)` trên `SocialManager`, `RankSystem`, `GadgetManager`, `CosmeticBonusManager`; Unity Test Runner **14/14 PASS (0.80s)**, **0 Compiler Errors & 0 Compiler Warnings**.

## [2026-12-30] — Loop 8 Verified (`6537b32`)
- Fixed `BUG-015..019` (`Bomb` throw/radar, `BotController` escape BFS, `FireTrailPatch` cleanup/dedupe, `PetFollower` reset/jump cancel, Audio SFX callers); **13/13 EditMode tests PASS**.

## [2026-12-30] — Loop 1–6 (`7d14a4a`, `c2290fc`, `9e5db98`, `708810b`, `d375fda`)
- Đóng `BUG-003..014`, **13/13 EditMode tests PASS**, 294/294 DB SHA-256 synced, Build Linux64 `Succeeded`.
