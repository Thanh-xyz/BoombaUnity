# Báo cáo hoàn thành P06 — Luồng hoàn chỉnh `Login → Chọn Nhân Vật → Sảnh → Trang bị → Chọn Map → Vào trận`

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D, Spine `3.4` Runtime)
- **Trạng thái Unity Console:** **0 errors**

## 1. Tài nguyên & File đã tạo / cập nhật
### Asset sạch (Spine `3.4.02`, không copy `.meta`/`.asset`/`.mat`, không import Spine `3.5–3.6`)
- Copy **8 icon Bom** (`Assets/BoomBaAssets/UI_Original/bomb_icons/ico_bomb_{1..8}.png`) và **Spine Bom `3..8`** (`Assets/BoomBaAssets/Spine/bomb/{3..8}/Boom{3..8}.{json,atlas.txt,png}`), sinh đủ Material URP 2D (`Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`), `AtlasAsset` và `SkeletonDataAsset`.
- Tái sử dụng toàn bộ UI gốc APK trong `Assets/BoomBaAssets/UI_Original/` (`scene`, `loginscene`, `selectcharacter`, `homescene`, `equipscene`, `roomscene`, `common`) & âm thanh `background_0.ogg`, `button_click.ogg`.

### Script mới tạo & cập nhật
- `Assets/_Project/Scripts/Core/GameSessionConfig.cs`: cầu nối `PlayerPrefs` (`PlayerName`, `SelectedHeroId`, `SelectedBombId`, `SelectedPetId`, `SelectedMapId`, `SelectedMode`, `MapStars_<id>`).
- `Assets/_Project/Scripts/UI/LoginSceneController.cs`: màn Login, nút **"CHƠI NGAY"**, `PopupSelectCharacter` (chọn Sún Ngơ `id=1` / Mốc Xoăn `id=3`, chặn tên rỗng).
- `Assets/_Project/Scripts/UI/LobbySceneController.cs`: hiển thị thông tin + tổng chỉ số từ `GameDatabaseLoader`, **preview Spine `3.4.02` trực tiếp** cho Hero + Pet + Bomb (không hồng shader), mở Popup Trang bị / Chọn Map, vào `BattleScene`.
- `Assets/_Project/Scripts/UI/EquipPanelController.cs`: 3 Tab (`Nhân vật 1..6`, `Bom 1..8`, `Thú cưng 1..6`), cập nhật preview & lưu `PlayerPrefs` tức thì.
- `Assets/_Project/Scripts/UI/MapSelectPanelController.cs`: 6 map đại diện 6 theme (`1, 1011, 1021, 1031, 1041, 1051`) kèm kỷ lục `0–3` sao, toggle `PvP Bot` / `PvE Quái`, nút **"VÀO TRẬN"**.
- Tích hợp `BattleScene`: cập nhật `GridManager.cs`, `HeroSkillController.cs`, `PetSkillController.cs`, `MonsterSpawner.cs`, `BombManager.cs` (`bombCatalog` 1..8), `GameManager.cs` (lưu `SetMapBestStars`), `BattleHUD.cs` (nút **"VỀ SẢNH"** trên `PausePanel` & `EndGamePanel`).
- `Assets/_Project/Editor/P06UiFlowBuilder.cs` (`BoomBa/P06/Build Login & Lobby Scenes`): dựng tự động `LoginScene.unity`, `LobbyScene.unity`, cập nhật `BattleScene.unity` và cấu hình `EditorBuildSettings` đúng thứ tự **`0: LoginScene` → `1: LobbyScene` → `2: BattleScene`**.

## 2. Kết quả kiểm thử End-to-End Play Mode
- **LoginScene:** Bấm `"CHƠI NGAY"` mở `PopupSelectCharacter` (`activeSelf = True`), chặn tên rỗng (`"Vui lòng nhập tên nhân vật!"`), nhập `"BoomerVN"` + Hero `3` → chuyển sang `LobbyScene`.
- **LobbyScene & EquipPanel:** Preview Spine `Hero/Pet/Bomb` đều `valid = True`, shader `Universal Render Pipeline/2D/Sprite-Unlit-Default` (không hồng shader); đổi sang Hero `5` + Bomb `3` + Pet `6` cập nhật ngay preview & lưu `PlayerPrefs`.
- **MapSelect → BattleScene → Về Sảnh:** Chọn `Map 1011 (Ice)` + `Mode PvE Quái` → vào `BattleScene` xác nhận `mapId=1011, bg=Ice, heroId=5, petId=6, pveMonsters=3` → gọi `"Về Sảnh"` quay lại `LobbyScene` mượt (`timeScale = 1`).
- Ảnh chụp xác nhận: `Assets/Screenshots/p06_login_lobby.png` và `Assets/Screenshots/p06_equip_panel.png`.
- **Unity Console:** `0 errors`.
