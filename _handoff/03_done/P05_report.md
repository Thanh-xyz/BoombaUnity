# Báo cáo hoàn thành P05 — Trạng thái Cầu cứu (`BURNING`), Quái vật Spine `3.4.02`, Bot AI Goal-Driven & Thắng/Thua 3 Sao

- **Ngày hoàn thành:** 2026-12-28
- **Unity Version:** `6000.0.85f2` (URP 2D, Spine `3.4` Runtime)
- **Trạng thái Unity Console:** **0 errors**

## 1. Tài nguyên & File đã tạo / cập nhật
### Asset sạch (CHỈ Spine `3.4.02`, tuyệt đối không import `monster/16..28` bản `3.5–3.6`)
- **15 Quái vật Spine `3.4.02`** (`Assets/BoomBaAssets/Spine/monster/1..15/`): toàn bộ 15/15 đã tạo Material (`Universal Render Pipeline/2D/Sprite-Unlit-Default`, `pmaVertexColors = false`), `AtlasAsset` và `SkeletonDataAsset`.
- **4 Endgame VFX Spine `3.4.02`** (`Assets/BoomBaAssets/Spine/effect/{win,lose,draw,stageclear}/`): `Start` → `Loop` / `StageClear`.

### Script mới tạo & cập nhật
- **`BURNING` / Cầu cứu (`HELP!!!`):**
  - `Assets/_Project/Scripts/Player/UnitStats.cs`: thêm `enableRescueState`, `IsBurning`, `BurningTimer (5.0s)`, `EnterBurning()`, `Rescue()`, `ExecuteFromBurning()`.
  - `Assets/_Project/Scripts/Player/SpineCharacterController.cs`: thêm `SetBurning(bool)` (`"Stunned"` loop khi vào, `"Idle_Down"` khi cứu, `PlayDie()` khi hết giờ / bị kết liễu).
  - `Assets/_Project/Scripts/Player/PlayerController.cs`: khóa di chuyển/đặt bom & ẩn `PetFollower` khi `IsBurning`, hiện label `"HELP!!! (5s)"`, phím **`R`** tự cứu (1 lần/trận, phát `cuuthuong.ogg`), địch chạm `<= 0.85` unit kết liễu ngay.
- **Quái vật Spine `3.4.02`:**
  - `Assets/_Project/Scripts/Monster/MonsterController.cs`: tuần tra ngang trục X (`OffMonster.cs`), đảo chiều khi đụng ô `!IsWalkable`, gây sát thương / kết liễu `BURNING`, nhận sát thương bom (`BlastEffect.cs`) và phát `Die`.
  - `Assets/_Project/Scripts/Monster/MonsterSpawner.cs`: nạp 15/15 quái `3.4.02`, phím **`M`** bật/tắt nhanh wave quái PvE trong Play Mode.
- **Bot AI Goal-Driven:**
  - `Assets/_Project/Scripts/AI/BotController.cs`: nâng cấp đủ 5 Evaluator (`Hide` > `Wait` > `Kill` > `Item` > `Explore`), kiểm tra an toàn `TrySafePlaceBomb()` trước khi đặt bom, ưu tiên chạy tới kết liễu Player đang `IsBurning`.
- **Endgame 3 Sao & VFX:**
  - `Assets/_Project/Scripts/Core/GameManager.cs`: thêm `MatchState.Draw`, delay `0.8s`, công thức sao (`>=120s`: 3 sao, `60..119s`: 2 sao, `<60s`: 1 sao, Lose/Draw: 0 sao).
  - `Assets/_Project/Scripts/UI/BattleHUD.cs`: hiển thị **3 ngôi sao** (vàng/xám), hỗ trợ `Draw`, và phát Spine VFX `win`/`lose`/`draw` (`Start` → `Loop`).
  - `Assets/_Project/Editor/P05SceneSetupTool.cs` (`BoomBa/P05/Build Monsters & Wire Endgame`).

## 2. Kết quả kiểm thử Play Mode
- **`BURNING` / Rescue:** `IsBurning = True`, `anim = Stunned`, `timer = 5.0s` → gọi `Rescue()` hồi `26/65 HP`, `IsBurning = False`, `anim = Idle_Down`.
- **Monsters `3.4.02`:** `SpawnTestWave(3)` sinh 3 quái `SpineValid = 3`, shader `Universal Render Pipeline/2D/Sprite-Unlit-Default`, tuần tra mượt không hồng shader.
- **Bot AI & Endgame 3 Sao:** `Bot ActiveGoal = Explore`; công thức sao `Win(150s)=3`, `Win(90s)=2`, `Win(30s)=1`, `Draw=0`; kích hoạt `Win` hiển thị đúng `3 sao` + Spine VFX `win` (`Start`→`Loop`).
- Ảnh chụp xác nhận: `Assets/Screenshots/p05_endgame_monster.png`.
- **Unity Console:** `0 errors`.
