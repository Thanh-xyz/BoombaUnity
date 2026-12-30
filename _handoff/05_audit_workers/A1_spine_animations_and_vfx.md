# Audit Report A1 (spine_animations_and_vfx)
- Worker: `worker13/gpt-6.3-astra` | Exit: `0` | Duration: `357.6s` | ToolCalls: `10` | Retries: `2` | Tokens: `in=59364, out=3252`

## 1. Parity Score (0-100%) & Những gì đã chuẩn gốc

**Parity A1 — Spine/Animation/VFX: 96%.** Đây là điểm cho phạm vi A1 đã kiểm tra, không phải điểm parity toàn bộ game.

Đã xác nhận trong project hiện tại:

- **117/117 Hero/Skin, 16/16 Pet, 18/18 Danh hiệu Spine và 5/5 UFO** đều có JSON Spine tương ứng.
- **28/28 Monster/Boss** và các Spine UI Sảnh được import; danh mục Spine có hiện diện trong `Assets/BoomBaAssets/FullEquipRosterCatalog.asset`.
- Đối chiếu các JSON có cùng đường dẫn trong bộ Spine chính: **không phát hiện animation key khác nhau**. Những tên gọi như `Idle_Down`, `Run_Top`, `Die`, `Idle` và các tên VFX được code gọi có fallback phù hợp trong các chỗ đã kiểm tra.
- Các sửa cũ về VFX Spine, pet tiến hóa, shader và sorting layer đã được ghi nhận là hoàn tất trong `_handoff/00_BOARD.md`; không tính lại những lỗi đó nếu trạng thái file hiện tại xác nhận đã sửa.

## 2. Danh sách sai lệch / thiếu sót THẬT CÒN TỒN TẠI (P0 / P1 / P2)

- **[P1] Thiếu Spine của hai bomb skin 53 và 54** | Mảng: `Asset/Extract`
  - **Game gốc:** Có đầy đủ Spine của hai bomb tại `.../MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/53/Boom53.json` và `.../bomb/54/Boom54.json`, cùng atlas, PNG và `SkeletonData.asset`.
  - **BoomBa hiện tại:** `Assets/BoomBaAssets/Spine/bomb/` chỉ có **67 JSON**; không có `bomb/53/Boom53.json` hoặc `bomb/54/Boom54.json`. `Assets/BoomBaAssets/FullEquipRosterCatalog.asset` vẫn liệt kê ID `53` và `54` ở khoảng dòng 120–122, nên roster có ID nhưng asset Spine tương ứng chưa có trong thư mục hiện tại.
  - **Cách sửa chuẩn gốc:** Trích xuất/import trọn bộ Spine `Boom53` và `Boom54` — JSON, atlas, PNG, material và SkeletonData — rồi gán đúng SkeletonData cho hai ID trong catalog.

- **[P2] Vùng thôi miên Mermaid vẫn là vòng tròn procedural thay vì VFX Spine/sprite gốc** | Mảng: `VFX`
  - **Game gốc:** Trong bộ Spine gốc có các VFX dùng cho kỹ năng và hiệu ứng (`Resources/pack/spine` cùng các asset hiệu ứng của MetaBomb); riêng đối chiếu hiện tại chưa xác định được asset gốc Mermaid nào để khẳng định tên bộ thay thế.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Player/HeroSkillController.cs:213–233` tạo `MermaidHypnosisZone`, gọi `GetOrCreateCircleSprite()` ở dòng 228 và tự scale vòng tròn theo bán kính.
  - **Cách sửa chuẩn gốc:** Đối chiếu lại hiệu ứng Mermaid trong asset gốc MetaBomb rồi thay vòng tròn procedural bằng đúng asset đó; không tự gán tên Spine khi chưa xác minh được asset tương ứng.

- **[P2] VFX lửa của Pet có fallback procedural còn tồn tại** | Mảng: `VFX`
  - **Game gốc:** Bộ Spine hiệu ứng lửa có trong `Resources/pack/spine`/MetaBomb và BoomBa đã có `Assets/BoomBaAssets/Spine/effect/fire/Pet.json`.
  - **BoomBa hiện tại:** `Assets/_Project/Scripts/Player/PetSkillController.cs:421–450` dùng Spine khi `fireVfx != null`, nhưng nhánh `else` tại dòng 443–450 vẫn dựng `SpriteRenderer` procedural qua `GetOrCreateFireSprite()`.
  - **Cách sửa chuẩn gốc:** Đảm bảo `fireVfx` được gán ở mọi đường tạo hiệu ứng lửa của Pet; bỏ fallback procedural nếu mục tiêu là luôn hiển thị VFX gốc.

## 3. Asset gốc cần trích xuất thêm (nếu có — ghi đường dẫn nguồn đầy đủ)

- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/53/` — trọn bộ `Boom53` JSON, atlas, PNG, material và SkeletonData.
- `/home/thanh/Documents/1.Projects/boombaonline/assest-boomba/MetaBomb_Exported/ExportedProject/Assets/Resources/pack/spine/bomb/54/` — trọn bộ `Boom54` JSON, atlas, PNG, material và SkeletonData.
- Chưa kết luận có asset Mermaid cụ thể nào cần trích xuất: cần xác định đúng hiệu ứng Mermaid trong cây asset gốc MetaBomb trước khi nêu đường dẫn/tên asset chuẩn.
