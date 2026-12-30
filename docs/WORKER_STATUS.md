# Worker Status — Boom Bá Online (Offline Continuous Orchestration)

Cập nhật lần cuối: 2026-12-30 (Loop 5 — Running, Safe Phased Separation)

| Worker | Model / Key | Vai trò | Task hiện tại | Phạm vi sở hữu (File Lock) | Trạng thái |
|---|---|---|---|---|---|
| **13** | `worker13/gpt-6.3-astra` | Bug Hunter & Debugging | `T-501`: Fix `BUG-011` (`MonsterController` contact cooldown) & `BUG-012` (`GameManager` Material poison % scaling) + Unit Test #12 | `MonsterController.cs`, `GameManager.cs`, `BoomBaRegressionTests.cs` | `Running` |
| **14** | `worker14/gpt-6.3-astra` | Unity MCP & Implementation | `T-502`: Dọn sạch 3 warning `CS0618` duy nhất trong Editor (`P18AuthenticArtBuilder.cs`, `UI13ExplorationRoomBossBuilder.cs`) | `P18AuthenticArtBuilder.cs`, `UI13ExplorationRoomBossBuilder.cs` | `Running` |
| **15** | `worker15/gpt-6.3-astra` | Original Game Verification & QA | `T-503`: Rà soát luồng Offline End-to-End (Login, Room, Arena, Clan, Social, Missions, Mail, VIP, Events) tìm lỗi logic/UI còn sót | Read-Only (`Scripts/UI/`, `Scripts/Core/`) | `Running` |

## Lịch sử vòng trước
- **Loop 1 (`DONE`):** 3/3 `rc=0`. 0 Missing Scripts trên 1,944 GameObjects.
- **Loop 2 (`VERIFIED`):** Fixed `BUG-005`, `BUG-006`; **10/10 EditMode tests PASS**, 0 errors (`d375fda`).
- **Loop 3 (`VERIFIED`):** Fixed `BUG-007` trên `BattleScene.unity`; xác nhận 11/11 Pet & 11/11 Item PASS (`708810b`).
- **Loop 4 (`VERIFIED`):** Fixed `BUG-008`, `BUG-009`, `BUG-010`; **11/11 EditMode tests PASS (0.81s)**, 0 errors; phát hiện `BUG-011` (quái đánh mỗi frame), `BUG-012` (độc Tinh Thạch) & 3 warning `CS0618`.
