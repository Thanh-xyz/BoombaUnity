# Worker Status — Boom Bá Online (Offline Continuous Orchestration)

Cập nhật lần cuối: 2026-12-30 (Loop 3 — Running, Safe Phased Separation)

| Worker | Model / Key | Vai trò | Task hiện tại | Phạm vi sở hữu (File Lock) | Trạng thái |
|---|---|---|---|---|---|
| **13** | `worker13/gpt-6.3-astra` | Bug Hunter & Debugging | `T-301`: Deep C# Bug Hunt trên toàn bộ Lobby/Equip/Shop/Upgrade/Room controllers | Read-Only (không sửa C# trong pha MCP) | `Running` |
| **14** | `worker14/gpt-6.3-astra` | Unity MCP & Implementation | `T-302`: Gán `caltropsSprite`/`pitSprite` (`nail.png`/`Pit.png`) trên `BattleScene.unity` qua `unityMCP` & kiểm tra Console | Exclusive owner of `unityMCP` & `BattleScene.unity` | `Running` |
| **15** | `worker15/gpt-6.3-astra` | Original Game Verification & QA | `T-303`: Ma trận đối chiếu 7 Hero / 11 Pet / 11 Battle Items vs `character.txt`, `pet.txt`, `item_consume.txt` | Read-Only (`Scripts/Player/` & `Database/`) | `Running` |

## Lịch sử vòng trước
- **Loop 1 (`DONE`):** 3/3 workers `rc=0`. Tìm thấy `BUG-005`, `BUG-006`, `BUG-007`; 0 Missing Scripts trên 1,944 GameObjects.
- **Loop 2 (`VERIFIED`):** Worker 13 sửa xong `BUG-005` (`UnitStats`) & `BUG-006` (`BattleHUD`) + thêm 2 Unit Tests; Orchestrator vá 1 dòng thiếu `using BoomBa.UI;`, chạy Unity Test Runner xác nhận **10/10 EditMode tests PASS (0.85s), 0 Console errors**. Rút kinh nghiệm tách pha không sửa C# song song với `unityMCP` để tránh domain reload reset WebSocket.
