# P08 — Chiến dịch PvE Boss (`gate_boss`), `BossController`, Hệ Ngũ Hành & Âm thanh theo Theme

> Tham chiếu spec gốc đã kiểm chứng: `/home/thanh/Documents/1.Projects/BoomBa/_handoff/01_specs/P08_campaign_boss_element_audio_spec.md`
> Unity đích: `6000.0.85f2` (2D URP, Spine `3.4` Runtime)

---

## 1. Mục tiêu & Phạm vi
Nâng cấp chế độ PvE và độ hoàn thiện âm thanh / cảm giác trận đấu trong `BoomBa`:
1. **`BossController` đa pha theo chuẩn gốc:** Khiên bất tử (`showShield`), chặn sát thương (`"Block"` `#FFCC33` + nháy đỏ `0.5f`), đòn đánh `Attack` / `Attack_Down/Right/Top` (khóa di chuyển tới khi kết thúc anim), thanh HP Boss trên đỉnh HUD.
2. **Chiến dịch PvE 15 Ải (`gate_boss` trong `map.txt`) + Thử thách 5 Boss `3.4.02`:** Chương 1 (*Khu rừng 1–10*, Ải 10 gặp **`Boss01`**), Chương 2 (*Bắc cực 11–15*), lưu mở khóa & sao `num/30`.
3. **Hệ Ngũ Hành:** đọc `element_monster.json`, hiển thị icon 5 hệ (`set/cay/nuoc/lua/dat.png`), áp dụng hệ số khắc chế (`+25%` / `-15%`) và chữ nổi `"Khắc chế!"`.
4. **Âm thanh hoàn chỉnh:** `ReadyGo.ogg` khi bắt đầu trận, nhạc nền trận `Battle_Grass_0..3.ogg` / `Battle_Ice.ogg` theo theme map, nhạc Sảnh `background_0/1.ogg`, nút bật/tắt **Nhạc nền & SFX** lưu `PlayerPrefs` (`"Music"`, `"SFX"`).

---

## 2. Đường dẫn Asset đã kiểm chứng (Tái sử dụng asset ĐÃ CÓ trong `BoomBa`)
- **Spine 5 Boss `3.4.02` (đã import từ `P05` trong `Assets/BoomBaAssets/Spine/monster/`):**
  - Ch0: `monster/3` (`Boss01`)
  - Ch1: `monster/6` (`boss_beast`)
  - Ch2: `monster/15` (`boss_dark`)
  - Ch3: `monster/12` (`Boss04_jelly`)
  - Ch4: `monster/9` (`03_golem`)
  - *(TUYỆT ĐỐI KHÔNG import `monster/25` `3.6.35` hoặc `monster/28` `3.6.39`!)*
- **Spine VFX `stageclear` (`3.4.02`, đã import từ `P05`):** `Assets/BoomBaAssets/Spine/effect/stageclear/` (`StageClear`).
- **Database (đã có trong `Assets/BoomBaAssets/Database/`):** `map.txt`, `element_monster.json`.
- **UI Icons (đã có trong `Assets/BoomBaAssets/UI_Original/`):**
  - Ngũ hành: `common/nguhanh/{set,cay,nuoc,lua,dat}.png`
  - Map Boss: `roomscene/{map_boss,Lock,star,star_0,star_1,complete_map,complete_map_3star}.png`
- **Audio (đã có trong `Assets/BoomBaAssets/Sounds/`):** `ReadyGo.ogg`, `Battle_Grass_0.ogg`, `Battle_Grass_1.ogg`, `Battle_Grass_2.ogg`, `Battle_Grass_3.ogg`, `Battle_Ice.ogg`, `background_0.ogg`, `background_1.ogg`, `clearStage.ogg`, `button_click.ogg`.

---

## 3. Thông số chuẩn gốc (chi tiết tại `01_specs/P08_campaign_boss_element_audio_spec.md`)
- **`BossController.cs`:** Shield (`STATUS_IMMORTAL=4`), Block (`"Block"` `#FFCC33`, red `0.5f`), Attack (`ANI_ATTACK=7` hoặc `8/9/10`, `lockMove` đến khi `AnimationEndListener`).
- **5 Hệ Ngũ Hành (`Util.cs:14-29`):** `0=Thuong (#FFFFFFFF)`, `1=Set (#FFFF00FF)`, `2=Cay (#00FF00FF)`, `3=Nuoc (#00FFFFFF)`, `4=Lua (#FF0000FF)`, `5=Dat (#D68900FF)`. Chu trình offline: `Set > Nuoc > Lua > Cay > Dat > Set` (`+25%` / `-15%`).
- **Audio (`GGSoundManager.cs`):** `PlayerPrefs` `"Music"` / `"SFX"` (default `1`); `ReadyGo` 1 lần lúc bắt đầu trận sau đếm ngược `3s`.

---

