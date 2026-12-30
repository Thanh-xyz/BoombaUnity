# QA Comparison — Boom Bá Online (Clone vs Original APK 1.5.0 & MetaBomb)

Cập nhật lần cuối: 2026-12-30 (Loop 1 baseline)

## 1. Mốc đối chiếu
- **Game gốc (Luật & Code C#):** `ExportedUnityProject` (`Boom Bá Online`, `bundleVersion: 1.5.0`, `Grepgame`)
- **Kho Asset / DB / Prefab:** `MetaBomb_Exported` (`294/294` DB, `43/43` Audio `.ogg`, `267/267` Maps, `117` Hero/Skin, `69` Bom, `16` Pet, `28` Quái/Boss, `18` Danh hiệu, `5` UFO)
- **Phạm vi hiện tại:** **100% Offline/Local** (chưa triển khai Online).

## 2. Bảng đối chiếu tổng quan (trước Loop 1)
| Hạng mục | Hiện trạng BoomBa | Sai lệch / Điểm cần QA sâu ở Loop 1 | Mức độ ưu tiên |
|---|---|---|---|
| **Build & Data Loading** | Đã chuyển 20/20 loader sang `StreamingAssets`, Build Linux64 `Succeeded` (`338.64 MB`) | Kiểm tra không còn lỗi load file ở mọi màn hình | `VERIFIED` |
| **PvE 140 Ải (`map.txt`)** | Đã nối `m.hp`, `m.atk`, `energy`, `times_atk`, `28/28` Spine quái, nhận diện Boss thật | Kiểm tra `drop_item`, cân bằng HP/ATK thực tế khi đánh ải 1 / 10 / 70 / 1001 | `P1` |
| **Battle Combat & Physics** | Ngòi nổ `3.0s`, nổ dây chuyền đồng thời, linger `0.28s`, ATK Bom đã cộng vào `UnitStats` | Đối chiếu `Bomb.ComputeDamage()`, cua góc 12 hướng `GameInput.cs`, `PushBomb/Gloves/Superman`, debuff `BURNING/CHAOTIC/AUTO_BOOMB/RADAR` | `P1` |
| **7 Heroes, 11 Pets, 11 Items** | Đủ roster & nhánh skill | Đối chiếu chi tiết timing/CD/VFX/SFX từng skill & item với APK | `P1` |
| **UI/UX & Audio** | `Hinh_1.png` Lobby, 7 tab Trang bị, 43/43 `.ogg` đã nối | Kiểm tra kỹ ảnh chụp thực tế & Missing Ref trong cả 3 scene | `P2` |
