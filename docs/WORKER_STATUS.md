# Worker Status — Boom Bá Online (Offline Continuous Orchestration)

Cập nhật lần cuối: 2026-12-30 (Loop 4 — Running, Safe Phased Separation)

| Worker | Model / Key | Vai trò | Task hiện tại | Phạm vi sở hữu (File Lock) | Trạng thái |
|---|---|---|---|---|---|
| **13** | `worker13/gpt-6.3-astra` | Bug Hunter & Debugging | `T-401`: Fix `BUG-008` (`ClaimOnlineReward` cooldown), `BUG-009` (Shop Bomb dup buy), `BUG-010` (Shop Gadget full-slot buy) + Unit Test #11 | `LobbySceneController.cs`, `ShopAndSellPanelController.cs`, `BoomBaRegressionTests.cs` | `Running` |
| **14** | `worker14/gpt-6.3-astra` | Unity MCP & Implementation | `T-402`: Audit compiler warnings & Prefab/Builder hygiene (Read-Only during W13 C# edit; runs `unityMCP` verification in Phase B) | Read-Only `Assets/_Project/Editor/` | `Running` |
| **15** | `worker15/gpt-6.3-astra` | Original Game Verification & QA | `T-403`: Đối chiếu Boss AI, Quái 28 loại, Đi Săn / Tinh Thạch / WorldBoss / Zombie vs APK 1.5.0 | Read-Only (`Monster/`, `AI/`, APK `BossController.cs`) | `Running` |

## Lịch sử vòng trước
- **Loop 1 (`DONE`):** 3/3 `rc=0`. Tìm `BUG-005`, `BUG-006`, `BUG-007`; 0 Missing Scripts trên 1,944 GameObjects.
- **Loop 2 (`VERIFIED`):** Sửa `BUG-005` & `BUG-006`, chạy Unity Test Runner đạt **10/10 PASS (0.85s), 0 Console errors**, pushed commit `d375fda`.
- **Loop 3 (`VERIFIED`):** 3/3 `rc=0` (6m53s). Worker 14 gán `caltropsSprite`/`pitSprite` trên `BattleScene.unity` (`BUG-007` VERIFIED, 0 errors); Worker 15 xác nhận **11/11 Pet Skills & 11/11 Battle Items PASS**; Worker 13 phát hiện **3 bug kinh tế P1** (`BUG-008`, `BUG-009`, `BUG-010`).