## 4. Kế hoạch chỉnh sửa / tạo mới trong `BoomBa`
1. **Hệ Ngũ Hành (`Assets/_Project/Scripts/Data/ElementSystem.cs`):**
   - Đọc `element_monster.json`, cung cấp `GetElementColor(int)`, `GetElementName(int)`, `GetElementMultiplier(int atkType, int defType)`, `GetElementIcon(int)`.
2. **Boss đa pha (`Assets/_Project/Scripts/Monster/BossController.cs` & cập nhật `MonsterSpawner.cs`):**
   - Kế thừa/mở rộng `MonsterController`: gắn VFX `Shield` (`3.4.02`) khi kích hoạt khiên bất tử theo chu kỳ (VD: mỗi `12s` bật khiên `3s` — đánh vào hiện `"Block"` `#FFCC33` + nháy đỏ `0.5f`), mỗi `5s` phát `Attack`/`Attack_Down/Right/Top` (khóa di chuyển tới khi kết thúc anim) và bắn tia cảnh báo quanh Boss.
   - Khi có `BossController` sống trong trận, `BattleHUD` hiện thanh HP Boss trên đầu màn hình.
   - `MonsterSpawner`: hỗ trợ `SpawnStageFromMapTxt(int stageId)` đọc chính xác `data_monster`, `hp`, `atk`, `gold`, `exp` từ `map.txt`.
3. **Chiến dịch PvE (`Assets/_Project/Scripts/UI/CampaignPanelController.cs`):**
   - Thêm nút **"Chiến Dịch"** trong `LobbyScene`: mở panel hiển thị **15 ải** (*Khu rừng 1–10* gặp `Boss01`, *Bắc cực 11–15*) + hàng **5 Boss Thử Thách** (`Boss01`, `boss_beast`, `boss_dark`, `Boss04_jelly`, `03_golem`).
   - Lưu mở khóa ải & số sao `0..3` bằng `GameSessionConfig` (`CampaignUnlockedStage`, `StageStars_<id>`), hiển thị tổng sao `X/30` cho Chương 1.
4. **Audio Polish (`Assets/_Project/Scripts/Core/AudioManager.cs`, `GameManager.cs`, `BattleHUD.cs`):**
   - Đọc/ghi `PlayerPrefs` `"Music"` & `"SFX"`.
   - Thêm đếm ngược ngắn & phát **`ReadyGo.ogg`** khi vào trận.
   - Tự chọn nhạc nền trận theo theme map (`Ice` → `Battle_Ice.ogg`, theme khác → random `Battle_Grass_0..3.ogg`); Sảnh luân phiên `background_0/1.ogg`.
   - Thêm 2 nút toggle **Music / SFX** gọn trong `PausePanel` và góc `LobbyScene`.
   - Khi thắng ải PvE, phát VFX `stageclear` (`StageClear`) + `clearStage.ogg`.
5. **Editor Tool (`Assets/_Project/Editor/P08CampaignAudioBuilder.cs`):**
   - Menu **`BoomBa/P08/Build Campaign UI & Audio Controls`**: gắn icon Ngũ hành, tạo panel Chiến dịch trong `LobbyScene.unity`, gắn Boss HP Bar & toggle Music/SFX vào `BattleScene.unity`.

---

## 5. Ràng buộc an toàn Unity 6 (2D URP & Spine 3.4)
- **KHÔNG** import `monster/25` hoặc `monster/28`.
- Mọi Spine Boss & VFX `stageclear` giữ `pmaVertexColors = false` và shader URP 2D (không hồng shader).
- Không sửa hỏng `P02`–`P07`.

---

## 6. Checklist Kiểm thử Play Mode & Tiêu chí DONE
- [ ] Menu `BoomBa/P08/Build Campaign UI & Audio Controls` chạy sạch, `Unity Console = 0 errors`.
- [ ] Test **Chiến dịch:** mở panel trong `LobbyScene` thấy đủ 15 ải + 5 Boss `3.4.02`, chọn **Ải 10 (`Boss01`)** vào trận.
- [ ] Test **`BossController`:** Boss hiện thanh HP trên HUD, có pha khiên bất tử (trúng bom hiện `"Block"` `#FFCC33` + nháy đỏ `0.5s`), phát `Attack` không bị kẹt.
- [ ] Test **Ngũ hành:** bom khắc hệ gây thêm sát thương & hiện `"Khắc chế!"`.
- [ ] Test **Audio:** phát `ReadyGo.ogg` khi bắt đầu trận, map `Ice` phát `Battle_Ice.ogg`, toggle Music/SFX tắt/bật được và lưu qua `PlayerPrefs`.
- [ ] Chụp ảnh xác nhận: `Assets/Screenshots/p08_boss_campaign.png`.
- [ ] Ghi báo cáo ngắn gọn vào `_handoff/03_done/P08_report.md` và cập nhật `P08 = DONE` trong `_handoff/00_BOARD.md`.
