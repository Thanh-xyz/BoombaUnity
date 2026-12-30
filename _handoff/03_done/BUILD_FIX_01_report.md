# Báo Cáo Thực Thi `BUILD_FIX_01`

**Gói:** `BUILD_FIX_01` — Chuyển toàn bộ 20 Loader sang `StreamingAssets` (`BoomBaAssetPaths`) + Sync Preprocessor + Kiểm chứng Build Standalone thật ngoài Editor  
**Ngày:** 2026-12-30  
**Trạng thái:** `DONE` (Build `StandaloneLinux64` `Succeeded`, **294/294** file DB + ảnh Loading trong bản Build, Unity Console = **0 errors** ở runtime/Play Mode)

---

## 1. Các thay đổi đã thực hiện

### 1.1 Tạo trung tâm đường dẫn `BoomBaAssetPaths.cs` & Chuyển đổi 20/20 Loader
- Tạo **[BoomBaAssetPaths.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Core/BoomBaAssetPaths.cs)**: `ResolveAssetPath` / `ResolveAssetDir` ưu tiên `Application.streamingAssetsPath/BoomBaAssets` và tự động fallback về `Application.dataPath/BoomBaAssets` khi chạy trong Editor.
- Đã chuyển đủ **20/20** file runtime loader (`MapJsonLoader`, `SceneLoadingOverlay`, `CraftPanelController`, `VipBenefitPanelController`, `RoomBossExplorationController`, `ShopAndSellPanelController`, `PetFoodPanelController`, `GadgetManager`, `RankSystem`, `UfoManager`, `PlayerEconomy`, `ClanManager`, `CosmeticBonusManager`, `SocialManager`, `EventAndQuickMenuManager`, `GameDatabaseLoader`, `ElementSystem`, `MapArchiveCatalog`, `HeroDatabaseLoader`, `MonsterSpawner`).
- Xác minh bằng `grep`: `Application.dataPath` trong `Assets/_Project/Scripts/` **chỉ còn duy nhất** trong `BoomBaAssetPaths.cs`.

### 1.2 Preprocessor đồng bộ `StreamingAssets` & Vá nốt 2 AudioClip Lobby
- **[UI06MissionsDailyCraftPetFoodBuilder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/UI06MissionsDailyCraftPetFoodBuilder.cs):** Sửa `CraftPanelController.openChestClip` → `open_chest.ogg` và `PetFoodPanelController.levelUpClip` → `levelUp.ogg`.
- **[BuildFix1StreamingAssetsSync.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/BuildFix1StreamingAssetsSync.cs):**
  - Cài `IPreprocessBuildWithReport` tự động đồng bộ `Assets/BoomBaAssets/{Database, UI_Original/scene/background.png, UI_Original/loginscene/logo.png, UI_Original/loading/bomb}` → `Assets/StreamingAssets/BoomBaAssets/` (bỏ `.meta`).
  - Menu `BoomBa/Build/Apply Build Fix 01 (Sync StreamingAssets & Audio)` đã đồng bộ **304** file (**294** DB + ảnh Loading) và gán `PetFoodClip=levelUp`, `CraftClip=open_chest` vào `LobbyScene.unity`.
  - Menu `BoomBa/Build/Build Standalone Linux64 Verification` đã chạy Build thật ra `Builds/Linux/BoomBa.x86_64`.

---

## 2. Kết quả kiểm thử & Build StandaloneLinux64

| Kiểm tra | Kết quả | Chi tiết |
|---|---|---|
| **`grep Application.dataPath`** | **PASS** | Chỉ xuất hiện trong `BoomBaAssetPaths.cs` (0/20 loader còn gọi trực tiếp) |
| **Đồng bộ `StreamingAssets`** | **PASS** | `304` file synced (`294` DB `.txt`/`.json` + `background.png`, `logo.png`, `loading/bomb/*`) |
| **Play Mode `LobbyScene` & `BattleScene`** | **PASS** | `STREAMING_PATHS=PASS`, `LOBBY_CLIPS=PASS (levelUp/open_chest)`, `DB_LOADED (7 heroes, 67 bombs, 11 pets)`, `BATTLE_STREAMING=PASS (map1=True, randGrass=2008)`, **0 errors** |
| **Build `StandaloneLinux64` thật** | **PASS** | `result=Succeeded`, `size=338.64 MB`, `Builds/Linux/BoomBa.x86_64` + `UnityPlayer.so` tạo thành công, `mapTxtExists=True`, `dbFilesInBuild=294`, có đủ `background.png` & `logo.png` |

---

## 3. Ảnh xác minh

- `LobbyScene` tải DB từ `StreamingAssets`: [BUILD_FIX_01_streaming_assets_lobby.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BUILD_FIX_01_streaming_assets_lobby.png)
- `BattleScene` tải `map_1` & danh mục map từ `StreamingAssets`: [BUILD_FIX_01_battle_playmode.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BUILD_FIX_01_battle_playmode.png)
