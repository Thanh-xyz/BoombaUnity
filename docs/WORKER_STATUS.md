# Worker Status — Boom Bá Online (Offline Continuous Orchestration)

Cập nhật lần cuối: 2026-12-30 (Loop 1 — Initializing)

| Worker | Model / Key | Vai trò | Task hiện tại | Phạm vi sở hữu (File Lock) | Trạng thái |
|---|---|---|---|---|---|
| **13** | `worker13/gpt-6.3-astra` | Bug Hunter & Debugging | `T-101`: Deep C# Runtime/Logic/Physics/UI Bug Hunt | Read-Only `Assets/_Project/Scripts/` (Loop 1) | `Running` |
| **14** | `worker14/gpt-6.3-astra` | Unity MCP & Implementation | `T-102`: Unity MCP Scene/Prefab/MissingRef Audit & EditMode Tests | Exclusive owner of `unityMCP` | `Running` |
| **15** | `worker15/gpt-6.3-astra` | Original Game Verification & QA | `T-103`: Deep Gameplay/Combat/Damage/VFX/UI Parity QA vs APK 1.5.0 | Read-Only `ExportedUnityProject/`, `MetaBomb_Exported/`, `_handoff/03_done/screenshots/` | `Running` |

## Quy tắc an toàn
- **1 phiên duy nhất / 1 key** (`worker13`, `worker14`, `worker15`).
- **CHƯA triển khai Online / Backend / Multiplayer.**
- **Không 2 worker cùng sửa 1 file hoặc cùng gọi `unityMCP`.**
