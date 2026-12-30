# MASTER AUDIT SUMMARY — Boom Bá Online (9/9 Báo cáo từ 3 OpenCode Workers `worker13–15`)

- **Model:** `worker13/gpt-6.3-astra`, `worker14/gpt-6.3-astra`, `worker15/gpt-6.3-astra` (3 key DuduPlus, 1 phiên/key, Read-Only)
- **Phạm vi:** Đối chiếu 100% Asset, UI, Logic & Database giữa Project Unity 6 (`BoomBa`), Code C# APK 2018 (`ExportedUnityProject`) và Prefab/Spine/DB MetaBomb 2.6.3 (`MetaBomb_Exported`).

## 1. Bảng tổng hợp 9/9 mảng rà soát

| Mã | Worker | Phạm vi | Parity (tĩnh) | Báo cáo chi tiết | Gói xử lý |
|---|---|---|---:|---|---|
| `A1` | `worker13` | Spine, Animation & VFX (117 Hero, 69 Bom, 16 Pet, 28 Quái, 18 Danh hiệu, 5 UFO) | **96%** | `A1_spine_animations_and_vfx.md` | `AUDIT_FIX_01` (`DONE`) |
| `A2` | `worker13` | 267 Maps, 10 Themes & Terrains | **86%** | `A2_maps_themes_and_terrains.md` | `AUDIT_FIX_02` (`READY`) |
| `A3` | `worker15` | Audio (43/43 `.ogg`) & Database (294/294 `.txt`/`.json`) | **92%** | `A3_audio_sfx_and_database.md` | `AUDIT_FIX_01` (`DONE`) |
| `B1` | `worker13` | Battle Movement, Input, Bomb & Explosion Physics | **76%** | `B1_battle_movement_bomb_physics.md` | `AUDIT_FIX_01` (`DONE`) |
| `B2` | `worker15` | 7 Heroes, 11 Battle Items, Powerups, 11 Pets, 5 UFOs & `UnitStats` | **88%** | `B2_heroes_items_pets_ufos_stats.md` | `AUDIT_FIX_01` (`DONE`) |
| `B3` | `worker13` | PvE 140 Stages, 28 Monsters/Bosses, Hunting, Material, WorldBoss & Bot AI | **45%** *(đã lọc phần server)* | `B3_pve_boss_monsters_campaign_ai.md` | `AUDIT_FIX_03` (`QA`) |
| `C1` | `worker14` | UI Login, SelectChar, Loading, Lobby (`Hinh_1`) & Equip 7 Tabs | **78%** | `C1_ui_login_loading_lobby_equip.md` | `AUDIT_FIX_03` (`QA`) |
| `C2` | `worker15` | Battle HUD, Waiting Room, Arena, EndGame & Exploration UI | **72%** | `C2_ui_battlehud_waiting_arena_endgame_exploration.md` | `AUDIT_FIX_02` (`READY`) |
| `C3` | `worker15` | Shop, Upgrade, Lucky/Spin/Slot/Graft, Clan, Social, Missions, VIP & Economy | **48%** *(đã lọc phần online server)* | `C3_ui_shop_lucky_clan_social_missions_economy.md` | `AUDIT_FIX_03` (`QA`) |

## 2. Những lỗi đã lọc bỏ (Không đóng gói vì là thiết kế có chủ đích hoặc sai lệch quy đổi)
- **Tỉ lệ World Scale (`0.55` APK vs `1.0` Unity 6):** `PlayerCollider 0.28f` (= `0.15/0.55 = 27.3%` ô) và `MaxSpeedUnits 7.1f` (= `4.0/0.55 = 7.27` ô/s) là **đúng tỉ lệ gốc**, không thu nhỏ về `0.15f`/`4.0f`.
- **Pet `addBoom/Speed/Length`:** Trong `PetModel.cs:78-97` APK gốc, `getAddPoint()` chính là bảng nội tại `Lv.15/Lv.30` đã có sẵn trong `UnitStats.cs:196-249` — không cộng trùng 2 lần.
- **Giftcode:** `SettingsPopupController.cs:118-138` đã kiểm tra chặt `code == "BOOMBA2026"` (không nhận chuỗi rác).
- **Tính năng Online/Server (`Proto`, Socket, Arena/Clan/Shop server):** Dự án `BoomBa` là bản remake chạy local/offline độc lập, nên giữ luồng local sạch sẽ thay vì đòi kết nối server 2018 đã đóng.

## 3. Lộ trình 3 gói sửa cuối cho phiên `BoomBa`
1. **`AUDIT_FIX_01` (`DONE`):** Cộng ATK Bom vào `UnitStats`, mở clamp `SelectedBombId 1..69`, ngòi nổ `3.0s`, bỏ tăng tốc tự chế `1.25x` Superman, import đủ 69/69 Spine Bom (`Boom53/54`), chuẩn hóa Audio wiring 43/43 `.ogg`.
2. **`AUDIT_FIX_02` (`READY`):** Ánh xạ chuẩn `itemId` gốc APK cho `map_*.json` `items[]`, tạo đủ 11 `PowerUpData` assets (`PushBomb/Gloves/Superman`), đồng hồ đếm ngược thật + mua `+1` lượt `-20 Gem` cho Boss Thế Giới, `PopupEndGame` ẩn 3 sao ở PvP & tách riêng `Draw`.
3. **`AUDIT_FIX_03` (`READY`):** Sửa nhận diện Boss theo ID thật ở `MonsterSpawner.cs:132` (hết biến quái thường đầu tiên của stage 10/70 thành Boss, xác nhận `BattleScene.unity` đã có đủ 28/28 `monsterSkeletons`), nối 3 điểm `SceneManager.LoadScene` cuối cùng qua `SceneLoadingOverlay.LoadScene(string)`, chặn gắn battle item khi tồn kho `== 0`, và chặn `amount < 0` ở `PlayerEconomy.TrySpendGold/TrySpendGem`.
