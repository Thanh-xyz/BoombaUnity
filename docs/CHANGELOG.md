# Changelog — Boom Bá Online (Unity 6 Offline Remake)

## [2026-12-31] — Micro-Batch 18 Verified (`PACK_68`, `PACK_72`, `PACK_73`, `PACK_74`, `PACK_77`, `PACK_78`, `PACK_82` — **69/69 EditMode Tests PASS**, **83/83 PACKs Covered**, `0 Errors/Warnings`)
- **`PACK_68` (`M3-04` — `UfoManager.cs`):** Thêm `ResolveRoomPreviewUfoId()` trả về `0` khi không mặc UFO hoặc ID UFO sở hữu ngay khi đổi trang bị (không làm nhân vật cưỡi Pet trong phòng).
- **`PACK_72 + PACK_74` (`M5-02/03/05` — `AudioManager.cs`):** Chuẩn hóa tên animation `Idle` cho bẫy `1/2` (`ResolveTrapIdleAnim`) và ánh xạ âm kỹ năng Hero `1→cuuthuong`, `2→lens` (`ResolveHeroSkillSfxName`).
- **`PACK_73` (`M5-04` — `UnitStats.cs`):** Theo dõi vòng nhận diện `IsFocusRingActive` (`SetFocusRingActive`) và tự dọn sạch trong `OnDisable()`.
- **`PACK_77` (`M5-08/14` — `PetFoodPanelController.cs`):** Tự động gọi `CancelFeed()` trong `OnDisable()` để đóng popup luôn bảo toàn 100% trái cây.
- **`PACK_78` (`M5-09` — `UpgradePanelController.cs`):** Chống phát trùng hiệu ứng lò (`TryBeginForgeEffect` / `StopForgeEffect` / `OnDisable`).
- **`PACK_82` (`M5-13` — `WarClanMapController.cs`):** Chuyển nền trang trí Super ↔ Thường (`SetSuperDecorTheme`) và giữ toàn bộ 11 cổng nhận bấm bình thường.
- **Verified:** Bổ sung Test #37 (`MicroBatch18_RoomUfo_TrapHeroSfx_FocusRing_ForgeVfx_And_WarClanDecor`) → **69/69 EditMode Tests PASS (`1.43s`)**, **0 Compiler Errors / 0 Warnings**, **83/83 PACKs đã hoàn tất**.

