# Audit Report A3 (audio_sfx_and_database)
- Worker: `worker15/gpt-6.3-astra` | Exit: `0` | Duration: `554.6s` | ToolCalls: `16` | Retries: `4` | Tokens: `in=54711, out=3137`

Tôi sẽ chỉ đọc trực tiếp ba nguồn đã nêu, bắt đầu bằng ghi chú bàn giao và kiểm kê audio/database; không dùng Unity MCP và không chỉnh sửa file. Báo cáo sẽ chỉ nêu sai lệch còn tái hiện được trong file hiện tại, kèm đối chiếu đường dẫn và vị trí cụ thể.

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity cho phạm vi A3: 92%** — database gốc đã được chép đầy đủ và trùng nội dung; 43/43 file âm thanh gốc đều có trong project hiện tại. Điểm trừ là phần âm thanh chưa được nối đồng đều vào gameplay/UI, và phần cài đặt hiện dùng nút bật/tắt chứ không có slider âm lượng.

**Đã chuẩn gốc**
- Database `MetaBomb_Exported/Assets/Resources/pack/database` và `BoomBa/Assets/BoomBaAssets/Database` có cùng **294 file dữ liệu `.txt`/`.json`** (kể cả các file map), không thấy thiếu/thừa file. Đối chiếu nội dung cho thấy **không có file dữ liệu nào khác nội dung**.
- Có đủ **43/43 `.ogg`** từ `MetaBomb_Exported/Assets/Resources/sounds` trong `BoomBa/Assets/BoomBaAssets/Sounds`.
- `character.txt`, `bomb.txt` và `pet.txt` đang được nạp bằng cách bọc mảng JSON thành `items` và parse qua `JsonUtility`: `Assets/_Project/Scripts/Data/GameDatabaseLoader.cs:119–128, 131–177`; `Assets/_Project/Scripts/Data/HeroDatabaseLoader.cs:76–103`.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI (P0 / P1 / P2)

- **[P1] Nhiều SFX gốc có asset nhưng chưa được nối vào AudioManager** | Mảng: `Audio`
  - **Game gốc:** các file có thật trong `MetaBomb_Exported/ExportedProject/Assets/Resources/sounds/`, gồm `alert.ogg`, `anti_rada.ogg`, `bombInvisible.ogg`, `crab_attack.ogg`, `lens.ogg`, `steal_shield.ogg` và các file âm thanh minigame/rương.
  - **BoomBa hiện tại:** đủ asset tại `Assets/BoomBaAssets/Sounds/`, nhưng `AudioManager` chỉ khai báo nhóm clip ở `AudioManager.cs:19–40`; wiring trung tâm trong `BoomBaSceneBuilder.cs:126–137` không gán các clip trên. Đặc biệt, hai hàm phát clip được tạo cho `amulet` và `radar` ở `AudioManager.cs:130–131`, nhưng asset tương ứng đang là `amulet.ogg` và `rada.ogg`; các wiring hiện tại có gán hai clip này (builder `HeroPetCatalogBuilder.cs:203–204`), còn một số hiệu ứng khác không có entry trong `AudioManager`.
  - **Cách sửa chuẩn gốc:** nối những SFX có hành động tương ứng vào đúng controller/hàm sự kiện và kiểm tra clip được gán trong scene. Không suy diễn thêm hành động cho các clip chỉ dựa trên tên file.

- **[P1] Âm thanh nâng cấp, nhận thưởng và một số minigame đang dùng sai clip** | Mảng: `Audio`
  - **Game gốc:** có clip riêng như `levelUp.ogg`, `open_chest.ogg`, `sm_bet.ogg`, `sm_spinning.ogg`, `sm_result.ogg`, `sm_cashout.ogg`, `popsicle_breaker.ogg` tại `MetaBomb_Exported/ExportedProject/Assets/Resources/sounds/`.
  - **BoomBa hiện tại:** `UI04MinigamesBuilder.cs:162–163, 252–256` gán `button_click.ogg` cho spin/bet/stop-reel và `GetGold.ogg` cho result/cashout; `UI03ShopUpgradeBuilder.cs:249` gán `GetGold.ogg` cho `levelUpClip`. Trong khi đó, `P13SlotShopBuilder.cs:56–60` đã gán đúng các clip slot riêng, và `P07RosterUpgradeBuilder.cs:177` đã dùng `levelUp.ogg` cho một luồng nâng cấp.
  - **Cách sửa chuẩn gốc:** thống nhất wiring ở các builder/controller còn dùng clip thay thế: nâng cấp dùng `levelUp.ogg`; mở rương dùng `open_chest.ogg`; từng bước slot dùng clip riêng tương ứng thay vì click/nhận vàng.

- **[P2] Cài đặt âm thanh không có slider âm lượng** | Mảng: `UI/Audio`
  - **Game gốc:** đối chiếu trong scope file hiện có xác nhận các asset âm thanh; không có bằng chứng từ nguồn đang kiểm tra để kết luận game gốc có slider âm lượng.
  - **BoomBa hiện tại:** `AudioManager.cs:42–43` có biến volume nội bộ, nhưng UI chỉ có nút toggle: `SettingsPopupController.cs:38–39`, `BattleHUD.cs:208–210`; `LobbySceneController.cs:656–671` chỉ đổi `PlayerPrefs` bật/tắt. `PlaySfx` áp dụng `sfxVolume` và trạng thái mute ở `AudioManager.cs:115–119`, còn BGM áp dụng `bgmVolume` khi chạy `PlayThemeBgm` tại `AudioManager.cs:91–97`.
  - **Cách sửa chuẩn gốc:** nếu yêu cầu giao diện Settings có slider là spec của project, thêm điều khiển slider và cập nhật trực tiếp volume của các AudioSource đang phát. Không thể gọi đây là sai lệch so với game gốc chỉ dựa trên ba nguồn file đã nêu.

**Danh mục 43 audio gốc hiện có trong BoomBa** (đối chiếu theo tên file):
`Battle_Grass_0–3`, `Battle_Ice`, `background_0–1`, `DropBomb`, `ThrowBomb`, `ReadyGo`, `ItemCollect`, `GetGold`, `alert`, `amulet`, `anti_rada`, `bear_trap`, `bombInvisible`, `button_click`, `caltrops`, `clearStage`, `crab_attack`, `cure`, `cuuthuong`, `dust`, `explosive`, `jump`, `jumpBomb`, `khoangach`, `lens`, `levelUp`, `lose`, `open_chest`, `popsicle_breaker`, `powerup`, `rada`, `shield`, `sm_bet`, `sm_cashout`, `sm_result`, `sm_spinning`, `steal_shield`, `win`, `zombie_skill`.

## 3. Asset gốc cần trích xuất thêm

**Không có asset audio/database thiếu theo tên file.** Các asset đã có nhưng một số chỗ cần sửa wiring clip như nêu ở trên.
