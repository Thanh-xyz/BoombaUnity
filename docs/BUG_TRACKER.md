# Bug Tracker — Boom Bá Online (Offline)

Cập nhật lần cuối: 2026-12-30 (Loop 1 baseline — post `BUILD_FIX_01`, `PVE_DATA_01`, `TEST_SUITE_01`)

| ID | Mức độ | Mô tả | Nguyên nhân gốc | File / Thành phần | Worker | Tiêu chí nghiệm thu | Trạng thái |
|---|---|---|---|---|---|---|---|
| `BUG-001` | `P1` | `MermaidHypnosisZone` & nhánh fallback lửa Pet vẫn dùng sprite procedural (`GetOrCreateCircleSprite` / `GetOrCreateFireSprite`) | Thiếu wiring VFX gốc ở mọi đường spawn | `HeroSkillController.cs`, `PetSkillController.cs` | 13 / 14 | Luôn dùng Spine/sprite VFX gốc, không còn hình tròn/vuông vẽ code khi có asset | `OPEN` |
| `BUG-002` | `P1` | Công thức `Bomb.ComputeDamage()` (`AttackPower * 0.35 + 12%`) & cân bằng sát thương PvE/Boss chưa đối chiếu chặt với APK 1.5.0 (`GameState.cs`) | Dùng công thức tạm thời khi dựng prototype | `Bomb.cs`, `UnitStats.cs` | 15 → 13 | Có bằng chứng đối chiếu APK/DB và test Unit/PlayMode PASS | `OPEN` |
| `BUG-003` | `P2` | Cần kiểm tra toàn bộ 3 Scene (`LoginScene`, `LobbyScene`, `BattleScene`) xem có Missing Script, Missing Sprite, Missing AudioClip, hoặc warning ẩn khi chạy Play Mode không | Chưa quét sâu qua Unity MCP sau 3 gói gần nhất | `LoginScene.unity`, `LobbyScene.unity`, `BattleScene.unity` | 14 | 0 Missing Script, 0 Console Error, 8/8 EditMode tests PASS | `IN_PROGRESS` |
| `BUG-004` | `P2` | Kiểm tra 8 map có cảnh báo trong `_handoff/MAP_AUDIT_REPORT.md` & tương tác thực tế của 12 hướng cua góc / bẫy / băng chuyền | Cần đối chiếu runtime & APK `GameInput.cs` | `GridManager.cs`, `PlayerController.cs` | 13 / 15 | 0 kẹt nhân vật, cua góc mượt chuẩn APK | `OPEN` |
