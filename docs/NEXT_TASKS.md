# Next Tasks — Boom Bá Online (3-Worker Continuous Queue)

Cập nhật lần cuối: 2026-12-30 (Loop 2 Running)

## Đang chạy (Loop 2)
- **`T-201` [P1] — Worker 13:** Sửa `BUG-005` (`UnitStats.cs` slow/boost multiplier) & `BUG-006` (`BattleHUD.cs` stamina check + `GetStageEnergyCost`), bổ sung 2 Unit Tests mới vào `BoomBaRegressionTests.cs` (tổng 10 tests).
- **`T-202` [P2] — Worker 14:** Kiểm tra & gán `GridManager.caltropsSprite` (`nail.png`) & `pitSprite` (`Pit.png`) trên `BattleScene.unity` qua `unityMCP`, kiểm tra `BombManager`/`MonsterSpawner` trên `BattleScene`, chạy kiểm tra Console.
- **`T-203` [P1] — Worker 15:** Lập bảng đối chiếu chi tiết 7 Hero Skills + 11 Pet Skills + 11 Battle Items giữa code thực thi hiện tại (`HeroSkillController`, `PetSkillController`, `BattleConsumableController`) và DB gốc (`character.txt`, `pet.txt`, `item_consume.txt`).

## Hàng đợi tiếp theo (Loop 3)
- **`T-301` — Orchestrator & Worker 14:** Chạy `run_tests` (EditMode 10/10 PASS) & `read_console` (0 errors) xác nhận toàn bộ sửa đổi của Loop 2 → Commit sạch vào Git.
- **`T-302` — Worker 13 & 14:** Sửa mọi sai lệch P0/P1 từ bảng đối chiếu `T-203` (7 Hero / 11 Pet / 11 Battle Items).
- **`T-303` — Worker 15:** QA xác minh lại sau khi sửa + đối chiếu sâu Boss AI & 8 map có cảnh báo.
