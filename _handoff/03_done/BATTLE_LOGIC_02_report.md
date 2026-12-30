# Báo cáo hoàn thành BATTLE_LOGIC_02 — Sửa Di Chuyển Mượt, Bẫy Có Tác Dụng Thật & Chuẩn Hóa 2 Loại Pet (Cưỡi vs Đi Theo)

**Ngày hoàn thành:** 2026-12-29  
**Unity Console:** **0 errors**  
**Kết quả kiểm thử Play Mode:** **5/5 PASS**

---

## 1. Các thay đổi đã thực hiện

### Phần 1 — Di chuyển mượt, hết khựng/mắc góc
- **[PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs):** Thu gọn `CircleCollider2D.radius = 0.28f` trong `Awake()`, tăng `cornerSlideThreshold = 0.45f`, tăng lực đẩy băng chuyền `Conveyor` lên `2.4f`.
- **[BotController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs):** Thu gọn `CircleCollider2D.radius = 0.28f` trong `Awake()`.
- **[GridManager.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Grid/GridManager.cs):** Thu gọn collider tường trong `CreateColliderOnly` & `CreateTileObject` từ `0.96f` về **`0.90f`** đúng tỉ lệ APK gốc (`0.15 / 0.55`).

### Phần 2 — Bẫy `Caltrops`, `Pits`, `Grass` & `Conveyor` cho cả Player & Bot
- **[PlayerController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PlayerController.cs):**
  - `Caltrops` (`type=9`): đổi từ chờ `1.0s` sang kích hoạt **ngay lập tức** (`cooldown 0.9s`), gây `max(10, 8% MaxHp)`, `ApplySlow(0.55f, 1.5f)`, `PlayCaltrops()`, `FloatingText "DÍNH CHÔNG!"`.
  - `Pits` (`type=15`): gây `max(12, 10% MaxHp)`, trói đứng yên **`1.5s`** (`cooldown 3.5s`), tint xám tối + khôi phục màu khi hết trói, `FloatingText "SẬP HỐ! (1.5s)"`.
  - `Grass` (`type=8`): hiện `FloatingText "ẨN THÂN"` khi bước vào.
- **[BotController.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/AI/BotController.cs):** Áp dụng đầy đủ 4 địa hình (`Caltrops`, `Pits`, `Grass`, `Conveyor * 2.4f`) trước early-return trong `FixedUpdate()`.

### Phần 3 — Chuẩn hóa 2 loại Pet (`5 Pet Cưỡi` vs `6 Pet Đi Theo`)
- **[PetFollower.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Scripts/Player/PetFollower.cs):**
  - Thêm `IsBaseBikePetId(int petId)` trả `true` cho đúng 5 Pet cưỡi `{6, 7, 8, 10, 11}` và `false` cho 6 Pet đi theo `{1, 2, 3, 4, 5, 9}`.
  - Khi `_isRidingMode == true`: tắt `_ySort.enabled = false`, đặt dưới chân Hero (`y - 0.10f`), đồng bộ `_petMr.sortingOrder = heroMr.sortingOrder - 2` để Hero luôn hiển thị đè trên Pet; gọi `SyncHeroRidingAnim()` trong cả `ApplyPetData()` và `Start()`.
- **[BattleLogic2Builder.cs](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/_Project/Editor/BattleLogic2Builder.cs):** Đã chạy menu `BoomBa/Fix/Apply Battle Logic 02` cập nhật đúng 5 cờ `isBike` trên `Pet_1..11.asset`, đặt `radius = 0.28f` trên prefab `Player_TiLun`, `Bot_TrauTre` và lưu `BattleScene.unity`.

---

## 2. Kết quả kiểm thử tự động Play Mode

| # | Kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| 1 | **`Pet_1..11.asset` & `Cưỡi` vs `Đi Theo`** | **PASS** | `bikeMatch=11/11`; Pet 11 (`Rồng HP`): `riding=True, ySortEnabled=False, petOrder=-1, heroOrder=1`; Pet 4 (`Gấu Tồ`): `riding=False, ySortEnabled=True`. |
| 2 | **Smooth Movement Colliders** | **PASS** | `pRad=0.28`, `bRad=0.28`, `wallSize=(0.90, 0.90)`. |
| 3 | **`Caltrops` kích hoạt ngay trên `map_2211`** | **PASS** | Ô `(1, 1)`: `dmg=40` (`>=10`), `speedMult=0.55` (`<1f`), hiện `DÍNH CHÔNG!` + `LÀM CHẬM!`. |
| 4 | **`Pits` gây sát thương & trói `1.5s`** | **PASS** | Ô `(1, 4)`: `dmg=50` (`>=12`), `pitTimer=1.50s`, hiện `SẬP HỐ! (1.5s)`. |
| 5 | **Unity Console = 0 errors** | **PASS** | `read_console(types=["error"])` = 0 lỗi. |

---

## 3. Ảnh xác minh

- [BATTLELOGIC02_pet_mount_riding.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/BATTLELOGIC02_pet_mount_riding.png) (sao lưu tại [_handoff/03_done/screenshots/BATTLELOGIC02_pet_mount_riding.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLELOGIC02_pet_mount_riding.png))
- [BATTLELOGIC02_pet_follower_and_traps.png](file:///home/thanh/Documents/1.Projects/BoomBa/Assets/Screenshots/BATTLELOGIC02_pet_follower_and_traps.png) (sao lưu tại [_handoff/03_done/screenshots/BATTLELOGIC02_pet_follower_and_traps.png](file:///home/thanh/Documents/1.Projects/BoomBa/_handoff/03_done/screenshots/BATTLELOGIC02_pet_follower_and_traps.png))
