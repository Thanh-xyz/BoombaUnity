# T-703 — Worker 15 (worker15/gpt-6.3-astra) — qa_audio_callers_and_original_vfx_assets
- Exit: `0` | Duration: `328.4s` | ToolCalls: `3` | Retries: `0` | Tokens: `in=21977, out=1794`

## Kết quả QA vòng 7 (T-703)

### 1. Audio SFX callers

Đối chiếu các method trong `Assets/_Project/Scripts/Core/AudioManager.cs` với toàn bộ lời gọi trong `Assets/_Project/Scripts/**/*.cs`. **Chưa tìm thấy caller gameplay** cho các SFX sau:

- `PlayThrowBomb` — `AudioManager.cs:131`; có caller tại `Bomb/Bomb.cs:270`.
- Chỉnh lại: **có caller**, không thiếu.
- `PlayBearTrap` — `AudioManager.cs:138`; có caller tại `Bomb/BearTrap.cs:67,88` và `Player/HeroSkillController.cs:144`.
- `PlayAmulet` — `AudioManager.cs:139`; có caller tại `Player/PetSkillController.cs:193`.
- `PlayRadar` — `AudioManager.cs:140`; có caller tại `Player/PetSkillController.cs:121`.
- `PlayRescue` — `AudioManager.cs:141`; có caller tại `Player/UnitStats.cs:684`.
- `PlayCaltrops` — `AudioManager.cs:143`; có caller tại `Player/PlayerController.cs:385` và `AI/BotController.cs:204`.

**Các method thực sự chưa có caller trong script gameplay:**

- `PlayButtonClick` — `AudioManager.cs:147`.
- `PlayAlert` — `AudioManager.cs:148`. Có sự kiện Sudden Death tại `Core/GameManager.cs:163-165` và HUD đăng ký xử lý tại `UI/BattleHUD.cs:239`; chưa thấy phát alert.
- `PlayOpenChest` — `AudioManager.cs:149`.
- `PlayLevelUp` — `AudioManager.cs:150`.
- `PlayBombInvisible` — `AudioManager.cs:151`. Có trạng thái vô hình được đặt tại `Player/UnitStats.cs:348`; nhánh skill Tinh Linh tại `Player/PetSkillController.cs:263`; chưa thấy gọi SFX này.
- `PlayAntiRadar` — `AudioManager.cs:152`.
- `PlayStealShield` — `AudioManager.cs:153`.
- `PlayCrabAttack` — `AudioManager.cs:154`.
- `PlayPopsicleBreaker` — `AudioManager.cs:155`.
- `PlayLens` — `AudioManager.cs:156`. Item 43 được khai báo là `RevealLens` tại `Battle/BattleConsumableController.cs:21,101`; chưa thấy caller SFX.

Các method trên có thể là khoảng trống âm thanh nếu gameplay tương ứng đang được triển khai; riêng các method như `PlayOpenChest`, `PlayCrabAttack`, `PlayPopsicleBreaker` cần xác nhận feature hiện có trước khi đánh dấu lỗi.

### 2. VFX Mermaid & Fire trong export gốc

Trong `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/`:

- **Không thấy tên file chứa** `mermaid`, `hypno`, `charm` hoặc `sleep`.
- Có asset `Resources/images/homescene/circle.png` (kèm `.asset` và `.meta`), nhưng đây là circle dùng trong nhánh `homescene`, không có dấu hiệu từ tên cho thấy là Spine/VFX Mermaid.
- Có VFX liên quan fire:
  - `Resources/spine/effect/fire/fire.png` và các atlas `.asset` `fire_0`–`fire_9`.
  - `Resources/images/sprites/effect/fire.anim`, `Fire.prefab`, `Eff_fire.prefab`, `Eff_Fireball.prefab`, `Fireball.prefab` cùng controller/animation liên quan.

Trong project hiện tại, Mermaid tạo zone ở `Player/HeroSkillController.cs:213-233`; sprite circle procedural được lấy/tạo bởi `GetOrCreateCircleSprite()` tại `HeroSkillController.cs:282-313`. Asset circle gốc có thể đáng kiểm tra trực quan, nhưng tìm kiếm tên chưa xác nhận đây là VFX Mermaid phù hợp.

### Tiêu chí nghiệm thu

- **SFX:** mỗi hành động có SFX gốc gọi đúng `AudioManager.Play*()` tại nhánh gameplay thực thi; kiểm tra cụ thể Lens/item 43, invisibility/item 46, alert khi Boss Enrage hoặc Sudden Death, và các feature đang dùng những method còn thiếu.
- **VFX:** Mermaid zone dùng asset VFX phù hợp có thể nhận diện từ export gốc (sprite/Spine) thay cho circle procedural; fire effect được xác nhận bằng asset gốc hiện có.
