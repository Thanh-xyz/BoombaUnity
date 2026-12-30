# TEST_SUITE_01 — Xây dựng Bộ Kiểm thử Hồi quy C# Cố định (Unity Test Framework EditMode)

> **Nguồn:** Báo cáo [tien-do-boomba-2026-12-30.md](file:///home/thanh/Documents/1.Projects/boombaonline/reports/tien-do-boomba-2026-12-30.md) (Mục G — Chưa có file C# kiểm thử riêng trong `Assets`, dù `com.unity.test-framework: 1.6.0` đã cài sẵn).
> **Mục tiêu:** Tạo bộ kiểm thử hồi quy NUnit EditMode vĩnh viễn chạy được ngay bằng Unity Test Runner (`run_tests` MCP) để xác minh tự động toàn bộ DB, Roster, Map, Audio, Economy & PvE Data chỉ trong vài giây sau mỗi thay đổi.

---

## Phần 1 — Tạo `Assets/_Project/Editor/Tests/BoomBaRegressionTests.cs`

> **Lưu ý kiến trúc Unity:** Đặt file test trực tiếp trong `Assets/_Project/Editor/Tests/` (**KHÔNG tạo `.asmdef`** vì các script runtime nằm trong `Assembly-CSharp` mặc định — nếu tạo `.asmdef` sẽ không reference được `Assembly-CSharp`). Unity Test Framework `1.6.0` tự động phát hiện `[TestFixture]` / `[Test]` trong `Assembly-CSharp-Editor`.

Tạo file `Assets/_Project/Editor/Tests/BoomBaRegressionTests.cs` (using `NUnit.Framework`, `System.IO`, `UnityEngine`, `UnityEditor`, `BoomBa.Core`, `BoomBa.Data`, `BoomBa.Monster`, `BoomBa.UI`) với **8 test thực tế, không làm bẩn dữ liệu người chơi** (khôi phục `PlayerPrefs` sau mỗi test dùng `try/finally`):

1. **`Database_All294FilesExist_AndStreamingAssetsSynced`**
   - Đếm tổng file `.txt` + `.json` trong `Assets/BoomBaAssets/Database/` (`SearchOption.AllDirectories`) → `Assert.AreEqual(294, count)`.
   - Kiểm tra `Assets/StreamingAssets/BoomBaAssets/Database/` tồn tại và có đủ `294` file `.txt` + `.json`.
2. **`Roster_FullEquipCatalog_HasAllHeroesBombsPetsTitles`**
   - Load `Assets/BoomBaAssets/FullEquipRosterCatalog.asset` (`AssetDatabase.LoadAssetAtPath<FullEquipRosterCatalog>`).
   - Xác nhận: `catalog != null`, `heroSpines.Count >= 117`, `petSpines.Count >= 16`, `GetBombSkeleton(53) != null`, `GetBombSkeleton(54) != null` (và tên skeleton của 53/54 chứa `Boom53` / `Boom54`, không phải fallback `Boom1`).
3. **`GameSessionConfig_SelectedBombId_AllowsFullRange1To69`**
   - Lưu giá trị cũ trong `try/finally`, gán `GameSessionConfig.SelectedBombId = 54` → `Assert.AreEqual(54, GameSessionConfig.SelectedBombId)`; gán `69` → `Assert.AreEqual(69, GameSessionConfig.SelectedBombId)`.
4. **`PlayerEconomy_RejectsNegativeSpend_AndAllowsZero`**
   - `Assert.IsFalse(PlayerEconomy.TrySpendGold(-100))`
   - `Assert.IsFalse(PlayerEconomy.TrySpendGem(-10))`
   - `Assert.IsTrue(PlayerEconomy.TrySpendGold(0))`
   - `Assert.IsTrue(PlayerEconomy.TrySpendGem(0))`
5. **`MapTxt_Stage1And1001_ParseAuthenticFields`**
   - `var s1 = MonsterSpawner.GetStageData(1);` → `Assert.IsNotNull(s1)`, `Assert.AreEqual(1, s1.energy)`, `Assert.AreEqual(-1, s1.times_atk)`, `Assert.AreEqual(80, s1.data_monster[0].hp)`, `Assert.AreEqual(13, s1.data_monster[0].atk)`.
   - `var s1001 = MonsterSpawner.GetStageData(1001);` → `Assert.IsNotNull(s1001)`, `Assert.AreEqual(5, s1001.energy)`, `Assert.AreEqual(3, s1001.times_atk)`, `Assert.AreEqual(160, s1001.data_monster[0].hp)`, `Assert.AreEqual(27, s1001.data_monster[0].atk)`.
6. **`MapArchiveCatalog_Loads267Maps_AndExcludesTestMapsFromPvP`**
   - Đếm file `map_*.json` trong `BoomBaAssetPaths.ResolveAssetDir("Database", "map")` → `Assert.AreEqual(267, files.Length)`.
   - Duyệt toàn bộ `theme` trong `MapArchiveCatalog.ThemeOrder` (mỗi theme gọi `MapArchiveCatalog.GetRandomPvpMapInTheme(theme)` 5 lần = 50 lần) → không lần nào trả về `{999, 9000, 9998, 9999, 10000, 10001}`.
7. **`AudioAssets_All43OriginalOggClipsExist`**
   - Đếm file `*.ogg` trong `Assets/BoomBaAssets/Sounds/` → `Assert.AreEqual(43, count)`.
   - Kiểm tra `levelUp.ogg`, `open_chest.ogg`, `sm_bet.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `sm_cashout.ogg`, `alert.ogg` đều load được `AudioClip != null`.
8. **`BattleConsumables_InventoryReadWriteConsume_Works`**
   - Lưu qty cũ của item `47` trong `try/finally`: set `5`, xác nhận `GetConsumeItemQty(47) == 5`, gọi `TryConsumeItem(47)` → `true` và qty còn `4`; set `0` → `TryConsumeItem(47)` trả `false`.

---

## Phần 2 — Chạy Unity Test Runner & Tiêu chí nghiệm thu (Bắt buộc)

1. `Unity Console = 0 errors` sau compile.
2. Thực thi gói **`PVE_DATA_01`** trước gói này (vì test #5 kiểm tra `energy` & `times_atk` trên `GateBossStageJson`).
3. Chạy `run_tests` (mode `EditMode`, filter `BoomBaRegressionTests`) qua Unity MCP → xác nhận **8/8 tests PASS, 0 failed, 0 skipped**.
4. Ghi báo cáo vào `_handoff/03_done/TEST_SUITE_01_report.md` (đính kèm log kết quả 8/8 PASS từ `run_tests`), cập nhật `_handoff/00_BOARD.md` thành `DONE`.
