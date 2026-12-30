# BUILD_FIX_01 — Chuyển toàn bộ 20 Loader sang `StreamingAssets` (`BoomBaAssetPaths`) + Sync Preprocessor + Kiểm chứng Build Standalone thật ngoài Editor

> **Nguồn:** Báo cáo [tien-do-boomba-2026-12-30.md](file:///home/thanh/Documents/1.Projects/boombaonline/reports/tien-do-boomba-2026-12-30.md) (Mục F — Rủi ro P0 khi Build ngoài Editor, và Mục G — clip sót lại trên `PetFoodPanelController` / `CraftPanelController`).
> **Mục tiêu:** Loại bỏ 100% lỗi phụ thuộc `Application.dataPath/BoomBaAssets` ở runtime để bản Build Standalone (Linux/Windows/macOS) chạy mượt 100% ngoài Unity Editor: tải đủ 294 DB, 267 Map JSON, ảnh nền/logo/bomb màn Loading, đồng thời vá nốt 2 clip âm thanh sót lại trong `LobbyScene.unity`.

---

## Phần 1 — Tạo lớp trung tâm `Assets/_Project/Scripts/Core/BoomBaAssetPaths.cs`

Tạo file mới `Assets/_Project/Scripts/Core/BoomBaAssetPaths.cs` (namespace `BoomBa.Core`):

```csharp
using System.IO;
using UnityEngine;

namespace BoomBa.Core
{
    public static class BoomBaAssetPaths
    {
        public static string ResolveAssetPath(params string[] relativeSegments)
        {
            string streamingPath = BuildPath(Application.streamingAssetsPath, relativeSegments);
            if (File.Exists(streamingPath))
                return streamingPath;

            string editorPath = BuildPath(Application.dataPath, relativeSegments);
            if (File.Exists(editorPath))
                return editorPath;

            return streamingPath;
        }

        public static string ResolveAssetDir(params string[] relativeSegments)
        {
            string streamingDir = BuildPath(Application.streamingAssetsPath, relativeSegments);
            if (Directory.Exists(streamingDir))
                return streamingDir;

            string editorDir = BuildPath(Application.dataPath, relativeSegments);
            if (Directory.Exists(editorDir))
                return editorDir;

            return streamingDir;
        }

        private static string BuildPath(string root, string[] relativeSegments)
        {
            string result = Path.Combine(root, "BoomBaAssets");
            if (relativeSegments != null)
            {
                for (int i = 0; i < relativeSegments.Length; i++)
                {
                    if (!string.IsNullOrEmpty(relativeSegments[i]))
                        result = Path.Combine(result, relativeSegments[i]);
                }
            }
            return result;
        }
    }
}
```

---

## Phần 2 — Thay toàn bộ 20 file C# đang gọi `Application.dataPath` sang `BoomBaAssetPaths`

Đổi đúng toàn bộ **20 file** dưới đây (thêm `using BoomBa.Core;` nếu file chưa có):

1. `Assets/_Project/Scripts/Grid/MapJsonLoader.cs:19` → `BoomBaAssetPaths.ResolveAssetPath("Database", "map", $"map_{mapId}.json")`
2. `Assets/_Project/Scripts/UI/SceneLoadingOverlay.cs`:
   - L56: `BoomBaAssetPaths.ResolveAssetPath("Database", "tip.txt")`
   - L81: `BoomBaAssetPaths.ResolveAssetPath("UI_Original", "scene", "background.png")`
   - L104: `BoomBaAssetPaths.ResolveAssetPath("UI_Original", "loginscene", "logo.png")`
   - L221: `BoomBaAssetPaths.ResolveAssetDir("UI_Original", "loading", "bomb")`
3. `Assets/_Project/Scripts/UI/CraftPanelController.cs:45` → `BoomBaAssetPaths.ResolveAssetPath("Database", "material.json")`
4. `Assets/_Project/Scripts/UI/VipBenefitPanelController.cs:55` → `BoomBaAssetPaths.ResolveAssetPath("Database", "vip_benefit.txt")`
5. `Assets/_Project/Scripts/UI/RoomBossExplorationController.cs:107` → `BoomBaAssetPaths.ResolveAssetPath("Database", "element_monster.json")`
6. `Assets/_Project/Scripts/UI/ShopAndSellPanelController.cs`:
   - L111: `BoomBaAssetPaths.ResolveAssetPath("Database", "item_consume.txt")`
   - L127: `BoomBaAssetPaths.ResolveAssetPath("Database", "thanhly.json")`
7. `Assets/_Project/Scripts/UI/PetFoodPanelController.cs:60` → `BoomBaAssetPaths.ResolveAssetPath("Database", "pet_fruit.txt")`
8. `Assets/_Project/Scripts/Core/GadgetManager.cs`:
   - L49: `BoomBaAssetPaths.ResolveAssetPath("Database", "item_gadget.txt")`
   - L61: `BoomBaAssetPaths.ResolveAssetPath("Database", "unlock_gadget.json")`
9. `Assets/_Project/Scripts/Core/RankSystem.cs:42` → `BoomBaAssetPaths.ResolveAssetPath("Database", "rank.txt")`
10. `Assets/_Project/Scripts/Core/UfoManager.cs:46` → `BoomBaAssetPaths.ResolveAssetPath("Database", "Ufo.txt")`
11. `Assets/_Project/Scripts/Core/PlayerEconomy.cs`:
    - L91: `BoomBaAssetPaths.ResolveAssetPath("Database", "upgrade_bomb.json")`
    - L107: `BoomBaAssetPaths.ResolveAssetPath("Database", "login_7_days.json")`
12. `Assets/_Project/Scripts/Core/ClanManager.cs:92` → `BoomBaAssetPaths.ResolveAssetPath("Database", "clan_config.json")`
13. `Assets/_Project/Scripts/Core/CosmeticBonusManager.cs:68` → `BoomBaAssetPaths.ResolveAssetDir("Database")`
14. `Assets/_Project/Scripts/Core/SocialManager.cs:311` → `BoomBaAssetPaths.ResolveAssetPath("Database", "item_marries.txt")`
15. `Assets/_Project/Scripts/Core/EventAndQuickMenuManager.cs:227` → `BoomBaAssetPaths.ResolveAssetPath("Database", "quick_menu.json")`
16. `Assets/_Project/Scripts/Data/GameDatabaseLoader.cs`:
    - L133: `BoomBaAssetPaths.ResolveAssetPath("Database", "character.txt")`
    - L157: `BoomBaAssetPaths.ResolveAssetPath("Database", "bomb.txt")`
17. `Assets/_Project/Scripts/Data/ElementSystem.cs:33` → `BoomBaAssetPaths.ResolveAssetPath("Database", "element_monster.json")`
18. `Assets/_Project/Scripts/Data/MapArchiveCatalog.cs:56` → `BoomBaAssetPaths.ResolveAssetDir("Database", "map")`
19. `Assets/_Project/Scripts/Data/HeroDatabaseLoader.cs:82` → `BoomBaAssetPaths.ResolveAssetPath("Database", "pet.txt")`
20. `Assets/_Project/Scripts/Monster/MonsterSpawner.cs:48` → `BoomBaAssetPaths.ResolveAssetPath("Database", "map.txt")`

- **Kiểm tra sau sửa:** Chạy grep `Application.dataPath` trong `Assets/_Project/Scripts/` → chỉ còn xuất hiện duy nhất trong `BoomBaAssetPaths.cs` (0 lần xuất hiện ở 20 loader trên!).

---

## Phần 3 — Tạo `Assets/_Project/Editor/BuildFix1StreamingAssetsSync.cs` (`IPreprocessBuildWithReport`) & Vá nốt 2 AudioClip Lobby

1. **Sửa `Assets/_Project/Editor/UI06MissionsDailyCraftPetFoodBuilder.cs`:**
   - L166 (`CraftPanelController`): `ctrl.openChestClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/open_chest.ogg");` (thay vì `GetGold.ogg`).
   - L223 (`PetFoodPanelController`): `ctrl.levelUpClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/levelUp.ogg");` (thay vì `GetGold.ogg`).
2. **Tạo `Assets/_Project/Editor/BuildFix1StreamingAssetsSync.cs`:**
   - Implement `UnityEditor.Build.IPreprocessBuildWithReport` (`callbackOrder => 0`) để tự động gọi `SyncStreamingAssets()` trước mọi lần Build Player.
   - Menu `[MenuItem("BoomBa/Build/Apply Build Fix 01 (Sync StreamingAssets & Audio)")]`:
     1. Đồng bộ sạch (copy file, bỏ qua `.meta`) từ `Assets/BoomBaAssets/` sang `Assets/StreamingAssets/BoomBaAssets/`:
        - Toàn bộ thư mục `Database/` (294 file `.txt`/`.json` kể cả `Database/map/map_*.json`)
        - `UI_Original/scene/background.png`
        - `UI_Original/loginscene/logo.png`
        - Toàn bộ thư mục `UI_Original/loading/bomb/`
     2. Gọi `AssetDatabase.Refresh()`.
     3. Mở `Assets/_Project/Scenes/LobbyScene.unity`, tìm `PetFoodPanelController` (`levelUpClip` → `levelUp.ogg`) và `CraftPanelController` (`openChestClip` → `open_chest.ogg`), `EditorUtility.SetDirty(...)`, Save `LobbyScene.unity`.
   - Menu `[MenuItem("BoomBa/Build/Build Standalone Linux64 Verification")]`:
     - Gọi `SyncStreamingAssets()`, sau đó chạy `BuildPipeline.BuildPlayer` với 3 scene trong `EditorBuildSettings.scenes` (`LoginScene`, `LobbyScene`, `BattleScene`), target `BuildTarget.StandaloneLinux64`, output `Builds/Linux/BoomBa.x86_64`, log rõ `report.summary.result`, `totalErrors`, `totalSize` và kiểm tra file `Builds/Linux/BoomBa_Data/StreamingAssets/BoomBaAssets/Database/map.txt` tồn tại thật!

---

## Phần 4 — Kiểm thử & Tiêu chí nghiệm thu (Bắt buộc)

1. `Unity Console = 0 errors` sau compile.
2. Chạy `BoomBa/Build/Apply Build Fix 01 (Sync StreamingAssets & Audio)` → xác nhận `Assets/StreamingAssets/BoomBaAssets/Database/` có đủ **294** file `.txt`/`.json` + ảnh Loading (`background.png`, `logo.png`, `bomb/*`).
3. Xác nhận `grep Application.dataPath Assets/_Project/Scripts/` chỉ còn duy nhất ở `BoomBaAssetPaths.cs`.
4. Test Play Mode `LoginScene → LobbyScene → BattleScene`: tải map, DB, Loading Screen và `PetFood`/`Craft` audio clip hoạt động bình thường (`0 errors`).
5. Chạy `BoomBa/Build/Build Standalone Linux64 Verification` → xác nhận `BuildResult.Succeeded` (`0 errors`) và thư mục `Builds/Linux/BoomBa_Data/StreamingAssets/BoomBaAssets/Database/` chứa đủ 294 file DB + ảnh Loading!
6. Chụp **2 ảnh xác minh** vào `_handoff/03_done/screenshots/` (`BUILD_FIX_01_streaming_assets_lobby.png` và `BUILD_FIX_01_battle_playmode.png`), ghi báo cáo vào `_handoff/03_done/BUILD_FIX_01_report.md`, cập nhật `_handoff/00_BOARD.md` thành `DONE`.
