# Spec Kỹ Thuật P08 — Chiến Dịch PvE Boss (`gate_boss`), `BossController`, Ngũ Hành & Âm Thanh Theo Theme

- **Ngày lập:** 2026-12-28
- **Nguồn C# gốc (Mono 2018):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/ExportedUnityProject/ExportedProject/Assets/Scripts/Assembly-CSharp/`
- **Nguồn Asset & DB (MetaBomb 2.6.3):** `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/`
- **Runtime đích:** Unity `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Cơ chế `BossController.cs` (Đa pha & Phản hồi Trạng thái)
- Kế thừa `PlayerController`, có thêm `sound_Atk` (`BossController.cs:5-7`).
- **Khiên bất tử (`showShield`):** bật/tắt `shield.SetActive(show)` (`BossController.cs:58-64`), map từ `MonsterStatus.STATUS_IMMORTAL = 4` (`MonsterStatus.cs:11`, `GameState.cs:1361-1373`).
- **Chặn sát thương (`blockDamage`):** hiện floating text `"Block"` màu `#FFCC33`, đổi màu `Color.red` trong `0.5f` giây rồi trả về `Color.white` (`BossController.cs:53-56, 105-112`), map từ `MonsterStatus.STATUS_BLOCK_DAMAGE = 3` (`MonsterStatus.cs:9`, `GameState.cs:1354-1360`).
- **Animation `Attack`, `Die` & `lockMove`:**
  - Khi `lockMove == true` và `animation != 6` (`ANI_DIE`), bỏ qua đổi animation (`BossController.cs:37-42`).
  - `ANI_ATTACK = 7` hoặc theo hướng `8/9/10` (`Attack_Down/Right/Top`) đặt `lockMove = true` (`GameState.cs:1325-1337`).
  - `AnimationEndListener`: kết thúc `"Attack"` → mở `lockMove = false` và về `Idle`; kết thúc `"Die"` → ẩn avatar (`BossController.cs:114-125`).
- **HP Bar:** ẩn mặc định trong `Start()` và khi `die()` (`BossController.cs:9-28`); tự hiện khi `0 < currHp/maxHp < 1` (`GameState.cs:1284-1314`).
- **Pattern AI & cooldown skill Boss online:** `UNKNOWN` (server-authoritative).

---

## 2. Bản Đồ Chiến Dịch Boss (`MapBossController.cs`, `ItemMapBossController.cs`, `map.txt`)
- Chế độ: `MAP_NORMAL = 1`, `MAP_SUPER = 2` (`MapBossController.cs:6-8`).
- Mỗi chương gồm **10 ải**; mở khóa chương khi `currentMap > id * 10`; tổng sao hiển thị `num/30` (`ItemMapBossController.cs:120-165`).
- **7 Chương Boss gốc (`ItemMapBossController.cs:77-118`) & kiểm toán Spine:**
  - Ch0: `3/Boss01` (`3.4.02` — **AN TOÀN**)
  - Ch1: `6/boss_beast` (`3.4.02` — **AN TOÀN**)
  - Ch2: `15/boss_dark` (`3.4.02` — **AN TOÀN**)
  - Ch3: `12/Boss04_jelly` (`3.4.02` — **AN TOÀN**)
  - Ch4: `9/03_golem` (`3.4.02` — **AN TOÀN**)
  - Ch5: `25/skeleton` (`3.6.35` — **CHẶN, KHÔNG IMPORT**)
  - Ch6: `28/Boss_earless` (`3.6.39` — **CHẶN, KHÔNG IMPORT**)

### 15 Ải đầu từ `pack/database/map.txt` (`gate_boss`)
- **Chương 1 — Khu rừng (Ải 1..10):**
  - Ải `1..5`: `monster id=1` (`hp=80..117, atk=13..20`, `gold=100..136, exp=10..14`).
  - Ải `6..9`: `monster id=1 + 2` (`hp=129..171, atk=21..32`, `gold=147..186, exp=15..21`).
  - **Ải `10` (BOSS):** `monster id=1, 2` + **`Boss01 (id=3, hp=1000, atk=150)`**, `gold=201, exp=23`.
- **Chương 2 — Bắc cực (Ải 11..15):**
  - Ải `11..15`: `monster id=4` (`hp=200..350, atk=33..58`, `gold=217..295, exp=25..37`).

---

## 3. Hệ Ngũ Hành (`Util.cs:14-29, 60-72`, `BombModel.cs:5`, `element_monster.json`)
| Index | Tên (`Util.typeBomb`) | Màu Hex (`Util.typeColor`) | Icon (`UI_Original/common/nguhanh/`) |
|---|---|---|---|
| `0` | `Thuong` | `#FFFFFFFF` (Trắng) | *(không có)* |
| `1` | `Set` | `#FFFF00FF` (Vàng) | `set.png` |
| `2` | `Cay` | `#00FF00FF` (Xanh lá) | `cay.png` |
| `3` | `Nuoc` | `#00FFFFFF` (Cyan) | `nuoc.png` |
| `4` | `Lua` | `#FF0000FF` (Đỏ) | `lua.png` |
| `5` | `Dat` | `#D68900FF` (Cam/Đất) | `dat.png` |

- **Bảng hệ số khắc chế trong C# client:** `UNKNOWN` (tính phía server).
- **Quy ước Offline khuyến nghị cho `BoomBa`:** Chu trình khắc chế `Sét(1) > Nước(3) > Lửa(4) > Cây(2) > Đất(5) > Sét(1)` (`+25%` damage khi khắc, `-15%` khi bị khắc, hiện FloatingText `"Khắc chế!"`).

---

## 4. Hệ Thống Âm Thanh & Nhạc Nền (`GGSoundManager.cs`, `GameScene.cs`, `MiniModel.cs`)
- **Lưu cài đặt `PlayerPrefs`:** `"Music"` (default `1`) và `"SFX"` (default `1`) (`GGSoundManager.cs:13-25, 56-85`).
- **Nhạc nền Sảnh (`MiniModel.cs:78-97`):** luân phiên `"background_0.ogg"` / `"background_1.ogg"`.
- **Nhạc nền Trận đấu (`GameScene.cs:178-179`):** APK gốc random `Battle_Grass_0..3.ogg`; trong `BoomBa` có thêm `Battle_Ice.ogg` để phát riêng cho theme `Ice`!
- **`ReadyGo.ogg` (`GameScene.cs:170-177, 1895`):** phát 1 lần khi bắt đầu trận sau đếm ngược (`3f` default).
- SFX đã có sẵn trong `BoomBa/Assets/BoomBaAssets/Sounds/`: `ReadyGo.ogg`, `Battle_Grass_0..3.ogg`, `Battle_Ice.ogg`, `background_0.ogg`, `background_1.ogg`, `clearStage.ogg`, `button_click.ogg`.