## [2026-12-31] — Micro-Batch 17 Verified (`1dc153e`)
- **`PACK_17` (`M1-05` — `PetSkillController.cs`):** Chuẩn hóa thông số vòng giảm tốc Trâu Chọi (`BuffaloSlowDuration = 2.0f`, `BuffaloSlowRadius = 3` không chạm ô 4, `GetBuffaloSlowFactor(star)` phân bậc sao).
- **`PACK_18` (`M1-06` — `MonsterSpawner.cs`):** Thêm `ResolveStageSpawnCount(stage)` đếm đúng theo `data_monster.Length` (không tự sinh 6 quái).
- **`PACK_19` (`M1-07` — `GridManager.cs`):** Sửa `BlocksExplosion(CellType)` chỉ chặn `HardWall`, cho tia nổ xuyên qua ô `Water` chuẩn game gốc.
- **`PACK_57 + PACK_76` (`M3-14`, `M5-07` — `MonsterSpawner.cs`):** Tách đội hình Chiến Bang Thường vs Super (`GetWarClanGateFormation`) và cô lập pha đặc biệt cho đúng quái ID `13` (Cua `IsCrabSpecialMonster`) và `21` (`IsShieldGuardMonster`).
- **`PACK_63` (`M1-11` — `GridManager.cs`):** Hằng nhịp khối rơi SuddenDeath `0.3f` (`FallingBlockDropDuration`) và `ShouldEnableSuddenDeath(...)` chặn kích hoạt trong mode Zombie.
- **Verified:** Bổ sung Test #36 (`MicroBatch17_BuffaloSlow_StageSpawn_WaterBlast_WarClanWave_And_SuddenDeath`) → **68/68 EditMode Tests PASS (`1.38s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 16 Verified (`6cf2a3d`)
- **`PACK_21` (`M4-03` — `EquipPanelController.cs`):** Bổ sung `SetBombOwned(...)` và cặp kiểm tra quyền sở hữu chặt `IsHeroOwnedStrict(...)` / `IsBombOwnedStrict(...)` (giữ mặc định Hero `1, 3` và Bom `1`, không làm mất món đã sở hữu).
- **`PACK_28` (`M4-15` — `VipBenefitPanelController.cs`):** Mở rộng bộ giải mã gói quà VIP hỗ trợ đầy đủ cả `type 5` (Pet), `type 6` (UFO), `type 11` (Mảnh trang phục), `type 13` (EXP Tướng) bên cạnh `1/2/3/4/7/8/9/10/17`, chống nhận lặp.
- **`PACK_33` (`M4-08` — `PlayerEconomy.cs`):** Thêm `GetHeroExp(heroId)` và `AddHeroExp(heroId, amount)` cộng EXP riêng từng Tướng, giữ EXP dư khi lên cấp và dừng sạch tại `MaxHeroLevel = 70`.
- **`PACK_34` (`M4-09` — `CosmeticBonusManager.cs`):** Thêm `GetCosmeticUpgradeFragmentCost(rank, level)` (phân bậc rank + mốc đột phá `19→20`) và `TryUpgradeCosmeticWithFragments(...)` chặn nâng khi thiếu dù chỉ 1 mảnh.
- **Verified:** Bổ sung Test #35 (`MicroBatch16_Ownership_VipAllTypes_HeroExp_And_CosmeticFragments`) → **67/67 EditMode Tests PASS (`1.37s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 15 Verified (`e5eefea`)
- **`PACK_75` (`M5-06` — `PetSkillController.cs`):** Chuẩn hóa bảng tên âm kỹ năng Pet chuẩn APK (`ResolvePetSkillSfxName(petId)` cho ID `3..11`, trả rỗng khi `petId == 0`).
- **`PACK_79` (`M5-10` — `LuckyBoxPanelController.cs`):** Thêm hằng nhịp mở thẻ `CardRevealStaggerSeconds = 0.5f` và `ComputeTotalRevealDuration(cardCount)` khớp chuẩn APK.
- **`PACK_80` (`M5-11` — `SlotMachinePanelController.cs`, `LobbySceneController.cs`):** Thêm `LobbySceneController.StopSfx()` và `SlotMachinePanelController.OnDisable()` dừng sạch coroutine & âm quay máy khi đóng bảng.
- **`PACK_81` (`M5-12` — `LobbySceneController.cs`):** Bổ sung `EvaluateAnyLobbyNotificationBadge(...)` đồng bộ chấm đỏ Thư / Nhiệm vụ / Sự kiện theo số dư quà thực tế.
- **Verified:** Bổ sung Test #34 (`MicroBatch15_PetSkillSfx_LuckyBoxPacing_SlotStop_And_LobbyBadges`) → **66/66 EditMode Tests PASS (`1.39s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 14 Verified (`9b63a29`)
- **`PACK_49` (`M2-03` — `LoginSceneController.cs`):** Lưu tiến trình hướng dẫn tân thủ (`IsTutorialCompleted`, `TutorialStep`, `AdvanceTutorialStep()`, `CompleteTutorial()`) bền vững qua tải lại.
- **`PACK_51` (`M3-07` — `ShopAndSellPanelController.cs`):** Hỗ trợ Thẻ chuyển cấp Nhân vật (`id 19`), Thẻ chuyển cấp Bom (`id 20`) và mở Trứng/Hộp quà (`id 7, 25, 26, 27, 37`) có xác thực mục tiêu tồn tại trong DB gốc; hủy hoặc chọn sai bảo toàn 100% kho vật phẩm.
- **`PACK_64 + PACK_65` (`M2-01/02` — `LoginSceneController.cs`):** Thêm `ValidateCharacterCreation(...)` chặn xác nhận khi chưa chọn nhân vật khởi đầu (`1` hoặc `3`) hoặc tên rỗng.
- **Verified:** Bổ sung Test #33 (`MicroBatch14_Tutorial_GiftBoxes_LevelTransfer_And_LoginValidation`) → **65/65 EditMode Tests PASS (`1.38s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 13 Verified (`17b4636`)
- **`PACK_45..48` (`M2-04` — `LevelModeManager.cs`, `GameSessionConfig.cs`, `GameManager.cs`):** Triển khai trọn nhánh 100 màn Level offline độc lập hoàn toàn với Chiến dịch:
  - Phân trang 7 trang (`15×6 + 10 = 100` màn), chỉ mở màn 1 ban đầu, lưu sao & điểm tốt nhất từng màn, trần mở khóa tại màn 100.
  - Thể lực Level riêng (`MaxLevelStamina = 15`, tự hồi `+1 / 900s`, đổi `1 Gem = +1 TL`), chỉ trừ 1 TL khi **Thắng** (Thua không mất TL, không đụng thể lực Chiến dịch).
  - Luật chiến đấu chuẩn APK (`500 HP`, `1 bom`, `lửa 1`, map `61..69` không đè Boss 61, quái khởi đầu `26/27`) và ngưỡng sao `120s (3★) / 60s (2★) / <60s (1★)`.
