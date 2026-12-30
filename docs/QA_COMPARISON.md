# QA Comparison — Boom Bá Online (Clone vs Original APK 1.5.0 & MetaBomb)

Cập nhật lần cuối: 2026-12-30 (Post Loop 3 — `T-303` Verified)

## 1. Mốc đối chiếu
- **Game gốc (Luật & Code C#):** `ExportedUnityProject` (`Boom Bá Online`, `bundleVersion: 1.5.0`, `Grepgame`)
- **Kho Asset / DB / Prefab:** `MetaBomb_Exported` (`294/294` DB, `43/43` Audio `.ogg`, `267/267` Maps, `117` Hero/Skin, `69` Bom, `16` Pet, `28` Quái/Boss, `18` Danh hiệu, `5` UFO)
- **Phạm vi hiện tại:** **100% Offline/Local** (CHƯA triển khai Online).

## 2. Bảng đối chiếu tổng hợp
| Hạng mục | Kết quả QA | Ghi chú bằng chứng |
|---|---|---|
| **Build & Data Loading** | `VERIFIED` | 20/20 loader qua `BoomBaAssetPaths` (`StreamingAssets`), Build Linux64 `Succeeded` (`338.64 MB`), `294/294` DB khớp byte. |
| **Scene Integrity (3 Scenes)** | `VERIFIED` | 0 Missing Scripts trên 1,944 GameObjects; `caltropsSprite`/`pitSprite` đã gán trên `BattleScene.unity`; 0 Console Errors. |
| **11 Pet Skills (`pet.txt`)** | `PASS` | `T-303` xác nhận 11/11 Pet khớp cooldown, duration, effect, range. |
| **11 Battle Items (`18, 38..47`)** | `PASS` | `T-303` xác nhận IDs & effects khớp `item_consume.txt` (cooldown mặc định 6s do DB không khai báo). |
| **7 Hero Skills (`character.txt`)** | `PASS (6/7) / NOTE (ID 2)` | 6/7 khớp 100%; Hero 2 (Lá chắn) `character.txt:54` có `duration: 4` (mô tả text L47 ghi 3s — DB gốc tự mâu thuẫn, code bám trường `duration: 4`). |
| **Battle Physics & Status** | `VERIFIED (Loop 2)` | Đã sửa `BUG-005` (`UnitStats` slow/boost độc lập) & `BUG-006` (`BattleHUD` stamina check), **10/10 EditMode tests PASS**. |
| **Shop & Lobby Economy** | `FIXING (Loop 4)` | Đang sửa `BUG-008` (`ClaimOnlineReward` spam), `BUG-009` (Shop Bom dup), `BUG-010` (Shop Gadget 6 ô đầy). |
| **Boss AI & PvE Modes** | `AUDITING (T-403)` | Worker 15 đang đối chiếu `BossController`, `MonsterController`, `BotController` với APK 1.5.0. |
