# T-102 — Worker 14 (worker14/gpt-6.3-astra) — unity_mcp_scene_and_tests_audit
- Exit: `0` | Duration: `391.4s` | ToolCalls: `9` | Retries: `0` | Tokens: `in=20772, out=2096`

## Báo cáo T-102 — kiểm tra Unity Editor

- **Unity instance:** `BoomBa` — Unity `6000.0.85f2`.
- **Console:** truy vấn 50 entry gần nhất lọc Error/Warning trả về **0 log entries**.
- **EditMode tests:** lần chạy không lọc hoàn tất **8/8** (`completed=8`, `total=8`, job `succeeded`, không có failure trong tiến trình). Unity MCP không trả summary cuối cùng (`result=null`), nên không xác nhận được số `passed` từ summary. Lần chạy chỉ lọc `BoomBaRegressionTests` trả **0 tests**; lần chạy toàn bộ EditMode mới thực sự thực thi 8 tests.

### Scene inspection

Đã mở additive để đọc và đóng lại, không lưu scene.

| Scene | GameObjects | Missing Scripts | CanvasScaler |
|---|---:|---:|---|
| `Assets/_Project/Scenes/LoginScene.unity` | 49 | 0 | `LoginCanvas`, mode `1`, reference `1280×720` |
| `Assets/_Project/Scenes/LobbyScene.unity` | 1759 | 0 | `LobbyCanvas`, mode `1`, reference `1280×720` |
| `Assets/_Project/Scenes/BattleScene.unity` | 136 | 0 | `HUDCanvas`, mode `1`, reference `1280×720` |

- **Physics2D:** gravity `(0, -9.81)`, `queriesStartInColliders=True`.
- **Sorting Layers:** `Default`, `Ground`, `Items`, `Obstacles`, `Bombs`, `Characters`, `VFX`, `UI`.
- **Serialized references có giá trị null được phát hiện:**
  - Lobby: một số field trên `EquipPanelController` và `LobbySceneController` (bao gồm `bombIcons` phần tử 15–24).
  - Battle: `AudioManager.bgmSource`, `AudioManager.sfxSource`, `GridManager.overrideMapJson`, `GridManager.caltropsSprite`, `GridManager.pitSprite`, `BattleHUD.nextStageButton`.
- Đây là các field đang null trong serialization; chỉ từ kiểm tra này không thể kết luận tất cả đều là lỗi vì có thể là field tùy chọn.
- Không thấy `BombManager` hoặc `MonsterSpawner` trong các component được kiểm tra ở ba scene này.