- **Verified:** Bổ sung Test #32 (`MicroBatch13_LevelMode100_Stamina_Rules_And_Stars`) → **64/64 EditMode Tests PASS (`1.38s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 12 Verified (`d703c91`)
- **`PACK_56 + PACK_58` (`M3-14/15` — `ClanManager.cs`):** Lưu lịch sử từng trận Chiến Bang cục bộ (`BoomBa_WarClanHistoryJson`), cung cấp `GetWarClanHistory()` và `GetWarClanPersonalStats(battles, wins, totalPoints)` tính tổng điểm thật từ lịch sử (xử lý sạch trạng thái 0 trận).
- **`PACK_70` (`M3-16/22` — `WorldBossManager.cs`):** Thống nhất nguồn thưởng mốc sát thương qua `GetRewardForDamage(...)` và `GetRewardTierDescriptions()` đảm bảo nhãn hiển thị khớp 100% biên nhận thực tế (không gắn hạng giả hay hệ số chưa triển khai).
- **`PACK_83` (`M5-16` — `ShopAndSellPanelController.cs`):** Bổ sung `ValidateShopPurchase(...)` trả lý do tiếng Việt cụ thể cho 4 trường hợp từ chối (không mở bán, đã sở hữu, kho Phụ kiện đầy, không đủ Vàng/Gem) và không trừ tiền.
- **Verified:** Bổ sung Test #31 (`MicroBatch12_WarClanHistory_WorldBossTiers_And_ShopValidation`) → **63/63 EditMode Tests PASS (`1.37s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 11 Verified (`b74ac88`)
- **`PACK_52` (`M3-08` — `EquipPanelController.cs`):** Tách `PreviewedPetId` khỏi `SelectedPetId` (xem Pet không tự đổi Pet đang mang); thêm `UnequipPet()` và nút `"Tháo"` trực tiếp trên thẻ Pet đang trang bị.
- **`PACK_60` (`M3-21` — `ArenaTournamentManager.cs`):** Bổ sung lịch sử nhánh đấu 30 ô lưu bền vững (`GetBracketHistorySlots()`, `RecordBracketSlot()`), tự ghi tiến trình loại/vô địch khi `RecordArenaMatchResult()`, đọc lịch sử không làm đổi vòng hiện tại.
- **`PACK_62` (`M1-09`, `M1-10` — `GameManager.cs`, `BattleHUD.cs`):** Đếm ngược vào trận chuẩn APK (`ResolveIntroCountdownDuration`: `5s` cho Zombie mode 3, `3s` cho các mode khác); cảnh báo mất HP (`ShouldTriggerLowHpAlert` + `PlayAlert()`) chỉ kích hoạt khi thực sự giảm HP xuống `<= 30%`, không tự phát khi chỉ đồng bộ số ban đầu.
- **Verified:** Bổ sung Test #30 (`MicroBatch11_PetPreviewUnequip_ArenaBracket30_And_IntroLowHpAlert`) → **62/62 EditMode Tests PASS (`1.36s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 10 Verified (`49aea23`)
- **`PACK_50` (`M3-07` — `ShopAndSellPanelController.cs`):** Bổ sung `InventoryFilterTab` (5 bộ lọc: `All`, `Consumable`, `PetFood`, `Material`, `Fragment`), `CollectInventoryEntries(...)` đọc số dư thực từ PlayerPrefs và `TryUseInventoryItem(...)` hỗ trợ dùng trực tiếp Bình Thể Lực (`id 8`, `+20 TL`/bình) theo số lượng 1/10/Tất cả.
- **`PACK_59` (`M3-19` — `PlayerEconomy.cs`, `LevelUpPopupController.cs`):** Thêm sự kiện `PlayerEconomy.OnUserLevelUp(oldLv, newLv)` phát đúng 1 lần khi tăng cấp; tạo `LevelUpPopupController` tự động phát `AudioManager.PlayLevelUp()` và hiển thị banner chúc mừng lên cấp (`0.3s` scale-in, `2.0s` giữ, `0.3s` fade-out) xuyên suốt Lobby & Battle.
- **`PACK_40 + PACK_42` (`M3-09`, `M6-08` — `PlayerProfileController.cs`, `ExplorationActivitiesController.cs`):** Kiểm tra mở khóa ảnh đại diện (`IsAvatarUnlocked`, `TrySelectAvatar`, làm mờ & khóa ảnh chưa mở); khóa cấp độ từng tầng Hoạt động (`Lv.1/10/20/30/40`, `CanEnterActivityFloor`) **trước** khi trừ lượt ngày.
- **Verified:** Bổ sung Test #29 (`MicroBatch10_Inventory_LevelUpEvent_AvatarLock_And_ActivityGate`) → **61/61 EditMode Tests PASS (`1.36s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 9 Verified (`5e614e9`)
- **`PACK_24` (`M6-03` — `UnitStats.cs`, `EquipPanelController.cs`, `PetFoodPanelController.cs`):** Thống nhất công thức chỉ số Pet chuẩn APK `base + (lv - 1) * growth * (star + 1)` qua `UnitStats.ComputePetStats(...)` giữa Battle, Tab Trang bị và Popup Cho Pet Ăn.
- **`PACK_53 + PACK_54` (`M3-08` — `GameSessionConfig.cs`, `PetFollower.cs`, `PetSkillController.cs`, `PetFoodPanelController.cs`):** Hỗ trợ tháo Pet (`SelectedPetId = 0`) an toàn qua tải lại: ẩn hoàn toàn visual & tắt `YSortRenderer` trên sân, khóa kỹ năng Pet, và xử lý sạch khi mở Cho Pet Ăn lúc chưa mang Pet.
- **`PACK_55 + PACK_66` (`M2-05`, `M5-15` — `GameManager.cs`, `BattleHUD.cs`, `AudioManager.cs`):** Thêm `LastRewardItemsSummary` (`FormatMaterialDropSummary`, `FormatFruitDropSummary`) hiển thị chi tiết nguyên liệu/trái cây/thưởng thư trên Popup Kết thúc trận; `AudioManager.PlayClearStage()` dừng `bgmSource` sạch trước khi phát SFX thắng ải.
- **Verified:** Bổ sung Test #28 (`MicroBatch9_PetFormula_PetUnequip_And_EndGameDropSummary`) → **60/60 EditMode Tests PASS (`1.35s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 8 Verified (`75d0822`)
- **`PACK_13` (`M1-03` — `BombManager.cs`, `PetSkillController.cs`):** Chặn đơn vị bị nhiễm Zombie (`isZombie` hoặc team địch trong mode 3) đặt bom và kích hoạt kỹ năng Pet.
- **`PACK_38 + PACK_39` (`M3-02/03` — `UfoManager.cs`, `UfoAndChooseEquipController.cs`):** Lưu điểm HP & ATK riêng cho từng UFO (`BoomBa_UfoHpPts_{id}`, `BoomBa_UfoAtkPts_{id}`, trần `200.000` chuẩn `config.json:13`); tách Mua UFO khỏi tự Trang bị.
- **`PACK_61 + PACK_69` (`M4-11`, `M3-10/11` — `ExplorationActivitiesController.cs`, `PlayerProfileController.cs`, `SettingsPopupController.cs`):** Nạp `tip_action.txt` qua `GetActivityTip(id)`; Hồ sơ hiển thị Bang & tỉ lệ thắng thật; Giftcode phân biệt rỗng/sai/đã dùng và không in lộ mã.
- **Verified:** Bổ sung Test #27 (`UfoStatPoints_Cap200k_And_ActivityTipLoaded`) → **59/59 EditMode Tests PASS (`1.61s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 7 Verified (`99ff7c7`)
- **`PACK_29` (`M6-05` — `PlayerEconomy.cs`, `CampaignPanelController.cs`):** Hợp nhất `SweepTickets` vào kho chung Bomb nguyên tử `id 15` (`BoomBa_ConsumeQty_15`, tự chuyển 1 lần từ key cũ) và ẩn nút càn quét `x10` khi ải giới hạn lượt ngày `< 10` (ải Super `times_atk = 3`).
- **`PACK_35 + PACK_36` (`M4-04/05/06` — `ShopAndSellPanelController.cs`):** Lọc bỏ vật phẩm `priceType == 0` (`NotSale`), giữ đúng giá gốc `item_consume.txt` (không đội giá `id 15/18` lên 10); thêm `LookupSellGold(type, rank)` tra đúng bảng `thanhly.json` theo `(type, rank)` thật.
- **`PACK_41 + PACK_67` (`M3-12/13` — `RoomBossExplorationController.cs`):** Hiển thị đúng quái, vàng, EXP và `drop_item` từng ải từ `MonsterSpawner.GetStageData(stageId)`; thêm `FormatClearTime(seconds)` chuẩn `MM:SS` (`82s → 01:22`).
- **Verified:** Bổ sung Test #26 (`Sweep15Unification_SellTable_And_BossTimerFormat`) & khóa deterministic `BoomBa_StaminaLastRegenUtc` trong `GameplayFlowRegressionTests` → **58/58 EditMode Tests PASS (`1.35s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 6 Verified (`8ac1bc1`)
- **`PACK_11` (`M1-04` — `BattleConsumableController.cs`, `BattleHUD.cs`):** Bình cứu hỏa (`id 18`) dùng trực tiếp từ kho `BoomBa_ConsumeQty_18` khi bị nhốt bóng (1 lần/trận, cấm Zombie, độc lập Q/E); nút Bom trên HUD tự đổi thành `"CỨU HỎA"` màu xanh ngọc khi đang bị nhốt bóng và đủ bình.
- **`PACK_26` (`M4-13` — `MonsterSpawner.cs`, `GameManager.cs`):** Parse mảng `drop_item` (`type=9` Trái cây Pet, `percent=70`) cho 54 ải Super trong `map.txt`, thêm `GameManager.RollStageFruitDrops` cộng thật vào `BoomBa_FruitQty_{id}` và bỏ phép nhân lặp `×1.5` trên vàng/EXP ải Super.
- **`PACK_31 + PACK_32` (`M4-07`, `M6-05` — `UpgradePanelController.cs`):** Hợp nhất Đá may mắn `id 5` về kho chung `BoomBa_ConsumeQty_5` (tự chuyển đổi 1 lần từ `BoomBa_LuckyCharmQty` cũ) và thêm `CalculateForgeSuccessRate(pts, req, charm)` chuẩn APK (`round(pts/req*100) + 30%`).
- **Verified:** Bổ sung Test #25 (`SuperCampaignDrops_And_ForgeSuccessRate_MatchApk`) → **57/57 EditMode Tests PASS (`0.52s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 5 Verified (`644f2e5`)
- **`PACK_43` (`M4-10` — `SlotMachinePanelController.cs`):** Nạp bảng trả thưởng thật từ `slot_machine.txt` (`EvaluatePayMultiplier`, xử lý đúng key `"unit-win"` & `"pay-table"`, wildcard `-1`, đếm Kim cương ID 10 trên mọi trục: `3×2 → ×500`, `3×10 → ×10`, `2×10 → ×5`, `1×10 → ×2`) — Unit Test #24 bắt trúng và đã sửa lỗi quên replace `"unit-win"` ngay trước khi commit!
- **`PACK_23 + PACK_25` (`M4-01`, `M6-04`, `M5-14` — `PetFoodPanelController.cs`):** Nâng trần Pet lên `Lv.50` dùng `long` (`ExpPetUpLevelLong`) chống tràn `Int32` ở cấp 47+, thêm phân trang `_fruitPage` (`NextFruitPage`) truy cập đủ 7 quả hợp lệ, bỏ chữ kỹ thuật `(pet.food)` & lời nhắc nút `HỦY` không tồn tại.
- **`PACK_71` (`M5-01` — `BombManager.cs`, `BlastEffect.cs`):** Thêm `BombManager.ResolveExplosivePrefabId(type)` chuẩn APK `[1, 5, 6, 7, 1, 8]` cho `type 0..5` (sửa Bom 1 `type 5` hiển thị đúng hệ Thủy đặc biệt `8`).
- **Verified:** Bổ sung Test #24 (`SlotMachine_Paytable_And_BombElement_And_PetFoodLv50`) → **56/56 EditMode Tests PASS (`1.24s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 4 Verified (`db92c36`)
- **`PACK_22 + PACK_27` (`M4-01`, `M4-14` — `PlayerEconomy.cs`, `GadgetManager.cs`):** Đặt trần cấp chuẩn `config.json` (User 70, Hero 70, Bom 150, Gadget 500 — chặn nâng không trừ vàng khi đạt trần); giải mã đủ quà Điểm danh 7 ngày (`login_7_days.json`: trang phục `4` & `25`, vật phẩm `3 ×20`, nguyên liệu `4 ×20`).
- **`PACK_30` (`M6-06` — `CraftPanelController.cs`, `GameManager.cs`):** Thêm `CraftPanelController.AddMatQty(tier, delta)` giữ đúng mặc định 9 cho bậc 1 (không còn thắng đầu `+3` biến `9 → 3`).
- **`PACK_37 + PACK_44` (`M4-02`, `M4-12` — `ClanManager.cs`, `QuickMenuPopupController.cs`):** Thành lập bang yêu cầu chuẩn `Lv.10` & `2,000 Gem` (`config.json`); `QuickMenu` điều hướng chính xác 15 mã chức năng tới đúng tab Trang phục / Pet / Lò tinh luyện / Hoạt động / Sự kiện.
- **Verified:** Bổ sung Test #23 (`EconomyCaps_And_MaterialDefault_And_ClanRequirements`) → **55/55 EditMode Tests PASS (`1.36s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 3 Verified (`16c960f`)
- **`PACK_14` (`M1-01` — `GridManager.cs`, `GameManager.cs`):** Lưu `GridManager.CurrentMapTime` từ `map.time` JSON; thêm `GameManager.ResolveMatchDuration(mapTime, campStage, mode)` ưu tiên `map.time > 0` (`60s` cho `map_3002..3004`), Boss Thế Giới `60s`, Zombie `120s`, mặc định `180s` và đồng bộ `TotalDuration` (mẫu số tính sao) + `TimeRemaining`.
- **`PACK_15` (`M1-02` — `SettingsPopupController.cs`, `VirtualJoystick.cs`):** Mặc định `JoyStick3 = 1` chuẩn APK, hỗ trợ xoay/chọn đủ 4 chế độ `0..3` (D-Pad, Joy Move động nửa trái màn hình, Joy Fix 1, Joy Fix 2).
- **`PACK_16 + PACK_20` (`M1-08`, `M1-13` — `PlayerController.cs`):** Khóa phím debug `F1–F7` / `Shift+1–6` trong `#if UNITY_EDITOR && BOOMBA_DEBUG_HOTKEYS` (không thể reset HP/hồi chiêu trong trận thường); băng chuyền không đẩy người chơi khi ô có bom và không cộng lực ngang khi đi vuông góc.
- **Verified:** Bổ sung Test #22 (`GameManager_ResolveMatchDuration_MatchesApkRules`) → **54/54 EditMode Tests PASS (`1.39s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 2 Verified (`90ce2aa`)
- **`PACK_07` (`M6-07`, `M2-06` — `WorldBossManager.cs`, `GameManager.cs`):** Chặn Restart Boss Thế Giới (ải 200) khi hết lượt, tự trừ lượt & gọi `ResetCurrentMatchDamage()` trước khi reload; đồng bộ cả `LastRewardGold` & `LastRewardGem` từ thưởng gửi thư lên HUD (không cộng lặp ví).
- **`PACK_08 + PACK_09` (`M3-17`, `M3-18`, `M3-20` — `BattleHUD.cs`, `RoomBossExplorationController.cs`, `CampaignPanelController.cs`):** `BattleHUD.ReturnToLobby()` dọn sạch ngữ cảnh `SelectedWarClanGateId`, `SelectedActivityType`, `IsArenaMatch`, `SelectedCampaignStageId` khi thoát giữa trận; đồng bộ cờ Super/Thường cục bộ với `GameSessionConfig.IsSuperBossMode` mỗi khi mở phòng Boss.
- **`PACK_10 + PACK_12` (`M3-05`, `M3-06` — `UfoAndChooseEquipController.cs`, `RoomTeamPanelController.cs`):** Thêm `EnsureInitialized()` idempotent trong `OpenChooseEquip()` để lần mở đầu từ Phòng Đội/Boss hoạt động chuẩn nút Close/Backdrop; lọc lưới ChooseEquip chỉ cho ID `38..47` (bỏ Bình cứu hỏa `18`), chống trùng 2 ô, dùng tên chuẩn `GetAuthenticItemName()`.
- **Verified:** **53/53 EditMode Tests PASS (`1.59s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-31] — Micro-Batch 1 Verified (`a04e332`)
- **`PACK_01 + PACK_02` (`M6-01` — `PlayerEconomy.cs`, `UfoManager.cs`):** Triển khai hồi thể lực tự động `+1 / 900s` chuẩn `config.json` (lưu `BoomBa_StaminaLastRegenUtc`, chống cộng lặp khi tải lại) + hàm `TryUseStaminaPotion(count)` tiêu thụ thuốc `id 8` (`BoomBa_ConsumeQty_8`) cộng `+20` thể lực; thêm overload `UfoManager.AddItem` / `TryConsumeItem` / `GetItemQty` an toàn.
- **`PACK_03..05` (`M6-02` — `EquipPanelController.cs`, `EquipSubPopupsController.cs`, `PetFollower.cs`):** Tách rõ **Nâng sao Pet bằng Mảnh** (`(star+1)*50`, chặn nếu thiếu mảnh hoặc mất callback) và **Tiến hóa 5★ bằng 200 Đá Omega `id 28`** (`BoomBa_ConsumeQty_28`, lưu cờ `BoomBa_PetEvolved_{id}`); `PetFollower.ResolveActivePetVisualId` chỉ đổi hình `300/400/600/1100` khi đủ 5★ **và** đã tiến hóa.
- **`PACK_06` (`M4-15` — `VipBenefitPanelController.cs`):** Giải mã đầy đủ stream quà biến độ dài trong `vip_benefit.txt` (`type 1/2` = 2 int `[type, amount]`, `type 3/4/7/8/9/10/17` = 3 int `[type, id, qty]`) — phát hiện và sửa bug `% 3 != 0` qua Unit Test #21; VIP 2 nay cộng đủ `150,000 Vàng`, `20 Mảnh Pet 5`, `Bom 28` và toàn bộ vật phẩm.
- **Verified:** Thêm 3 Unit Tests mới (#19–#21) trong `BoomBaRegressionTests.cs` → **53/53 EditMode Tests PASS (`1.35s`)**, **0 Compiler Errors / 0 Warnings**.

## [2026-12-30] — UI Visual Audit Batch 3 Verified (`7eb9914`)
- **Rà soát trực tiếp 6 popup Đợt 3 bằng ảnh Play Mode (`Friends`, `RankTop`, `Arena`, `Settings`, `Chat`, `MyProfile`):**
  - **Bảng xếp hạng (`RankTop`):** Hạ khung `Holder` `-26px` để không đè lên thanh tài nguyên trên & nút đóng không đè lên Gem.
  - **Cài đặt (`Settings`):** Chuyển 3 ô nền trắng gắt (`PanelSound`, `PanelControl`, `PanelOther`) sang khung bo kem ấm `bgr_round_4` đồng bộ thẩm mỹ Boom Bá Online.
  - **Chat (`ChatPopup`):** Đổi chữ 3 nút chat nhanh (`Chào mọi người!`, `Lập team 2v2?`, `GG! Quá hay!`) sang màu nâu đậm rõ nét trên nền kem.
  - **Bạn bè (`Friends`), Đấu trường (`Arena`), Hồ sơ cá nhân (`MyProfile`):** Đạt chuẩn sạch đẹp (tất cả 18/18 popup Lobby đã qua kiểm duyệt ảnh Play Mode!).
- **Verified:** **50/50 EditMode Tests PASS**, **0 Console Errors / 0 Warnings**.

## [2026-12-30] — UI Visual Audit Batch 2 Verified (`db12439`)
- **Rà soát trực tiếp 6 popup Đợt 2 bằng ảnh Play Mode (`VIP`, `DailyReward`, `Event`, `Mission`, `Clan`, `Mail`):**
  - **Điểm danh (`DailyReward`):** Ẩn text thừa `"ĐIỂM DANH 7 NGÀY"` bị vẽ chồng lên hình tiêu đề nghệ thuật `"ĐIỂM DANH NHẬN THƯỞNG"`; hạ khung `-18px` khỏi thanh tài nguyên trên.
  - **VIP (`VipPanel`):** Căn giữa popup `(0, -24)`, ẩn `previewPedestalGo` trong `LobbySceneController.OpenVipPanel()` và thêm lớp nền tối `VipBackdrop` để không lộ khung trống phía sau.
  - **Sự kiện (`Event`) & Nhiệm vụ (`Mission`):** Hạ khung `-20px` để không cắt thanh tài nguyên trên của Sảnh.
  - **Bang hội (`Clan`):** Sửa `preserveAspect = true` cho nút làm mới `RefreshBtn`.
  - **Hòm thư (`Mail`):** Đạt chuẩn sạch đẹp (không lỗi).
- **Verified:** Chụp ảnh Play Mode kiểm chứng sau sửa, **50/50 EditMode Tests PASS (`1.41s`)**, **0 Console Errors / 0 Warnings**.

## [2026-12-30] — UI Visual Audit Batch 1 Verified (`ba3c329`)
- **Rà soát trực tiếp 6 popup bằng ảnh Play Mode trên Unity (`LuckyBox`, `SlotMachine`, `LuckySpin`, `Craft`, `Upgrade`, `WorldBoss`):**
  - **Rương (`LuckyBox`):** Sửa sai giá hiển thị Rương Kim Cương `30 / 270` → `50 / 450` khớp logic `OpenGemBox()`; đẩy nhãn `"Có thể nhận:"` sang phải `+18px` khỏi viền.
  - **Vòng quay (`LuckySpin`):** Ẩn thanh tài nguyên trùng đè lên thanh trên của Sảnh (`Holder/Stamina, Gold, Diamond`); đẩy icon sao vàng sang trái hết đè chữ `"Tặng +1 Điểm May Mắn"`; tách khoảng cách vòng quay và danh sách thưởng.
  - **Chế tạo (`Craft`):** Xóa chữ kỹ thuật `(material.json)` ở tiêu đề (`CraftPanelController.cs`); sửa giá trên nút `6,000G` → `3,000G` khớp `BuyTier1()`; hạ khung `-24px` không còn cắt ngang thanh tài nguyên trên.
  - **Tinh luyện (`Upgrade`):** Ẩn thanh tài nguyên trùng ở trên; thay 3 ô trắng trơn (`Material_0..2`, `ForgeGadgetIcon`) thành khung bo tối `bgr_round_1` (`Sliced`).
  - **Boss Thế Giới (`WorldBoss`):** Thay khung viền trắng thô `BossFrame` bằng khung bo xanh đậm `bgr_round_1` (`Sliced`); hạ khung `-24px` không cắt thanh tài nguyên trên.
  - **Xèng (`SlotMachine`):** Đạt chuẩn sạch đẹp (không lỗi).
- **Verified:** Chụp kiểm chứng lại Play Mode sau sửa, **50/50 EditMode Tests PASS (`1.35s`)**, **0 Console Errors / 0 Warnings**.

## [2026-12-30] — Loop 14 Verified (`8d6204d`)
- **3/3 Worker Loop 14 hoàn tất:**
  - `T-1401` (Worker 13 — `BoomBaRegressionTests.cs`): bổ sung **4 EditMode NUnit tests (#15–18)** khóa cứng `BattleConsumableController.IsValidBattleItemId`, `RankSystem.RecordPvpDraw`, `PetFollower` tiến hóa 5 sao, `LuckyBox` & `Craft` invalid parameters.
  - `T-1402` (Worker 14 — `LOOP14_W14_CORE_INFRA_AUDIT.md`): phát hiện `BUG-035..037` ở `PlayerEconomy`, `AudioManager`, `LoginSceneController`.
  - `T-1403` (Worker 15 — `LOOP14_W15_COSMETIC_EVENT_QA.md`): xác nhận `UfoAndChooseEquipController`, `FirstRechargePopupController`, `QuickMenuPopupController` **CLEAN (0 P0/P1/P2)**.
- **Fixed `BUG-035..037`:** Chống tràn `int` khi cộng Gold/Gem/Stamina/SweepTickets/UserExp + trần Lv.99 (`PlayerEconomy`); mute & stop `sfxSource` ngay khi tắt SFX (`AudioManager`); lọc ký tự điều khiển & giới hạn tên tối đa 20 ký tự (`LoginSceneController`).

## [2026-12-30] — Loop 13 Verified (`4e7f1c6`)
- **3/3 Worker Loop 13 hoàn tất báo cáo:**
  - `T-1301` (Worker 13 — `LOOP13_W13_BATTLE_CORE.md`): phát hiện `BUG-032` PvP Sudden Death bật nhầm ở Zombie/Hoạt động.
  - `T-1302` (Worker 14 — `LOOP13_W14_HUD_ENDGAME_RANK.md`): phát hiện `BUG-033` ở `RankSystem.cs`.
  - `T-1303` (Worker 15 — `LOOP13_W15_CLAN_MAIL_VIP_QA.md`): phát hiện `BUG-034` ở `MailPanelController.cs`.
- **Fixed `BUG-032..034`:** Giới hạn PvP Sudden Death chỉ chạy ở PvP 1v1/2v2 (`GameManager`); cộng thưởng trước khi khóa cờ nhận & thêm `RecordPvpDraw()` (`RankSystem`); disable `claimSelectedButton` khi thư đã nhận/trống và reset `_selectedMailId` (`MailPanelController`).

## [2026-12-30] — Loop 12 Verified (`68c3ab5`)
- **3/3 Worker Loop 12 hoàn tất báo cáo:**
  - `T-1201` (Worker 13 — `LOOP12_W13_BOSS_MONSTER.md`): phát hiện `BUG-030` ở `MonsterSpawner.cs`.
  - `T-1202` (Worker 14 — `LOOP12_W14_CAMPAIGN_ACTIVITIES.md`): phát hiện `BUG-028` & `BUG-029` ở `CampaignPanelController.QuickSweep`.
  - `T-1203` (Worker 15 — `LOOP12_W15_UPGRADE_MISSION_QA.md`): xác nhận `Upgrade`, `Mission`, `DailyReward` sạch; phát hiện `BUG-031` ở `PetFoodPanelController.cs`.
- **Fixed `BUG-028..031`:** Chặn Càn quét ải chưa mở khóa và enforce giới hạn lượt ngày `times_atk` + tăng lượt khi sweep (`CampaignPanelController`); chỉ tăng `spawned` khi spawn khác `null` (`MonsterSpawner`); khóa `_pendingPetId` khi xếp trái cây cho Pet ăn (`PetFoodPanelController`).

## [2026-12-30] — Loop 11 Verified (`880a7d8`)
- **3/3 Worker Loop 11 hoàn tất báo cáo:**
  - `T-1101` (Worker 13 — `LOOP11_W13_ITEMS_TERRAIN.md`): xác nhận 11 battle item `18, 38..47` khớp `item_consume.txt`, phát hiện `BUG-027` ở `BattleConsumableController.cs`.
  - `T-1102` (Worker 14 — `LOOP11_W14_HERO457_AUDIT.md`): xác nhận Hero 4 (`BearTrap` 30% ATK / cap 30% HP) & Hero 5 (`ExecuteJumpSkill` tối đa 4 ô) **PASS** chuẩn APK `character.txt`.
  - `T-1103` (Worker 15 — `LOOP11_W15_LOBBY_POPUPS_QA.md`): phát hiện `BUG-025` (`LuckyBoxPanelController`) & `BUG-026` (`CraftPanelController`).
- **Fixed `BUG-025..027`:** Chặn `count` khác `1`/`10` trong `LuckyBoxPanelController`, chặn `fromTier` ngoài `1..2` trong `CraftPanelController`, thêm `IsValidBattleItemId` và chặn tiêu hao Giày nhảy/lướt khi `_playerController == null` trong `BattleConsumableController`.

## [2026-12-30] — Loop 10 Verified (`29241f0`)
- **Báo cáo Worker 13 (`T-1001` — `LOOP10_W13_HERO_PET_SKILLS.md`):** Đối chiếu toàn bộ 7 Hero (`character.txt`) & 11 Pet (`pet.txt`), phát hiện 4 lỗi P1 ở `PetSkillController.cs`.
- **Fixed `BUG-021..024` (`PetSkillController.cs`):**
  - Pet 4 (Gấu Tồ `Bomb hóa lá`): phạm vi đúng 2 ô, hấp thụ **20% sát thương thực tế** của từng bom bị hóa giải thành máu.
  - Pet 6 (Ngựa Bảnh `Đứng hình`): thêm đúng **2s kích hoạt** (`Pet6FreezeRoutine`) và phạm vi **4 ô**.
  - Pet 7 (Trâu Chọi `Trâu húc`): thêm đúng **2s kích hoạt** (`Pet7ChargeRoutine`) và phạm vi **3 ô**.
  - Pet 10 (Heo Hớn `Rải bomb`): ném đúng **`5 + _ownerStats.MaxBombs`** quả bom thay vì cố định 5.

## [2026-12-30] — Revert Riding in Lobby/Equip/Room per Authentic APK `CanvasAvatarUI` (`9ec5d87`)
- **Đối chiếu trực tiếp APK `PopupEquip.prefab`, `RoomTeamScene.unity` & `CanvasAvatarUI.cs`:** Trong game gốc, ở Sảnh chờ, Tab Trang bị và Phòng chờ, **nhân vật KHÔNG cưỡi pet** — nhân vật luôn đứng bằng chân (`Idle_Down`) trên bệ còn pet đứng ở ô riêng bên cạnh (cưỡi pet chỉ diễn ra trong trận đấu ở `BattleScene`).
- **Đã revert & sửa chuẩn (`EquipPanelController`, `LobbySceneController`, `RoomTeamPanelController`):**
  - Nhân vật luôn chạy `Idle_Down` (hết hoàn toàn lỗi bị đẩy lên trống 1 khoảng ở dưới).
  - Pet luôn đứng ở ô riêng bên cạnh nhân vật (ưu tiên `Idle_Down_Pet` trên Spine pet để các pet cưỡi `6, 7, 8, 10, 11, 400, 1100` luôn hiển thị rõ ràng, không bị ẩn).
- **Verified:** Chụp kiểm tra trực tiếp Play Mode (`PopupEquip` với Pet 6 Ngựa Bảnh đứng cạnh nhân vật), **14/14 EditMode Tests PASS (0.84s)**, **0 Console Errors / 0 Warnings**.

## [2026-12-30] — Authentic APK Pet Evolution (`evolutionStar: 5`) & Sub Menu (`Bottom_0 ↔ Bottom_1`) (`a339dd0`)
- **Khôi phục thẻ Pet đúng chuẩn APK `ItemPet.prefab` & `pet.txt` (`EquipPanelController`, `PetFollower`, `PlayerEconomy`):**
  - Gỡ bỏ nút `"Tiến hóa"` và các tên tự đặt không có trong APK; giữ nguyên cấu trúc 2 nút `Cơ bản` / `Đặc biệt` và tên gốc từ `pet.txt`.
  - Sửa `PetFollower.ResolveActivePetVisualId` chuyển tiến hóa theo đúng **`evolutionStar: [5]`** (đạt 5 sao qua `ToolTipUpgradePet` khi bấm `+` ở thanh sao) thay vì Level 30 — đúng `pet.txt` APK (`3 → 300`, `4 Gấu Tồ → 400 Gấu Bắc Cực [lstBike]`, `6 → 600`, `11 → 1100`).
  - Giữ phần căn chỉnh nhân vật cưỡi pet (`EquipPanelController`, `LobbySceneController`, `RoomTeamPanelController`) để nhân vật ngồi khít lên thú cưỡi không bị trống khoảng ở dưới.
- **Sửa lại Sub Menu đúng 100% `GameSelectScene.unity` APK (`LobbySceneController`, `LobbyScene.unity`):**
  - Import bổ sung 2 texture gốc từ APK bị thiếu: `Bottom.png` và `friend.png` vào `Assets/BoomBaAssets/UI_Original/lobby_icons/`.
  - `Bottom_0` (mặc định, nền `Bottom.png`): đúng 4 nút APK — **Rương** (`chest.png`), **Xèng** (`slotmachine.png`), **Vòng quay** (`lucky_spin.png`), **Túi đồ** (`inventory.png`).
  - `Bottom_1` (`extraMenuDrawer`, bật/tắt qua `Menu_Btn` `menu_btn.png` đổi qua lại ngay trên thanh dưới giống `GameSelectScene.MenuOnclick`): đúng 5 nút APK — **Bạn bè** (`friend.png`), **Hòm thư** (`mail.png`), **Chế tạo** (`icon_graft.png`), **Tinh luyện** (`upgrade_bomb.png`), **Cài đặt** (`setting.png`).
- **Verified:** Chụp kiểm tra trực tiếp Play Mode trên Unity (`Bottom_0`, `Bottom_1` Sub Menu, `PopupEquip` Tab Thú cưng), **14/14 EditMode Tests PASS (1.26s)**, **0 Console Errors / 0 Warnings**.

## [2026-12-30] — Mount Pet Alignment (`53e3414`)
- **Sửa nhân vật bị đẩy lên trống 1 khoảng khi chọn Pet cưỡi (`EquipPanelController`, `LobbySceneController`, `RoomTeamPanelController`):** Khi chọn pet cưỡi (`lstBike`: `6, 7, 8, 10, 11, 400, 1100`), `leftPetSpine` / `petPreviewSpine` / `playerPetSpine` tự động di chuyển vào chính giữa ngay dưới chân nhân vật (cùng tỉ lệ và thứ tự vẽ nằm sau nhân vật) để nhân vật ngồi khít lên lưng thú cưỡi không còn khoảng trống; khi đổi về pet đi theo (`1..5, 9`), pet tự trở về vị trí bên trái mặc định.
- **Mở nhanh Pet tiến hóa & Gấu Bắc Cực (`EquipPanelController`, `PlayerEconomy`):** Xác minh từ `pet.txt` gốc — **Gấu Bắc Cực (`Pet 400` / `ico_pet_400.png`)** là dạng **Tiến hóa Lv.30 của Pet 4 (Gấu Tồ)** (chuyển từ pet đi theo sang pet cưỡi). Đã bổ sung nút bật/tắt **"Tiến hóa" / "Dạng gốc"** trực tiếp trên thẻ của 4 pet có tiến hóa (`3 → 300 Phượng Hoàng`, `4 → 400 Gấu Bắc Cực`, `6 → 600 Kỳ Lân Cánh`, `11 → 1100 Thần Long`), tự đổi icon + tên + Spine cưỡi/bay tương ứng.
- **Verified:** Chụp kiểm tra trực tiếp Play Mode trên Unity (Ngựa Bảnh, Gấu Bắc Cực, Cánh Cụt), **14/14 EditMode Tests PASS (0.89s)**, **0 Console Errors / 0 Warnings**.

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
